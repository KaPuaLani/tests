using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ebullet : MonoBehaviour
{
    public string excludedTag = "Enemy";
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != excludedTag)
        {
            Destroy(gameObject);
        }
    }
}