using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneShatter : MonoBehaviour
{
	public float delay = 0;
	float rotationPower = 0.7f;
	Material platformMat;
	Material ffMat;
	bool isShattered = false;

	public void Update(){
		if (delay > 0){
			delay -= Time.deltaTime;
			//Debug.Log(delay);
			if (delay <= 0){
				(gameObject.GetComponent(typeof(Renderer)) as Renderer).material = platformMat;
			}
		}
	}

	void OnTriggerEnter(Collider other){
        if (other.gameObject.CompareTag("VoidBox")){
            Destroy(gameObject);
        }
    }

	public void Start(){
		ffMat = Resources.Load("Forcefield", typeof(Material)) as Material;
		platformMat = Resources.Load("Platform", typeof(Material)) as Material;
		if (delay > 0){
			(gameObject.GetComponent(typeof(Renderer)) as Renderer).material = ffMat;
		} else {
			(gameObject.GetComponent(typeof(Renderer)) as Renderer).material = platformMat;
		}
	}

    public void Shatter(){
    	if (delay > 0) return;
    	if (isShattered) return;
    	isShattered = true;
    	Vector3 localScale = transform.localScale;
    	if (localScale.x <= 1 || localScale.z <= 1) return;

    	Vector3 offset = new Vector3(localScale.x/4,0,localScale.z/4);

    	for (int i=0; i<=1; i++){
    		for (int k=0; k<=1; k++){
    			GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Cube);
    			plane.transform.position = gameObject.transform.position - transform.rotation*(new Vector3(i*localScale.x/2,0,k*localScale.z/2)) + transform.rotation*offset;
    			plane.transform.localScale = new Vector3(localScale.x/2,.2f,localScale.z/2);
    			plane.transform.rotation = transform.rotation;
    			PlaneShatter ps = plane.AddComponent<PlaneShatter>();
    			ps.delay = 0.5f;
    			plane.tag = "Platform";
    			Rigidbody rb = plane.AddComponent<Rigidbody>();
    			rb.AddTorque(Random.Range(0,rotationPower),Random.Range(0,rotationPower),Random.Range(0,rotationPower),ForceMode.VelocityChange);
    			Destroy(gameObject);
    		}
    	}
    	
    }
}
