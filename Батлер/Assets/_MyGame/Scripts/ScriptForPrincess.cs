using System;
using UnityEngine;

public class ScriptForPrincess : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particle;

    private void OnTriggerEnter(Collider other)
    {
        _particle.Play();
    }
}
 