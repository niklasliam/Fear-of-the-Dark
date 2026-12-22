
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// This script is responible for the camera logic.
/// The following code was created with the help
/// of the OVL "Spielmechaniken - Chapter 1 - Morgens".
/// </summary>
public class CameraBehavior : MonoBehaviour
{
    private const string MouseSensitivity = "MouseSensitivity";
    private const string ControllerSensitivity = "ControllerSensitivity";
    private const string Mouse = "Mouse Sensitivity: ";
    private const string Controller = "Controller Sensitivity: ";

    [Header("Sliders")]
    [SerializeField] private Slider _mouseSlider;
    [SerializeField] private Slider _controllerSlider;

    [Header("Texts")]
    [SerializeField] private TMP_Text _mouseText;
    [SerializeField] private TMP_Text _controllerText;

    [Header("Sensitivity")]
    [SerializeField] private float _mouseSensitivity = 90f;
    [SerializeField] private float _controllerSensitivity = 150f;

    //Using the input system
    private Player_Controls _cameraInput;

    //Will catch the movement of the camera
    private InputAction _lookAround;

    //Responsible for camera rotation
    Vector3 _eulerAngles;


    void Awake()
    {
        //Initializes the controls of the input system
        _cameraInput = new Player_Controls();

        //Will save the "Look" action from the action map
        _lookAround = _cameraInput.Player.Look;

        //Either use adjusted sensitivity or the standard values
        _mouseSensitivity = PlayerPrefs.GetFloat(MouseSensitivity, _mouseSensitivity);
        _controllerSensitivity = PlayerPrefs.GetFloat(ControllerSensitivity, _controllerSensitivity);

        //Set UI sliders
        if (_mouseSlider != null) _mouseSlider.value = _mouseSensitivity;
        if (_controllerSlider != null) _controllerSlider.value = _controllerSensitivity;

        //Initiate value displays
        UpdateMouseText(_mouseSensitivity);
        UpdateControllerText(_controllerSensitivity);

        //To connect the sliders
        if (_mouseSlider != null) _mouseSlider.onValueChanged.AddListener(SetMouseSensitivity);

        if (_controllerSlider != null) _controllerSlider.onValueChanged.AddListener(SetControllerSensitivity);
    }

    //Will activate lookAround, when scirpt is active
    void OnEnable()
    {
        _lookAround.Enable();
    }

    //Will deactivate lookAround, when scirpt is inactive
    void OnDisable()
    {
        _lookAround.Disable();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        //Read current look input
        Vector2 _lookInput = _lookAround.ReadValue<Vector2>();

        //The mouse already reports the distance moved during this frame.
        //90 on the slider will turn the camera by 12 degrees per 100 pixels.
        float _sensitivity = _mouseSensitivity / 750f;

        //The stick controls how many degrees the player turns per second
        if (_lookAround.activeControl?.device is Gamepad || _lookAround.activeControl?.device is Joystick)
        {
            _sensitivity = _controllerSensitivity * Time.deltaTime;
        }

        //Calculate the rotations
        _eulerAngles.x -= _lookInput.y * _sensitivity;
        _eulerAngles.y += _lookInput.x * _sensitivity;

        //Deny camera to not be able to look above player
        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, -90f, 90f);
        transform.eulerAngles = _eulerAngles;
    }

    /// <summary>
    /// Will be called upon adjusting mouse slider,
    /// to set and save adjustments.
    /// </summary>
    /// <param name="_value">Value for slider</param>
    public void SetMouseSensitivity(float _value)
    {
        _mouseSensitivity = _value;
        PlayerPrefs.SetFloat(MouseSensitivity, _value);
        UpdateMouseText(_value);
    }

    /// <summary>
    /// Will be called upon adjusting controller slider,
    /// to set and save adjustments.
    /// </summary>
    /// <param name="_value">Value for slider</param>
    public void SetControllerSensitivity(float _value)
    {
        _controllerSensitivity = _value;
        PlayerPrefs.SetFloat(ControllerSensitivity, _value);
        UpdateControllerText(_value);
    }

    /// <summary>
    /// Will Update the displayed sensitivity text for mouse.
    /// </summary>
    /// <param name="_value">value for sensitivity</param>
    private void UpdateMouseText(float _value)
    {
        _mouseText.text = Mouse + Mathf.RoundToInt(_value).ToString();
    }

    /// <summary>
    /// Will Update the displayed sensitivity text for controller.
    /// </summary>
    /// <param name="_value">value for sensitivity</param>
    private void UpdateControllerText(float _value)
    {
        _controllerText.text = Controller + Mathf.RoundToInt(_value).ToString();
    }
}
