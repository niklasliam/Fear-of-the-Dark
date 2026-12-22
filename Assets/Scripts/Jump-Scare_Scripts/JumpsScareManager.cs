using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// The manager for the 2 jumpscares.
/// </summary>
public class JumpScareManager : MonoBehaviour
{
    private const string Untagged = "Untagged";
    private const string Camera = "MainCamera";

    [Header ("Cameras")]
    [FormerlySerializedAs("mainCamera")]
    [SerializeField] private Camera _mainCamera;
    [FormerlySerializedAs("puppetCamera")]
    [SerializeField] private Camera _puppetCamera;
    [FormerlySerializedAs("sinnerCamera")]
    [SerializeField] private Camera _sinnerCamera;

    [Header("Scripts")]
    [FormerlySerializedAs("puppetJumpscare")]
    [SerializeField] private PuppetJumpscare _puppetJumpscare;
    [FormerlySerializedAs("sinnerJumpscare")]
    [SerializeField] private SinnerJumpscare _sinnerJumpscare;
    [FormerlySerializedAs("fade")]
    [SerializeField] private Fade _fade;
    [FormerlySerializedAs("gameOver")]
    [SerializeField] private GameOver _gameOver;

    private bool _hasTriggered = false;

    /// <summary>
    /// Triggers the puppet jumpscare.
    /// </summary>
    public void TriggerPuppet()
    {
        _mainCamera.enabled = false;
        _puppetCamera.enabled = true;

        if (_puppetJumpscare != null)
        {
            _puppetJumpscare.StartJumpScare();
        }
    }

    /// <summary>
    /// Triggers the sinner jumpscare.
    /// </summary>
    public void TriggerSinner()
    {
        if (_hasTriggered) return; 
        _hasTriggered = true;

        _mainCamera.enabled = false;
        _sinnerCamera.enabled = true;
        
        _mainCamera.tag = Untagged;
        _sinnerCamera.tag = Camera;

        if (_sinnerJumpscare != null)
        {
            _sinnerJumpscare.StartJumpscare();
        }
        if (_fade != null)
        {
            StartCoroutine(GameOverDelay(2.2f));
        }
    }

    /// <summary>
    /// The game over happens over a ceratin duration of time.
    /// </summary>
    /// <param name="_delay">The times value for the delay</param>
    /// <returns></returns>
    private IEnumerator GameOverDelay(float _delay)
    {
        yield return StartCoroutine(_fade.Fading(_delay));
        _gameOver.InitiateGameOver();
    }
}
