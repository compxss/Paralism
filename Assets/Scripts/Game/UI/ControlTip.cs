using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlTip : MonoBehaviour
{
    public GameObject tipPanel;
    public float displayTime;

    void Start()
    {
        StartCoroutine(ShowHintRountine());
    }

    private IEnumerator ShowHintRountine()
    {
        tipPanel.SetActive(true);
        yield return new WaitForSeconds(displayTime);
        tipPanel.SetActive(false);
    }
}
