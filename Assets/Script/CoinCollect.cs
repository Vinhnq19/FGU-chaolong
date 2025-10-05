using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    private int score = 0;
    private int trapDetected = 0;
    public TextMeshProUGUI scoreText;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            score++;
            Debug.Log("Coin collected! Scrore: " + score);
            scoreText.text = "Score: " + score;
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Trap"))
        {
            score--;
            trapDetected++;

            if (trapDetected == 3) Destroy(gameObject);
            Destroy(other.gameObject);
            Debug.Log("Trap hit! Score: " + score);
            scoreText.text = "Score: " + score;
        }
    }
}
