
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// The Note System that allows the player to read notes
/// </summary>
public class Notes : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("activeNotePanel")]
    private GameObject _activeNotePanel;
    [FormerlySerializedAs("notePanelToOpen")]
    [SerializeField] private GameObject _notePanelToOpen;
    [FormerlySerializedAs("canvasForNotes")]
    [SerializeField] private GameObject _canvasForNotes;
    [FormerlySerializedAs("noteIsOpen")]
    [SerializeField] bool _noteIsOpen;
    [FormerlySerializedAs("noteCollider")]
    [SerializeField] private BoxCollider _noteCollider;
    [FormerlySerializedAs("pauseCanvas")]
    [SerializeField] private GameObject _pauseCanvas;

    [Header("Original Size")]
    [FormerlySerializedAs("originalXSize")]
    [SerializeField] private float _originalXSize;
    [FormerlySerializedAs("originalYSize")]
    [SerializeField] private float _originalYSize;
    [FormerlySerializedAs("originalZSize")]
    [SerializeField] private float _originalZSize;

    [Header("Adjusted Size")]
    [FormerlySerializedAs("adjustedXSize")]
    [SerializeField] private float _adjustedXSize;
    [FormerlySerializedAs("adjustedYSize")]
    [SerializeField] private float _adjustedYSize;
    [FormerlySerializedAs("adjustedZSize")]
    [SerializeField] private float _adjustedZSize;

    [Header("Original Position")]
    [FormerlySerializedAs("originalXPosition")]
    [SerializeField] private float _originalXPosition;
    [FormerlySerializedAs("originalYPosition")]
    [SerializeField] private float _originalYPosition;
    [FormerlySerializedAs("originalZPosition")]
    [SerializeField] private float _originalZPosition;

    [Header("Adjusted Position")]
    [FormerlySerializedAs("adjustedXPosition")]
    [SerializeField] private float _adjustedXPosition;
    [FormerlySerializedAs("adjustedYPosition")]
    [SerializeField] private float _adjustedYPosition;
    [FormerlySerializedAs("adjustedZPosition")]
    [SerializeField] private float _adjustedZPosition;

    [Header("Sounds")]
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("openSound")]
    [SerializeField] private AudioClip _openSound;
    [FormerlySerializedAs("closeSound")]
    [SerializeField] private AudioClip _closeSound;

    public void Interacting()
    {
        if (_pauseCanvas.activeSelf)
        {
            return;
        }
        else
        {
            if (_noteIsOpen)
            {
                //Will close the note whenever whereever the player
                //presses the interaction input again 
                CloseNote();

                //To cancel out the Raycast, as long as a note is opened
                return;
            }
            OpenNote(_notePanelToOpen);
        }
    }
    /// <summary>
    /// This  video helped me with my note system:
    /// https://youtu.be/cMTCx4_5Jqc?si=svzQpOEd0ms6FfoQ
    /// </summary>

    /// <summary>
    /// Is responsible for opening the note and activating,
    /// the fitting note-canvas.
    /// </summary>
    void OpenNote(GameObject _noteCanvas)
    {
        //Play sound
        if (_openSound != null && _audioSource != null)
        {
            _audioSource.clip = _openSound;
            _audioSource.Play();
        }

        //Change the Note collider so the player Ray can't miss it
        if (_noteCollider != null)
        {
            _noteCollider.size = new Vector3(_adjustedXSize,_adjustedYSize,_adjustedZSize);
            _noteCollider.center = new Vector3(_adjustedXPosition, _adjustedYPosition, _adjustedZPosition);   
        }

        _noteIsOpen = true;
        Time.timeScale = 0f;

        //Activate canvas
        if (_noteCanvas != null && _canvasForNotes != null)
        {
            _canvasForNotes.SetActive(true);
            _noteCanvas.SetActive(true);
            _activeNotePanel = _noteCanvas; 
        }
    }

    /// <summary>
    /// Is responsible for closing the active note.
    /// </summary>
    void CloseNote()
    {
        //Play close sound
        if (_closeSound != null && _audioSource != null)
        {
            _audioSource.clip = _closeSound;
            _audioSource.Play();
        }

        _noteIsOpen = false;
        Time.timeScale = 1f;

        //Deactivate canvas
        if (_activeNotePanel != null && _canvasForNotes!= null)
        {
            _canvasForNotes.SetActive(false);
            _activeNotePanel.SetActive(false);
            _activeNotePanel = null; 
        }

        //Sets the note canvas back to it's original size.
        if (_noteCollider != null)
        {
            _noteCollider.size = new Vector3(_originalXSize, _originalYSize, _originalZSize);
            _noteCollider.center = new Vector3(_originalXPosition,_originalYPosition,_originalZPosition);
        }
    }
}
