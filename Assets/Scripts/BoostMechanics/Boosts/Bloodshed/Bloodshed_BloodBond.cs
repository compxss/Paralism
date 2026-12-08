using System.Collections.Generic;
using UnityEngine;

public class Bloodshed_BloodBond : MonoBehaviour
{
    private List<LineRenderer> activeLines = new List<LineRenderer>();
    [HideInInspector] public List<EnemyBoosts> bloodshededEnemies = new List<EnemyBoosts>();

    [SerializeField] private LineRenderer lineRendererPref;

    void Update()
    {
        if (Bloodshed.instance.tier31.activated)
        {
            FindBloodshededEnemies();

            DrawBond();
        }
    }

    private void FindBloodshededEnemies()
    {
        bloodshededEnemies.Clear();

        EnemyBoosts[] allEnemies = FindObjectsByType<EnemyBoosts>(FindObjectsSortMode.None);

        foreach (EnemyBoosts enemy in allEnemies)
        {
            if (enemy != null && enemy.isBloodsheded)
            {
                bloodshededEnemies.Add(enemy);
            }
        }
    }

    private void DrawBond()
    {
        int neededLines = bloodshededEnemies.Count - 1;

        if (neededLines < 0) neededLines = 0;

        while (activeLines.Count > neededLines)
        {
            Destroy(activeLines[activeLines.Count - 1].gameObject);
            activeLines.RemoveAt(activeLines.Count - 1);
        }

        while (activeLines.Count < neededLines)
        {
            LineRenderer newLine = Instantiate(lineRendererPref, transform);
            activeLines.Add(newLine);
        }

        for (int i = 0; i < neededLines; i++)
        {
            if (bloodshededEnemies[i] != null && bloodshededEnemies[i + 1] != null)
            {
                activeLines[i].SetPosition(0, bloodshededEnemies[i].transform.position);
                activeLines[i].SetPosition(1, bloodshededEnemies[i + 1].transform.position);
            }
        }
    }
}
