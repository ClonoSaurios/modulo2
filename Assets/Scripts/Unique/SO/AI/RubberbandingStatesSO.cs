using System.Collections.Generic;
using UnityEngine;

public enum RubberBandingType
{
    VerySlow,
    Slow,
    Normal,
    Fast,
    VeryFast
}

[CreateAssetMenu(fileName = "RubberbandingStatesSO", menuName = "Scriptable Objects/Overcharjed/RubberbandingStatesSO")]

public class RubberbandingStatesSO : ScriptableObject
{
    public float verySlowMultiplier;
    public float SlowMultiplier;
    public float FastMultiplier;
    public float veryFastMultiplier;

    public float GetMultiplier(RubberBandingType currentType)
    {
        switch (currentType)
        {
            case RubberBandingType.VerySlow: 
                return verySlowMultiplier;
                case RubberBandingType.Slow: 
                return SlowMultiplier;
                case RubberBandingType.Fast: 
                return FastMultiplier;
                case RubberBandingType.VeryFast: 
                return veryFastMultiplier;
        }
        return 1;
    }


}
