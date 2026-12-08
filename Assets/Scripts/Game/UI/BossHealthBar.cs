using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private GameObject bossBar;
    [SerializeField] private Image filler;

    [SerializeField] private AnotherEnemyHealth aeh;

    void Update()
    {
        if (aeh == null) return;

        filler.fillAmount = aeh.health / aeh.maxHealth;
    }

    public void BossSpawned(AnotherEnemyHealth aehS)
    {
        aeh = aehS;
        bossBar.SetActive(true);
    }

    public void BossDied()
    {
        aeh = null;
        bossBar.SetActive(false);
    }

    #region KOHCTAHT's
    public static BossHealthBar instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
