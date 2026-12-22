using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// This script is responsible for opening
/// the metal box and the coffin.
/// </summary>
public class Opening : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("time")]
    [SerializeField] private float _time;
    [FormerlySerializedAs("SecondTime")]
    [SerializeField] private float _secondTime;
    [FormerlySerializedAs("speed")]
    [SerializeField] private float _speed;
    [FormerlySerializedAs("position")]
    [SerializeField] private Vector3 _position;
    private bool _wasOpened = false;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("interactingSound")]
    [SerializeField] private AudioClip _interactingSound;

    public void Interacting()
    {
        //Works only once
        if (_wasOpened) return;
        StartCoroutine(Open());
    }

    /// <summary>
    /// The animation for the object to be opened.
    /// </summary>
    /// <returns></returns>
    IEnumerator Open()
    {
        //Play sound
        if (_interactingSound != null && _audioSource != null)
        {
            _audioSource.clip = _interactingSound;
            _audioSource.Play();
        }

        _wasOpened = true;
        yield return new WaitForSeconds(_time);
        Vector3 _originPosition = transform.position;
        Vector3 _targetPosition = _originPosition + _position;

        //To determine the final destination and duration for the object that moves
        while (Vector3.Distance(transform.position, _targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _speed * Time.deltaTime);
            yield return null;
        }
        yield return new WaitForSeconds(_secondTime);
        Destroy(gameObject); 
    }
}
