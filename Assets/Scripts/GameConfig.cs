using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="ZZZ",menuName ="ConfigMenu")]
public class GameConfig : ScriptableObject
{
    [SerializeField] private float _dayTime;
    public float DayTime=>_dayTime;
}
