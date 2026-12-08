using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RundomizerAndSelectBoost : MonoBehaviour
{
    public Boost[] boosts;
    private List<Boost> boostsToUse;

    [SerializeField] private Boost[] selectedBoost;

    public TMP_Text nameDisplay;
    public TMP_Text infoDisplay;
    public Image[] iconImage;
    public GameObject selectButton;

    [SerializeField] private int buttonNum;
    [SerializeField] private int upgradeNum;

    [SerializeField] private GameObject[] boostsBorders;
    [SerializeField] private GameObject[] upgradeBorders;

    private void OnEnable()
    {
        int randomIndex;
        Boost selectBoost;
        int totalIcons = 0;
        boostsToUse = new List<Boost>(boosts);

        while (totalIcons < iconImage.Length)
        {
            randomIndex = Random.Range(0, boostsToUse.Count);
            selectBoost = boostsToUse[randomIndex];
            boostsToUse.RemoveAt(randomIndex);
            selectedBoost[totalIcons] = selectBoost;
            iconImage[totalIcons].sprite = selectedBoost[totalIcons].iconSprite;
            iconImage[totalIcons].color = selectedBoost[totalIcons].iconcColor;
            totalIcons++;
        }

        buttonNum = 0;
        upgradeNum = 0;
        nameDisplay.text = selectedBoost[buttonNum].name;
        infoDisplay.text = selectedBoost[buttonNum].boostInfo[upgradeNum];

        if (selectedBoost[buttonNum].selectUpgrade[upgradeNum] == true)
        {
            selectButton.SetActive(true);
        }
        else
        {
            selectButton.SetActive(false);
        }

        foreach (GameObject border in boostsBorders)
        {
            border.SetActive(false);
        }
        boostsBorders[0].SetActive(true);

        foreach (GameObject border in upgradeBorders)
        {
            border.SetActive(false);
        }
        upgradeBorders[0].SetActive(true);
    }

    public void EnterName(int num)
    {
        buttonNum = num;
        upgradeNum = 0;
        nameDisplay.text = selectedBoost[num].name;
        infoDisplay.text = selectedBoost[num].boostInfo[0];
        if (selectedBoost[buttonNum].selectUpgrade[upgradeNum] == true)
        {
            selectButton.SetActive(true);
        }
        else
        {
            selectButton.SetActive(false);
        }

        foreach (GameObject border in boostsBorders)
        {
            border.SetActive(false);
        }
        boostsBorders[num].SetActive(true);

        foreach (GameObject border in upgradeBorders)
        {
            border.SetActive(false);
        }
        upgradeBorders[0].SetActive(true);
    }

    public void EnterInfo(int num)
    {
        upgradeNum = num;
        infoDisplay.text = selectedBoost[buttonNum].boostInfo[num];

        if (selectedBoost[buttonNum].selectUpgrade[upgradeNum] == true)
        {
            selectButton.SetActive(true);
        }
        else
        {
            selectButton.SetActive(false);
        }

        foreach (GameObject border in upgradeBorders)
        {
            border.SetActive(false);
        }
        upgradeBorders[num].SetActive(true);
    }

    public void Select()
    {
        Boost currentBoost = selectedBoost[buttonNum];

        currentBoost.ApplyUpgrade(upgradeNum);
        currentBoost.selectUpgrade[upgradeNum] = false;

        if (upgradeNum == 0)
        {
            for (int i = 1; i <= 4; i++)
            {
                selectedBoost[buttonNum].selectUpgrade[i] = true;
            }
        }
        if  (upgradeNum > 4)
        {

        }
        else
        {
            selectedBoost[buttonNum].selectUpgrade[upgradeNum + 4] = true;
        }
    }
}
