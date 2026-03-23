using UnityEngine;

[CreateAssetMenu(fileName = "PowerUps", menuName = "PowerUps")]
public class PowerUps : ScriptableObject
{
    [SerializeField] string poweruptype;
    [SerializeField] float changevalue;
    [SerializeField] float duration;

    public string GetPowerUpType()
    {
        return poweruptype;
    }

    public float GetChangeValue()
    {
        return changevalue;
    }

    public float GetDuration()
    {
        return duration;
    }
}
