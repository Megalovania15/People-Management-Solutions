using UnityEngine;
using UnityEngine.InputSystem;

public class OpenItem : MonoBehaviour
{
    public GameObject itemToOpen;

    private InputAction mouseButtonPress;
    private InputAction screenPos;

    private Vector3 currentScreenPos;

    private float? lastClickedTime = null;

    private Camera camera;

    private bool IsClickedOn
    {
        get
        {
            Ray ray = camera.ScreenPointToRay(currentScreenPos);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

            if (hit && gameObject != null)
            {
                return hit.transform == transform;
            }

            return false;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        camera = Camera.main;

        mouseButtonPress = InputSystem.actions.FindAction("Press");
        screenPos = InputSystem.actions.FindAction("ScreenPos");

        if (TryGetComponent<IDocument>(out IDocument document))
        {
            itemToOpen = GameObject.Find("Canvas").transform.Find("Document").gameObject;
        }

        screenPos.performed += context =>
        {
            currentScreenPos = context.ReadValue<Vector2>();
        };

        mouseButtonPress.performed += _ => { if (DoubleClick()) OpenApplication(); };
    }

    void Start()
    {

    }

    void Update()
    {
        //print("Last clicked time: " + (Time.time - lastClickedTime));
    }

   public bool DoubleClick()
    {
        if (IsClickedOn)
        {
            if(lastClickedTime != null && Time.time - lastClickedTime <= 0.2)
            {
                lastClickedTime = Time.time;
                return true;
            }
        }
        lastClickedTime = Time.time;
        return false;
    }

    void OpenApplication()
    {
        itemToOpen.SetActive(true);
        if (TryGetComponent<IDocument>(out IDocument document))
        {
            document.FillFields();
        }
        else if (TryGetComponent<Folder>(out Folder folder))
        {
            folder.UpdateFolderRuleDescriptions();
        }
        
    }
}
