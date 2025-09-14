using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;

public class WaveConntroller : MonoBehaviour
{
    [SerializeField] private List<MapConfigure> _mapConfigures;
    private GameObject _currentMap;
    private List<Transform> transforms= new List<Transform>();
    private List<WaveConfigure> _waveConfigures=new List<WaveConfigure>() ;
    private int _currentMapIndex;
    private int _currentWaveIndex;
    public event Action DayReady;
    private void Start()
    {
        InitMap(0);
        StartCoroutine(CheckEnemy());

    }
    public void AddWaveIndex()
    {
        _currentWaveIndex++;
    }
    public void InitMap(int mapindex)
    {
        if (_currentMap)
        {
            _currentMap.SetActive(false);
        }
        _currentMap = _mapConfigures[mapindex].Map;
        transforms = _mapConfigures[mapindex].TransformList;
        _waveConfigures = _mapConfigures[mapindex].ConfigureList;
        _currentWaveIndex = 0;
        _currentMap.SetActive(true);
    }
    public void StartWave()
    {
       StartCoroutine(StartWaveDelayed());
    }
    public void CHeckReadyNextMap()
    {
        if (_currentWaveIndex >= _waveConfigures.Count)
        {
            _currentMapIndex++;
            InitMap(_currentMapIndex);
        }
    }
    public void CheckReadyNextNight()
    {
        Enemy enemy = FindObjectOfType<Enemy>();
        if (enemy == null)
        {
            DayReady.Invoke();
        }
    }
    private IEnumerator StartWaveDelayed()
    {
        foreach (Enemy v in _waveConfigures[_currentWaveIndex].Enemys)
        {
            Instantiate(v, transforms[UnityEngine.Random.Range(0,transforms.Count)].position,Quaternion.identity);
            yield return new WaitForSeconds(_waveConfigures[_currentWaveIndex].TimeSpawn);
        }
    }
    private IEnumerator CheckEnemy()
    {
        while(true) 
        {
            CheckReadyNextNight();
            yield return new WaitForSeconds(5);
        }
    }
}
[Serializable] public class MapConfigure
{
    [SerializeField] private GameObject _map;
    [SerializeField] private List<WaveConfigure> _configureList;
    [SerializeField] private List<Transform> _transformList;

    public GameObject Map { get => _map; set => _map = value; }
    public List<WaveConfigure> ConfigureList { get => _configureList; set => _configureList = value; }
    public List<Transform> TransformList { get => _transformList; set => _transformList = value; }


}

