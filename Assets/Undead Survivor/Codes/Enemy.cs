using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public float speed;
    public float health;
    public float maxHelth;
    public RuntimeAnimatorController[] animCon;
    Animator anim;

    public Rigidbody2D target;
    bool isLive;
    Rigidbody2D rigid;

    Collider2D  coll;
    SpriteRenderer spriter;
    WaitForFixedUpdate wait;
    void Awake()
    {   
        rigid = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        spriter = GetComponent<SpriteRenderer>();
        wait = new WaitForFixedUpdate();

    }

     void FixedUpdate()
    {
        if (!gamemanager.instance.isLive)
        {
            return;
        }
        if (!isLive || anim.GetCurrentAnimatorStateInfo(0).IsName("Hit"))
        {
            return;
        }   
        Vector2 dirVec = target.position - rigid.position;
        Vector2 nextVec = dirVec.normalized * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVec);
        rigid.velocity = Vector2.zero;

    }
     void LateUpdate()
    {
        if (!gamemanager.instance.isLive)
        {
            return;
        }
        if (!isLive )
        {
            return;
        }
        spriter.flipX = target.position.x < rigid.position.x;    
    }
     void OnEnable()
    {
        isLive = true;
        coll.enabled = true;
        rigid.simulated = true;
        spriter.sortingOrder = 2;
        anim.SetBool("Dead", false);
        target = gamemanager.instance.player.GetComponent<Rigidbody2D>();
        isLive = true;
        health = maxHelth;

    }
    public void Init(SpawnData data)
    {
        anim.runtimeAnimatorController = animCon[data.spriteType];
        speed = data.speed;
        maxHelth = data.health;
        health = data.health;

    }
     void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Buliet") ||!isLive )
            return;

        health -= collision.GetComponent<Buliet>().damage;
        StartCoroutine("KnockBack");
        if (health > 0)
        {
            anim.SetTrigger("Hit");
            AudioManager.instance.PlaySfx(AudioManager.Sfx.Hit);
        }
        else
        {

            isLive = false;
            coll.enabled = false;
            rigid.simulated = false;
            spriter.sortingOrder = 1;
            anim.SetBool("Dead",true);
            gamemanager.instance.kill++;
            gamemanager.instance.GetExp();
            if(gamemanager.instance.isLive)
            AudioManager.instance.PlaySfx(AudioManager.Sfx.Dead);
            //  Dead();
        }

    }
    IEnumerator KnockBack()
    {
        yield return wait;
        Vector3 playerPos = gamemanager.instance.player.transform.position;
        Vector3 dirVec = transform.position - playerPos;
        rigid.AddForce(dirVec.normalized*3,ForceMode2D.Impulse);

      //  yield return new WaitForSeconds(2f);

    }
    void Dead()
    {

        gameObject.SetActive(false);
    }
}
