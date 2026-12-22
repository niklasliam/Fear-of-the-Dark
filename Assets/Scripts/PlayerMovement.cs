using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

//If object doesn't already have a rigidbody, assign one
[RequireComponent(typeof(Rigidbody))]

/// <summary>
/// Is responsible for the movement of the player. 
/// This includes walking, sprinting and crouching.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    private const string Terrain = "Terrain";
    private const string Stone = "Stone";
    private const string Mansion = "Mansion";

    [FormerlySerializedAs("rb")]
    [SerializeField] private Rigidbody _rb = null;

    [Header("Movement Speed")]
    [FormerlySerializedAs("speed")]
    [SerializeField] private float _speed = 5f;
    [FormerlySerializedAs("currentSpeed")]
    [SerializeField] private float _currentSpeed;
    [FormerlySerializedAs("sprintBoost")]
    [SerializeField] private float _sprintBoost = 1.5f;
    [FormerlySerializedAs("defaultSpeed")]
    [SerializeField] private float _defaultSpeed = 2.5f;
    [FormerlySerializedAs("maxStamina")]
    [SerializeField] private float _maxStamina = 100f;
    [FormerlySerializedAs("currentStamina")]
    [SerializeField] private float _currentStamina;
    [FormerlySerializedAs("staminaDrainRate")]
    [SerializeField] private float _staminaDrainRate = 10f;
    [FormerlySerializedAs("staminaRegenRate")]
    [SerializeField] private float _staminaRegenRate = 5f;
    [FormerlySerializedAs("isSprinting")]
    [SerializeField] private bool _isSprinting = false;

    [Header("Crouching")]
    [FormerlySerializedAs("body")]
    [SerializeField] private GameObject _body;
    [FormerlySerializedAs("crouchScale")]
    [SerializeField] private float _crouchScale = 0.5f;
    [FormerlySerializedAs("normalScale")]
    [SerializeField] private float _normalScale = 1f;
    [FormerlySerializedAs("isCrouching")]
    [SerializeField] private bool _isCrouching = false;
    [FormerlySerializedAs("crouchLerpSpeed")]
    [SerializeField] private float _crouchLerpSpeed = 10f;
    private Vector3 _targetScale;
    [FormerlySerializedAs("targetSpeed")]
    [SerializeField] private float _targetSpeed;

    [Header("Camera Shake")]
    [FormerlySerializedAs("shakeStrength")]
    [SerializeField] private float _shakeStrength = 0.1f;
    [FormerlySerializedAs("cameraTransform")]
    [SerializeField] private Transform _cameraTransform;
    private Vector3 _originPosition;

    [Header("Sounds")]
    [FormerlySerializedAs("footstepSource")]
    [SerializeField] private AudioSource _footstepSource;
    [FormerlySerializedAs("terrainSteps")]
    [SerializeField] private AudioClip _terrainSteps;
    [FormerlySerializedAs("terrainSprintSteps")]
    [SerializeField] private AudioClip _terrainSprintSteps;
    [FormerlySerializedAs("terrainCrouchSteps")]
    [SerializeField] private AudioClip _terrainCrouchSteps;
    [FormerlySerializedAs("stoneSteps")]
    [SerializeField] private AudioClip _stoneSteps;
    [FormerlySerializedAs("stoneSprintSteps")]
    [SerializeField] private AudioClip _stoneSprintSteps;
    [FormerlySerializedAs("stoneCrouchSteps")]
    [SerializeField] private AudioClip _stoneCrouchSteps;
    [FormerlySerializedAs("mansionSteps")]
    [SerializeField] private AudioClip _mansionSteps;
    [FormerlySerializedAs("mansionSprintSteps")]
    [SerializeField] private AudioClip _mansionSprintSteps;
    [FormerlySerializedAs("mansionCrouchSteps")]
    [SerializeField] private AudioClip _mansionCrouchSteps;
    [FormerlySerializedAs("exhaustionSource")]
    [SerializeField] private AudioSource _exhaustionSource;
    [FormerlySerializedAs("exhaustionClip")]
    [SerializeField] private AudioClip _exhaustionClip;
    [FormerlySerializedAs("exhaustionThreshold")]
    [SerializeField] private float _exhaustionThreshold = 10f;
    private bool _isExhausted = false;

    //Current move direction
    Vector3 _moveDirection;

    //Coroutine for camera shake
    private Coroutine _shakeCoroutine;

    //Using the input system
    Player_Controls inputMove = null;

    Player_Controls inputSprint = null;

    Player_Controls inputCrouch = null;

    private bool _hasSprintSpeed = false;
    void Awake()
    {
        //Gets rigidbody from object
        _rb = GetComponent<Rigidbody>();

        //To hide the mouse cursor
        Cursor.visible = false;

        //To initialize the default speed value 
        _defaultSpeed = _speed;

        //To initialize the stamina
        _currentStamina = _maxStamina;

        //To initialize the "normal scale" in the beginning
        _targetScale = new Vector3(_normalScale, _normalScale, _normalScale);

        //To initialize the targetSpeed, that is mainly responsible for the crouch mechanic
        _targetSpeed = _defaultSpeed;

        //Starting position for camera
        _originPosition = _cameraTransform.localPosition;
    }

    //The OnEnable and OnDisable methods with the contents were shown to me by Marcus
    void OnEnable()
    {
        //Will initialize the input system for movement
        inputMove = new();
        inputMove.Enable();
        inputMove.Player.Move.performed += Movement;
        inputMove.Player.Move.canceled += Movement;

        inputSprint = new();
        inputSprint.Enable();
        inputSprint.Player.Sprint.performed += Sprinting;
        inputSprint.Player.Sprint.canceled += StopSprinting;

        inputCrouch = new();
        inputCrouch.Enable();
        inputCrouch.Player.Crouch.performed += Crouching;
        inputCrouch.Player.Crouch.canceled += StopCrouching;
    }

    void OnDisable()
    {
        //Will deactivate the input system for movement
        inputMove.Player.Move.canceled -= Movement;
        inputMove.Player.Move.performed -= Movement;
        inputMove.Disable();

        inputSprint.Player.Sprint.canceled -= Sprinting;
        inputSprint.Player.Sprint.performed -= StopSprinting;
        inputSprint.Disable();

        inputCrouch.Player.Crouch.canceled -= Crouching;
        inputCrouch.Player.Crouch.performed -= StopCrouching;
        inputCrouch.Disable();
    }

    void Update()
    {
        UpdatePlayerMovement();
        StaminaManager();
        HandleCrouchTransition();
        HandleFootsteps();
    }

    /// <summary>
    /// Is responsible for the movement input.
    /// </summary>
    /// <param name="_context">context for the movement action</param>
    void Movement(InputAction.CallbackContext _context)
    {
        //When input stops, moving direction will be set to 0
        if (_context.canceled)
        {
            _moveDirection = Vector3.zero;
            return;
        }

        //Gets the input and will calculate the movin direction based on that
        Vector2 _inputVector = _context.ReadValue<Vector2>();
        _moveDirection = new Vector3(_inputVector.x, 0, _inputVector.y).normalized;
    }


    void UpdatePlayerMovement()
    {
        //Will stop horizontal movement, when no direction input is given
        if (_moveDirection == Vector3.zero)
        {
            _rb.linearVelocity = new Vector3(0, _rb.linearVelocity.y, 0);
            return;
        }

        //Will adjust movement direction with camera
        Vector3 _camera = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0) * _moveDirection;

        //To manage the sprint boost when the player is sprinting
        if (_isSprinting && _currentStamina > 0)
        {
            _currentSpeed = _speed * _sprintBoost;
            _hasSprintSpeed = true;
        }
        else
        {
            _currentSpeed = _speed;
            _hasSprintSpeed = false;
        }

        //Calculate horizontal movement
        Vector3 _velocity = _camera * _currentSpeed;

        //Responsible for the gravity and collision reaction
        _velocity.y = _rb.linearVelocity.y;

        //To set the direct speed for the rigidbody
        _rb.linearVelocity = _velocity;
    }

    #region Sprinting
    /// <summary>
    /// Will manage the beginning of the sprint
    /// </summary>
    /// <param name="_context"></param>
    void Sprinting(InputAction.CallbackContext _context)
    {
        _isSprinting = true;

        //To check if shake coroutine is already running, if so stop it
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
        }
        //Start the new shake coroutine
        _shakeCoroutine = StartCoroutine(Shake());
    }

    /// <summary>
    /// Will manage the end of the sprint
    /// </summary>
    /// <param name="_context"></param>
    void StopSprinting(InputAction.CallbackContext _context)
    {
        _isSprinting = false;

        //To check if shake coroutine is already running, if so stop it
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);

            //Resets coroutine reference
            _shakeCoroutine = null;
        }
        //Resets camera to origin position
        _cameraTransform.localPosition = _originPosition;
    }

    /// <summary>
    /// The coroutine that initiates the shake effect when the player sprints.
    /// </summary>
    /// <returns></returns>
    IEnumerator Shake()
    {
        while (_isSprinting && _currentStamina > 0 && _rb.linearVelocity.magnitude >= 0.1f && !_isCrouching)
        {
            //This will (randomly) shake the camera during the sprint
            _cameraTransform.localPosition = _originPosition + Random.insideUnitSphere * _shakeStrength;

            //The time before the next shake will happen
            yield return new WaitForSeconds(0.05f);
        }
        //After finishing the camera will reset
        _cameraTransform.localPosition = _originPosition;
    }

    /// <summary>
    /// Setting the rules of the stamina system for the sprint.
    /// </summary>
    void StaminaManager()
    {
        //When the player is currently sprinting, moving and has stamina
        if (_isSprinting && _moveDirection != Vector3.zero && _currentStamina > 0)
        {
            //The equation for the stamina that will be drained
            _currentStamina -= _staminaDrainRate * Time.deltaTime;
            if (_currentStamina < 0)
            {
                //So stamina can't fall below 0
                _currentStamina = 0;
            }
        }

        //When the Play isn't sprinting nor moving
        else if (!_isSprinting || _moveDirection == Vector3.zero)
        {
            //The equation for the stamina that will be regained
            _currentStamina += _staminaRegenRate * Time.deltaTime;
            if (_currentStamina > _maxStamina)
            {
                //So maxStamina is the limit
                _currentStamina = _maxStamina;
            }
        }
        HandleExhaustionAudio();
    }
    #endregion

    #region Crouching

    /// <summary>
    /// The transition to reach the targeted scale for the player in a process.
    /// </summary>
    void HandleCrouchTransition()
    {
        //To come closer to the target scale every frame with a soft transition
        _body.transform.localScale = Vector3.Lerp(_body.transform.localScale, _targetScale, _crouchLerpSpeed * Time.deltaTime);

        //Adjust speed for crouching
        _speed = _targetSpeed;
    }

    /// <summary>
    /// To give the player the right scale and speed during chrouching.
    /// </summary>
    /// <param name="_context"></param>
    void Crouching(InputAction.CallbackContext _context)
    {
        _isCrouching = true;
        _targetScale = new Vector3(_crouchScale, _crouchScale, _crouchScale);

        //Slow Player down when crouching
        _targetSpeed = _defaultSpeed * 0.5f;
    }

    /// <summary>
    /// To stop crouching.
    /// </summary>
    /// <param name="_context"></param>
    void StopCrouching(InputAction.CallbackContext _context)
    {
        _isCrouching = false;
        _targetScale = new Vector3(_normalScale, _normalScale, _normalScale);

        //Adjust targetSpeed to normal after ending crouching 
        _targetSpeed = _defaultSpeed;

        //Speed value will be returned to default 
        _speed = _defaultSpeed;
    }
    #endregion

    #region Sounds

    /// <summary>
    /// To check if the player is moving with a certain speed 
    /// and if therefore an audio should play.
    /// </summary>
    void HandleFootsteps()
    {
        if (_moveDirection != Vector3.zero && _rb.linearVelocity.magnitude > 0.1f)
        {
            //Gets the fitting Audioclip
            AudioClip _clipToUse = GetGroundClip();

            if (_footstepSource.clip != _clipToUse)
            {
                _footstepSource.clip = _clipToUse;
                _footstepSource.loop = true;      
                _footstepSource.Play();
            }

            //Loops the step sounds
            if (!_footstepSource.isPlaying)
            {
                _footstepSource.loop = true;      
                _footstepSource.Play();
            }
        }

        //When the player stops, the loop will stop aswell, but the soundclip will finish
        else
        {
            if (_footstepSource.loop)
            {
                _footstepSource.loop = false;
            }
        }
    }

    /// <summary>
    /// Determines wich audioclip is actively fitting to be played,
    /// by using the Layer system and a ray.
    /// </summary>
    /// <returns></returns>
    AudioClip GetGroundClip()
    {
        RaycastHit _hit;
        Vector3 _origin = transform.position + Vector3.up * 0.1f;
        float _raycastDistance = 1.25f;

        //Raycast will check underneath player
        if (Physics.Raycast(_origin, Vector3.down, out _hit, _raycastDistance))
        {
            int _layer = _hit.collider.gameObject.layer;

            //The ceratain types of layers and movements all have their own audio clips
            if (_layer == LayerMask.NameToLayer(Terrain))
            {
                if (_isCrouching) return _terrainCrouchSteps;
                else if (_isSprinting && _hasSprintSpeed) return _terrainSprintSteps;
                else return _terrainSteps;
            }

            if (_layer == LayerMask.NameToLayer(Stone))
            {
                if (_isCrouching) return _stoneCrouchSteps;
                else if (_isSprinting && _hasSprintSpeed) return _stoneSprintSteps;
                else return _stoneSteps;
            }

            if (_layer == LayerMask.NameToLayer(Mansion))
            {
                if (_isCrouching) return _mansionCrouchSteps;
                else if (_isSprinting && _hasSprintSpeed) return _mansionSprintSteps;
                else return _mansionSteps;
            }
        }

        //If no layer can be determined play mansion clips by default
        if (_isCrouching) return _mansionCrouchSteps;
        else if (_isSprinting) return _mansionSprintSteps;
        else return _mansionSteps;
    }

    /// <summary>
    /// The audio clip that will play when the player
    /// is exhausted due to using the stamina.
    /// </summary>
    void HandleExhaustionAudio()
    {
        //If the stamina reaches a ceratin low value play the audio
        if (_currentStamina <= _exhaustionThreshold && !_isExhausted)
        {
            _isExhausted = true;
            if (_exhaustionClip != null && !_exhaustionSource.isPlaying)
            {
                _exhaustionSource.clip = _exhaustionClip;
                _exhaustionSource.loop = true;
                _exhaustionSource.Play();
            }
        }

        //Stop the audio when the player regains all the stamina again
        else if (_currentStamina >= _maxStamina && _isExhausted)
        {
            _isExhausted = false;
            if (_exhaustionSource.isPlaying)
            {
                _exhaustionSource.Stop();
                _exhaustionSource.clip = null;
            }
        }
    }
    #endregion
}

