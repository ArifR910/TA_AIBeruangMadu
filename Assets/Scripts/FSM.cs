using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class FSM : MonoBehaviour
{
    public enum State { Tidur, Mengamati, CariMakan, Makan, Menghindar, Kabur, Menyerang }
    public State currentState;

    private StatusBeruang statusBeruang;
    private NavMeshAgent agent;
    private PancaIndra pancaIndra;
    private PengaruhPerilaku pengaruhPerilaku;
    private AStar pathfinding;

    public float jarakAman = 10f;
    public float kecepatanNormal = 6f;
    public float kecepatanMenghindar = 10f;
    public float kecepatanLari = 15f;

    private Transform targetAncaman;
    private Transform makananTarget;
    private Vector3 arahAncamanTerakhir;
    private float stuckTimer = 0f;
    private bool melihatArahTerakhir = false;
    private float waktuArahAncamanTerakhir = 0f;
    private float timeoutAncaman = 3f;

    void Start()
    {
        statusBeruang = GetComponent<StatusBeruang>();
        agent = GetComponent<NavMeshAgent>();
        pancaIndra = GetComponent<PancaIndra>();
        pengaruhPerilaku = GetComponent<PengaruhPerilaku>();
        pathfinding = GetComponent<AStar>();

        if (pathfinding == null)
            Debug.LogError("Komponen AStar tidak ditemukan!");

        currentState = State.Tidur;
    }

    void Update()
    {
        if (pengaruhPerilaku == null || pancaIndra == null) return;

        statusBeruang.PerbaruiStatus();

        targetAncaman = null;
        if (pancaIndra.visibleTargets.Count > 0) targetAncaman = pancaIndra.visibleTargets[0];
        else if (pancaIndra.audibleTargets.Count > 0) targetAncaman = pancaIndra.audibleTargets[0];

        if (targetAncaman != null)
        {
            arahAncamanTerakhir = targetAncaman.position;
            waktuArahAncamanTerakhir = Time.time;
            melihatArahTerakhir = true;
        }

        if (melihatArahTerakhir && Time.time - waktuArahAncamanTerakhir > timeoutAncaman)
            melihatArahTerakhir = false;

        if (makananTarget != null && makananTarget.gameObject == null)
        {
            Debug.LogWarning("🍴 Makanan sudah dihancurkan (null), reset makananTarget.");
            makananTarget = null;
        }

        UpdateAncaman();

        float z = FuzzySugeno.HitungFuzzySugeno(statusBeruang.energi, statusBeruang.lapar, statusBeruang.ancaman);
        string keputusan = FuzzySugeno.KeputusanFuzzy(z);

        statusBeruang.TampilkanHasilFuzzy(z);
        statusBeruang.TampilkanKeputusan(keputusan);

        switch (keputusan)
        {
            case "Tidur": ChangeState(State.Tidur); break;
            case "Mengamati": ChangeState(State.Mengamati); break;
            case "Mencari Makan": ChangeState(State.CariMakan); break;
            case "Menghindar": ChangeState(State.Menghindar); break;
            case "Melarikan Diri": ChangeState(State.Kabur); break;
            case "Menyerang": ChangeState(State.Menyerang); break;
            case "Makan": ChangeState(State.Makan); break;
        }

        PerformAction();
        CekJikaTerjebak();
    }

    void UpdateAncaman()
    {
        if (targetAncaman == null) return;

        bool terlihat = pancaIndra.visibleTargets.Contains(targetAncaman);
        bool terdengar = pancaIndra.audibleTargets.Contains(targetAncaman);

        int bonusIndra = 0;

        if (terlihat)
        {
            float distance = Vector3.Distance(transform.position, targetAncaman.position);
            bonusIndra = (distance <= pancaIndra.viewRadius) ? 5 : 2;
        }
        else if (terdengar)
        {
            bonusIndra = 0;
        }

        statusBeruang.ancaman = pengaruhPerilaku.nilaiAncamanSaatIni + bonusIndra;
    }

    void ChangeState(State newState)
    {
        if (currentState != newState)
        {
            Debug.Log($"FSM Berubah ke: {newState}");
            currentState = newState;
        }
    }

    void PerformAction()
    {
        switch (currentState)
        {
            case State.Tidur:
                agent.isStopped = true;
                break;

            case State.Mengamati:
                agent.isStopped = true;
                if (melihatArahTerakhir)
                {
                    Vector3 arah = arahAncamanTerakhir - transform.position;
                    if (arah.magnitude > 0.1f)
                    {
                        Quaternion rotasiTarget = Quaternion.LookRotation(arah);
                        transform.rotation = Quaternion.Slerp(transform.rotation, rotasiTarget, Time.deltaTime * 2f);
                    }
                }
                else
                {
                    float maxAngle = 20f;
                    float rotasiSpeed = 5f;
                    float targetAngle = Mathf.Sin(Time.time * 0.5f) * maxAngle;
                    Quaternion targetRot = Quaternion.Euler(0, targetAngle, 0);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotasiSpeed);
                }
                break;

            case State.CariMakan:
                agent.isStopped = false;
                agent.speed = kecepatanNormal;

                // Periksa apakah makanan masih ada
                if (makananTarget != null && makananTarget.gameObject == null)
                {
                    makananTarget = null;
                }

                if (pancaIndra.smellTargets.Count > 0)
                {
                    Transform makananTerdekat = CariMakananTerdekat();
                    if (makananTerdekat != null && pathfinding != null)
                    {
                        if (Vector3.Distance(transform.position, makananTerdekat.position) > 1.5f)
                        {
                            pathfinding.SetDestination(makananTerdekat.position);
                        }
                        makananTarget = makananTerdekat;
                    }
                }
                else
                {
                    RandomPatrol();
                }
                break;

            case State.Makan:
                agent.isStopped = true; // cukup berhenti saat makan
                break;

            case State.Menghindar:
                agent.isStopped = false;
                agent.speed = kecepatanMenghindar;
                if (targetAncaman != null && pathfinding != null)
                {
                    Vector3 arahMenghindar = transform.position - targetAncaman.position;
                    Vector3 tujuan = transform.position + arahMenghindar.normalized * jarakAman;
                    pathfinding.SetDestination(tujuan);
                }
                break;

            case State.Kabur:
                agent.isStopped = false;
                agent.speed = kecepatanLari;
                if (targetAncaman != null && pathfinding != null)
                {
                    Vector3 arahKabur = transform.position - targetAncaman.position;
                    Vector3 tujuan = transform.position + arahKabur.normalized * (jarakAman * 2);
                    pathfinding.SetDestination(tujuan);
                }
                break;

            case State.Menyerang:
                agent.isStopped = false;
                agent.speed = kecepatanLari;
                if (targetAncaman != null && pathfinding != null)
                    pathfinding.SetDestination(targetAncaman.position);
                break;
        }
    }

    public void ForceStateMakan()
    {
        ChangeState(State.Makan);
    }



    Transform CariMakananTerdekat()
    {
        Transform makananTerdekat = null;
        float jarakTerdekat = Mathf.Infinity;

        foreach (Transform makanan in pancaIndra.smellTargets)
        {
            float jarak = Vector3.Distance(transform.position, makanan.position);
            if (jarak < jarakTerdekat)
            {
                jarakTerdekat = jarak;
                makananTerdekat = makanan;
            }
        }
        return makananTerdekat;
    }

    void RandomPatrol()
    {
        if (pathfinding == null) return;

        Vector3 randomPos = transform.position + new Vector3(Random.Range(-30f, 30f), 0, Random.Range(-30f, 30f));
        pathfinding.SetDestination(randomPos);
    }

    void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & pancaIndra.foodMask) != 0)
        {
            if (makananTarget == null)
            {
                makananTarget = other.transform;
                Debug.Log("🎯 Trigger makanan: " + makananTarget.name);
            }
        }
    }

    void CekJikaTerjebak()
    {
        if (agent.velocity.magnitude < 0.2f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer > 2f)
            {
                RandomPatrol();
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
    }

    void SelesaiMakan()
    {
        float z = FuzzySugeno.HitungFuzzySugeno(statusBeruang.energi, statusBeruang.lapar, statusBeruang.ancaman);
        string keputusan = FuzzySugeno.KeputusanFuzzy(z);

        statusBeruang.TampilkanHasilFuzzy(z);
        statusBeruang.TampilkanKeputusan(keputusan);

        switch (keputusan)
        {
            case "Tidur": ChangeState(State.Tidur); break;
            case "Mengamati": ChangeState(State.Mengamati); break;
            case "Mencari Makan": ChangeState(State.CariMakan); break;
            case "Menghindar": ChangeState(State.Menghindar); break;
            case "Melarikan Diri": ChangeState(State.Kabur); break;
            case "Menyerang": ChangeState(State.Menyerang); break;
            case "Makan": ChangeState(State.Makan); break;
        }
    }

}
