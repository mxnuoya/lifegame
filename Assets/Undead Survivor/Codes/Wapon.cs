using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wapon : MonoBehaviour
{
    public int id;
    public int prefabId;
    public float damage;
    public int count;
    public float speed;
    
    float timer;
    Player player;
     void Awake()
    {
        player = gamemanager.instance.player;
        
    }

    void Update()
    {
        if (!gamemanager.instance.isLive)
        {
            return;
        }
        switch (id)
        {
            case 0:
                transform.Rotate(Vector3.back * speed * Time.deltaTime);
                break;
            default:
                timer += Time.deltaTime;
                if (timer > speed)
                {
                    timer = 0f;
                    Fire();
                }
                break;


              
        }  
       

    }
    public void LevelUp(float damage,int count)
    {
        this.damage = damage * Character.Damage;
        this.count += count;
        if (id == 0)
        {
            Batch();
            player.BroadcastMessage("ApplyGear", SendMessageOptions.DontRequireReceiver);
        }
    }
    public void Init(itemData data)
    {

        //basic sec
        name = "Weapon" + data.itemId;
        transform.parent = player.transform;
        transform.localPosition = Vector3.zero;

        id = data.itemId;
        damage = data.baseDamage * Character.Damage;
        count = data.baseCount+Character.Count;

        for(int i = 0; i < gamemanager.instance.pool.prefabs.Length; i++)
        {
            if (data.porjectile == gamemanager.instance.pool.prefabs[i])
            {
                prefabId = i;
                break;
            }
        }

        switch (id)
        {
            case 0:
                speed = 150*Character.WeaponSpeed;
                Batch();
                break;
            default:
                speed = 0.5f*Character.WeaponRate;

                break;
        }
        hand hand = player.Hands[(int)data.itemType];
        hand.spriter.sprite = data.hand;
        hand.gameObject.SetActive(true);

        player.BroadcastMessage("ApplyGear",SendMessageOptions.DontRequireReceiver);

    }
void Batch()
    {
        for(int i = 0; i < count; i++)
        {
            Transform bullet;  if(i < transform.childCount)
            {
                bullet = transform.GetChild(i);
            }
            else
            {
                bullet = gamemanager.instance.pool.Get(prefabId).transform;
              bullet.parent = transform;
            }
               
         
           
            bullet.localPosition = Vector3.zero;
            bullet.localRotation = Quaternion.identity;
   

            Vector3 rotVec = Vector3.forward * 360 * i / count;
            bullet.Rotate(rotVec);
            bullet.Translate(bullet.up * 1.2f, Space.World);
            bullet.GetComponent<Buliet>().Init(damage, -100,Vector3.zero);
        }
    } 
    void Fire()
    {
        if (!player.scanner.nearestTarget)
            return;
        Vector3 targetPos = player.scanner.nearestTarget.position;
        Vector3 dir = targetPos - transform.position;
        dir = dir.normalized;

         Transform bullet = gamemanager.instance.pool.Get(prefabId).transform;
        bullet.position = transform.position;

        bullet.rotation = Quaternion.FromToRotation(Vector3.up,dir);
        bullet.GetComponent<Buliet>().Init(damage, count, dir) ;
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Range);
    }
}

