using System;
using UnityEngine;

public class Door : MonoBehaviour
{
    private Collider _collider;
    private bool _isOpen = false;
    [SerializeField] GameObject KeyToUnlock;
    private void Start()
    {
        _collider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(_isOpen) return;
        OpenDoor();
    }

    private void OpenDoor()
    {
        if (KeyToUnlock != null) return;
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y + 120f, 0);
        _collider.enabled = false;
        _isOpen = true;
    }
}
