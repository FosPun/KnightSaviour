
using UnityEngine;

public class EnemiyAnimator : MonoBehaviour
{
    private Unit _unit;
    private Animator[] _animators;
    [SerializeField] private int deadAnimation = 1;
    [SerializeField] private int attackAnimation = 3;
    [SerializeField] private bool isAtacking;
    void Start()
    {
        _animators = GetComponentsInChildren<Animator>();
        _unit = GetComponent<Unit>();
        if (_unit != null)
        {
            _unit.OnDead += DeadAnimation;
        }

        if (isAtacking)
        {
            PlayAttackAnimationOnStart();
        }
    }

    private void PlayAttackAnimationOnStart()
    {
        foreach (Animator animator in _animators)
        {
            animator.SetInteger("animation", attackAnimation);
        }
    }

    private void OnDestroy()
    {
        if (_unit != null)
        {
            _unit.OnDead -= DeadAnimation;
        }
    }

    private void DeadAnimation()
    {
        foreach (Animator animator in _animators)
        {
            animator.SetInteger("animation", deadAnimation);
        }
        
    }
}
