using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
public class Checkpoint : MonoBehaviour
{
    public VisualEffect vfx;
    public bool On = false;
    public static GameObject waypoint;
    Gradient OnGradient;
    Gradient OffGradient;
    public int numBullets;
    public float gunPower;
    public float reloadTime = 1.7f;
    public GameObject[] objsToReset;
    GameObject[] objClones;
    GameObject Player;

    void Start(){
        Player = GameObject.FindGameObjectWithTag("Player");
        OnGradient = vfx.GetGradient("ColorGradient");
        OffGradient = vfx.GetGradient("ColorGradient2");
        objClones = new GameObject[objsToReset.Length];

        for (int i=0; i<objsToReset.Length; i++){
            objClones[i] = Instantiate(objsToReset[i]);
            objClones[i].SetActive(false);
        }
    }

    public void Reset(){
        if (objsToReset.Length > 0){

            for (int i=0; i<objsToReset.Length; i++){
                if (objsToReset[i] == null){
                    objClones[i].SetActive(true);
                    objsToReset[i] = objClones[i];
                    objClones[i] = Instantiate(objsToReset[i]);
                    objClones[i].SetActive(false);
                }
            }
            
        }

    }

    public void turnOn(){
        On = true;
        waypoint = gameObject;
        vfx.SetGradient("ColorGradient2", OnGradient);
        if (numBullets != null){
            PlayerController controller = Player.GetComponent<PlayerController>();
            controller.numBullets = numBullets;
            controller.blastPower = gunPower;
            controller.reloadTime = reloadTime;
        }
    }

    void Update(){
        if (waypoint != gameObject){
            vfx.SetGradient("ColorGradient2", OffGradient);
        }
    }
}
