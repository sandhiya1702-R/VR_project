using UnityEngine;
using UnityEngine.InputSystem;

public class FireExtinguisher : MonoBehaviour
{
    public ParticleSystem sprayParticle;
    public InputActionReference sprayAction;

    private void OnEnable()
    {
        sprayAction.action.Enable();
    }

    private void OnDisable()
    {
        sprayAction.action.Disable();
    }

    private void Update()
    {
        if (sprayAction.action.IsPressed())
        {
            if (!sprayParticle.isPlaying)
                sprayParticle.Play();
        }
        else
        {
            if (sprayParticle.isPlaying)
                sprayParticle.Stop();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Fire") && sprayParticle.isPlaying)
        {
            other.gameObject.SetActive(false);
            Debug.Log("🔥 Fire Extinguished");
        }
    }
}
