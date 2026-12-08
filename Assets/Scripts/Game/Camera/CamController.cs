using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamController : MonoBehaviour
{
    public static Action<float, float, float> cameraShake;
    public static Action<float> changeCameraSizeEvent;
    public static Action<Transform> changeFollowTargetEvent;

    [HideInInspector] public CinemachineFramingTransposer transposer;
    private CinemachineBasicMultiChannelPerlin channelPerlin;

    private CinemachineVirtualCamera cam;

    private float camSize;

    private void OnEnable()
    {
        cam = GetComponent<CinemachineVirtualCamera>();
        transposer = cam.GetCinemachineComponent<CinemachineFramingTransposer>();
        channelPerlin = cam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();

        cameraShake += Shake;
        changeCameraSizeEvent += ChangeCameraSize;
        changeFollowTargetEvent += ChangeFollowTarget;
    }

    private void OnDisable()
    {
        cameraShake -= Shake;
        changeCameraSizeEvent -= ChangeCameraSize;
        changeFollowTargetEvent -= ChangeFollowTarget;
    }

    void Shake(float strenght, float time, float fadeTime)
    {
        float intensityModifier = PlayerPrefs.GetFloat("CameraShakeIntensity", 1.0f);

        float finalStrenght = strenght * intensityModifier;

        StartCoroutine(ShakeCam(finalStrenght, time, fadeTime));
    }

    private IEnumerator ShakeCam(float strenght, float time, float fadeTime)
    {
        channelPerlin.m_AmplitudeGain = strenght;

        yield return new WaitForSeconds(time);

        for (float i = 0; i < fadeTime; i += Time.deltaTime)
        {
            channelPerlin.m_AmplitudeGain -= Time.deltaTime * strenght / fadeTime;
            yield return null;
        }
        channelPerlin.m_AmplitudeGain = 0;
    }

    void ChangeCameraSize(float newSize)
    {
        StopCoroutine(ChangeSize(newSize));
        camSize = cam.m_Lens.OrthographicSize;
        StartCoroutine(ChangeSize(newSize));
    }

    private IEnumerator ChangeSize(float newSize)
    {
        if (cam.m_Lens.OrthographicSize == newSize) yield break;

        for (float i = 0; i < 1f; i += Time.deltaTime)
        {
            cam.m_Lens.OrthographicSize = Mathf.Lerp(camSize,  newSize, EaseInOut(i));
            yield return null;
        }
    }

    void ChangeFollowTarget(Transform followObject)
    {
        if (followObject != null) cam.m_Follow = followObject;
    }

    float EaseInOut(float x)
    {
        return x < 0.5 ? x * x * 2 : (1 - (1 - x) * (1 - x) * 2);
    }
}
