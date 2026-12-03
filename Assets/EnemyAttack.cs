using System.Collections;
using UnityEngine;

public enum HitTarget
{
    Player1,
    Player2,
    Both
}
public enum AttackSize
{
    Small,
    Medium,
    Big
}

[System.Serializable]
public class Hit
{
    public float delayBefore = 0.5f;          // czas oczekiwania przed uderzeniem (s)
    public float damage = 10f;                // obra¿enia tego uderzenia
    public HitTarget target = HitTarget.Both; // kogo uderza
    public AttackSize attackSize;
    public float attacktime;
}

public class EnemyAttack : MonoBehaviour
{
    
    KeyCode klawisz1 = KeyCode.Z;
    KeyCode klawisz2 = KeyCode.X;
    KeyCode klawisz3 = KeyCode.C;
    KeyCode klawisz4 = KeyCode.B;
    KeyCode klawisz5 = KeyCode.N;
    KeyCode klawisz6 = KeyCode.M;
    [SerializeField] float cooldownKlawisza = 1f;
    Vector3 targetPositionredsm = new Vector3(-4.5f, -1f, 0f);
    Vector3 targetPositionredmed = new Vector3(-4.5f, -2f, 0f);
    Vector3 targetPositionredbig = new Vector3(-4.5f, -3f, 0f);
    Vector3 targetPositionbluesm = new Vector3(4.5f, -1f, 0f);
    Vector3 targetPositionbluemed = new Vector3(4.5f, -2f, 0f);
    Vector3 targetPositionbluebig = new Vector3(4.5f, -3f, 0f);
    Vector3 fromposred = new Vector3(-4.5f, 4f, 0f);
    Vector3 fromposblue = new Vector3(4.5f, 4f, 0f);
    int activeHits = 0;
    [SerializeField] AudioSource damage_taken;
    [SerializeField] AudioSource parried;
    [SerializeField] AudioSource indicator1;
    [SerializeField] AudioSource dindicator2;

    [Header("Gracze")]
    [SerializeField] obrona skryptGracza; // klasa ze skryptu, który zawiera ZadajObrazenia
    [SerializeField] Transform gracz1;    // pasek zdrowia gracza 1
    [SerializeField] Transform gracz2;    // pasek zdrowia gracza 2
    [SerializeField] GameObject att_ind_sma_red1; 
    [SerializeField] GameObject att_ind_med_red1;
    [SerializeField] GameObject att_ind_big_red1;
    [SerializeField] GameObject att_ind_sma_blue1;
    [SerializeField] GameObject att_ind_med_blue1;
    [SerializeField] GameObject att_ind_big_blue1;

    [Header("Atak")]
    [SerializeField] Hit[] hits;
    [Header("Animacje")]
    [SerializeField] Animator redattack1Animator;
    [SerializeField] Animator blueattack1Animator;
    public bool IsAttacking { get; private set; }

    bool nacisniete1, nacisniete2, nacisniete3, nacisniete4, nacisniete5, nacisniete6;
    float ostatni1 = -999f, ostatni2 = -999f, ostatni3 = -999f, ostatni4 = -999f,ostatni5 = -999f, ostatni6 = -999f;

    void Update()
    {
        if (Input.GetKeyDown(klawisz1) && Time.time >= ostatni1 + cooldownKlawisza)
        {
            nacisniete1 = true;
            ostatni1 = Time.time;
        }
        if (Input.GetKeyDown(klawisz2) && Time.time >= ostatni2 + cooldownKlawisza)
        {
            nacisniete2 = true;
            ostatni2 = Time.time;
        }
        if (Input.GetKeyDown(klawisz3) && Time.time >= ostatni3 + cooldownKlawisza)
        {
            nacisniete3 = true;
            ostatni3 = Time.time;
        }
        if (Input.GetKeyDown(klawisz4) && Time.time >= ostatni4 + cooldownKlawisza)
        {
            nacisniete4 = true;
            ostatni4 = Time.time;
        }
        if (Input.GetKeyDown(klawisz5) && Time.time >= ostatni5 + cooldownKlawisza)
        {
            nacisniete5 = true;
            ostatni5 = Time.time;
        }
        if (Input.GetKeyDown(klawisz6) && Time.time >= ostatni6 + cooldownKlawisza)
        {
            nacisniete6 = true;
            ostatni6 = Time.time;
        }
    }
    private void Start()
    {
        IsAttacking = false;
    }

