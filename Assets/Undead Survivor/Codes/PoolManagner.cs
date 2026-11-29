using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManagner : MonoBehaviour
{

    public GameObject[] prefabs;
    List<GameObject>[] pools;

     void Awake()
    {
        pools = new List<GameObject>[prefabs.Length];

        for(int  index = 0; index < pools.Length; index++)
        {
            pools[index] = new List<GameObject>();
        }


    }
    public GameObject Get(int index)
    {
        GameObject select = null;

        // ... 接近选择的、非活动的（未激活的）游戏对象
        // ... 如果找到，则应用到 select 变量
        foreach (GameObject item in pools[index])
        {
            if (!item.activeSelf)
            {
                select = item;
                select.SetActive(true);
                break;

            } 
        }
        // ... 如果未找到？
        // ... 重新创建并应用到 select 变量
        if( !select)
        {
            select = Instantiate(prefabs[index], transform);
            pools[index].Add(select);


        }

        return select;
    }
}
