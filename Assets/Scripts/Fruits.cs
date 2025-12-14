using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruits : MonoBehaviour
{
    private SpriteRenderer playerSprite;

    private void Awake()
    {
        playerSprite = GameManager.Instance.PlayerSprite;
        Destroy(gameObject, 5f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {       
        playerSprite.color = gameObject.GetComponent<SpriteRenderer>().color;
        GameManager.Instance.IncrementScore(1);
        Destroy(gameObject);
        
    }

}