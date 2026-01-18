using UnityEngine;
using UnityEngine.SceneManagement;

/*
Bu script bitiş çizgisini kontrol eder.
Oyuncu bitiş çizgisine ulaşırsa:
- Kutlama efekti çıkar
- Kısa bir süre sonra oyun baştan başlar
*/

public class FinishLine : MonoBehaviour
{
    /*
    restartDelay:
    Bitişe geldikten kaç saniye sonra
    oyunun yeniden başlayacağını belirler.
    */
    [SerializeField] float restartDelay = 1f;

    /*
    finishParticles:
    Oyuncu bitişe ulaştığında çıkan
    kutlama / ışık efekti.
    */
    [SerializeField] ParticleSystem finishParticles;

    /*
    OnTriggerEnter2D:
    Bir obje bitiş çizgisine değdiğinde çalışır.
    Burada sadece oyuncu kontrol edilir.
    */
    void OnTriggerEnter2D(Collider2D collision)
    {
        /*
        "Player" katmanının numarasını alır.
        Böylece sadece oyuncu algılanır.
        */
        int layerIndex = LayerMask.NameToLayer("Player");

        /*
        Eğer bitiş çizgisine değen obje oyuncuysa:
        - Kutlama efekti oynar
        - Kısa süre sonra sahne tekrar yüklenir
        */
        if (collision.gameObject.layer == layerIndex)
        {
            finishParticles.Play();
            Invoke("ReloadScene", restartDelay);
        }
    }

    /*
    ReloadScene:
    Oyunu en baştan başlatır.
    0 numaralı sahne tekrar yüklenir.
    */
    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
