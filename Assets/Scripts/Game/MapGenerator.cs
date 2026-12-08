using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [SerializeField] private GameObject map;
    [SerializeField] private GameObject chunk;
    [SerializeField] private float distance;

    [SerializeField] private bool isY;
    [SerializeField] private bool isN;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            float dist = distance;
            Vector3 mp = map.transform.position;

            if (isN)
            {
                dist = -dist;
            }
            
            if (isY)
            {
                map.transform.position = new Vector3(mp.x, mp.y + dist, mp.z);
            }
            else
            {
                map.transform.position = new Vector3(mp.x + dist, mp.y, mp.z);
            }
        }
    }
}
