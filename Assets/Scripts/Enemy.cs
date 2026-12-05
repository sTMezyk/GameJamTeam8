
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private  Vector2[] patrolPoints;
    [SerializeField] private float patrolSpeed;
    [SerializeField] private float chaseTime;
    [SerializeField] private float chaseSpeed;
    [SerializeField] private bool patrolLoops;
    private Rigidbody2D _rb;
    private Vector2 _target;
    private int _patrolDirection;
    private State _enemyState;
    private int _currentPatrolPointIndex;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _currentPatrolPointIndex = 0;
        _target = patrolPoints[_currentPatrolPointIndex];
        _patrolDirection = 1;
    }
    private enum State
    {
        Patrol,
        Chase,
        GoingBack
    }
    

    // Update is called once per frame
    void FixedUpdate()
    {
        Patrol();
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
        Vector2 newPosition = Vector2.MoveTowards(transform.position, _target, Time.deltaTime * patrolSpeed);
        _rb.MovePosition(newPosition);
        if (Vector2.Distance(_rb.position, _target) < 0.1f)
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
        }

    }
}
