using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Transform _target;
    [SerializeField] private float _speed;
    [SerializeField] private float _damage;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
       if (_target != null)
       {
            transform.position=Vector3.MoveTowards(transform.position, _target.position, _speed*Time.deltaTime);
       }
       else
       {
            transform.position += transform.forward * _speed * Time.deltaTime;
       }
    }
    public void Strelba(Transform target)
    {
        _target = target;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Enemy enemy)) 
        {
            enemy.GetDamage(_damage);
            Destroy(gameObject);
        }   
    }
}
