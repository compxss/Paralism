using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    #region Save System
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [SerializeField] private Toggle fpsToggle;
    [SerializeField] private TMPro.TMP_Dropdown fpsDropdown;

    [SerializeField] private Toggle createFileUponExit;

    [SerializeField] private Slider shakeSlider;

    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private TMPro.TMP_Dropdown resolutionDropdown;
    [SerializeField] private Slider pixalateSlider;

    [SerializeField] private Slider aberrationSlider;

    private void LoadAndApplySettings()
    {
        float masterVol = PlayerPrefs.GetFloat("MasterVolumeValue", 1.0f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolumeValue", 1.0f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolumeValue", 1.0f);

        mainMixer.SetFloat("MasterVol", masterVol);
        mainMixer.SetFloat("MusicVol", musicVol);
        mainMixer.SetFloat("SFXVol", sfxVol);

        int targetFPS = PlayerPrefs.GetInt("TargetFPS", 60);
        Application.targetFrameRate = targetFPS;

        masterSlider.value = masterVol;
        musicSlider.value = musicVol;
        sfxSlider.value = sfxVol;

        fpsToggle.isOn = PlayerPrefs.GetInt("ShowFPS", 0) == 1;
        fpsDropdown.value = PlayerPrefs.GetInt("FPSDropdownIndex", 1);

        createFileUponExit.isOn = PlayerPrefs.GetInt("create a file upon exit", 0) == 1;

        shakeSlider.value = PlayerPrefs.GetFloat("CameraShakeIntensity", 1.0f);

        pixalateSlider.value = PlayerPrefs.GetFloat("PixelIntensity", 1.0f);

        aberrationSlider.value = PlayerPrefs.GetFloat("AberrationIntensity", 0.1f);
    }
    #endregion

    #region Sound Settings
    [SerializeField] private AudioMixer mainMixer;

    public void SetMasterVolume(float value)
    {
        float volume = value > 0 ? Mathf.Log10(value) * 20 : -80f;
        mainMixer.SetFloat("MasterVol", volume);

        PlayerPrefs.SetFloat("MasterVolumeValue", value);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float value)
    {
        float volume = value > 0 ? Mathf.Log10(value) * 20 : -80f;
        mainMixer.SetFloat("MusicVol", volume);

        PlayerPrefs.SetFloat("MusicVolumeValue", value);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float value)
    {
        float volume = value > 0 ? Mathf.Log10(value) * 20 : -80f;
        mainMixer.SetFloat("SFXVol", volume);

        PlayerPrefs.SetFloat("SFXVolumeValue", value);
        PlayerPrefs.Save();
    }
    #endregion

    #region FPS
    public void OnFPSToggled(bool isValueActive)
    {
        PlayerPrefs.SetInt("ShowFPS", isValueActive ? 1 : 0);
        PlayerPrefs.Save();

        if (FPSCounter.instance != null)
        {
            FPSCounter.instance.ToggleFPSDisplay(isValueActive);
        }
    }

    public void OnFPSTargetChanged(int index)
    {
        int targetFPS = -1;
        switch (index)
        {
            case 0:
                targetFPS = -1; break;
            case 1:
                targetFPS = 30; break;
            case 2:
                targetFPS = 60; break;
            case 3:
                targetFPS = 120; break;
        }

        Application.targetFrameRate = targetFPS;

        PlayerPrefs.SetInt("FPSDropdownIndex", index);
        PlayerPrefs.SetInt("TargetFPS", targetFPS);
        PlayerPrefs.Save();
    }
    #endregion

    #region create a file upon exit
    public void CreateFileUponExitToggle(bool isValueActive)
    {
        PlayerPrefs.SetInt("create a file upon exit", isValueActive ? 1 : 0);
        PlayerPrefs.Save();
    }
    #endregion

    #region Set Camera Shake Intesity
    public void SetCameraShakeIntesity(float value)
    {
        PlayerPrefs.SetFloat("CameraShakeIntensity", value);
        PlayerPrefs.Save();
    }
    #endregion

    #region Screen
    private Resolution[] resolutions;

    private void SetupResolutionDropdown()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        List<Resolution> uniqueResolutionsList = new List<Resolution>();

        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            if (resolutions[i].width < 1024) continue;

            string option = resolutions[i].width + "x" + resolutions[i].height;

            if (!options.Contains(option))
            {
                options.Add(option);
                uniqueResolutionsList.Add(resolutions[i]);
            }
        }

        resolutions = uniqueResolutionsList.ToArray();

        resolutionDropdown.AddOptions(options);

        for (int i = 0; i < resolutions.Length; i++)
        {
            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
                break;
            }
        }

        int savedResIndex = PlayerPrefs.GetInt("ResolutionIndex", currentResolutionIndex);
        resolutionDropdown.value = savedResIndex;
        resolutionDropdown.RefreshShownValue();

        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        fullscreenToggle.isOn = isFullscreen;

        Screen.fullScreen = isFullscreen;
        if (savedResIndex < resolutions.Length)
        {
            Screen.SetResolution(
                resolutions[savedResIndex].width,
                resolutions[savedResIndex].height,
                isFullscreen);
        }
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;

        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];

        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        PlayerPrefs.Save();
    }
    #endregion

    #region Pixelate Shader
    [SerializeField] private Material pixelateMaterial;
    [SerializeField] private Renderer2DData rendererData;

    private ScriptableRendererFeature pixelFeature;

    private void FindPixelFeatue()
    {
        foreach (var feature in rendererData.rendererFeatures)
        {
            if (feature != null && feature.name == "PixaleteFeature")
            {
                pixelFeature = feature;
                break;
            }
        }
    }

    public void  SetPixelIntensity(float value)
    {
        float pixelCount = Mathf.Lerp(64f, 2048f, value);

        pixelateMaterial.SetFloat("_PixelCount", pixelCount);

        if (pixelFeature != null)
        {
            pixelFeature.SetActive(value < 1.0f);
        }

        PlayerPrefs.SetFloat("PixelIntensity", value);
        PlayerPrefs.Save();
    }
    #endregion

    #region ChromaticAberration
    [SerializeField] private Volume globalVolume;
    private ChromaticAberration chromaticAberration;

    public void SetAberrationIntensity(float value)
    {
        if (chromaticAberration != null)
        {
            chromaticAberration.intensity.value = value;
            chromaticAberration.active = value > 0.01f;
        }

        PlayerPrefs.SetFloat("AberrationIntensity", value);
        PlayerPrefs.Save();
    }
    #endregion

    #region KOHCTAHT's
    void Start()
    {
        QualitySettings.vSyncCount = 0;

        if (globalVolume != null && globalVolume.profile.TryGet<ChromaticAberration>(out var ca))
            chromaticAberration = ca;

        LoadAndApplySettings();

        SetupResolutionDropdown();
        FindPixelFeatue();
        SetAberrationIntensity(PlayerPrefs.GetFloat("AberrationIntensity", 0.1f));
    }
    #endregion
}
