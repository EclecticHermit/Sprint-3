using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFollowPlayer : MonoBehaviour
{
    public Transform Playerpos;
    public const float lookRadius=10f;
    public float distance;
    NavMeshAgent agent;
    void Start()
    {
        agent=GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        distance=Vector3.Distance(Playerpos.position, transform.position);
        if(distance<=lookRadius)
        {
            agent.destination=Playerpos.position;
        }
    }
}
