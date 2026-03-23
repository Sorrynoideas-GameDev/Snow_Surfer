using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerController : MonoBehaviour
{
    InputAction moveaction;
    Vector2 moveVector;
    Rigidbody2D myRigidBody2d;
    SurfaceEffector2D surfaceeffector2d;
    public bool CanControlPlayer = true;
    float PreviousRotation;
    float TotalRotation;
    ScoreManager scoremanager;
    [SerializeField] float TorqueAmount = 1.6f;
    [SerializeField] float basespeed = 23f;
    [SerializeField] float boostspeed = 46f;
    [SerializeField] ParticleSystem powerparticles;

    void Start()
    {
        moveaction = InputSystem.actions.FindAction("Move");
        myRigidBody2d = GetComponent<Rigidbody2D>();
        surfaceeffector2d = FindFirstObjectByType<SurfaceEffector2D>();
        scoremanager = FindFirstObjectByType<ScoreManager>();
    }

    void Update()
    {
        if(CanControlPlayer)
        {
            Rotate();
            BoostSpeed();
            CalculateFlips();   
        }        
    }

    void Rotate()
    {
        moveVector = moveaction.ReadValue<Vector2>();
        if(moveVector.x < 0)
        {
            myRigidBody2d.AddTorque(TorqueAmount);
        }
        else if(moveVector.x > 0)
        {
            myRigidBody2d.AddTorque(-TorqueAmount);
        }
    }

    void BoostSpeed()
    {
        if(moveVector.y > 0)
        {
            surfaceeffector2d.speed = boostspeed;
        }
        else
        {
            surfaceeffector2d.speed = basespeed;
        }
    }

    public void RemoveControls()
    {
        CanControlPlayer = false;
    }

    void CalculateFlips()
    {
        float CurrentRotation = transform.rotation.eulerAngles.z;
        TotalRotation += Mathf.DeltaAngle(PreviousRotation, CurrentRotation);

        if (TotalRotation > 340 || TotalRotation < -340)
        {
            TotalRotation = 0;
            scoremanager.AddScore(100);
        }
        PreviousRotation = CurrentRotation;
    }

    public void ActivatePowerUps(PowerUps powerup)
    {
        if (powerup.GetPowerUpType() == "Speed")
        {
            powerparticles.Play();
            basespeed += powerup.GetChangeValue();
            boostspeed += powerup.GetChangeValue();
        }
    }

    public void DeactivatePowerUps( PowerUps powerup)
    {
        if(powerup.GetPowerUpType() == "Speed")
        {
            powerparticles.Pause();
            basespeed -= powerup.GetChangeValue();
            boostspeed -= powerup.GetChangeValue();
        }
    }
}
