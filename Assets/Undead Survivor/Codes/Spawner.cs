using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Transform[] spawPoint;
    public SpawnData[] spawnData;
    public float levelTime;

    int level;
    float timer;
     void Awake()
    {
        spawPoint = GetComponentsInChildren<Transform>();
        levelTime = gamemanager.instance.maxGameTime / spawnData.Length;

    }
    void Update()
    {
        if (!gamemanager.instance.isLive)
        {
            return;
        }

        timer += Time.deltaTime;
        level =Mathf.Min( Mathf.FloorToInt(gamemanager.instance.gameTime / levelTime),spawnData.Length -1);

        if (timer >spawnData[level].spawnTime)
        {
 
            timer = 0;
            Spawn();
        }
       

    }
    void Spawn()
    {
       GameObject enemy = gamemanager.instance.pool.Get(0);

        enemy.transform.position = spawPoint[Random.Range(1,spawPoint.Length)].position;
        enemy.GetComponent<Enemy>().Init(spawnData[level]);
    }
}
[System.Serializable]
public class SpawnData
{
    public int spriteType;
    public float spawnTime;
    public int health;
    public float speed;

}
