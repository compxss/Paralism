using UnityEngine;

public class EnemyWithRandomCharacteristics : MonoBehaviour
{
    private bool healthIsDown;
    private bool healthIsUp;

    private bool speedIsDown;
    private bool speedIsUp;

    public void RandomaizerCharacteristics(GameObject e)
    {
        int randomIndex;
        EnemyStats es = e.GetComponent<EnemyStats>();
        if (es != null)
        {
            randomIndex = Random.Range(0, 99);
            if (randomIndex >= 0 && randomIndex <= 33)
            {
                es.health.health /= 1.25f;
                healthIsDown = true; healthIsUp = false;
            }
            else if (randomIndex >= 34 && randomIndex <= 66)
            {
                healthIsDown = false; healthIsUp = false;
            }
            else if (randomIndex >= 67 && randomIndex <= 99)
            {
                es.health.health *= 1.25f;
                healthIsDown = false; healthIsUp = true;
            }

            randomIndex = Random.Range(0, 99);
            if (randomIndex >= 0 && randomIndex <= 33)
            {
                es.control.speed /= 1.25f;
                speedIsDown = true; speedIsUp = false;
            }
            else if (randomIndex >= 34 && randomIndex <= 66)
            {
                speedIsDown = false; speedIsUp = false;
            }
            else if (randomIndex >= 67 && randomIndex <= 99)
            {
                es.control.speed *= 1.25f;
                speedIsDown = false; speedIsUp = true;
            }

            if (healthIsDown && speedIsDown)
            {
                es.control.startStopTime *= 1.25f;
                es.another.experiencePoints = (int)(es.another.experiencePoints * 1.25f);
            }
            else if (healthIsUp && speedIsUp)
            {
                es.control.startStopTime /= 1.25f;
                es.another.experiencePoints = (int)(es.another.experiencePoints * 1.25f);
            }
        }
    }

    #region KOHCTAHT's
    public static EnemyWithRandomCharacteristics instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
