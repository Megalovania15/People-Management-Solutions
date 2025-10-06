using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DraggableObject : MonoBehaviour
{
    private InputAction mouseButtonPress;
    private InputAction screenPos;

    private Vector3 currentScreenPos;

    private Camera camera;

    private bool isDragging = false;

    private bool IsClickedOn 
    {
        get 
        {
            Ray ray = camera.ScreenPointToRay(currentScreenPos);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

            if (hit)
            {
                return hit.transform == transform;
            }

            return false;
        }
    }

    private Vector3 WorldPos {
        get { 
            float z = camera.ScreenToWorldPoint(transform.position).z;
            return camera.ScreenToWorldPoint(currentScreenPos + new Vector3(0, 0, z));
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        camera = Camera.main;

        mouseButtonPress = InputSystem.actions.FindAction("Press");
        screenPos = InputSystem.actions.FindAction("ScreenPos");

        screenPos.performed += context =>
        {
            currentScreenPos = context.ReadValue<Vector2>();
        };

        mouseButtonPress.performed += _ => { if(IsClickedOn) StartCoroutine(Drag()); };
        mouseButtonPress.canceled += _ => { isDragging = false; };
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Drag()
    {
        isDragging = true;
        Vector3 offset = transform.position - WorldPos;
        //while we are dragging
        while (isDragging)
        {
            transform.position = WorldPos + offset;
            yield return null;
        }
    }

}
