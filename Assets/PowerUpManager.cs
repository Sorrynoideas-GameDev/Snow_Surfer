using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [SerializeField] PowerUps powerup;
    PlayerController player;
    SpriteRenderer spriterenderer;
    float timeleft;
    bool hasdeactivated = false;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        spriterenderer = GetComponent<SpriteRenderer>();
        timeleft = powerup.GetDuration();
    }

    void Update()
    {
        if(spriterenderer.enabled == false)
        {
            if(timeleft > 0)
            {
                timeleft -= Time.deltaTime;
            }

            if (timeleft <= 0 && !hasdeactivated)
            {
                player.DeactivatePowerUps(powerup);
                hasdeactivated = true;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int PlayerIndex = LayerMask.NameToLayer("Player");
        
        if(collision.gameObject.layer == PlayerIndex && spriterenderer.enabled)
        {
            spriterenderer.enabled = false;
            player.ActivatePowerUps(powerup);
        }
    }
}
