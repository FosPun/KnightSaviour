using System;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    [SerializeField] private GameObject room;
    [SerializeField] private ParticleSystem particle;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            room.SetActive(true);
            particle.Stop();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            room.SetActive(false);
            particle.Play();
        }
    }
}
