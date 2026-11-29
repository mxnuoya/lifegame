using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;




public class Player : MonoBehaviour
{
   public Vector2 inputVec;
    
    public float speed;
    public Scanner scanner;
    public hand[] Hands;
    public RuntimeAnimatorController[] animCon;


    
    Rigidbody2D rigid;
    SpriteRenderer spriter;
    Animator anim;

    void Awake()  //初始化
    {
        rigid = GetComponent<Rigidbody2D>();
        spriter = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        scanner = GetComponent<Scanner>();
        Hands = GetComponentsInChildren<hand>(true);
    }

     void OnEnable()
    {
        speed *= Character.Speed;
        anim.runtimeAnimatorController = animCon[gamemanager.instance.playerId];    
    }
    private void FixedUpdate()
    {
        //力量控制
        // rigid.AddForce(inputVec);
        //速度
        // rigid.velocity = inputVec;
        //移动位置
        if (!gamemanager.instance.isLive)
        {
            return;
        }
        Vector2 nextVec = inputVec * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVec);

    }
 
    private void LateUpdate()
    {
        if (!gamemanager.instance.isLive)
        {
            return;
        }
        anim.SetFloat("Speed", inputVec.magnitude);

        if (inputVec.x !=0)
        {
            spriter.flipX = inputVec.x < 0;
        }
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if (!gamemanager.instance.isLive)
            return;

        gamemanager.instance.health -= Time.deltaTime * 10;

        if (gamemanager.instance.health < 0)
        {
            for (int index = 2; index < transform.childCount; index++)
            {
                transform.GetChild(index).gameObject.SetActive(false);
            }

            anim.SetTrigger("Dead");
            gamemanager.instance.GameOver();
        }
    } 
    void OnMove(InputValue value)
    {
        if (!gamemanager.instance.isLive)
        {
            return;
        }
        inputVec = value.Get<Vector2>();

    }
}
