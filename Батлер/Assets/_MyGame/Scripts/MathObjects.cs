
using UnityEngine;
public abstract class MathObjects : MonoBehaviour
{
    private Animator _animator;
    private Collider _collider;
    
    [Header("Effect Settings")]
    [SerializeField] public EffectType effectType = EffectType.Multiply;
    public float effectValue = 2f;
    
    public enum EffectType { Multiply, Divide, Add, Subtract }

    private void Start()
    {
        _animator = GetComponent<Animator>(); 
        _collider = GetComponent<Collider>();

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Unit unit))
        {
            if (other.CompareTag("Player"))
            {
                unit.isMerging = true;
            }
            ApplyEffect(unit);
            DestroyObject();
        }
    }

    private void ApplyEffect(Unit unit)
    {
        float newPower = unit.unitPower;
        
        switch (effectType)
        {
            case EffectType.Multiply:
                newPower *= effectValue;
                break;
            case EffectType.Divide:
                if (effectValue != 0) newPower /= effectValue;
                break;
            case EffectType.Add:
                newPower += effectValue;
                break;
            case EffectType.Subtract:
                newPower -= effectValue;
                break;
        }
        
            unit.StartPowerChange(newPower);
    }

    private void DestroyObject()
    {
        _collider.enabled = false;
        if (_animator != null)
        {
            _animator.SetTrigger("Activated");
            
            Destroy(gameObject, _animator.GetCurrentAnimatorStateInfo(0).length);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected abstract void OnObjectInteract(Unit unit);
}