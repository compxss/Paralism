using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectWeapon : MonoBehaviour
{
    public static string weapon;
    public static string attackType;

    [SerializeField] private GameObject loadingUI;
    [SerializeField] private Image loadingLine;

    public void Play()
    {
        StartCoroutine(LoadingScreen());
    }

    IEnumerator LoadingScreen()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
        loadingUI.SetActive(true);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            loadingLine.fillAmount = progress;

            yield return null;
        }
    }

    public void SelectWepon(string WeaponName)
    {
        switch (WeaponName)
        {
            case "Pistol":
                weapon = "Pistol";
                attackType = "bullet";

                break;

            case "Machine Gun":
                weapon = "Machine Gun";
                attackType = "bullet";

                break;

            case "Sniper Rifle":
                weapon = "Sniper Rifle";
                attackType = "bullet";

                break;

            case "Shotgun":
                weapon = "Shotgun";
                attackType = "bullet";

                break;

            case "Burst Rifle":
                weapon = "Burst Rifle";
                attackType = "bullet";

                break;

            case "Knife":
                weapon = "Knife";
                attackType = "slash";

                break;

            case "Claymore":
                weapon = "Claymore";
                attackType = "slash";

                break;

            case "Dual Flyssas":
                weapon = "Dual Flyssas";
                attackType = "slash";

                break;
        }
    }
}
