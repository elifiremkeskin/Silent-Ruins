using System.Collections.Generic;
using UnityEngine;

public class BalanceArea : MonoBehaviour
{
    public float TotalWeight { get; private set; }

    private readonly List<WeightObject> objects = new();

    private void OnTriggerEnter(Collider other)
    {
        WeightObject weight = other.GetComponent<WeightObject>();

        if (weight == null)
            return;

        if (!objects.Contains(weight))
        {
            objects.Add(weight);
            CalculateWeight();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        WeightObject weight = other.GetComponent<WeightObject>();

        if (weight == null)
            return;

        if (objects.Remove(weight))
        {
            CalculateWeight();
        }
    }

    private void CalculateWeight()
    {
        TotalWeight = 0;

        foreach (WeightObject obj in objects)
            TotalWeight += obj.weight;
    }
}