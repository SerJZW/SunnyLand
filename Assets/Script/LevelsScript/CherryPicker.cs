using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CherryPicker : MonoBehaviour
{
    
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            Score.cherry += 1;
            Panels.cherrycount+= 1;
            PlayerPrefs.SetInt("cherry", Panels.cherrycount);
            Destroy(gameObject);
            PlayerPrefs.Save();



        }


    }
}
