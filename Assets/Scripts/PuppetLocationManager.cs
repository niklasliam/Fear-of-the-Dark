
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;

/// <summary>
/// Will handle the visibility and locations
/// for the puppets during phases.
/// </summary>
public class PuppetLocationManager : MonoBehaviour
{
    [FormerlySerializedAs("puppetLocations")]
    [SerializeField] private List<GameObject> _puppetLocations = new List<GameObject>();
    private int _newIndex;
    private int _lastIndex = -1;

    /// <summary>
    /// Will chose the random new location 
    /// the puppet can spawn in (never the same in a row).
    /// </summary>
    public void ActivateRandomLocation()
    {
        //Only works with valid puppet locations
        if (_puppetLocations.Count == 0) return;

        //Chose a random new index, not the same though
        do
        {
            _newIndex = Random.Range(0, _puppetLocations.Count);
        } 

        while (_newIndex == _lastIndex && _puppetLocations.Count > 1);

        //Update index stats
        _lastIndex = _newIndex;

        //Deactivate all locations 
        foreach (var _location in _puppetLocations)
        {
            _location.SetActive(false);
        }

        //Activate the chosen spot
        _puppetLocations[_newIndex].SetActive(true);

        //Ensure that active puppet is visible
        Renderer _renderer = _puppetLocations[_newIndex].GetComponent<Renderer>();
        if (_renderer != null)
        {
            _renderer.enabled = true;  
        }
    }
}
