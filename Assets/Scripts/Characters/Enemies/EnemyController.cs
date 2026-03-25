using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class EnemyController : MonoBehaviour
{



    [HideInInspector]
    public Animator anim;
    public  NavMeshAgent agent;
    public CharacterStats characterStats;
    public GameObject attackTarget;
    public BaseState currentState;
    public BaseState guardState;
    public BaseState patrolState;
    public BaseState chaseState;
    public BaseState deadState;
    public BaseState normalState;



    [Header("基本参数")]
    public bool isGuard;
    public float normalSpeed;
    public float chaseSpeed;
    public float viewRadius;
    public float patrolRadius;
    public Vector3 guardPosition;

    [Header("计时参数")]
    public float lookAtTime;
    public float lookAtTimeCounter;
    public float lastAttackTime;

    [Header("状态参数")]
    public bool isWalk;
    public bool isChase;
    public bool isRun;
    public Vector3 wayPoint;




    protected virtual void Awake()
    {
        agent= GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        characterStats = GetComponent<CharacterStats>();
        attackTarget = null;
        guardPosition = transform.position;
        lookAtTimeCounter = lookAtTime;
    }

    private void Start()
    {

        currentState = isGuard ? guardState : patrolState;
        currentState.OnEnter(this);
        characterStats.currentDefence=characterStats.basedefence;
        characterStats.currentHealth=characterStats.maxHealth;
    }

    private void Update()
    {
        FoundPlayer();
        currentState.LogicUpdate();
        lastAttackTime -= Time.deltaTime;
    }

    public bool FoundPlayer()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, viewRadius);
        foreach(Collider target in colliders)
        {
            if (target.CompareTag("Player"))
            {
                attackTarget = target.gameObject;
                return true;
            }
        }
        attackTarget = null;
        return false;
    }

    public void SwitchState(NPCState state)
    {
        currentState.OnExit();
        switch (state)
        {
            case NPCState.Guard:
                currentState = guardState;
                break;
            case NPCState.Patrol:
                currentState = patrolState;
                break;
            case NPCState.Chase:
                currentState = chaseState;
                break;
            case NPCState.Dead:
                currentState = deadState;
                break;
            
        }
        
        currentState.OnEnter(this);

    }

    public bool IsInAttackRange()
    {
        if(attackTarget==null) return false;
        return Vector3.Distance(attackTarget.transform.position,transform.position)<characterStats.attackData.attackRange;
    }

    public bool IsInSkillRange()
    {
        if(attackTarget==null) return false;
        return Vector3.Distance(attackTarget.transform.position,transform.position)<characterStats.attackData.skillRange;
    }

    public void SetAnimation()
    {
        anim.SetBool("walk",isWalk);
        anim.SetBool("chase",isChase);
        anim.SetBool("run", isRun);

    }

    public abstract void attack();
   

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position,viewRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
    }

    public void GetRandomPoint()
    {
        float randomX=Random.Range(-patrolRadius,patrolRadius);
        float randomZ=Random.Range(-patrolRadius,patrolRadius);
        Vector3 randomPoint = new Vector3(guardPosition.x + randomX, transform.position.y, guardPosition.z + randomZ);
        NavMeshHit hit;
        wayPoint = NavMesh.SamplePosition(transform.position, out hit, patrolRadius, 1<< 0)?randomPoint:transform.position;
    }



}
