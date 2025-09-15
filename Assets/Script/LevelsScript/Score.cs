using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Score : MonoBehaviour
{

    [Header("Texts")]
    [SerializeField] TMP_Text GemText;
    [SerializeField] TMP_Text CherryText;
    

    public static int gem;
    public static int cherry;
    void Start()
    {
        gem = 0;
        cherry = 0;
    }

    // Update is called once per frame
    void Update()
    {
        GemText.text = "GEMS: " + gem.ToString();
        CherryText.text = "CHERRY: " + cherry.ToString();
    }

}
