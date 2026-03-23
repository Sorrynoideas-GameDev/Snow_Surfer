using UnityEngine;

public class SnowParticleBehaviour : MonoBehaviour
{
    [SerializeField] ParticleSystem snowparticles;

    void OnCollisionEnter2D(Collision2D collision)
    {
        int FloorIndex = LayerMask.NameToLayer("Floor");

        if(collision.gameObject.layer == FloorIndex)
        {
            snowparticles.Play();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        int FloorIndex = LayerMask.NameToLayer("Floor");

        if(collision.gameObject.layer == FloorIndex)
        {
            snowparticles.Pause();
        }
    }
}
