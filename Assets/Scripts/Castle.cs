using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.UI;
using TMPro;

public class Castle : MonoBehaviour
{
    [SerializeField] private int _health;
    [SerializeField] private GameObject _proigrs;
    [SerializeField] private TMP_Text _textMeshPro;
    private void Start()
    {
        _textMeshPro.text = $"Жизни: {_health}";
    }
    public void MinusHealth(int damage)
    {
        _health-=damage;
        _textMeshPro.text = $"Жизни: {_health}";
        if (_health < 0)
        {
            _proigrs.SetActive(true);
        }
    }
}