    [ContextMenu("Test Attack")]
    public void StartAttack()
    {
        Debug.Log("start");
        if (IsAttacking) return;
        StartCoroutine(AttackRoutine());
    }
    IEnumerator AttackRoutine()
    {
        IsAttacking = true;

        foreach (Hit hit in hits)
        {
            // delayBefore is now the time since the PREVIOUS hit STARTED
            yield return new WaitForSeconds(hit.delayBefore);

            activeHits++;
            StartCoroutine(HitRoutine(hit)); // no yield, so the loop continues immediately
        }

        // wait until every hit has finished
        while (activeHits > 0)
            yield return null;

        IsAttacking = false;
    }
    IEnumerator HitRoutine(Hit hit)
    {
        

            nacisniete1 = false;
            nacisniete2 = false;
            yield return new WaitForSeconds(hit.delayBefore);

            if ((hit.target == HitTarget.Player1) || hit.target == HitTarget.Both)
            {
                if (hit.attackSize == AttackSize.Small)
                {
                    att_ind_sma_red1.GetComponent<Animator>().SetBool("sizechange", true);
                    StartCoroutine(MoveOverTime(att_ind_sma_red1.transform, fromposred, targetPositionredsm, hit.attacktime));
                }
                if (hit.attackSize == AttackSize.Medium)
                {
                    att_ind_med_red1.GetComponent<Animator>().SetBool("sizechange", true);
                    StartCoroutine(MoveOverTime(att_ind_med_red1.transform, fromposred, targetPositionredmed, hit.attacktime));
                }
                if (hit.attackSize == AttackSize.Big)
                {
                    att_ind_big_red1.GetComponent<Animator>().SetBool("sizechange", true);
                    StartCoroutine(MoveOverTime(att_ind_big_red1.transform, fromposred, targetPositionredbig, hit.attacktime));
                }
            }
            if ((hit.target == HitTarget.Player2) || hit.target == HitTarget.Both)
            {
                if (hit.attackSize == AttackSize.Small)
                {
                    att_ind_sma_blue1.GetComponent<Animator>().SetBool("sizechange", true);
                    StartCoroutine(MoveOverTime(att_ind_sma_blue1.transform, fromposblue, targetPositionbluesm, hit.attacktime));
                }
                if (hit.attackSize == AttackSize.Medium)
                {
                    att_ind_med_blue1.GetComponent<Animator>().SetBool("sizechange", true);
                    StartCoroutine(MoveOverTime(att_ind_med_blue1.transform, fromposblue, targetPositionbluemed, hit.attacktime));
                }
                if (hit.attackSize == AttackSize.Big)
                {
                    att_ind_big_blue1.GetComponent<Animator>().SetBool("sizechange", true);
                    StartCoroutine(MoveOverTime(att_ind_big_blue1.transform, fromposblue, targetPositionbluebig, hit.attacktime));
                }
            }



        yield return new WaitForSeconds(hit.attacktime - 0.2f);
            nacisniete1 = false;
            nacisniete2 = false;
            
            yield return new WaitForSeconds(0.3f);
            
            ApplyHit(hit);
            
            
            
            activeHits--;

        
        
        
    }

    IEnumerator MoveOverTime(Transform obj, Vector3 from, Vector3 to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;
            obj.position = Vector3.Lerp(from, to, progress);
            yield return null; 
        }
        obj.position = to; 
    }

    void ApplyHit(Hit hit)
    {
        if (skryptGracza == null) return;

        if ((hit.target == HitTarget.Player1 || hit.target == HitTarget.Both) && gracz1 != null)
        {
            if (hit.attackSize == AttackSize.Small) {
                att_ind_sma_red1.GetComponent<Animator>().SetBool("sizechange", false);
                if (!nacisniete1)
                {
                    skryptGracza.ZadajObrazenia(hit.damage, gracz1);
                    damage_taken.Play();
                }
                else parried.Play();
            }
            if (hit.attackSize == AttackSize.Medium)
            {
                att_ind_med_red1.GetComponent<Animator>().SetBool("sizechange", false);
                if (!nacisniete2)
                {
                    skryptGracza.ZadajObrazenia(hit.damage, gracz1);
                    damage_taken.Play();
                }
                else parried.Play();
            }
            if (hit.attackSize == AttackSize.Big)
            {
                att_ind_big_red1.GetComponent<Animator>().SetBool("sizechange", false);
                if (!nacisniete3)
                {
                    skryptGracza.ZadajObrazenia(hit.damage, gracz1);
                    damage_taken.Play();
                }
                else parried.Play();
            }
        }
        if ((hit.target == HitTarget.Player2 || hit.target == HitTarget.Both) && gracz2 != null)
        {
            if (hit.attackSize == AttackSize.Small)
            {
                att_ind_sma_blue1.GetComponent<Animator>().SetBool("sizechange", false);
                if (!nacisniete4)
                {
                    skryptGracza.ZadajObrazenia(hit.damage, gracz2);
                    damage_taken.Play();
                }
                else parried.Play();
            }
            if (hit.attackSize == AttackSize.Medium)
            {
                att_ind_med_blue1.GetComponent<Animator>().SetBool("sizechange", false);
                if (!nacisniete5)
                {
                    skryptGracza.ZadajObrazenia(hit.damage, gracz2);
                    damage_taken.Play();
                }
                else parried.Play();
            }
            if (hit.attackSize == AttackSize.Big)
            {
                att_ind_big_blue1.GetComponent<Animator>().SetBool("sizechange", false);
                if (!nacisniete6)
                {
                    skryptGracza.ZadajObrazenia(hit.damage, gracz2);
                    damage_taken.Play();
                }
                else parried.Play();
            }
        }



        

    }
}