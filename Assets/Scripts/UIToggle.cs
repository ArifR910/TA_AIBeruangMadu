using UnityEngine;

public class ToggleUIGroup : MonoBehaviour
{
    public GameObject uiGroup1; // versi ringkas
    public GameObject uiGroup2; // versi lengkap

    private bool showingGroup1 = true;

    public void ToggleUI()
    {
        showingGroup1 = !showingGroup1;

        uiGroup1.SetActive(showingGroup1);
        uiGroup2.SetActive(!showingGroup1);
    }
}
