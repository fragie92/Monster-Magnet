using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.AI;
public class EnemyManager : MonoBehaviour
{
    [SerializeField] private Transform _followTarget;
    private NavMeshAgent _navMeshAgent;

    public float damageAmount = 10;

    void Awake()
    {
        _navMeshAgent= GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        _navMeshAgent.destination = _followTarget.position;
    }

    public void SetTarget(Transform target) // Dusmanlarin ilerleyecegi hedefi EnemySpawner ustunden verebilmek icin boyle bir public method tanimladim
    {
        _followTarget = target;
        // boylelikle inspector uzerinden istersek bu scriptle istersek SpawnManager scriptiyle atama yapabiliyoruz

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out PlayerHealth health))
        {
            health.DecreaseHealth(damageAmount);
        }
    }

}
