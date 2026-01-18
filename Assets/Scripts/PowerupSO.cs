using UnityEngine;
using UnityEngine.InputSystem.Interactions;

/*
Bu script bir güçlendirme kartı gibidir.
Power-up’ların bilgilerini saklar.
Mesela:
- Ne tür güçlendirme?
- Ne kadar etkili?
- Kaç saniye sürüyor?
Bu script sahnede durmaz, sadece bilgi taşır.
*/

[CreateAssetMenu(fileName = "Powerup", menuName = "PowerupSO")]
public class PowerupSO : ScriptableObject
{
    /*
    powerupType:
    Power-up’ın ne işe yaradığını söyler.
    Örnek:
    "speed"  → hız artırır
    "torque" → daha güçlü döndürür
    */
    [SerializeField] string powerupType;

    /*
    valueChange:
    Güçlendirme alınca ne kadar artış olacağını belirtir.
    */
    [SerializeField] float valueChange;

    /*
    time:
    Bu power-up’ın kaç saniye süreceğini söyler.
    */
    [SerializeField] float time;

    /*
    GetPowerupType:
    Power-up’ın türünü geri verir.
    */
    public string GetPowerupType()
    {
        return powerupType;
    }

    /*
    GetValueChange:
    Power-up’ın ne kadar güç verdiğini söyler.
    */
    public float GetValueChange()
    {
        return valueChange;
    }

    /*
    GetTime:
    Power-up’ın kaç saniye süreceğini geri verir.
    */
    public float GetTime()
    {
        return time;
    }
}
