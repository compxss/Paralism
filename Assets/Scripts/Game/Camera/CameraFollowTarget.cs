using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowTarget : MonoBehaviour
{
    private Transform playerTransform;

    [Range(0f, 1f)]
    [SerializeField] private float mouseInfluence;
    [SerializeField] private float maxThreshold;

    private Camera mainCanera;

    void Start()
    {
        mainCanera = Camera.main;

        playerTransform = PlayerStats.instance.transform;
    }

    void Update()
    {
        Vector3 mousePosition = mainCanera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        Vector3 targetDirection = mousePosition - playerTransform.position;

        Vector3 clampedDirection = Vector3.ClampMagnitude(targetDirection * mouseInfluence, maxThreshold);

        transform.position = playerTransform.position + clampedDirection;
    }
}
