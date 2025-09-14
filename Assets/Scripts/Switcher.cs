using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Switcher : MonoBehaviour
{
    private float _currentTime;
    private State _state;
    [SerializeField] private GameConfig _gameConfig;
    public event UnityAction daySwitched;
    public event UnityAction nightSwitched;
    public State state=>_state;
    public void SwitchDay()
    {
        _state = State.Day;
        daySwitched?.Invoke();
    }
    public void SwitchNight()
    {
        _state=State.Night;
        nightSwitched?.Invoke();
    }
    public void Update()
    {
        if (_state == State.Day)
        {
            _currentTime += Time.deltaTime;
            if (_gameConfig.DayTime < _currentTime)
            {
                SwitchNight();
                _currentTime = 0;
            }
        }
    }
}
