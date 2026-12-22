using UnityEngine;

/// <summary>
/// To ensure that sound will only be audible in 
/// the designated area, by checking the collision of the player.
/// </summary>
public class AreaSoundTrigger : MonoBehaviour
{
    private const string Player = "Player";
    [SerializeField] private AudioSource[] _audioSources;

    private bool _isPlayerInside = false;

    //To ensure a silent start
    private void Awake()
    {
        foreach (var _source in _audioSources)
        {
            if (_source != null)
            {
                _source.Stop();
            }
        }
    }

    /// <summary>
    /// When the player collides with the hitbox, all sounds in the area,
    /// that shall be heard will start to play.
    /// </summary>
    /// <param name="_other"></param>
    private void OnTriggerEnter(Collider _other)
    {
        if (_other.CompareTag(Player) && !_isPlayerInside)
        {
            _isPlayerInside = true;
            foreach (var _source in _audioSources)
            {
                if (_source != null && !_source.isPlaying)
                {
                    _source.Play();
                }
            }
        }
    }

    /// <summary>
    /// When the player leaves the hitbox, 
    /// all said sounds will stop again.
    /// </summary>
    /// <param name="_other"></param>
    private void OnTriggerExit(Collider _other)
    {
        if (_other.CompareTag(Player) && _isPlayerInside)
        {
            _isPlayerInside = false;
            foreach (var _source in _audioSources)
            {
                if (_source != null && _source.isPlaying)
                {
                    _source.Stop();
                }
            }
        }
    }
}
