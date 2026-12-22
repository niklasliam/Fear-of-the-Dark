using UnityEditor;
using UnityEngine;

/// <summary>
/// The Window logic and everything the user sees,
/// when interacting with the window from the editor tool is made here.
/// </summary>
public class DesignerView : EditorWindow
{
    private const string Title = "Designer Tool";
    private const string Drag = "Drag Tree Prefabs here";
    private const string Label = "Designer";
    private const string Missing = "Missing";
    private const string Prefab = "A Prefabe must be added before being able to paint";
    private const string ScaleAndRotate = "Scale and Rotation";
    private const string Scale = "Scale";
    private const string RotateX = "Rotation X";
    private const string RotateY = "Rotation Y";
    private const string RotateZ = "Rotation Z";
    private const string PrefabPaint = "Prefab Painter Settings";
    private const string Square = "Use Square Form";
    private const string Brush = "Brush Radius";
    private const string PrefabsPerClick = "Prefabs per Click";
    private const string Space = "Space between Prefabs";
    private const string AlignPrefabs = "Align Prefabs to surface";
    private const string AlignAndRotate = "Align and rotate Prefabs to surface";
    private const string RandomY = "Random Y Rotation";
    private const string PaintModeActive = "Paint Mode is active. Click in the Scene to place prefabs. Selecting more than one prefab at a time " +
                                            "will cause the painter to randomly choose between them for each placement.";
    private const string PaintModeInactive = "Paint Mode is inactive.";
    private const string PaintMode = "Paint Mode";
    private const string Button = "Button";
    private const string Added = "Added Prefabs";
    private const string Remove = "Remove";

    private DesignerModel _model;
    private DesignerController _controller;

    //The entry for the menu to use the Editor 
    [MenuItem("Tools/Designer Tool")]
    public static void ShowWindow()
    {
        //Open editor window
        var _window = GetWindow<DesignerView>(Title);
        //Smallest possible settings for window
        _window.minSize = new Vector2(300, 500);
    }

    /// <summary>
    /// Initializes the data from model and the controller logic.
    /// </summary>
    private void OnEnable()
    {

        _model = new DesignerModel();
        _controller = new DesignerController(_model, this);
    }

    /// <summary>
    /// This is the main method for the GUI and the drag and drop logic.
    /// I got help by making the drag and drop system by looking at this forum post https://gist.github.com/bzgeb/3800350.
    /// </summary>
    private void OnGUI()
    {
        WindowDesign();

        //Drag and Drop area set up for the prefabs from user
        //Current UI event
        Event _event = Event.current;
        //Area with 50 height and full width
        Rect _dropArea = GUILayoutUtility.GetRect(0, 50, GUILayout.ExpandWidth(true));
        //Draw box and affiliated text
        GUI.Box(_dropArea, Drag);

        //To handle the drag and drop "hovering"
        if (_event.type == EventType.DragUpdated && _dropArea.Contains(_event.mousePosition))
        {
            //Shows user the copy symbol
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            //Signal Unity that the event was used
            _event.Use();
        }

        //To handle when Drag and Drop performed
        else if (_event.type == EventType.DragPerform && _dropArea.Contains(_event.mousePosition))
        {
            //Accepts and takes over the objects from user
            DragAndDrop.AcceptDrag();

            //Go trhough all dropped prefabs
            foreach (var _draggedObject in DragAndDrop.objectReferences)
            {
                //Check if it is a valid gameobject and not allready in List
                if (_draggedObject is GameObject _valid && !_model._treePrefabs.Contains(_valid))
                {
                    //Add prefab to list
                    _model._treePrefabs.Add(_valid);
                    //Alphabetical Order
                    _model._treePrefabs.Sort((a, z) => a.name.CompareTo(z.name));
                }
            }
            //Mark event as processed
            _event.Use();
        }
    }

    /// <summary>
    /// Will sort the controller when closing the window.
    /// </summary>
    private void OnDisable()
    {
        _controller.Dispose();
    }

