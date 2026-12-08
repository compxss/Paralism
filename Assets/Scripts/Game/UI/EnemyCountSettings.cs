using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyCountSettings : MonoBehaviour
{
    public static int maxEnemyCount;

    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text count;

    void Start()
    {
        int maxEnemyCountPP = PlayerPrefs.GetInt("MaxEnemyCount", 100);

        maxEnemyCount = maxEnemyCountPP;
        slider.value = maxEnemyCountPP;
        count.text = maxEnemyCountPP.ToString();
    }

    public void SetMaxEnemyCount(float value)
    {
        int intValue = (int)value;
        maxEnemyCount = intValue;
        count.text = intValue.ToString();

        PlayerPrefs.SetInt("MaxEnemyCount", intValue);
        PlayerPrefs.Save();
    }
}
