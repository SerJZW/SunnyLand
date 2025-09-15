using TMPro;
using UnityEngine;

public class GemPicker : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            Score.gem += 1;
            Panels.gemcount+= 1;
            PlayerPrefs.SetInt("gem", Panels.gemcount);
            Destroy(gameObject);
            


        }


    }
}
