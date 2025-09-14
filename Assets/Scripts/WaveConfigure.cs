using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Z", menuName = "WaveMenu")]

public class WaveConfigure : ScriptableObject
{
    [SerializeField] private float _timeSpawn;
    [SerializeField] private List<Enemy> _enemys;

    public List<Enemy> Enemys { get => _enemys; set => _enemys = value; }
    public float TimeSpawn { get => _timeSpawn; set => _timeSpawn = value; }
}
