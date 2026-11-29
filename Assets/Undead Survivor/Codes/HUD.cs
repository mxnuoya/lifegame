using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HUD : MonoBehaviour
{
public enum InfoType { Exp, Level,Kill,Time,Health}
    public InfoType type;


    Text myText;
    Slider mySlider;

     void Awake()
    {
        myText = GetComponent<Text>();
        mySlider = GetComponent<Slider>();

    }

    void LateUpdate()
    {
        switch (type)
        {
            case InfoType.Exp:
                float curExp = gamemanager.instance.exp;
                float maxExp = gamemanager.instance.nextExp[Mathf.Min(gamemanager.instance.level, gamemanager.instance.nextExp.Length - 1)];
                mySlider.value = curExp / maxExp;


                break;
            case InfoType.Level:
                myText.text =string.Format("Lv.{0:F0}", gamemanager.instance.level);
                break;
            case InfoType.Kill:
                myText.text = string.Format("{0:F0}", gamemanager.instance.kill);
                break;
            case InfoType.Time:
                float remainTime = gamemanager.instance.maxGameTime - gamemanager.instance.gameTime;
                int min = Mathf.FloorToInt(remainTime / 60) ;
                int sec = Mathf.FloorToInt(remainTime % 60);
                myText.text = string.Format("{0:D2}:{1:D2}", min,sec);
                break;
            case InfoType.Health:
                float curhealth = gamemanager.instance.health;
                float maxHealth = gamemanager.instance.maxHealth;
                mySlider.value = curhealth / maxHealth;

                break;
         
        }    
    }
}
