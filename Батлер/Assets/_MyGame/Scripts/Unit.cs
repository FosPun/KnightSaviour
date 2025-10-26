using UnityEngine;
using System;
using System.Collections;

public class Unit : MonoBehaviour
{
    private Collider _collider;
    
    public event Action<int> OnPowerChanged;
    public event Action OnDead;
    
    public float unitPower = 10f;

    public float mergeDuration = 1f;
    private Coroutine _powerChangeCoroutine;
    public bool isMerging;


    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    private void MergeWith(Unit otherUnit)
    {
        if (otherUnit == null || otherUnit == this) return;

        if (unitPower > otherUnit.unitPower)
        {
            float transferPower = otherUnit.unitPower;
            otherUnit.StartPowerChange(0f);
            StartPowerChange(unitPower + transferPower);
        }
        else if (unitPower < otherUnit.unitPower)
        {
            float transferPower = unitPower;
            StartPowerChange(0f);
            otherUnit.StartPowerChange(otherUnit.unitPower + transferPower);
        }
        else
        {
            StartPowerChange(0f);
            otherUnit.StartPowerChange(0f);
        }
    }

    public void StartPowerChange(float targetPower)
    {
        if (_powerChangeCoroutine != null)
            StopCoroutine(_powerChangeCoroutine);

        _powerChangeCoroutine = StartCoroutine(ChangePowerOverTime(targetPower));
    }

    private IEnumerator ChangePowerOverTime(float targetPower)
    {
        float start = unitPower;
        float elapsed = 0f;
        while (elapsed < mergeDuration)
        {
            unitPower = Mathf.Lerp(start, targetPower, elapsed / mergeDuration);
            OnPowerChanged?.Invoke(Mathf.RoundToInt(unitPower));
            elapsed += Time.deltaTime;
            yield return null;
        }
        unitPower = targetPower;
        OnPowerChanged?.Invoke(Mathf.RoundToInt(unitPower));

        if (unitPower <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        OnDead?.Invoke();
        _collider.enabled = false;
        Destroy(gameObject, 1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        Unit otherUnit = other.GetComponent<Unit>();
        if (otherUnit != null)
        {
            MergeWith(otherUnit);
        }
    }
    
}
