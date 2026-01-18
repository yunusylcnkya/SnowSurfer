using UnityEngine;

/*
Bu script karakter seçme ekranını yönetir.
Oyuncu oyuna başlamadan önce
Dinozor mu yoksa Kurbağa mı seçeceğine karar verir.
Karakter seçilene kadar oyun durur.
*/

public class CharSelectManager : MonoBehaviour
{
    /*
    scoreCanvas:
    Oyunda puanların göründüğü ekran.
    Oyun başlayınca açılır.
    */
    [SerializeField] GameObject scoreCanvas;

    /*
    dinoSprite:
    Dinozor karakterinin resmi.
    */
    [SerializeField] GameObject dinoSprite;

    /*
    frogSprite:
    Kurbağa karakterinin resmi.
    */
    [SerializeField] GameObject frogSprite;

    /*
    Start:
    Oyun açılır açılmaz çalışır.
    Zamanı durdurur, yani oyun başlamaz.
    Oyuncu önce karakter seçmek zorundadır.
    */
    void Start()
    {
        Time.timeScale = 0;
    }

    /*
    BeginGame:
    Oyun başlatma fonksiyonu.
    - Zaman tekrar akmaya başlar
    - Puan ekranı açılır
    - Karakter seçme ekranı kapanır
    */
    void BeginGame()
    {
        Time.timeScale = 1f;
        scoreCanvas.SetActive(true);
        gameObject.SetActive(false);
    }

    /*
    ChooseDino:
    Oyuncu Dinozor'u seçerse çalışır.
    Dinozor görünür olur ve oyun başlar.
    */
    public void ChooseDino()
    {
        dinoSprite.SetActive(true);
        BeginGame();
    }

    /*
    ChooseFrog:
    Oyuncu Kurbağa'yı seçerse çalışır.
    Kurbağa görünür olur ve oyun başlar.
    */
    public void ChooseFrog()
    {
        frogSprite.SetActive(true);
        BeginGame();
    }
}
