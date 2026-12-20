
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AiSO", menuName = "Scriptable Objects/Overcharjed/AiSO")]
public class AiSO : ScriptableObject
{
    public string aiName;

    [Header("Personality")]

    [Range(0, 1)] public float agression;
    [Range(0, 1)] public float hostility;
    [Range(0, 1)] public float intelligence;
    [Range(0, 1)] public float anxiety;
    [Range(0, 1)] public float defensiveness;
    [Range(0, 1)] public float unpredictability;

    [Header("Driving")]
    [Range(0, 1)] public float skillRacing;
    [Range(0, 1)] public float skillTurning;

    [Header("Audio")]
    [SerializeField] List<Voice> cursesVoices;
    [SerializeField] List<Voice> deathVoices;
    [SerializeField] List<Voice> triumphVoices;
    [SerializeField] List<Voice> selfTriumphVoices;



}
