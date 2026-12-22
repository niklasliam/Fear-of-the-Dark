using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Responsible for the jumpscare of the puppet, 
/// that happens after being caught.
/// </summary>
public class SinnerJumpscare : MonoBehaviour
{
    private const string Jumpscare = "JumpscareTrigger";

    [FormerlySerializedAs("monsterAnimator")]
    [SerializeField] private Animator _monsterAnimator;
    [FormerlySerializedAs("pointPanel")]
    [SerializeField] private GameObject _pointPanel;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("jumpscareSound")]
    [SerializeField] private AudioClip _jumpscareSound;
    [FormerlySerializedAs("player")]
    [SerializeField] private GameObject _player;
    [FormerlySerializedAs("camS")]
    [SerializeField] private Camera _camS;
    [FormerlySerializedAs("pauseMenu")]
    [SerializeField] private GameObject _pauseMenu;

    /// <summary>
    /// Initiates the jumpscare sequence.
    /// </summary>
    public void StartJumpscare()
    {
        _pointPanel.SetActive(false);
        //Takes the player the option to pause and denys possibilities for errors by destroying the player
        Object.Destroy(_pauseMenu);
        Object.Destroy(_player);

        //Different Audiolistener for second camera 
        _camS.GetComponent<AudioListener>().enabled = true;

        //Kills all background noises, no matter where
        foreach (var _source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) _source.Stop();

        //Initiates the animation and plays sound
        _monsterAnimator.SetTrigger(Jumpscare);
        if (_jumpscareSound != null && _audioSource != null)
        {
            _audioSource.clip = _jumpscareSound;
            _audioSource.Play();
        }
    }
}
