using UnityEngine;

/*
Bu script güçlendirme (power-up) objesini kontrol eder.
Oyuncu bu objeye değerse:
- Güçlendirme aktif olur
- Obje görünmez olur
- Belirli bir süre sonra güçlendirme biter
*/

public class PowerupManager : MonoBehaviour
{
    /*
    powerup:
    Bu objenin hangi güçlendirmeyi verdiğini tutar.
    Mesela hız artışı veya daha güçlü dönme.
    */
    [SerializeField] PowerupSO powerup;

    /*
    player:
    Oyuncuyu kontrol eden script.
    */
    PlayerController player;

    /*
    spriteRenderer:
    Power-up objesinin görünür olup olmadığını kontrol eder.
    */
    SpriteRenderer spriteRenderer;

    /*
    timeLeft:
    Güçlendirmenin bitmesine kalan süre.
    */
    float timeLeft;

    /*
    Start:
    Oyun başlarken 1 kere çalışır.
    - Oyuncuyu bulur
    - Power-up süresini ayarlar
    */
    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timeLeft = powerup.GetTime();
    }

    /*
    Update:
    Oyun çalıştığı sürece sürekli çalışır.
    Süreyi geri saymak için kullanılır.
    */
    void Update()
    {
        CountdownTimer();
    }

    /*
    CountdownTimer:
    Power-up alındıktan sonra süreyi azaltır.
    Süre biterse güçlendirmeyi kapatır.
    */
    void CountdownTimer()
    {
        /*
        Eğer power-up objesi görünmüyorsa,
        yani oyuncu onu zaten aldıysa:
        */
        if (spriteRenderer.enabled == false)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;

                /*
                Süre bittiyse güçlendirme kapatılır.
                */
                if (timeLeft <= 0)
                {
                    player.DeactivatePowerup(powerup);
                }
            }
        }
    }

    /*
    OnTriggerEnter2D:
    Oyuncu power-up objesine değdiğinde çalışır.
    */
    void OnTriggerEnter2D(Collider2D collision)
    {
        /*
        Player katmanının numarasını alır.
        */
        int layerIndex = LayerMask.NameToLayer("Player");

        /*
        Eğer değen obje oyuncuysa
        VE power-up hâlâ görünüyorsa:
        - Power-up görünmez olur
        - Oyuncu güçlenir
        */
        if (collision.gameObject.layer == layerIndex && spriteRenderer.enabled)
        {
            spriteRenderer.enabled = false;
            player.ActivatePowerup(powerup);
        }
    }
}
