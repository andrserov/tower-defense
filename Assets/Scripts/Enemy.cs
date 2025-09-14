using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private float _HP;
    [SerializeField] private int delay;
    private PlayerMoney _money;
    private Castle _castle;
    private float _ellepsedTime;
    void Start()
    {
      _castle=FindObjectOfType<Castle>();  
        _money=FindObjectOfType<PlayerMoney>();
    }
    void Update()
    {
        _ellepsedTime+=Time.deltaTime;
        _agent.SetDestination(_castle.transform.position);

        if (Math.Abs(transform.position.z - _castle.transform.position.z) < 1)
        {
            if (_ellepsedTime > delay)
            {
                _castle.MinusHealth(1);
                _ellepsedTime = 0;
            }          
        }
    }
    public void GetDamage(float damage)
    {
        _HP-=damage;
        if (_HP <= 0)
        {
            Destroy(gameObject);
            _money.AddMoney(5);
        }
    }
}
