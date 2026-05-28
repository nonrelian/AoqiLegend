using UnityEngine;

public class SpiritTest : MonoBehaviour
{
    private void Start()
    {
        Spirit spirit = SpiritDatabase.GetSpirit(1001);

        if (spirit == null)
        {
            Debug.LogError("Cannot find XiaoNuo.");
            return;
        }

        Debug.Log("Found spirit: " + spirit.Name);
        Debug.Log("Base HP: " + spirit.BaseMaxHP);

        SpiritRepository repository = new SpiritRepository();
        SpiritInstance instance = repository.AddNewSpiritToRepository(1001);

        if (instance == null)
        {
            Debug.LogError("Failed to add XiaoNuo to repository.");
            return;
        }

        Debug.Log("Added player spirit, uniqueId: " + instance.uniqueId);
        Debug.Log("Current HP: " + instance.currentHP);
    }
}
