using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraAround : MonoBehaviour
{
    public GameObject MainCamera;

    public GameObject AroundPoint;

    private float aroundSpeed;
    // Start is called before the first frame update
    void Start()
    {
        aroundSpeed = 50f;
    }
    
    // Update is called once per frame
    void Update()
    {//按Q围着点位顺时针旋转，反之亦然
        if (Input.GetKey(KeyCode.E))
        {
            transform.RotateAround(AroundPoint.transform.position, Vector3.up, aroundSpeed * Time.deltaTime * -1);
        }

        if (Input.GetKey(KeyCode.Q))
        {
            transform.RotateAround(AroundPoint.transform.position, Vector3.up, aroundSpeed * Time.deltaTime);
        }

    }
}
