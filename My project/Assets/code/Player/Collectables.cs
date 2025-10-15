using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Collectables : MonoBehaviour
{
    //store the number of collected items in a variable
    public int coins = 0;
    //text that we want to update
    public TMP_Text text;
    //whenever we collide with a new collectable, add to my variable
    //destroy the collected item so we can't spam collect
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        //check to see if we hit a coin specifically
        if(collision.gameObject.tag == "Coin")
        {
            coins++;
            // add + " / #" after coins to telling players how many coins you need
            text.text = "Coins: " + coins; 
            //Destroy the coin gameobject that we hit
            Destroy(collision.gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
