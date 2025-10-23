using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    //Variables
    Transform pivot;
    
    private float mouse_x;
    private float mouse_y;

    [SerializeField] protected float mouse_sensitivity;
    [SerializeField] protected float move_speed;

    private float zoom;
    private float max_zoom;
    private float min_zoom;


    void CameraMovement()
    {
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            pivot.position += Input.GetAxis("Horizontal") * new Vector3(transform.right.x, 0f, transform.right.z) * mouse_sensitivity * Time.deltaTime;

            pivot.position += Input.GetAxis("Vertical") * new Vector3(transform.forward.x, 0f, transform.forward.z) * mouse_sensitivity * Time.deltaTime;
        }

        // Ran out of time to implement collisions
    }

    void CameraRotation()
    {
        if (Input.GetMouseButton(2))
        {
            mouse_x = Input.GetAxis("Mouse X") * mouse_sensitivity * 100f * Time.deltaTime;
            mouse_y = Input.GetAxis("Mouse Y") * mouse_sensitivity * 100f * Time.deltaTime;

            Vector3 euler = new Vector3((pivot.eulerAngles.x - mouse_y), (pivot.eulerAngles.y + mouse_x), 0f);

            if (euler.x > 180)
            {
                euler.x -= 360;
            }

            euler.x = Mathf.Clamp(euler.x, -10, 25);
            pivot.eulerAngles = euler;
        }
    }

    void CameraZoom()
    {
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            zoom += Input.GetAxis("Mouse ScrollWheel") * 10f;
            zoom = Mathf.Clamp(zoom, min_zoom, max_zoom);

            transform.position = pivot.position + (transform.forward * zoom);


            // Clipping Planes have to be adjused as camera gets closer to objects.
            // Currently this is hardcoded because I don't have time to automate it,
            // but I'd like to in the future.
            if (zoom <= -20)
            {
                gameObject.GetComponent<Camera>().nearClipPlane = 7.5f;
            }
            else if (zoom > -20 && zoom < -12)
            {
                gameObject.GetComponent<Camera>().nearClipPlane = 4;
            }
            else if (zoom >= -12)
            {
                gameObject.GetComponent<Camera>().nearClipPlane = 1;
            }
            else
            {
                gameObject.GetComponent<Camera>().nearClipPlane = 7.5f;
            }
        }
    }

    void Start()
    {
        pivot = transform.parent.transform;

        min_zoom = transform.position.z - 2f;
        max_zoom = pivot.position.z - 7.5f;
        zoom = min_zoom;
    }


    void Update()
    {

        CameraMovement();
        CameraRotation();
        CameraZoom();
    }
}
