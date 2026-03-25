using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{

    private NavMeshAgent agent;
    private Animator anim;
    private GameObject attackTarget;
    private float lastAttackTime;
    private CharacterStats characterStats;


    private void Awake()
    {
        agent=GetComponent<NavMeshAgent>();
        anim=GetComponent<Animator>();  
        characterStats=GetComponent<CharacterStats>();
    }

    void Start()
    {
        MouseManager.Instance.OnMouseClicked += MovetoTarget;
        MouseManager.Instance.OnEnemyClicked += EventAttack;
        characterStats.currentDefence=characterStats.basedefence;
        characterStats.currentHealth = characterStats.maxHealth;
    }



    private void Update()
    {
        SwitchAnimation();
        lastAttackTime-=Time.deltaTime;

    }

    public void MovetoTarget(Vector3 target)
    {
        StopAllCoroutines();
        agent.isStopped = false;
        agent.destination = target;
    }

    private void EventAttack(GameObject target)
    {
        if (target != null)
        {
            attackTarget = target;
            StartCoroutine(MovetoAttackTarget());
        }


    }

    public void SwitchAnimation()
    {
        anim.SetFloat("speed",agent.velocity.magnitude);
    }

    IEnumerator MovetoAttackTarget()
    {
        agent.isStopped = false;
        transform.LookAt(attackTarget.transform);
        
        while (Vector3.Distance(this.transform.position, attackTarget.transform.position) > characterStats.attackData.attackRange)
        {
            agent.destination = attackTarget.transform.position;
            yield return null;

        }
        agent.isStopped = true;
        if (lastAttackTime <= 0)
        {
            anim.SetTrigger("attack");
            //ÖØÖÃ¹¥»÷ÀäÈ´Ê±¼ä
            lastAttackTime = this.characterStats.attackData.coolDown; ;
        }
        
    }

    public void Attack()
    {
        if (attackTarget != null)
        {
            if (Random.Range(0f, 1f) > this.characterStats.attackData.criticalChance)
            {
                anim.SetTrigger("attack");
            }
        }
    }

}
