using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// This script handles the animations of the Sinner with the fitting sounds to each animation.
/// </summary>
public class SinnerAnimations : MonoBehaviour
{
    private const string Idle = "Idle";
    private const string Screaming = "IsScreaming";
    private const string Walking = "IsWalking";
    private const string Running = "IsRunning";

    private Animator _animator;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("idleSound")]
    [SerializeField] private AudioClip _idleSound;
    [FormerlySerializedAs("flashedSound")]
    [SerializeField] private AudioClip _flashedSound;
    [FormerlySerializedAs("walkSound")]
    [SerializeField] private AudioClip _walkSound;
    [FormerlySerializedAs("runSound")]
    [SerializeField] private AudioClip _runSound;

    /// <summary>
    /// To get access to the animator.
    /// </summary>
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void PlayIdle()
    {
        _animator.SetBool(Idle, true);
        if (_idleSound != null && _audioSource != null)
        {
            _audioSource.clip = _idleSound;
            _audioSource.Play();
        }
    }

    public void StopIdle()
    {
        _animator.SetBool(Idle, false);
    }

    public void PlayScream()
    {
        _animator.SetBool(Screaming, true);
        if (_flashedSound != null && _audioSource != null)
        {
            _audioSource.clip = _flashedSound;
            _audioSource.Play();
        }
    }

    public void StopScream()
    {
        _animator.SetBool(Screaming, false);
    }

    public void PlayWalk()
    {
        _animator.SetBool(Walking, true);
        if (_walkSound != null && _audioSource != null)
        {
            _audioSource.clip = _walkSound;
            _audioSource.Play();
        }

    }

    public void StopWalk()
    {
        _animator.SetBool(Walking, false);
    }

    public void PlayRun()
    {
        _animator.SetBool(Walking, false);
        _animator.SetBool(Running, true);
        if (_runSound != null && _audioSource != null)
        {
            _audioSource.clip = _runSound;
            _audioSource.Play();
        }
    }

    public void StopRun()
    {
        _animator.SetBool(Running, false);
    }


}
