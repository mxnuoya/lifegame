using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchiveManagers : MonoBehaviour
{
    public GameObject[] lockCharacter;
    public GameObject[] unlockCharacter;
    public GameObject uiNotice;


    enum Achive { UnlockPotato, UnlockBean }
    Achive[] achives;
    WaitForSecondsRealtime wait;

    void Awake()
    {
        achives = (Achive[])System.Enum.GetValues(typeof(Achive));
        wait = new WaitForSecondsRealtime(5 );
        if (!PlayerPrefs.HasKey("MyData"))
        {
            Init();
        }
    }

    void Init()
    {
        PlayerPrefs.SetInt("MyData", 1);
        foreach (Achive achive in achives)
        {
            PlayerPrefs.SetInt(achive.ToString(), 0);
        }
    }

    void Start()
    {
        UnlockCharacter();
    }
    void UnlockCharacter()
    {
        for (int index = 0; index < lockCharacter.Length; index++)
        {
            string achiveName = achives[index].ToString();
            bool isUnlock = PlayerPrefs.GetInt(achiveName) == 1;
            lockCharacter[index].SetActive(!isUnlock);
            unlockCharacter[index].SetActive(isUnlock);
        }
    }


    void LateUpdate()
    {
        foreach (Achive achive in achives)
        {
            CheckAchieve(achive);
        }
    }

    void CheckAchieve(Achive achive)
    {
        bool isAchieve = false;

        switch (achive)
        {
            case Achive.UnlockPotato:
                isAchieve = gamemanager.instance.kill >= 10;
                break;
            case Achive.UnlockBean:
                isAchieve = gamemanager.instance.gameTime == gamemanager.instance.maxGameTime;
                break;
        }

        if (isAchieve && PlayerPrefs.GetInt(achive.ToString()) == 0)
        {
            PlayerPrefs.SetInt(achive.ToString(), 1);

            for (int index = 0; index < uiNotice.transform.childCount; index++)
            {
                bool isActive = index == (int)achive;
                uiNotice.transform.GetChild(index).gameObject.SetActive(isActive);
            }

            StartCoroutine(NoticeRoutine());
        }
    }
IEnumerator NoticeRoutine()
{
    uiNotice.SetActive(true);
        AudioManager.instance.PlaySfx(AudioManager.Sfx.LevelUp);
        yield return wait;
    uiNotice.SetActive(false);
}




}
