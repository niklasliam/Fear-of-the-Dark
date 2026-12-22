
using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// Responsible for the jumpscare of the puppet, 
/// that happens through eye movement.
/// </summary>
public class PuppetJumpscare : MonoBehaviour
{
    [FormerlySerializedAs("leftEye")]
    [SerializeField] private Transform _leftEye;
    [FormerlySerializedAs("rightEye")]
    [SerializeField] private Transform _rightEye;

    [FormerlySerializedAs("fade")]
    [SerializeField] private Fade _fade;
    [FormerlySerializedAs("pointPanel")]
    [SerializeField] private GameObject _pointPanel;
    [FormerlySerializedAs("gameOver")]
    [SerializeField] private GameOver _gameOver;

    private Vector3 _lookLeft = new Vector3(0, 210, 0);
    private Vector3 _lookRight = new Vector3(0, 150, 0);
    private Vector3 _lookForward = new Vector3(-10, 180, 0);

    [FormerlySerializedAs("jumpscareAudioSource")]
    [SerializeField] private AudioSource _jumpscareAudioSource;
    [FormerlySerializedAs("whisperSound")]
    [SerializeField] private AudioClip _whisperSound;
    [FormerlySerializedAs("backgroundSource")]
    [SerializeField] private AudioSource _backgroundSource;
    [FormerlySerializedAs("backgroundSound")]
    [SerializeField] private AudioClip _backgroundSound;
    [FormerlySerializedAs("player")]
    [SerializeField] private GameObject _player;
    [FormerlySerializedAs("camP")]
    [SerializeField] private Camera _camP;
    [FormerlySerializedAs("pauseMenu")]
    [SerializeField] private GameObject _pauseMenu;

    /// <summary>
    /// Will initaite the jumpscare.
    /// </summary>
    public void StartJumpScare()
    {
        _pointPanel.SetActive(false);
        StartCoroutine(JumpScare());
    }

    /// <summary>
    /// The logic for the jumpscare.
    /// </summary>
    /// <returns></returns>
    private IEnumerator JumpScare()
    {
        //Takes the player the option to pause and denys possibilities for errors by destroying the player
        Object.Destroy(_pauseMenu);
        Object.Destroy(_player);

        //Different Audiolistener for second camera 
        _camP.GetComponent<AudioListener>().enabled = true;

        //Kills all background noises, no matter where
        foreach (var source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))source.Stop();
        if (_backgroundSound != null && _backgroundSource != null)
        {
            _backgroundSource.clip = _backgroundSound;
            _backgroundSource.Play();
        }

        //Play jumpscare audio
        if (_whisperSound != null && _jumpscareAudioSource != null)
        {
            _jumpscareAudioSource.clip = _whisperSound;
            _jumpscareAudioSource.Play();
        }

        //The logic for the eye movement with waiting time
        yield return new WaitForSeconds(2f);

        _leftEye.localEulerAngles = _lookLeft;
        _rightEye.localEulerAngles = _lookLeft;
        yield return new WaitForSeconds(2f);

        _leftEye.localEulerAngles = _lookRight;
        _rightEye.localEulerAngles = _lookRight;
        yield return new WaitForSeconds(2f);

        _leftEye.localEulerAngles = _lookForward;
        _rightEye.localEulerAngles = _lookForward;
        yield return new WaitForSeconds(2f);

        if (_fade != null)
        {
           StartCoroutine(GameOverDelay(0));
        }
    }

    /// <summary>
    /// Manages the delay and initates the final game over.
    /// </summary>
    /// <param name="_delay"></param>
    /// <returns></returns>
    private IEnumerator GameOverDelay(float _delay)
    {
        _backgroundSource.Stop();
        _jumpscareAudioSource.Stop();
        yield return StartCoroutine(_fade.Fading(_delay));
        _gameOver.InitiateGameOver();
    }
}
