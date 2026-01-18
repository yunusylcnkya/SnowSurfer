using UnityEngine;
using UnityEngine.InputSystem;

/*
Bu script oyuncuyu kontrol eder.
Oyuncu sağa–sola dönebilir, hızlanabilir, takla atarsa puan kazanır.
Ayrıca güçlendirme (power-up) alıp daha hızlı ya da daha güçlü dönebilir.
*/

public class PlayerController : MonoBehaviour
{
    /*
    torqueAmount:
    Oyuncunun ne kadar güçlü döneceğini belirler.
    */
    [SerializeField] float torqueAmount = 1f;

    /*
    baseSpeed:
    Oyuncunun normal hızı.
    */
    [SerializeField] float baseSpeed = 15f;

    /*
    boostSpeed:
    Hızlanınca (boost yapınca) gidilen hız.
    */
    [SerializeField] float boostSpeed = 20f;

    /*
    powerupParticles:
    Güçlendirme alındığında çıkan ışık / efekt.
    */
    [SerializeField] ParticleSystem powerupParticles;

    /*
    scoreManager:
    Puan eklemek için kullanılan script.
    */
    [SerializeField] ScoreManager scoreManager;

    /*
    moveAction:
    Oyuncunun klavye veya kontrolcüden verdiği hareket komutu.
    */
    InputAction moveAction;

    /*
    myRigidbody2D:
    Oyuncunun fizik kurallarına uymasını sağlar.
    */
    Rigidbody2D myRigidbody2D;

    /*
    surfaceEffector2D:
    Oyuncuyu ileri doğru iten zemin (kaygan yol gibi).
    */
    SurfaceEffector2D surfaceEffector2D;

    /*
    moveVector:
    Oyuncunun hangi yöne bastığını tutar.
    */
    Vector2 moveVector;

    /*
    canControlPlayer:
    Oyuncu şu anda kontrol edilebilir mi?
    false olursa oyuncu hareket edemez.
    */
    bool canControlPlayer = true;

    /*
    previousRotation ve totalRotation:
    Oyuncunun ne kadar döndüğünü takip eder.
    Takla atıp atmadığını anlamak için kullanılır.
    */
    float previousRotation;
    float totalRotation;

    /*
    activePowerupCount:
    Kaç tane power-up aktif olduğunu sayar.
    */
    int activePowerupCount;

    /*
    Start:
    Oyun başlarken sadece 1 kere çalışır.
    Gerekli kontroller ve bileşenler burada bulunur.
    */
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        myRigidbody2D = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>();
    }

    /*
    Update:
    Oyun çalıştığı sürece sürekli çalışır.
    Eğer oyuncu kontrol edilebiliyorsa:
    - Döner
    - Hızlanır
    - Takla hesabı yapılır
    */
    void Update()
    {
        if (canControlPlayer)
        {
            RotatePlayer();
            BoostPlayer();
            CalculateFlips();
        }
    }

    /*
    RotatePlayer:
    Sağ veya sola basılınca oyuncuyu döndürür.
    */
    void RotatePlayer()
    {
        moveVector = moveAction.ReadValue<Vector2>();

        if (moveVector.x < 0)
        {
            myRigidbody2D.AddTorque(torqueAmount);
        }
        else if (moveVector.x > 0)
        {
            myRigidbody2D.AddTorque(-torqueAmount);
        }
    }

    /*
    BoostPlayer:
    Yukarı basılırsa oyuncu hızlanır,
    basılmazsa normal hızda gider.
    */
    void BoostPlayer()
    {
        if (moveVector.y > 0)
        {
            surfaceEffector2D.speed = boostSpeed;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    /*
    CalculateFlips:
    Oyuncunun ne kadar döndüğünü hesaplar.
    Eğer neredeyse tam bir tur atarsa:
    - 100 puan verir
    */
    void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);

        if (totalRotation > 340 || totalRotation < -340)
        {
            totalRotation = 0;
            scoreManager.AddScore(100);
        }

        previousRotation = currentRotation;
    }

    /*
    DisableControls:
    Oyuncunun kontrolünü kapatır.
    Mesela oyunu kaybedince kullanılabilir.
    */
    public void DisableControls()
    {
        canControlPlayer = false;
    }

    /*
    ActivatePowerup:
    Güçlendirme alındığında çalışır.
    - Efekt başlar
    - Hız veya dönme gücü artar
    */
    public void ActivatePowerup(PowerupSO powerup)
    {
        powerupParticles.Play();
        activePowerupCount += 1;

        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed += powerup.GetValueChange();
            boostSpeed += powerup.GetValueChange();
        }
        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount += powerup.GetValueChange();
        }
    }

    /*
    DeactivatePowerup:
    Güçlendirme süresi bitince çalışır.
    - Değerler eski haline döner
    - Hiç power-up kalmazsa efekt durur
    */
    public void DeactivatePowerup(PowerupSO powerup)
    {
        activePowerupCount -= 1;

        if (activePowerupCount == 0)
        {
            powerupParticles.Stop();
        }

        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed -= powerup.GetValueChange();
            boostSpeed -= powerup.GetValueChange();
        }
        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount -= powerup.GetValueChange();
        }
    }
}
