
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This controls the logic for all prefabs that can be placed  
/// and adjusted in various ways with the Designer Tool. This script
/// is responsible for controling the tool.
/// </summary>
public class DesignerController
{
    private const string Prefab = "A Prefabe must be added before being able to paint";
    private const string NoSpace = "No valid space!";
    private const string NoPrefab = "There are no Prefabs selected";
    private const string Place = "Place Tree";

    private DesignerModel _model;
    private DesignerView _view;
    private int _prefabCounter = 0;
    private float _randomY;

    /// <summary>
    /// Constructor to connect model and view.
    /// </summary>
    public DesignerController(DesignerModel _model, DesignerView _view)
    {
        this._model = _model;
        this._view = _view;

        //To register mouseclicks in Scene
        SceneView.duringSceneGui += ClickHandling;
    }

    /// <summary>
    /// To show the UI that is responsible if paintmode is active and valid prefabs are available.
    /// </summary>
    public void ToolUI()
    {
        //Display UI from View
        _view.WindowDesign();

        //When paint mode is active but there are no prefabs
        if (_model._treePrefabs.Count == 0 && _model._paintMode)
        {
            // Deactivate paintmode automatically via setter
            _model.SetPaintMode(false);
            _view.ShowMessage(Prefab, MessageType.Warning);
        }
    }

    /// <summary>
    /// To handle the mouseclicks and the brush depiction.
    /// </summary>
    private void ClickHandling(SceneView _sceneView)
    {
        //Only react if paint mode is active
        if (!_model._paintMode) return;

        BrushCreation();

        //To react to left mouseclicks (without ALT)
        Event _event = Event.current;

        //Check if event is mouse click
        if (_event.type == EventType.MouseDown && _event.button == 0 && !_event.alt)
        {
            //Puts a ray in the scene coming from mouse for orientation
            Ray _ray = HandleUtility.GUIPointToWorldRay(_event.mousePosition);

            //Check if ray hits a collider object
            if (Physics.Raycast(_ray, out RaycastHit _hit))
            {
                //Put Prefab at Clickposition
                PlacePrefab(_hit.point);
                //Event was used
                _event.Use();
            }
            else
            {
                //When there was no valid hit
                Debug.LogWarning(NoSpace);
            }
        }
    }

    //Logic for creating the prefab at the fitting spot
    private void PlacePrefab(Vector3 _center)
    {
        //Only execute if valid prefab is available
        if (_model._treePrefabs.Count == 0) return;

        //List of all active and available prefabs
        List<GameObject> _availablePrefabs = new List<GameObject>();

        //Go through all prefabs that are saved to the model
        for (int i = 0; i < _model._treePrefabs.Count; i++)
        {
            //Check if prefab is selected and valid
            if (_model._prefabSelect[i] && _model._treePrefabs[i] != null)
            {
                //Add prefab to list
                _availablePrefabs.Add(_model._treePrefabs[i]);
            }
        }

        //Abort when there is no prefab available
        if (_availablePrefabs.Count == 0)
        {
            Debug.LogWarning(NoPrefab);
            return;
        }

        //Paint multiple prefabs per click
        for (int i = 0; i < _model._prefabsPerClick; i++)
        {
            //Chose random valid prefab
            GameObject _prefab = _availablePrefabs[UnityEngine.Random.Range(0, _availablePrefabs.Count)];

            //Generating random position inside square and circle radius
            Vector3 _offset;
            if (_model._squareBrush)
            {
                float x = UnityEngine.Random.Range(-_model._brushRadius, _model._brushRadius);
                float z = UnityEngine.Random.Range(-_model._brushRadius, _model._brushRadius);
                //Y is 10, so Raycast can start from top
                _offset = new Vector3(x, 10f, z);
            }
            else
            {
                Vector2 _random = UnityEngine.Random.insideUnitCircle * _model._brushRadius;
                //Y is 10, so Raycast can start from top
                _offset = new Vector3(_random.x, 10f, _random.y);
            }

            //Adding a random spread to the positions
            Vector3 _noise = new Vector3(UnityEngine.Random.Range(-_model._spreadNoise, _model._spreadNoise),0f, UnityEngine.Random.Range(-_model._spreadNoise, _model._spreadNoise));

            //Starting point for Raycast (from top  to surface)
            Vector3 _rayOrigin = _center + _offset + _noise;

            //Raycast down with a maximum of 100f distance, to find surface
            if (Physics.Raycast(_rayOrigin, Vector3.down, out RaycastHit _hit, 100f))
            {
                //Create chosen Prefab in Scene
                GameObject _object = (GameObject)PrefabUtility.InstantiatePrefab(_prefab);
                //To make Strg+Z possible
                Undo.RegisterCreatedObjectUndo(_object, Place);
                //Set positon to hit surface
                _object.transform.position = _hit.point;
                //Scaling the prefab
                _object.transform.localScale = Vector3.one * _model._scale;

                //For random or set roatation
                if (_model._randomYRotation)
                {
                    _randomY = UnityEngine.Random.Range(0f, 360f);
                }
                else
                {
                    _randomY = _model._rotation.y;
                }

                Vector3 _finalRotation = new Vector3(_model._rotation.x, _randomY, _model._rotation.z);

                //Standard rotation
                Quaternion _rotation;

                //If active clip to surface
                if (_model._clipToSurface)
                {
                    _rotation = Quaternion.LookRotation(Vector3.forward, _hit.normal) * Quaternion.Euler(_finalRotation);
                }

                //Use fixed rotation without surface clipping
                else
                {
                    _rotation = Quaternion.Euler(_finalRotation);
                }

                //When active prefabs adjust perfect to surface
                if (_model._rotateToSurface)
                {
                    _rotation = Quaternion.FromToRotation(Vector3.up, _hit.normal) * Quaternion.Euler(_finalRotation);
                }

                //Set final rotation to prefab
                _object.transform.rotation = _rotation;

                //Give the prefab a name with number
                _object.name = $"{_prefab.name} ({_prefabCounter})";
                //Raise number for prefab
                _prefabCounter++;
            }
        }
    }

    /// <summary>
    /// To create a visible brush for the scene. 
    /// </summary>
    private void BrushCreation()
    {
        if (Event.current.type == EventType.Repaint)
        {
            //Create a ray coming from the mouse position into world
            Ray _ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
            if (Physics.Raycast(_ray, out RaycastHit _hit))
            {
                //Brush color with transparency
                Color _brushcolor = new Color(1f, 0f, 0f, 0.3f);
                Handles.color = _brushcolor;

                //Draws brush, depending on chosen variant
                if (_model._squareBrush)
                {
                    //Square form
                    Handles.DrawWireCube(_hit.point, new Vector3(_model._brushRadius * 2f, 0.1f, _model._brushRadius * 2f));
                }
                else
                {
                    //Circle form
                    Handles.DrawSolidDisc(_hit.point, Vector3.up, _model._brushRadius);
                }
            }
        }
    }

    /// <summary>
    /// Only works when opened to deny errors while being closed.
    /// </summary>
    public void Dispose()
    {
        SceneView.duringSceneGui -= ClickHandling;
    }
}
