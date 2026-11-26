
using UnityEngine;
using TMPro;

public class CrystalManager : MonoBehaviour
{
    public static CrystalManager Instance;

    public int crystalsCollected = 0;
    public int totalCrystals = 3;

    public TextMeshProUGUI crystalText;

    private void Awake()
    {
        Instance = this;
    }

    public void CollectCrystal()
    {
        crystalsCollected++;

        crystalText.text = "Crystals: " +
            crystalsCollected + "/" + totalCrystals;

        Debug.Log("Crystals: " + crystalsCollected);
    }
}
