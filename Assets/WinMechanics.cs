using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMechanics : MonoBehaviour
{
    
    [SerializeField] float delayTime = 1f;
    [SerializeField] ParticleSystem finishparticles;

    void OnTriggerEnter2D(Collider2D collision)
    {
        int PlayerIndex = LayerMask.NameToLayer("Player");
        
        if(collision.gameObject.layer == PlayerIndex)
        {
           finishparticles.Play();
           Invoke("ReloadScene", delayTime); 
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
