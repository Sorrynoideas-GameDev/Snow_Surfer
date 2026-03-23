using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseMechanics : MonoBehaviour
{
    [SerializeField] float delayTime = 1f;
    [SerializeField] ParticleSystem crashparticles;
    PlayerController playercontrols;

    void Start()
    {
        playercontrols = FindFirstObjectByType<PlayerController>();
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int FloorIndex = LayerMask.NameToLayer("Floor");

        if(collision.gameObject.layer == FloorIndex)
        {
            playercontrols.RemoveControls();
            crashparticles.Play();
            Invoke("ReloadScene", delayTime);
        }
    }
}
