using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.AI;
public class Enemy : MonoBehaviour
{
    private NavMeshAgent _navMeshAgent;
    [SerializeField] private Transform _followTarget;

    public float damageAmount = 10;

    void Awake()
    {
        _navMeshAgent= GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        _navMeshAgent.destination = _followTarget.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out PlayerHealth health))
        {
            health.DecreaseHealth(damageAmount);
        }
    }

}
