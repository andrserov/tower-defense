using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameMAnager : MonoBehaviour
{
    [SerializeField] private Switcher _switcher;
    [SerializeField] private WaveConntroller waveConntroller;
    private void OnDaySwitched()
    {
        waveConntroller.AddWaveIndex();
        waveConntroller.CHeckReadyNextMap();
    }
    private void OnNightSwitched()
    {
        waveConntroller.StartWave();
    }
    private void OnEnable()
    {
        _switcher.daySwitched += OnDaySwitched;
        _switcher.nightSwitched += OnNightSwitched;
        waveConntroller.DayReady += SwitchToDay;
    }
    private void OnDisable()
    {
        _switcher.daySwitched -= OnDaySwitched;
        _switcher.nightSwitched -= OnNightSwitched;
        waveConntroller.DayReady -= SwitchToDay;
    }
    private void SwitchToDay()
    {
        if (_switcher.state == State.Night)
        {
        _switcher.SwitchDay();
        }
    }
}
