using UnityEngine;

public class SwordBoosts : MonoBehaviour
{
    #region Shrapnel
    private Shrapnel spl;

    #region Spawn Shrapnel
    public void SpawnShrapnel(Transform eT)
    {
        if (spl.tier34.activated && spl.tier34.shrapnelNow >= spl.tier34.shrapnelTo)
        {
            spl.tier34.shrapnelNow = 0;

            Option(150, eT);

            Option(90, eT);

            Option(30, eT);

            Option(-30, eT);

            Option(-90, eT);

            Option(-150, eT);
        }
        else if (spl.tier24.activated)
        {
            int randomIndex = Random.Range(1, 100);

            if (randomIndex <= spl.tier24.chance)
            {
                Option(135, eT);

                Option(45, eT);

                Option(-45, eT);

                Option(-135, eT);
            }
            else
            {
                Option(90, eT);

                Option(-90, eT);
            }

            if (spl.tier34.activated)
            {
                spl.tier34.shrapnelNow++;
            }
        }
        else if (spl.tier1.activated)
        {
            Option(90, eT);

            Option(-90, eT);
        }

        if (spl.tier34.activated)
        {
            spl.tier34.shrapnelNow++;
        }
    }
    #endregion

    private void Option(float rot, Transform eT)
    {
        float rotZ = eT.localEulerAngles.z;
        Quaternion rotation = Quaternion.Euler(eT.eulerAngles.x, eT.eulerAngles.y, rotZ + 90);

        GameObject atk = Instantiate(Redirector.instance.attackPref, eT.position, rotation);

        Swing atkS = atk.GetComponent<Swing>();

        atk.transform.Rotate(0f, 0f, rot);
        atkS.pos = eT.position;
        atkS.atkType = AttackTypes.Shrapnel;
        atkS.isShrapnel = true;
        atkS.shrapnelMultiplier = spl.dmgMultiplier + spl.GetCurrentStackMultiplier31();
        atkS.multiplierSZ += spl.szMultiplier;
        atkS.multiplierSP += spl.spMultiplier;

        IsGoldenBullet(atk);
        Infected(atk);
    }
    #endregion

    #region Golden Bullets
    private GoldenBullets gd;

    public void IsGoldenBullet(GameObject s)
    {
        SpriteRenderer[] sspr = s.GetComponent<SwingAnim>().sr;
        Swing ss = s.GetComponent<Swing>();
        if (gd.tier1.activated)
        {
            int randomIndex = Random.Range(0, 100);
            if (randomIndex <= gd.CurrentGoldenBulletChance())
            {
                Gradient goldenGradient = new Gradient();
                goldenGradient.SetKeys(gd.colorKeys, gd.alphaKeys);

                for (int i = 0; i < sspr.Length; i++)
                {
                    sspr[i].color = new Color32(218, 200, 100, 255);
                }
                ss.floatingTextColor = new Color32(218, 200, 100, 255);

                ss.goldenBulletMultiplier += gd.goldenBulletMultiplier;
                ss.isGoldenBullet = true;

                gd.goldenBulletChanceStacks = 0;
            }
            else if (gd.tier32.activated)
            {
                gd.goldenBulletChanceStacks += gd.tier32.increaseChance;
            }
        }
    }
    #endregion

    #region Infection
    private Infection inf;

    public void Infected(GameObject s)
    {
        int randomIndex;
        Swing ss = s.GetComponent<Swing>();

        if (inf.tier1.activated)
        {
            randomIndex = Random.Range(0, 100);
            if (randomIndex <= inf.infectionChance)
            {
                ss.isInfection = true;
                ss.infectionEffect.SetActive(true);
            }
        }
    }
    #endregion

    #region KOHCTAHTA's
    void Start()
    {
        spl = Shrapnel.instance;
        gd = GoldenBullets.instance;
        inf = Infection.instance;
    }

    public static SwordBoosts instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
