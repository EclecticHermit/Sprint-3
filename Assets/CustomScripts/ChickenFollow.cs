using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ChickenFollow : MonoBehaviour
{
    public float lookRadius=100f;
    public float movementSpeed=2f;
    public float rotateSpeed=2f;
    Transform target;
    void Start()
    {
        target=GameObject.FindGameObjectWithTag("Chicken").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float distance=Vector3.Distance(target.position,transform.position);
        transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(target.position-transform.position),rotateSpeed*Time.deltaTime);
        if(distance<=lookRadius)
        {
            transform.position+=transform.forward*movementSpeed*Time.deltaTime;
            if(transform.position.y>0)
            {
                transform.position+=Vector3.down*Time.deltaTime*movementSpeed;
            }
        }
    }
}
