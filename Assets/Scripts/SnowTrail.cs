using UnityEngine;

/*
Bu script kar izini kontrol eder.
Oyuncu yerdeyken arkadan kar efekti çıkar.
Yerden ayrılınca kar efekti durur.
*/

public class SnowTrail : MonoBehaviour
{
    /*
    snowParticles:
    Kayarken çıkan kar / toz efekti.
    */
    [SerializeField] ParticleSystem snowParticles;

    /*
    OnCollisionEnter2D:
    Oyuncu bir şeye çarptığında çalışır.
    Burada özellikle yere değip değmediği kontrol edilir.
    */
    void OnCollisionEnter2D(Collision2D collision)
    {
        /*
        "Floor" katmanının numarasını alır.
        */
        int layerIndex = LayerMask.NameToLayer("Floor");

        /*
        Eğer çarpılan obje yer ise:
        - Kar efekti başlar
        */
        if (collision.gameObject.layer == layerIndex)
        {
            snowParticles.Play();
        }
    }

    /*
    OnCollisionExit2D:
    Oyuncu bir objeden ayrıldığında çalışır.
    */
    void OnCollisionExit2D(Collision2D collision)
    {
        /*
        Yerden ayrılıp ayrılmadığı kontrol edilir.
        Eğer yerden ayrıldıysa:
        - Kar efekti durur
        */
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            snowParticles.Stop();
        }
    }
}
