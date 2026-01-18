using System;
using TMPro;
using UnityEngine;

/*
Bu script oyundaki puanı yönetir.
Oyuncu iyi bir şey yaptığında (mesela takla atınca)
puan artar ve ekranda gösterilir.
*/

public class ScoreManager : MonoBehaviour
{
    /*
    scoreText:
    Ekranda görünen puan yazısı.
    */
    [SerializeField] TextMeshProUGUI scoreText;

    /*
    score:
    Oyuncunun toplam puanı.
    Oyun başladığında 0’dır.
    */
    int score = 0;

    /*
    AddScore:
    Oyuncu puan kazandığında çağrılır.
    Gelen puanı toplama ekler
    ve ekrandaki yazıyı günceller.
    */
    public void AddScore(int additionalScore)
    {
        score += additionalScore;
        scoreText.text = "Score: " + score;
    }
}
