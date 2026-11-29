using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Item",menuName ="Scripble Object/ItemDate ")]

public class itemData :ScriptableObject
    {
    public enum ItemType { Melee ,Range,Glove,Shoe,Heal}
    [Header("# main Info")]
    public ItemType itemType;
    public int itemId;
    public string iteamName;
    [TextArea]
    public string itemDesc;
    public Sprite itemIcon;

    [Header("#Level data")]
    public float baseDamage;
    public int baseCount;
    public float[] damages;
    public int[] counts;

    [Header("# Weapon")]
     public GameObject porjectile;
    public Sprite hand;


}
