using UnityEngine;

public struct InteractInput
{
    public bool Interact;
    public bool Use;
}

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private UnityEngine.Camera cam;
    [SerializeField] private LayerMask interactableLayerMask;

    [Header("Held Item Settings")]
    [SerializeField] private Transform holdPosition;

    private Item _heldItem;
    private Item _targetItem;
    Rigidbody itemRigidbody;

    private Vector3 _lookDirection;

    private bool _lookingAtInteractable;

    private bool _requestedInteract;
    private bool _requestedUse;

    private void Awake()
    {
        cam = UnityEngine.Camera.main;
    }

    public void Initialize()
    {
        
    }

    public void UpdateInput(InteractInput input)
    {
        _requestedInteract = input.Interact && (_lookingAtInteractable || _heldItem != null);
        _requestedUse = input.Use && _heldItem != null;
    }

    private void Update()
    {
        RaycastForInteractable();

        if (_requestedInteract)
        {
            if (_heldItem != null)
            {
                Drop();
            }
            else
            {
                Interact();
            }
            _requestedInteract = false;
        }

        if (_requestedUse)
        {
            Use();
            _requestedUse = false;
        }
    }

    private void LateUpdate()
    {
        if (_heldItem == null || holdPosition == null)
        {
            return;
        }

        if (_heldItem.transform.parent != holdPosition)
        {
            _heldItem.transform.SetParent(holdPosition);
        }

        _heldItem.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }

    private void RaycastForInteractable()
    {
        if (cam == null)
        {
            cam = UnityEngine.Camera.main;
        }

        if (cam == null)
        {
            _lookingAtInteractable = false;
            Debug.LogWarning("PlayerInteract has no main Unity camera assigned.", this);
            return;
        }

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        Vector3 targetPoint;

        if(Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point; //if hit an object, that is the point to hit
        }
        else
        {
            targetPoint = ray.GetPoint(75); //if dont hit anything, 75 is max distance
        }

        _lookDirection = ray.direction.normalized;

        if (Physics.Raycast(ray, out RaycastHit hitInfo, interactDistance, interactableLayerMask))
        {
            _lookingAtInteractable = true;
            _targetItem = hitInfo.collider.GetComponent<Item>();
            // Additional logic for highlighting or indicating the interactable object can be added here
        }
        else
        {
            _lookingAtInteractable = false;
        }
    }

    private void Interact()
    {
        _heldItem = _targetItem;
        _heldItem.transform.SetParent(holdPosition);
        _heldItem.transform.localPosition = Vector3.zero;
        _heldItem.transform.localRotation = Quaternion.identity;
        
        itemRigidbody = _heldItem.GetComponent<Rigidbody>();
        if (itemRigidbody != null)
        {
            itemRigidbody.isKinematic = true; // Disable physics while held
            itemRigidbody.linearVelocity = Vector3.zero; // Reset velocity to prevent unexpected 
            itemRigidbody.angularVelocity = Vector3.zero; // Reset angular velocity
        }
    }

    private void Drop()
    {
        if (_heldItem != null)
        {
            _heldItem.transform.SetParent(null);
            if (itemRigidbody != null)
            {
                itemRigidbody.isKinematic = false; // Re-enable physics when dropped
            }
            _heldItem = null;
            itemRigidbody = null;
        }
    }

    private void Use()
    {
        Item lastHeldItem = _heldItem;
        Drop();

        lastHeldItem.Activate(_lookDirection);
    }
}
