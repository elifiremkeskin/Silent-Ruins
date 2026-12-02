using System;
using UnityEngine;

[Serializable]
public class MoveData
{
    public GameObject targetObject;
    public Transform[] transform;

    [HideInInspector] public int currentIndex = 0;
    [HideInInspector] public bool isMoving = false;
}