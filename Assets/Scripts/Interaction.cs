using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;
/// <summary>
/// Will manage the player Interaction,
/// that uses the input system for interacting
/// with different gameobjects.
/// </summary> 
public interface IInteractable
{
    void Interacting();
}

public class Interaction : MonoBehaviour
{
    private const string Enabled = "Interaction enabled";
    private const string Performed = "Interact action performed!";
    private const string Pressed = "Interact button pressed!";
    private const string Hit = "Hit something: ";
    private const string NoHit = "Raycast did not hit any object.";

    [FormerlySerializedAs("rayDistance")]
    [SerializeField] private float _rayDistance = 2f;
    [FormerlySerializedAs("interactableLayer")]
    [SerializeField] private LayerMask _interactableLayer;
    [FormerlySerializedAs("middlePoint")]
    [SerializeField] private Image _middlePoint;

    Player_Controls inputInteract = null;

    void OnEnable()
    {
        Debug.Log(Enabled);
        inputInteract = new();
        inputInteract.Enable();
        inputInteract.Player.Interact.performed += _context => Debug.Log(Performed);
        inputInteract.Player.Interact.performed += Interacting;
    }

    void OnDisable()
    {
        inputInteract.Player.Interact.canceled -= Interacting;
        inputInteract.Player.Interact.performed -= Interacting;
        inputInteract.Disable();
    }

    void Update()
    {
        //Red debug ray
        if (Camera.main != null)
        {
            Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * _rayDistance, Color.red);
        }

        //When looking at interactable object dot is red, otherwise it's white
        if (Camera.main != null && IsLookingAtInteractable(out RaycastHit hit))
        {
            _middlePoint.color = Color.red;
        }
        else
        {
            _middlePoint.color = Color.white;
        }
    }

    /// <summary>
    /// This will be called upon, when the player uses the interaction key.
    /// </summary>
    /// <param name="_context"></param>
    public void Interacting(InputAction.CallbackContext _context)
    {
        Debug.Log(Pressed);
        //A Raycast will be casted always exactly in the middle of the screen, wehre the interaction dot is too
        Ray _ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));

        //Will save the information of what the Raycast hit
        RaycastHit _hit;

        if (Physics.Raycast(_ray, out _hit, _rayDistance, _interactableLayer))
        {
            Debug.Log(Hit + _hit.collider.name);
            IInteractable _interactable = _hit.collider.GetComponent<IInteractable>();
            if (_interactable != null)
            {
                _interactable.Interacting();
            }
        }
        else
        {
            Debug.Log(NoHit);
        }
    }

    /// <summary>
    /// This method will check, if a interactive object is in fornt of the camera.
    /// </summary>
    /// <param name="_hitInfo">Is a interactable in front of player</param>
    /// <returns></returns>
    private bool IsLookingAtInteractable(out RaycastHit _hitInfo)
    {
        Ray _ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        return Physics.Raycast(_ray, out _hitInfo, _rayDistance, _interactableLayer);
    }
}
