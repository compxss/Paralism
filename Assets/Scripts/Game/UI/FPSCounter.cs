using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;
    [SerializeField] private float interval;

    private float accum;
    private int frames;
    private float timeleft;

    void Start()
    {
        int showFPS = PlayerPrefs.GetInt("ShowFPS", 0);

        ToggleFPSDisplay(showFPS == 1);
    }

    void Update()
    {
        timeleft -= Time.unscaledDeltaTime;
        accum += 1.0f / Time.unscaledDeltaTime;
        frames++;

        if (timeleft <= 0)
        {
            float fps = accum / frames;
            fpsText.text = ((int)fps).ToString();

            timeleft = interval;
            accum = 0.0f;
            frames = 0;
        }
    }

    public void ToggleFPSDisplay(bool textActive)
    {
        fpsText.gameObject.SetActive(textActive);
        enabled = textActive;
    }

    #region KOHCTAHT's
    public static FPSCounter instance;

    void Awake()
    {
        instance = this;
        timeleft = interval;
    }
    #endregion
}
