using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CreateArrow : MonoBehaviour
{
    public LayerMask clickmask;
    [SerializeField] GameObject arrow;
    Vector3 ArrowSpawn=-Vector3.one;
    [SerializeField] GameObject player;
    void Update()
    {
        Ray ray=Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if(Input.GetMouseButtonDown(0))
        {
            if(Physics.Raycast(ray, out hit, 5f, clickmask))
            {
                ArrowSpawn=hit.point;
                arrow.transform.position=ArrowSpawn+Vector3.forward;
                Instantiate(arrow);
            }

        }
    }
}
