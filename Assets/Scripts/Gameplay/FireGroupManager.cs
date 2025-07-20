using UnityEngine;

public class FireGroupManager : MonoBehaviour
{
    public FireUnitController[] fireUnits;
    public FireGameManager gameManager;
    private int extinguishedCount = 0;
    private bool groupDone = false;

    void Start()
    {
        extinguishedCount = 0;
        groupDone = false;
    }

    public void ReportUnitExtinguished()
    {
        extinguishedCount++;

        if (!groupDone && extinguishedCount >= fireUnits.Length)
        {
            groupDone = true;
            Debug.Log("🔥 Seluruh api dalam satu FireGroup padam.");

            if (gameManager != null)
            {
                gameManager.ReportFireExtinguished(); // lapor ke misi
            }
        }
    }
}
