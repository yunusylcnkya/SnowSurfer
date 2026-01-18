using UnityEngine;
using UnityEngine.SceneManagement;

/*
Bu script oyuncunun çarpıp çarpmadığını kontrol eder.
Eğer oyuncu yere (Floor) çarparsa:
- Oyuncunun kontrolü kapanır
- Patlama efekti çıkar
- Kısa bir süre sonra oyun baştan başlar
*/

public class CrashDetector : MonoBehaviour
{
    /*
    restartDelay:
    Çarptıktan kaç saniye sonra oyunun yeniden başlayacağını belirler.
    */
    [SerializeField] float restartDelay = 1f;

    /*
    crashParticles:
    Çarpınca çıkan patlama / duman efekti.
    */
    [SerializeField] ParticleSystem crashParticles;

    /*
    playerController:
    Oyuncunun hareketini kontrol eden script.
    */
    PlayerController playerController;

    /*
    Start:
    Oyun başlarken 1 kere çalışır.
    Sahnedeki PlayerController scriptini bulur.
    */
    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
    }

    /*
    OnTriggerEnter2D:
    Oyuncu bir objeye değdiği anda çalışır.
    Burada özellikle "Floor" yani yer kontrol edilir.
    */
    void OnTriggerEnter2D(Collider2D collision)
    {
        /*
        "Floor" katmanının numarasını alır.
        Unity'de her katmanın gizli bir numarası vardır.
        */
        int layerIndex = LayerMask.NameToLayer("Floor");

        /*
        Eğer çarpılan objenin katmanı Floor ise:
        - Oyuncu kontrol edilemez hale gelir
        - Patlama efekti oynar
        - Bir süre sonra sahne yeniden yüklenir
        */
        if (collision.gameObject.layer == layerIndex)
        {
            playerController.DisableControls();
            crashParticles.Play();
            Invoke("ReloadScene", restartDelay);
        }
    }

    /*
    ReloadScene:
    Oyunu en baştan başlatır.
    0 numaralı sahneyi tekrar yükler.
    */
    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
