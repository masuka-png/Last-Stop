using UnityEngine;


interface IInteractable
{
    public void Interact();
}
public class Interactor : MonoBehaviour
{

    public Transform InteractorSource;
    public float InteractRange;
    public GameObject InteractUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InteractUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray r = new Ray(InteractorSource.position, InteractorSource.forward);
            if (Physics.Raycast(r, out RaycastHit hitInfo, InteractRange))
            {
                IInteractable interactObj = hitInfo.collider.GetComponentInParent<IInteractable>();
                interactObj?.Interact();
                InteractUI.SetActive(true);
            }
        }
    }
}
