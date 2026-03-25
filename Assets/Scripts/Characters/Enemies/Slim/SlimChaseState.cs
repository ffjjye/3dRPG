using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimChaseState : BaseState
{
    public override void OnEnter(EnemyController enemy)
    {

        Debug.Log("Chase");
        currentEnemy = enemy;
        currentEnemy.agent.speed = currentEnemy.chaseSpeed;
        currentEnemy.lookAtTimeCounter=currentEnemy.lookAtTime;
        currentEnemy.isChase = true;
        currentEnemy.isWalk = false;
        currentEnemy.isRun = false;
        currentEnemy.SetAnimation();
    }

    public override void LogicUpdate()
    {
        
        if (currentEnemy.attackTarget != null)
        {
            if (currentEnemy.IsInAttackRange())
            {
                //×¼±¸¹¥»÷
                currentEnemy.isRun = false;
                currentEnemy.agent.isStopped = true;
                if (currentEnemy.lastAttackTime <= 0)
                {
                    currentEnemy.lastAttackTime = currentEnemy.characterStats.attackData.coolDown;
                    currentEnemy.attack();

                }

            }
            else
            {
                //×·¸ÏÍæ¼Ò
                currentEnemy.isRun = true;
                currentEnemy.agent.isStopped = false;
                currentEnemy.agent.SetDestination(currentEnemy.attackTarget.transform.position);
            }
        }
        else
        {
            
            if (currentEnemy.lookAtTimeCounter > 0)
            {
                currentEnemy.agent.destination = currentEnemy.transform.position;
                currentEnemy.isRun = false;
                currentEnemy.lookAtTimeCounter -= Time.deltaTime;
            }
            else
            {
                currentEnemy.agent.destination = currentEnemy.guardPosition;
                if (Vector3.Distance(currentEnemy.transform.position, currentEnemy.guardPosition) < 0.1f)
                {
                    if(currentEnemy.isGuard)
                    {
                        currentEnemy.SwitchState(NPCState.Guard);
                    }
                    else
                    {
                        currentEnemy.SwitchState(NPCState.Patrol);
                    }
                }
            }
        }
        currentEnemy.SetAnimation();
    }

    public override void OnExit()
    {
        
    }
}
