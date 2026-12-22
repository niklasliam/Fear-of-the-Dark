using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// This is responsible for the phases of the puppet, the duration 
/// and additional sounds and lights are managed through this script. 
/// </summary>
public class PuppetPhases : MonoBehaviour
{
    private const string FPhase = "Phase 1 gestartet";
    private const string SPhase = "Phase 2 gestartet";
    private const string TPhase = "Phase 3 gestartet";
    private const string Lost = "Game Over";

    private Coroutine _timerCoroutine;
    [FormerlySerializedAs("allMansionLights")]
    [SerializeField] private List<Light> _allMansionLights = new List<Light>();
    [FormerlySerializedAs("allRadios")]
    [SerializeField] public List<AudioSource> _allRadios = new List<AudioSource>();
    [FormerlySerializedAs("staticSource")]
    [SerializeField] public List<AudioSource> _staticSource = new List<AudioSource>();
    [FormerlySerializedAs("staticAudio")]
    [SerializeField] private AudioClip _staticAudio;

    //Keep each song and its playback volume together when reordering the list
    [System.Serializable]
    private class RadioTrack
    {
        public AudioClip _clip;
        [Range(0f, 1f)] public float _volume = 0.2f;
    }

    [SerializeField] private List<RadioTrack> _radioTracks = new List<RadioTrack>();
    [FormerlySerializedAs("allPuppets")]
    [SerializeField] private List<AudioSource> _allPuppets = new List<AudioSource>();
    [FormerlySerializedAs("puppetAudio")]
    [SerializeField] private AudioClip _puppetAudio;
    [FormerlySerializedAs("isInSecondPhase")]
    [SerializeField] private bool _isInSecondPhase = false;
    [FormerlySerializedAs("isActive")]
    [SerializeField] private bool _isActive = false;
    [FormerlySerializedAs("jumpScareManager")]
    [SerializeField] private JumpScareManager _jumpScareManager;
    [FormerlySerializedAs("firstPhaseTime")]
    [SerializeField] private float _firstPhaseTime;
    [FormerlySerializedAs("secondPhaseTime")]
    [SerializeField] private float _secondPhaseTime;
    [FormerlySerializedAs("thirdPhaseTime")]
    [SerializeField] private float _thirdPhaseTime;

    /// <summary>
    /// Puppet was activated, the cycle will start.
    /// </summary>
    public void StartPuppetPhaseCycle()
    {
        if (_timerCoroutine != null)
            StopCoroutine(_timerCoroutine);

        _timerCoroutine = StartCoroutine(PuppetTimer());
    }

    /// <summary>
    /// All the phases and the game over initiation
    /// are mangaged through this coroutine.
    /// </summary>
    /// <returns></returns>
    private IEnumerator PuppetTimer()
    {
        InitializeFirstPhase();

        Debug.Log(FPhase);
        yield return new WaitForSeconds(_firstPhaseTime);
        InitializeSecondPhase();

        Debug.Log(SPhase);
        yield return new WaitForSeconds(_secondPhaseTime);
        InitializeThirdPhase();

        Debug.Log(TPhase);
        yield return new WaitForSeconds(_thirdPhaseTime);

        Debug.Log(Lost);
        GameOver();
    }

    /// <summary>
    /// In phase 1 all lights are enabled, the radios
    /// and active puppets are silent though.
    /// </summary>
    private void InitializeFirstPhase()
    {
        _isInSecondPhase = false;
        foreach (Light _light in _allMansionLights)
        {
            if (_light != null)
                _light.enabled = true;
        }
        foreach (AudioSource _radio in _allRadios)
        {
            _radio.Stop();
        }

        foreach (AudioSource _statics in _staticSource)
        {
            if (_statics != null)
                _statics.Stop();
        }

        foreach (AudioSource _puppet in _allPuppets)
        {
            _puppet.Stop();
        }
    }

    /// <summary>
    /// The lights start flickering now, 
    /// radios and puppet now make noise aswell.
    /// </summary>
    private void InitializeSecondPhase()
    {
        _isInSecondPhase = true;
        StartCoroutine(LightFlicker());

        foreach (AudioSource _radio in _allRadios)
        {
            if (_radio != null && _radioTracks.Count > 0)
            {
                int _randomIndex = Random.Range(0, _radioTracks.Count);
                RadioTrack _track = _radioTracks[_randomIndex];
                if (_track == null || _track._clip == null) continue;

                //Set the volume for this song every time a new phase starts
                _radio.clip = _track._clip;
                _radio.volume = _track._volume;
                _radio.Play();
            }
        }

        if (_staticSource != null && _staticAudio != null)
        {
            foreach (AudioSource _staticSrc in _staticSource)
            {
                if (_staticSrc != null)
                {
                    _staticSrc.clip = _staticAudio;
                    _staticSrc.loop = true;
                    _staticSrc.Play();
                }
            }
        }

        foreach (AudioSource _puppet in _allPuppets)
        {
            if (_puppet != null &&
                _puppetAudio != null &&
                _puppet.gameObject.activeInHierarchy)
            {
                _puppet.clip = _puppetAudio;
                _puppet.Play();
            }
        }
    }

    /// <summary>
    /// The lights are out, the radios silent again,
    /// only the active puppet is audible.
    /// </summary>
    private void InitializeThirdPhase()
    {
        _isInSecondPhase = false;

        foreach (Light _light in _allMansionLights)
        {
            if (_light != null)
                _light.enabled = false;
        }
        foreach (AudioSource _radio in _allRadios)
        {
            _radio.Stop();
        }
        foreach (AudioSource _statics in _staticSource)
        {
            if (_statics != null)
                _statics.Stop();
        }
    }

    /// <summary>
    /// Game Over will initialize
    /// </summary>
    private void GameOver()
    {
        _jumpScareManager.TriggerPuppet();
    }

    /// <summary>
    /// A coroutine for the process of flickerin lights.
    /// </summary>
    /// <returns></returns>
    private IEnumerator LightFlicker()
    {
        while (_isInSecondPhase)
        {
            _isActive = !_isActive;

            foreach(Light _light in _allMansionLights)
            {
                if (_light != null)
                {
                    _light.enabled = _isActive;
                }
            }
            yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
        }
    }
}
