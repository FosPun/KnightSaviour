using TMPro;
using UnityEngine;

public class MathObjectUI : MonoBehaviour
{
    private MathObjects _mathObjects;
    private TextMeshPro _text;
    private Transform MainCamera;
    
    private string _cachedString;
    void Start()
    {
        _mathObjects = GetComponentInParent<MathObjects>();
        MainCamera = Camera.main.transform;
        _text = GetComponent<TextMeshPro>();
        
        switch (_mathObjects.effectType)
        {
            case MathObjects.EffectType.Multiply:
                _text.SetText("x" + _mathObjects.effectValue);
                break;
            case MathObjects.EffectType.Divide:
                _text.SetText("/" + _mathObjects.effectValue);
                break;
            case MathObjects.EffectType.Add:
                _text.SetText("+" + _mathObjects.effectValue);       
                break;
            case MathObjects.EffectType.Subtract:
                _text.SetText("-" + _mathObjects.effectValue);
                break;
        }
    }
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
