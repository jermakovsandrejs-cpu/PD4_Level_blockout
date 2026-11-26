
using UnityEngine;

public class CrystalCollectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something touched the crystal: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Crystal collected!");

            CrystalManager.Instance.CollectCrystal();

            Destroy(gameObject);
        }
    }
}
