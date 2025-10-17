using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TimeManager", menuName = "Game/Time Manager")]
public class TimeManager : ScriptableObject
{
    [SerializeField] private float currentTimeScale = 1f;
    public float CurrentTimeScale => currentTimeScale;
    public static float ObjectTimeScale { get; private set; } = 10000f;

    private readonly List<ITimeAffectable> listeners = new();

    public event Action<float> OnTimeScaleChanged;

    public void Register(ITimeAffectable listener)
    {
        currentTimeScale = 1f;
        if (!listeners.Contains(listener))
            listeners.Add(listener);
    }

    public void Unregister(ITimeAffectable listener)
    {
        listeners.Remove(listener);
    }

    public void SetTimeScale(float newScale)
    {
        if (Mathf.Approximately(currentTimeScale, newScale))
            return;

        currentTimeScale = newScale;
        OnTimeScaleChanged?.Invoke(newScale);

        foreach (var listener in listeners)
            listener.OnTimeScaleChanged(newScale);
    }

    public void PauseTime()
    {
        SetTimeScale(1 / ObjectTimeScale);

    }
    public void ResumeTime()
    {
        SetTimeScale(1f);
    }

    public float GetDeltaTime(bool isPlayer)
    {
        return isPlayer ? Time.deltaTime : Time.deltaTime / ObjectTimeScale;
    }

        public float GetFixedDeltaTime(bool isPlayer)
    {
        return isPlayer ? Time.fixedDeltaTime : Time.fixedDeltaTime / ObjectTimeScale;
    }
}
