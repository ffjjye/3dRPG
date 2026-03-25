using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimPatrolState : BaseState
{
    
   public override void OnEnter(EnemyController enemy)
    {
        Debug.Log("Patrol");
        currentEnemy = enemy;
        currentEnemy.agent.speed = currentEnemy.normalSpeed;
        currentEnemy.lookAtTimeCounter= currentEnemy.lookAtTime;
        currentEnemy.isWalk = true;
        currentEnemy.isChase = false;
        currentEnemy.isRun = false;
        currentEnemy.GetRandomPoint();
        currentEnemy.agent.SetDestination(currentEnemy.wayPoint);
        currentEnemy.SetAnimation();

    }
   

    public override void LogicUpdate()
    {
        if (currentEnemy.attackTarget!=null)
        {
            currentEnemy.SwitchState(NPCState.Chase);
        }
        else
        {
            //到达目标点
            if (Vector3.Distance(currentEnemy.transform.position, currentEnemy.wayPoint) < 0.5f)
            {
                currentEnemy.isWalk = false;
                if (currentEnemy.lookAtTimeCounter > 0)
                {
                    currentEnemy.lookAtTimeCounter -= Time.deltaTime;

                }
                else
                {
                    currentEnemy.lookAtTimeCounter= currentEnemy.lookAtTime;
                    currentEnemy.isWalk = true;
                    currentEnemy.GetRandomPoint();
                    currentEnemy.agent.SetDestination(currentEnemy.wayPoint);
                }
            }
                
        }
        currentEnemy.SetAnimation();

    }

    public override void OnExit()
    {

    }

}
