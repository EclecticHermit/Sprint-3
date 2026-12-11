using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PetFollowPlayer : MonoBehaviour
{
    public Transform Playerpos;
    NavMeshAgent agent;
    void Start()
    {
        agent=GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        agent.destination=Playerpos.position+new Vector3(10,4,10);
    }
}
