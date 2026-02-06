using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bouncy : MonoBehaviour
{
    Vector3 normal;
    float debounce;
    void Start(){
        normal = transform.rotation * new Vector3(0,1,0);
    }
}
