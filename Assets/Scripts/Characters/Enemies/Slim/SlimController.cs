using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimController : EnemyController
{

    protected override void Awake()
    {
        base.Awake();
        patrolState=new SlimPatrolState();
        chaseState=new SlimChaseState();
    }

    public override void attack()
    {
        if (this.IsInAttackRange())
        {
            this.transform.LookAt(this.attackTarget.transform);
            if (Random.Range(0f, 1f)>this.characterStats.attackData.criticalChance)
            {
                this.anim.SetTrigger("attack");
            }
            else
            {
                this.anim.SetTrigger("critical");
            }
            
        } 
    }


}
