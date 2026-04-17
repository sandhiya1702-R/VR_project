using UnityEngine;

public class TrashFire : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Spray"))
        {
            gameObject.SetActive(false);
            Debug.Log("🔥 Fire Extinguished");
        }
    }
}
