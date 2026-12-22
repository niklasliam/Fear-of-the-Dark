
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Is used by the controller and the view to manage the logic for placing and UI.
/// </summary>
public class DesignerModel 
{
    public List<GameObject> _treePrefabs { get; private set; } = new List<GameObject>();
    public int _selectedPrefabIndex { get; private set; } = 0;
    public float _scale { get; private set; } = 1f;
    public Vector3 _rotation { get; private set; } = Vector3.zero;
    public bool _paintMode { get; private set; } = false;

    public float _brushRadius { get; private set; } = 1f;
    public bool _squareBrush { get; private set; } = false;
    public int _prefabsPerClick { get; private set; } = 1;
    //Determines how much spread there will be inbetween prefabs
    public float _spreadNoise { get; private set; } = 0.5f;
    public bool _clipToSurface { get; private set; } = false;
    public bool _rotateToSurface { get; private set; } = true;
    public bool _randomYRotation { get; private set; } = false;

    //Random selection list for prefabs
    public List<bool>_prefabSelect { get; private set; } = new List<bool>();

    public void SetPaintMode(bool value) => _paintMode = value;
    public void SetScale(float value) => _scale = value;
    public void SetRotation(Vector3 value) => _rotation = value;
    public void SetBrushRadius(float value) => _brushRadius = value;
    public void SetPrefabsPerClick(int value) => _prefabsPerClick = value;
    public void SetSpreadNoise(float value) => _spreadNoise = value;
    public void SetSquareBrush(bool value) => _squareBrush = value;
    public void SetClipToSurface(bool value) => _clipToSurface = value;
    public void SetRotateToSurface(bool value) => _rotateToSurface = value;
    public void SetRandomYRotation(bool value) => _randomYRotation = value;
}
