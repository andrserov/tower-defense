using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerCreate : MonoBehaviour
{
    [SerializeField] private Transform _position;
    [SerializeField] private Tower _towerPrefab;
    [SerializeField] private Transform _parent;
    [SerializeField] private PlayerMoney _money;
    public void TowerSozd()
    {
        if (_money.TryNalog(Tower.Price) == true)
        {
            Instantiate(_towerPrefab, _position.position, _position.rotation, _parent);
            Destroy(gameObject);
            Tower.Price += 5;
        }
        
    }
}
