using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraCollision : MonoBehaviour
{

    public Vector2 collision_check;
    [SerializeField] protected float move_speed;
    protected Vector3 distance_u;
    protected Vector3 distance_d;
    protected Vector3 distance_l;
    protected Vector3 distance_r;
    [SerializeField] protected new Transform camera;

    void CameraMovement()
    {
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            
            transform.position += (Input.GetAxis("Horizontal") + collision_check.x) * new Vector3(camera.right.x, 0f, camera.right.z) * move_speed * Time.deltaTime;

            transform.position += (Input.GetAxis("Vertical") + collision_check.y) * new Vector3(camera.forward.x, 0f, camera.forward.z) * move_speed * Time.deltaTime;
        }
    }

    void CameraCollisionRadius()
    {
        float zoom_level = transform.GetChild(0).GetChild(0).GetComponent<CameraScript>().zoom;
        float zoom_percent = (zoom_level / -24);
        Debug.Log(zoom_percent);
        for (int i = 1; i < 5; i++)
        {
            Vector3 distance;
            GameObject collider = transform.GetChild(i).gameObject;
            switch (i)
            {
                case 1:
                    distance = distance_u;
                    break;
                case 2:
                    distance = distance_d;
                    break;
                case 3:
                    distance = distance_r;
                    break;
                case 4:
                    distance = distance_l;
                    break;
                default:
                    distance = distance_u;
                    break;
            }
            collider.transform.position = new Vector3(distance.x * zoom_percent, collider.transform.position.y, distance.z * zoom_percent);


        }
    }

    private void Start()
    {
        transform.GetChild(0).GetChild(0).GetComponent<CameraScript>().update_collision_position += CameraCollisionRadius;

        distance_u = transform.GetChild(1).transform.position - transform.GetChild(0).transform.position;
        distance_d = transform.GetChild(2).transform.position - transform.GetChild(0).transform.position;
        distance_r = transform.GetChild(3).transform.position - transform.GetChild(0).transform.position;
        distance_l = transform.GetChild(4).transform.position - transform.GetChild(0).transform.position;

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
