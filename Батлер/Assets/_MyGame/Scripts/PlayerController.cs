using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public event Action OnLevelEnd;
    public event Action OnEnemyTrigger;
    public event Action OnPickUp;
    public event Action OnTrap;
    
    private Animator _animator;
    private PlayerMovement _playerMovement;
    private Unit _unit;
    private CharacterController _characterController;
    
    [SerializeField] private ParticleSystem _particlePickUp;
    [SerializeField] private ParticleSystem _particleTrap;
    [SerializeField] private ParticleSystem _particleEnemy;
    
    private Vector3 _positionForParticle;

    public float fallSpeed = .5f;
    [SerializeField] private float yParticle;
    [SerializeField] private bool isFalling = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponentInChildren<Animator>();
        _playerMovement = GetComponent<PlayerMovement>();
        _unit = GetComponent<Unit>();
        _unit.OnDead += PlayDeadAnimation;
    }

    private void OnDisable()
    {
        _unit.OnDead -= PlayDeadAnimation;
    }
    private void OnTriggerEnter(Collider other)
    {
        _positionForParticle = gameObject.transform.localPosition + new Vector3(0, yParticle, 0);
        switch (other.tag)
        {
            case "PickUp":
                OnPickUp?.Invoke();
                StartCoroutine(StopMovementCoroutine());
                Instantiate(_particlePickUp,  _positionForParticle, Quaternion.identity);
                break;
            case "Trap":
                DieOnTrap();
                break;
            case "Enemy":
                OnEnemyTrigger?.Invoke();
                Instantiate(_particleEnemy,  _positionForParticle, Quaternion.identity);
                StartCoroutine(StopMovementCoroutine());
                break;
            case "FallTrigger":
                _characterController.enabled = false;
                isFalling = true;
                DieOnTrap();
                break;
            case "LevelEnd":
                _unit.isMerging = true;
                OnLevelEnd?.Invoke();
                break;
        }
    }
    
    private void Update()
    {
        if (isFalling)
        {
            transform.Translate(0, -fallSpeed * Time.deltaTime, 0);
        }
    }

    public void DieOnTrap()
    {   
        PlayDeadAnimation();
        StartCoroutine(StopMovementCoroutine());
        Destroy(gameObject,1f);
        _positionForParticle = gameObject.transform.localPosition + new Vector3(0, yParticle, 0);
        Instantiate(_particleTrap,  _positionForParticle, Quaternion.identity);
        OnTrap?.Invoke();
    }


    private void PlayDeadAnimation()
    {
        StopAllCoroutines();
        StartCoroutine(StopMovementCoroutine());
        _animator.SetBool("isDead", true);
    }
    
    private IEnumerator StopMovementCoroutine()
    {
        _unit.isMerging = true;
        yield return new WaitForSeconds(_unit.mergeDuration);
        _unit.isMerging = false;
    }
}
