using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{

	public float xSense = 1f;
	public float ySense = 1f;
	public float moveSpeed = 5f;
	public float jumpPower = 5f;
    public float blastPower = 1f;
    public float dragCoefficient;
    public float reloadTime = 1.7f;
    public float spread = 15f;
    public float flashTime = 0.3f;
    public int numBullets;
    public Slider HealthBar;
    public GameObject Barrel;
    public GameObject Flash;
    ParticleSystem FlashAnim;
    public VisualEffect Muzzlevfx;
    float health = 1f;
    float flashCountdown;
    float blastTime = 0f;
    float reloadCountdown;
    public GameObject bullet;
	float xRotation = 0f;
	float yRotation = 0f;
	Camera camera;
	CharacterController controller;
	Vector3 fallSpeed = new Vector3(0,0,0);
    Vector3 blastDir = new Vector3(0,0,0);
	float sprintMult;

    void SetHealth(float num){
        HealthBar.value = num;
        health = num;
        if (health <= 0){
            controller.enabled = false;
            transform.position = Checkpoint.waypoint.transform.position;
            Checkpoint.waypoint.GetComponent<Checkpoint>().Reset();
            controller.enabled = true;
            SetHealth(1f);
        }
    }

    public void ChangeHealth(float num){
        HealthBar.value += num;
        health += num;
        if (health <= 0){
            controller.enabled = false;
            transform.position = Checkpoint.waypoint.transform.position;
            Checkpoint.waypoint.GetComponent<Checkpoint>().Reset();
            controller.enabled = true;
            SetHealth(1f);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
    	camera = Camera.main;
    	controller = GetComponent<CharacterController>();
    	Cursor.lockState = CursorLockMode.Locked;
        FlashAnim = Flash.GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
    	//#### MOVEMENT
    	if (controller.isGrounded && fallSpeed.y < 0){
    		fallSpeed.y = -0.5f;
    	}

        if (reloadCountdown > 0){
            reloadCountdown -= Time.deltaTime;
        }
        if (blastTime > 0){
            blastTime -= Time.deltaTime;
        }
        if (flashCountdown > 0){
            flashCountdown -= Time.deltaTime;
            if (flashCountdown <= 0){
                Muzzlevfx.gameObject.active = false;
            }
        }

        float mouseX = Input.GetAxis("Mouse X") * xSense;
        float mouseY = Input.GetAxis("Mouse Y") * ySense;

        yRotation += mouseY;
        yRotation = Mathf.Clamp(yRotation, -89.9f, 89.9f);
        xRotation += mouseX;
        camera.transform.eulerAngles = new Vector3(-yRotation, xRotation, 0f);

        //if (Input.GetButtonDown("Jump") && controller.isGrounded){     Jumps are disabled
        	//fallSpeed.y += jumpPower;
        //}
        //Debug.Log(controller.isGrounded);

        if (blastTime <= 0) {blastDir = new Vector3(0,0,0);}
        else {
            blastDir -= (blastDir * dragCoefficient) * Time.deltaTime;
        }

        if(Input.GetMouseButtonDown(0) && reloadCountdown <= 0){ // bullet
            for (int i=0; i<numBullets; i++){
                GameObject bulletClone = Instantiate(bullet, Barrel.transform.position,camera.transform.rotation * Quaternion.Euler(90,0,0)); // camera pos: camera.transform.TransformPoint(Vector3.forward*1f) - new Vector3(0,0.9f,0)
                (bulletClone.GetComponent(typeof(Rigidbody)) as Rigidbody).AddForce(Quaternion.Euler(Random.Range(-spread,spread), Random.Range(-spread,spread), Random.Range(-spread,spread)) * camera.transform.TransformDirection(Vector3.forward*60),ForceMode.VelocityChange);
            }
            
            blastDir = camera.transform.TransformDirection(-Vector3.forward);
            blastTime = 1f;
            reloadCountdown = reloadTime;
            FlashAnim.Play();
            Muzzlevfx.gameObject.active = true;
            Muzzlevfx.Play();
            flashCountdown = flashTime;
        }

        //Debug.Log(blastTime);

        fallSpeed.y += -10f * Time.deltaTime;
        Vector3 movement = (camera.transform.TransformDirection(Vector3.forward) * Input.GetAxisRaw("Vertical")) + (camera.transform.TransformDirection(Vector3.right) * Input.GetAxisRaw("Horizontal"));
        movement.y = 0;
        controller.Move(movement.normalized * moveSpeed * Time.deltaTime + fallSpeed * Time.deltaTime + blastDir*blastPower*Time.deltaTime*35);

    }

    void OnTriggerEnter(Collider other){
        if (other.gameObject.CompareTag("VoidBox")){
            SetHealth(-1f);
        }
        if (other.gameObject.tag == "Checkpoint"){
            other.gameObject.GetComponent<Checkpoint>().turnOn();
        }
        if (other.gameObject.name == "FirstSwitch"){
            SceneManager.LoadScene("indoors");
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit){
        if (hit.collider.gameObject.tag == "Bouncy"){
            blastDir = Vector3.Reflect(blastDir, hit.normal);
            fallSpeed = Vector3.Reflect(fallSpeed, hit.normal) * 0.7f;
        }

        if (hit.collider.gameObject.CompareTag("Stop")){
            blastDir = new Vector3(0,0,0);
        }
    }
}
