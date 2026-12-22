using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// This code ensures, that the eyes will always follow the 
/// location of the player, within a ceratain range.
/// </summary>
public class EyeTracking : MonoBehaviour
{
    [FormerlySerializedAs("detectedRadius")]
    [SerializeField] private float _detectedRadius = 10f;
    private bool _playerIsInRange = false;

    private void Start()
    {
        SphereCollider _collider = gameObject.AddComponent<SphereCollider>();
        _collider.isTrigger = true;
        _collider.radius = _detectedRadius;
    }

    private void Update()
    {
        if (_playerIsInRange)
        {
            LookAtPlayer();
        }
    }

    /// <summary>
    /// Look at the player.
    /// </summary>
    private void LookAtPlayer()
    {
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0f, 180f, 0f);
        }
    }

    /// <summary>
    /// When the player is in range.
    /// </summary>
    /// <param name="_other"></param>
    private void OnTriggerEnter(Collider _other)
    {
        if (_other.CompareTag("Player"))
        {
            _playerIsInRange = true;
        }
    }

    /// <summary>
    /// When the player is not in range.
    /// </summary>
    /// <param name="_other"></param>
    private void OnTriggerExit(Collider _other)
    {
        if (_other.CompareTag("Player"))
        {
            _playerIsInRange = false;
        }
    }
}
