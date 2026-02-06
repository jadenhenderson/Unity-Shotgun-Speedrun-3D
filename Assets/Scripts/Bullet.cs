using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject BulletTrail;
    float trailDelay = 0.03f;
    void Start(){
        Destroy(gameObject,8f);
    }

    void Update(){
        if (trailDelay <= 0f){
           (BulletTrail.GetComponent(typeof(TrailRenderer)) as TrailRenderer).emitting = true;
        }
        if (trailDelay > 0) trailDelay -= Time.deltaTime;
        
    }
    void OnCollisionEnter(Collision other){
    	if (other.gameObject.tag == "Platform"){
    		(other.gameObject.GetComponent(typeof (PlaneShatter)) as PlaneShatter).Shatter();
    	}
    }
}
