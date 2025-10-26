using System;
using UnityEngine;

public class PickUp : MathObjects
{
    [SerializeField] private bool isRotating = true;
    [SerializeField] private float rotationSpeed = 1f;
    private void Update()
    {
        if (isRotating)
        {
            RotatingObject();
        }
    }

    private void RotatingObject()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    protected override void OnObjectInteract(Unit unit)
    {
        
    }
}
