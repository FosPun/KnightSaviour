using UnityEngine;
using TMPro;

public class UnitUI : MonoBehaviour
{
    private Unit _unit;
    private TextMeshPro _text;
    private Transform MainCamera;
    
    void Awake()
    {
        MainCamera = Camera.main.transform;
        _unit = GetComponentInParent<Unit>();
        _text = GetComponent<TextMeshPro>();
        _text.text = _unit.unitPower.ToString();
        if (_unit != null)
        {
            _unit.OnPowerChanged += UpdatePowerText;
        }
    }
    
    private void OnDestroy()
    {
        if (_unit != null)
        {
            _unit.OnPowerChanged -= UpdatePowerText;
        }
    }
    
    private void UpdatePowerText(int newPower)
    {
        _text.text = newPower.ToString(); // ✔ без точки или запятой
    }
    
    // Update is called once per frame
    void LateUpdate()
    {
        RotateTextToCamera();
    }

    private void RotateTextToCamera()
    {
        if (MainCamera == null) return;
        transform.rotation = MainCamera.rotation;
    }
}
