using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneController : MonoBehaviour
{

    GameObject player;
    PlayerController playerScript;
    LineRenderer ray;
    float countdown = 2f;
    float cooldown = 0f;
    public float fireDelay = 2f;
    Gradient gradient = new Gradient();

    public int frameDelay = 5;
    Vector3[] posframes;
    

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerScript = player.GetComponent<PlayerController>();
        ray = gameObject.AddComponent<LineRenderer>();
        ray.positionCount = 2;
        ray.widthMultiplier = 0.15f;
        ray.material = new Material(Shader.Find("Shader Graphs/RayShader"));


        Color color = new Color(1,1,1,1f);
        float alpha = .1f;
        gradient.SetKeys( // this does nothing but we still need it i think
            new GradientColorKey[] { new GradientColorKey(color, 0.0f), new GradientColorKey(color, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(alpha, 0.0f), new GradientAlphaKey(alpha, 1.0f) }
        );
        ray.colorGradient = gradient;

        posframes = new Vector3[frameDelay+1];
    }

    void Update()
    {
        if (cooldown > 0){
            cooldown -= Time.deltaTime;
            return;
        }

        transform.LookAt(posframes[posframes.Length-1]);
        

        countdown -= Time.deltaTime;
        float colorVal = 1-countdown/fireDelay;
        Color actualColor = new Color(1,1-colorVal,1-colorVal,1f);
        ray.widthMultiplier = 0.15f;

        ray.material.SetFloat("Vector1_3201381D",0.7f);
        ray.material.SetColor("Color_C520D004",actualColor);

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit)){
            ray.SetPositions(new Vector3[]{transform.position, hit.point});
            if (countdown <= 0f){
                countdown = fireDelay;
                if (hit.transform.gameObject.CompareTag("Player")){
                    playerScript.ChangeHealth(-0.5f);
                }
                cooldown = 0.4f;
                ray.material.SetFloat("Vector1_3201381D",1f);
                ray.material.SetColor("Color_C520D004",actualColor*10);
                ray.widthMultiplier = 0.2f;
            }
        } else {
            ray.SetPositions(new Vector3[]{transform.position, transform.TransformPoint(Vector3.forward*100)});
        }

        transform.Rotate(new Vector3(90,0,0));
        //ray.SetPositions([transform.position, hit.point]);
    }

    void FixedUpdate(){
        for (int i=frameDelay; i>0; i--){
            posframes[i] = posframes[i-1];
        }
        posframes[0] = player.transform.position;
    }
}
