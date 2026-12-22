using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.VFX;

/// <summary>
/// This script handels the logic from the puppets,
/// with the activation of the first and cycle to the next ones.
/// </summary>
public class Puppet : MonoBehaviour, IInteractable
{
    private const string EventName = "Smoke";

    [FormerlySerializedAs("activationPuppet")]
    [SerializeField] private GameObject _activationPuppet;
    [FormerlySerializedAs("isStarterPuppet")]
    [SerializeField] private bool _isStarterPuppet = false;
    [FormerlySerializedAs("locationManagerScript")]
    [SerializeField] private PuppetLocationManager _locationManagerScript;
    [FormerlySerializedAs("lockDoorScrip")]
    [SerializeField] private LockDoor _lockDoorScript;
    public static event Action<string> OnPuppetPickedUp;
    [FormerlySerializedAs("keyID")]
    [SerializeField] private string _keyID;

    [FormerlySerializedAs("puppets")]
    [SerializeField] private List<GameObject> _puppets;
    private int _currentPuppetIndex = 0;
    [FormerlySerializedAs("frontDoor")]
    [SerializeField] private Door _frontDoor;

    [FormerlySerializedAs("puppetPhases")]
    [SerializeField] private PuppetPhases _puppetPhases;

    [FormerlySerializedAs("smokeVFX")]
    [SerializeField] private GameObject _smokeVFX;
    [SerializeField] private float _smokeOffsetX = 0f;
    [SerializeField] private float _smokeOffsetY = 0.5f;
    [SerializeField] private float _smokeOffsetZ = 0f;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("interactionSound")]
    [SerializeField] private AudioClip _interactionSound;

    public void Interacting()
    {
        //Initiates the whole hide and seek logic with the puppet
        Activation();
        //The next puppet activates
        ActivateNextPuppet();

        //Start the hide and seek cycle
        if (_puppetPhases != null)
        {
            _puppetPhases.StartPuppetPhaseCycle();
        }

        //Play sound on interaction
        if (_interactionSound != null && _audioSource != null)
        {
            _audioSource.clip = _interactionSound;
            _audioSource.Play();
        }

        //Offest for smoke effect to handle it more accurate
        Vector3 _offset = new Vector3(_smokeOffsetX, _smokeOffsetY, _smokeOffsetZ); 
        GameObject _vfx = Instantiate(_smokeVFX, transform.position + _offset, Quaternion.identity);

        //Get the smoke vfx effect
        VisualEffect _vfxComponent = _vfx.GetComponent<VisualEffect>();

        //To initiate the smoke effect
        if (_vfxComponent != null)
        {
            _vfxComponent.SendEvent(EventName);
        }

        //Destroy the effect
        Destroy(_vfx, 5f);
    }
    
    /// <summary>
    /// Handles the interaction with puppet.
    /// </summary>
    private void Activation()
    {
        //Make doors accessable through passcode
        if (OnPuppetPickedUp != null)
        {
            OnPuppetPickedUp.Invoke(_keyID);
        }

        if (_isStarterPuppet)
        {
            FirstPuppet();
        }
        //Hide puppet
        _activationPuppet.SetActive(false);
    }

    /// <summary>
    /// Special door animation and sounds come with 
    /// first puppet activation.
    /// </summary>
    private void FirstPuppet()
    {
        if (_frontDoor != null)
        {
            _frontDoor.ResetKeyAccess();
            if (_lockDoorScript != null)
            {
                _lockDoorScript.ResetPosition();
            }
        }
    }

    /// <summary>
    /// After a puppet was found, the next will be activated.
    /// </summary>
    private void ActivateNextPuppet()
    {
        //If there is no puppet
        if (_puppets.Count == 0) return;  

        //Deactivate the visibility for the picked up puppet
        if (_puppets[_currentPuppetIndex] != null)
        {
            _puppets[_currentPuppetIndex].SetActive(false);
        }

        //Goes through the next index of puppets
        _currentPuppetIndex = _currentPuppetIndex + 1;
        if (_currentPuppetIndex >= _puppets.Count)
        {
            _currentPuppetIndex = 0;
        }

        //Show new active puppet
        if (_puppets[_currentPuppetIndex] != null)
        {
            _puppets[_currentPuppetIndex].SetActive(true);
        }

        //A new random puppet location will be chosen
        if (_locationManagerScript != null)
        {
            _locationManagerScript.ActivateRandomLocation();
        }
    }
}
