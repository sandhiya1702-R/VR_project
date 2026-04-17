using UnityEngine;

public class SprayController : MonoBehaviour
{
    public ParticleSystem spray;

    void Update()
    {
        // Mouse (Editor) OR Quest Trigger
        if (Input.GetMouseButton(0))
        {
            if (!spray.isPlaying)
                spray.Play();
        }
        else
        {
            if (spray.isPlaying)
                spray.Stop();
        }
    }
}
