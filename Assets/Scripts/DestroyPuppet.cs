using UnityEngine;

/// <summary>
/// This script is responisble for when the player
/// kills the puppet to destroy it with all it's phases.
/// </summary>
public class DestroyPuppet : MonoBehaviour, IInteractable
{
    [Header("Destroy Puppet")]
    [SerializeField] private GameObject _puppetLocation;
    [SerializeField] private GameObject _puppetManager;
    [SerializeField] private GameObject _puppetPhase;
    [SerializeField] private PuppetPhases _puppetPhasesScript;
    [SerializeField] private GameObject _puppet;

    [Header("Sound")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _interactingSound;
    private bool _wasSoundPlayed = false;

    public void Interacting()
    {
        DestroyingPuppet();
    }

    private void DestroyingPuppet()
    {
        //If the Puppet is in a phase where it is activly making sound, the sound stops
        if (_puppetPhasesScript != null)
        {
            foreach (AudioSource _radio in _puppetPhasesScript._allRadios)
            {
                _radio.Stop();
            }
            foreach(AudioSource _statics in _puppetPhasesScript._staticSource)
            {
                _statics.Stop();
            }
        }

        //Destroy all logic for the puppet and it's phases
        Destroy(_puppetLocation);
        Destroy(_puppetManager);
        Destroy(_puppetPhase);
        //Show the dead puppet
        _puppet.SetActive(true);

        //Puppet death sound
        if (!_wasSoundPlayed && _interactingSound != null && _audioSource != null)
        {
            _wasSoundPlayed = true;
            _audioSource.clip = _interactingSound;
            _audioSource.Play();
        }
    }
}
