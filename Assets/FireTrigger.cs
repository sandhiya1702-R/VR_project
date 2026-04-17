using UnityEngine;

public class FireTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Spray"))
        {
            Debug.Log(" Fire Extinguished");
            gameObject.SetActive(false);
        }
    }
}
