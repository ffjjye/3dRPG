using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Attack : MonoBehaviour
{
    CharacterStats attacker;

    private void OnEnable()
    {
        attacker= this.GetComponentInParent<CharacterStats>();
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Attack hit: " + other.name);
        other.GetComponent<CharacterStats>()?.TakeDamage(attacker);

    }
}
