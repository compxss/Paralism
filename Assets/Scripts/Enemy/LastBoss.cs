using UnityEngine;

public class LastBoss : MonoBehaviour
{
    void OnDestroy()
    {
        ScenesManager.instance.End(false);
    }
}
