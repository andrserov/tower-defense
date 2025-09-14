using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMoney : MonoBehaviour
{
    [SerializeField] private int _money=10;
    [SerializeField] private TMP_Text _textMeshPro;
    private void Start()
    {
        _textMeshPro.text = $"Δενόγθ: {_money}";
    }
    public void AddMoney(int money)
    {
        _money += money;
        _textMeshPro.text = $"Δενόγθ: {_money}";
    }
    public bool TryNalog(int money)
    {
        if (money > _money)
        {
            return false;
        }
        else
        {
            _money -= money;
            _textMeshPro.text = $"Δενόγθ: {_money}";
            return true;
        }
    }
}
