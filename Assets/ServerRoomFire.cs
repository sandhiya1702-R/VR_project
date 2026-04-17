using UnityEngine;

public class ServerRoomFire : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("CO2Spray"))
        {
            Debug.Log(" Server fire extinguished by CO2");
            gameObject.SetActive(false);
        }
    }
}
