using UnityEngine;

public class Makanan : MonoBehaviour
{
    public float radiusMakan = 1.5f;
    public float nilaiLaparBerkurang = 75f;
    public GameObject beruangMadu; // drag langsung dari Hierarchy
    private bool sudahDimakan = false;

    void Update()
    {
        if (sudahDimakan || beruangMadu == null) return;

        float jarak = Vector3.Distance(transform.position, beruangMadu.transform.position);
        if (jarak <= radiusMakan)
        {
            StatusBeruang status = beruangMadu.GetComponent<StatusBeruang>();
            FSM fsm = beruangMadu.GetComponent<FSM>();

            if (status != null && fsm != null)
            {
                status.lapar = Mathf.Max(0, status.lapar - nilaiLaparBerkurang);
                status.UpdateUI();

                fsm.ForceStateMakan();

                sudahDimakan = true;
                gameObject.SetActive(false); // Bisa diganti Destroy(gameObject);
                Debug.Log("🍯 Makanan dimakan oleh Beruang Madu");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radiusMakan);
    }
}
