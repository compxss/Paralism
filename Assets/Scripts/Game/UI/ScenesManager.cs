using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScenesManager : MonoBehaviour
{
    [System.Serializable]
    public class GameUIVariables
    {
        public GameObject gameUI;
        public Image healthLineBar;
        public Image experienceLineBar;
        public TMP_Text levelDisplay;

        public Image vampirismOverhealthLineBar;
    }
    public GameUIVariables gameUIVariables;

    [System.Serializable]
    public class LostUIVariables
    {
        [HideInInspector] public bool lost;
        public GameObject lostUI;
        public TMP_Text killsDisplay;
        public TMP_Text minibossesKillsDisplay;
        public TMP_Text bossesKillsDisplay;
        public TMP_Text levelsDisplay;
        public TMP_Text scoreDisplay;
        public float duration;
        public TMP_Text title;
        public GameObject continueButton;
    }
    public LostUIVariables lostUIVariables;

    [HideInInspector] public bool pause;
    public GameObject pauseUI;

    [HideInInspector] public bool boost;
    public GameObject boostUI;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !lostUIVariables.lost && !boost)
        {
            if (!pause)
            {
                Pause();
            }
            else
            {
                Resume();
            }
        }

        gameUIVariables.healthLineBar.fillAmount = ps.healthVariables.health / ps.healthVariables.maxHealth;
        gameUIVariables.experienceLineBar.fillAmount = ps.experienceVariables.exp / ps.experienceVariables.amountOfExpToLevelUp;
        gameUIVariables.levelDisplay.text = ps.experienceVariables.level.ToString();

        gameUIVariables.vampirismOverhealthLineBar.fillAmount = Mathf.Clamp01(
            Vampirism.instance.tier31.GetCurrentOverhealth() /
            ps.healthVariables.maxHealth *
            Vampirism.instance.tier31.maxVampirismHP);
    }

    private void Pause()
    {
        Time.timeScale = 0f;
        pause = true;
        pauseUI.SetActive(true);
        gameUIVariables.gameUI.SetActive(false);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        pause = false;
        pauseUI.SetActive(false);
        lostUIVariables.lostUI.SetActive(false);
        gameUIVariables.gameUI.SetActive(true);
    }

    public void End(bool isLost)
    {
        if (ps.healthVariables.health <= 0 || !isLost)
        {
            Time.timeScale = 0f;
            lostUIVariables.lost = true;
            gameUIVariables.gameUI.SetActive(false);
            lostUIVariables.lostUI.SetActive(true);

            if (isLost)
            {
                lostUIVariables.title.text = "You Lost";
                lostUIVariables.continueButton.SetActive(false);
            }
            else
            {
                lostUIVariables.title.text = "You Win";
                lostUIVariables.continueButton.SetActive(true);
            }

            StartCoroutine(CountToNum(lostUIVariables.killsDisplay, ps.scoresVariables.kills));
            StartCoroutine(CountToNum(lostUIVariables.minibossesKillsDisplay, ps.scoresVariables.minibossesKills));
            StartCoroutine(CountToNum(lostUIVariables.bossesKillsDisplay, ps.scoresVariables.bossesKills));
            StartCoroutine(CountToNum(lostUIVariables.levelsDisplay, ps.scoresVariables.levels));
            int finalScore = (1 + ps.scoresVariables.kills) * (1 + ps.scoresVariables.minibossesKills * 5) * (1 + ps.scoresVariables.bossesKills * 10) * (1 + ps.scoresVariables.levels);
            StartCoroutine(CountToNum(lostUIVariables.scoreDisplay, finalScore));
        }
    }

    private IEnumerator CountToNum(TMP_Text display, int endNum)
    {
        float elapsed = 0f;

        while (elapsed < lostUIVariables.duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = elapsed / lostUIVariables.duration;
            int currentValue = (int)Mathf.Lerp(0, endNum, progress);

            display.text = currentValue.ToString();
            yield return null;
        }

        display.text = endNum.ToString();
    }

    public void Select()
    {
        Time.timeScale = 1f;
        boost = false;
        boostUI.SetActive(false);
        gameUIVariables.gameUI.SetActive(true);
    }

    #region KOHCTAHT's
    private PlayerStats ps;

    void Start()
    {
        Time.timeScale = 1f;

        ps = PlayerStats.instance;

        gameUIVariables.vampirismOverhealthLineBar.fillAmount = 0f;
    }

    public static ScenesManager instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
