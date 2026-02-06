using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TotemController : MonoBehaviour
{
    LineRenderer[] ray;
    GameObject player;
    PlayerController playerScript;
    public float timePerRotation = 1f;
    public int numLasers = 2;
    Color actualColor;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerScript = player.GetComponent<PlayerController>();

        ray = new LineRenderer[numLasers];

        for (int i=0; i<numLasers; i++){
        GameObject newObj = new GameObject("laser " + i);
        ray[i] = newObj.AddComponent<LineRenderer>();
        ray[i].positionCount = 2;
        ray[i].widthMultiplier = 0.2f;
        ray[i].material = new Material(Shader.Find("Shader Graphs/RayShader"));
        }
        actualColor = Color.red;
        transform.Rotate(90f,0f,0f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        for (int i=0; i<numLasers; i++){
            ray[i].material.SetColor("Color_C520D004", actualColor*10);
            ray[i].material.SetFloat("Vector1_3201381D",1f);
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.TransformDirection(Quaternion.Euler(0f,90f * i,0f) * Vector3.forward), out hit)){
                ray[i].SetPositions(new Vector3[]{transform.position, hit.point});
                if (hit.transform.gameObject.CompareTag("Player")){
                    playerScript.ChangeHealth(-0.5f);
                }
            } else {
                ray[i].SetPositions(new Vector3[]{transform.position, transform.TransformPoint(Quaternion.Euler(0f,90f * i,0f) * Vector3.forward*100)});
            }
        }
        

        transform.Rotate(0f,360f * Time.deltaTime * (1/timePerRotation),0f);
    }

}
