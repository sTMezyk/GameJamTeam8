using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
public class Enemy : MonoBehaviour
{
    [SerializeField] private  Vector2[] patrolPoints;
    [SerializeField] private float patrolSpeed;
    [SerializeField] private float chaseTime;
    [SerializeField] private float chaseSpeed;
    [SerializeField] private float goBackSpeed;
    [SerializeField] private bool patrolLoops;
    [SerializeField] private State startingState;
    [SerializeField] private float activationTime;
    private SpriteRenderer _spriteRenderer;
    private float _exposureTime;
    private bool _wasSeen;
    private Transform _chaseTarget;
    private bool _canStartChase;
    private Vector2 _target;
    private int _patrolDirection;
    private NavMeshAgent _agent;
    private State _enemyState;
    private int _currentPatrolPointIndex;
    private float _chaseTimer;

    public void OnSeen(Transform player)
    {
        if (_wasSeen)
            return;
        _wasSeen = true;
        _spriteRenderer.enabled = true;
        if (IsChasing()) return;
        _exposureTime += Time.deltaTime;

        if (_exposureTime >= activationTime)
        {
            StartChase(player);
            _exposureTime = 0;
        }
    }   
    
    public bool IsChasing()
    {
        return _enemyState.Equals(State.Chase);
    }

    public void ChangeVisibility()
    {
        if (!_wasSeen)
        {
            _spriteRenderer.enabled = false;
            _exposureTime = 0;
        }
        _wasSeen = false;
    }
    
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.enabled = false;
        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false;
        _agent.updateUpAxis = false;    
        _currentPatrolPointIndex = 0;
        _target = patrolPoints[_currentPatrolPointIndex];
        _patrolDirection = 1;   
    }
 
    private void Start()
    {
        SetState(startingState);
    }
   
    private enum State
    {
        Patrol,
        Chase,
        GoingBack
    }

    private void Chase()
    {
        if (!_chaseTarget)
        {
            SetState(State.GoingBack);
            return;
        }
        if(_chaseTimer <= 0)
        {
            SetState(State.GoingBack);
            return;
        }
        _chaseTimer -= Time.deltaTime;
        _agent.SetDestination(_chaseTarget.position);
    }

    public void StartChase(Transform target)
    {
        if (!_canStartChase) return;
        SetState(State.Chase);
        _chaseTarget = target;
    }
    
    private void SetState(State state)
    {
        switch (state)
        {
            case State.Patrol:
                _canStartChase = true;
                _agent.speed = patrolSpeed;
                _agent.SetDestination(patrolPoints[_currentPatrolPointIndex]); 
                _enemyState = State.Patrol;
                break;
            case State.Chase:
                _canStartChase = false;
                _agent.speed = chaseSpeed;
                _chaseTimer = chaseTime;
                _enemyState = State.Chase;
                break;
            case State.GoingBack:
                _canStartChase = true;
                _agent.speed = goBackSpeed;
                _agent.SetDestination(patrolPoints[_currentPatrolPointIndex]);
                _enemyState = State.GoingBack;
                break;
        }
    }
        
    void Update()
    {
        ChangeVisibility();
        switch (_enemyState)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                break;
            case State.GoingBack:
                CheckIfBack();
                break;
        }
    }

    private void CheckIfBack()
    {
        if (_agent.remainingDistance <= _agent.stoppingDistance)
        {
            SetState(State.Patrol);
        }
    }

    private void OnDrawGizmosSelected()
    {
        
        for (int i = 0; i < patrolPoints.Length - 1; i++)
        {
            Gizmos.DrawLine(patrolPoints[i], patrolPoints[i + 1]);
        }
        if(patrolLoops) Gizmos.DrawLine(patrolPoints[patrolPoints.Length - 1], patrolPoints[0]);
    }

    private void Patrol()
    {
        if (_agent.remainingDistance <= _agent.stoppingDistance)
        {
            if (patrolLoops)
            {
                _currentPatrolPointIndex= (_currentPatrolPointIndex + 1) % patrolPoints.Length;
            }
            else
            {
                if (_currentPatrolPointIndex == patrolPoints.Length - 1)
                {
                    _patrolDirection = -1;
                }
                else if (_currentPatrolPointIndex == 0)
                {
                    _patrolDirection = 1;
                }
                _currentPatrolPointIndex+= _patrolDirection;
            }
            _target = patrolPoints[_currentPatrolPointIndex];
            _agent.SetDestination(_target);
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player")&& _enemyState == State.Chase)
        {
            string currentScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene("Death");
            //SceneManager.LoadScene(currentScene);
        }   
    }
}
