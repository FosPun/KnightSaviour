using UnityEngine;

public class TrapParticleTrigger : MonoBehaviour
{
    private void OnParticleTrigger()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        player.DieOnTrap();
    }
}