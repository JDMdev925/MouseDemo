using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraCollision : MonoBehaviour
{

    public Vector2 collision_check;
    [SerializeField] protected float move_speed;

    [SerializeField] protected new Transform camera;

    void CameraMovement()
    {
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            
            transform.position += (Input.GetAxis("Horizontal") + collision_check.x) * new Vector3(camera.right.x, 0f, camera.right.z) * move_speed * Time.deltaTime;

            transform.position += (Input.GetAxis("Vertical") + collision_check.y) * new Vector3(camera.forward.x, 0f, camera.forward.z) * move_speed * Time.deltaTime;
        }
    }

    private void Start()
    {
        //start
    }

    private void Update()
    {
        CameraMovement();
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.name)
        {
            case "Wall1":
                collision_check.y = 1;
                break;
            case "Wall2":
                collision_check.x = -1;
                break;
            case "Wall3":
                collision_check.y = -1;
                break;
            case "Wall4":
                collision_check.x = 1;
                break;
        }
        Debug.Log(other.name);
    }

    private void OnTriggerExit(Collider other)
    {
        switch (other.name)
        {
            case "Wall1":
                collision_check.y = 0;
                break;
            case "Wall2":
                collision_check.x = 0;
                break;
            case "Wall3":
                collision_check.y = 0;
                break;
            case "Wall4":
                collision_check.x = 0;
                break;
        }
    }

}
