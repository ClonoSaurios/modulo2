using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vector3Randomize : Modulo
{
    [SerializeField]
    Vector3Reference vector3ToRandomize;

    [SerializeField]
    Vector3Reference minVectorValues;

    [SerializeField]
    Vector3Reference maxVectorValues;

    public override void Execute()
    {
        base.Execute();

        Vector3 minVector = minVectorValues.GetVector3Value();
        Vector3 maxVector = maxVectorValues.GetVector3Value(); 

        float randomX = Random.Range(minVector.x, maxVector.x);
        float randomY = Random.Range(minVector.y, maxVector.y);
        float randomZ = Random.Range(minVector.z, maxVector.z);

        vector3ToRandomize.WriteVector3Value(new Vector3(randomX, randomY, randomZ));


    }
}
