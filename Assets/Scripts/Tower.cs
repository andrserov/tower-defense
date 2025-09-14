using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private float _attackRange;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private float _delay;
    [SerializeField] private float _delayStroiki;
    [SerializeField] private Bullet _bullet;
    [SerializeField] private LayerMask _who;
    [SerializeField] private Mesh _mesh;
    [SerializeField] private MeshFilter _filter;
    private float _ellepsedTime;
    private float _ellepsedTime1;
    private GameObject _target;
    public static int Price = 0;
    void Start()
    {
        
    }
    void Update()
    {
        _ellepsedTime1+=Time.deltaTime;
        if (_ellepsedTime1 > _delayStroiki)
        {
            _filter.mesh = _mesh;
            Collider[] targets = Physics.OverlapSphere(transform.position, _attackRange, _who);
            if (targets.Length > 0)
            {
                _target = targets[0].gameObject;
                if (_target)
                {
                    _ellepsedTime += Time.deltaTime;
                    _shootPoint.LookAt(_target.transform.position);
                    if (_ellepsedTime >= _delay)
                    {
                        _ellepsedTime = 0;
                        Instantiate(_bullet, _shootPoint.transform.position, _shootPoint.transform.rotation).Strelba(_target.transform);
                    }
                }
            }
            else
            {
                _target = null;
            }
        }
        
           
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawSphere(transform.position,_attackRange);
    }
}