    /// <summary>
    /// This method will draw the whole UI of the window.
    /// </summary>
    public void WindowDesign()
    {
        //Synchronizing the selection list for prefabs
        while (_model._prefabSelect.Count < _model._treePrefabs.Count)
        {
            //New prefabs are selected by default
            _model._prefabSelect.Add(true);
        }

        while (_model._prefabSelect.Count > _model._treePrefabs.Count)
        {
            //Dispose of unneeded prefabs
            _model._prefabSelect.RemoveAt(_model._prefabSelect.Count - 1);
        }

        //Titel for tool
        EditorGUILayout.LabelField(Label, EditorStyles.boldLabel);

        //When at least one prefab has been added
        if (_model._treePrefabs.Count > 0)
        {
            //Create dropdown with names of all prefabs
            string[] _prefabNames = new string[_model._treePrefabs.Count];
            for (int i = 0; i < _model._treePrefabs.Count; i++)
            {
                //If prefab is available show name
                if (_model._treePrefabs[i] != null) _prefabNames[i] = _model._treePrefabs[i].name;
                //otherwise show missing
                else _prefabNames[i] = Missing;
            }
        }
        else
        {
            //If there is no prefab show info box
            EditorGUILayout.HelpBox(Prefab, MessageType.Info);
        }

        AdjustableSettings();

        //Info if paint mode is active
        if (_model._paintMode)
        {
            EditorGUILayout.HelpBox(PaintModeActive, MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox(PaintModeInactive, MessageType.Warning);
        }

        //Toggle button for paint mode
        bool newValue = GUILayout.Toggle(_model._paintMode, PaintMode, Button);
        _model.SetPaintMode(newValue);

        PrefabList();
    }

    /// <summary>
    /// The adjustable settings for the prefab designer.
    /// </summary>
    private void AdjustableSettings()
    {
        EditorGUILayout.LabelField(ScaleAndRotate, EditorStyles.boldLabel);

        float newScale = EditorGUILayout.Slider(Scale, _model._scale, 0.01f, 5f);
        _model.SetScale(newScale);

        Vector3 newRotation = _model._rotation;
        newRotation.x = EditorGUILayout.Slider(RotateX, newRotation.x, 0f, 360f);
        newRotation.y = EditorGUILayout.Slider(RotateY, newRotation.y, 0f, 360f);
        newRotation.z = EditorGUILayout.Slider(RotateZ, newRotation.z, 0f, 360f);
        _model.SetRotation(newRotation);

        EditorGUILayout.Space(12);

        //Paint Settings
        EditorGUILayout.LabelField(PrefabPaint, EditorStyles.boldLabel);

        bool newSquareBrush = GUILayout.Toggle(_model._squareBrush, Square);
        _model.SetSquareBrush(newSquareBrush);

        float newBrushRadius = EditorGUILayout.Slider(Brush, _model._brushRadius, 0.1f, 100f);
        _model.SetBrushRadius(newBrushRadius);

        int newPrefabsPerClick = EditorGUILayout.IntSlider(PrefabsPerClick, _model._prefabsPerClick, 1, 100);
        _model.SetPrefabsPerClick(newPrefabsPerClick);

        float newSpreadNoise = EditorGUILayout.Slider(Space, _model._spreadNoise, 0f, 10f);
        _model.SetSpreadNoise(newSpreadNoise);

        //Surface settings
        bool newClipToSurface = GUILayout.Toggle(_model._clipToSurface, AlignPrefabs);
        _model.SetClipToSurface(newClipToSurface);

        bool newRotateToSurface = GUILayout.Toggle(_model._rotateToSurface, AlignAndRotate);
        _model.SetRotateToSurface(newRotateToSurface);

        bool newRandomYRotation = GUILayout.Toggle(_model._randomYRotation, RandomY);
        _model.SetRandomYRotation(newRandomYRotation);

        EditorGUILayout.Space(30);
    }

    /// <summary>
    /// Checks if prefabs are present and shows them in list with check boxes and option to remove.
    /// </summary>
    private void PrefabList()
    {
        if (_model._treePrefabs.Count > 0)
        {
            EditorGUILayout.LabelField(Added);

            //Goes through all prefabs
            for (int i = 0; i < _model._treePrefabs.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();

                //Checkbox for random selection of prefabs
                _model._prefabSelect[i] = EditorGUILayout.Toggle(_model._prefabSelect[i], GUILayout.Width(22));

                //Show/Change prefabs
                _model._treePrefabs[i] = (GameObject)EditorGUILayout.ObjectField(_model._treePrefabs[i], typeof(GameObject), false);

                //Remove button to remove added prefabs
                if (GUILayout.Button(Remove, GUILayout.Width(63)))
                {
                    _model._treePrefabs.RemoveAt(i);
                    //Update index
                    i--;
                }
                EditorGUILayout.EndHorizontal();
            }
        }
    }

    /// <summary>
    /// Shows a message if no prefab was added and the user still wants to paint.
    /// </summary>
    public void ShowMessage(string _message, MessageType _type = MessageType.Info)
    {
        EditorGUILayout.HelpBox(_message, _type);
    }
}

