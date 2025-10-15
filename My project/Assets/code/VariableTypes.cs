using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class VariableTypes : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        string name = "Hoku";
        int health = 10;
        //reduce health by 1
        health = health - 1;
        //also reduces health by 1
        health -= 1;
        //also also reduced healthy by 1
        health--;
        //the associated inverses for + also all exist
        health++;
        Debug.Log(health);
        float critChance = 0.1f;
        critChance += 0.2f;
        bool isDead = false;
        //if the health reaches 0, then the character is dead
        //double == compares the values, returns true if same, false
        //if different
        if(health <= 0)
        {
            isDead = true;

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
