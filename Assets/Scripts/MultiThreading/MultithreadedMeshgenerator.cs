
using UnityEngine;
using System.Threading;

//Gameobject needs MeshRenderer and MeshFilter
[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]

/// <summary>
/// This is the threaded version of the Meshgenerator, before I added 
/// the suggestions from my feedback talk to the Meshgenerator.
/// Therefore those two scripts are not 100% identical anymore, 
/// though the changes in Meshgenerator were only minor and not performance relevant.
/// </summary>
public class MultithreadedMeshgenerator : MonoBehaviour
{
    private const string WarningOne = "Multithreading is only used, when the mesh is large enough to speed up the process. ";
    private const string WarningTwo = "This is the case with meshes that have at least: Grid Size 250, 9 Octaves and Cell Size 1, ";
    private const string WarningThree = "Or at least Grid Size 180, 12 Octaves and Cell Size 1.";

    [SerializeField, Tooltip("Size of mesh grid, controls width and depth.")]
    private int _gridSize;
    [SerializeField, Tooltip("Randomizes how the fixed settings are arranged as a mesh.")]
    private int _randomDistribution;
    [SerializeField, Tooltip("Controls the strength of the noise (small value = few big hills, high value =  many small hills).")]
    private float _noiseScale;
    [SerializeField, Tooltip("Scales the height of the mesh.")]
    private float _heightMultiplier;
    [SerializeField, Tooltip("For non-linear manipulation of heights (more detail).")]
    private AnimationCurve _heightCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [SerializeField, Tooltip("Amount of layers.")]
    [Range(1, 14)]
    private int _octaves;
    [SerializeField, Tooltip("Strength of existing layers.")]
    private float _persistence;
    [SerializeField, Tooltip("Frequency increase per layer.")]
    private float _lacunarity;
    [SerializeField, Tooltip("Size of quads (vertex distance).")]
    private float _cellSize;
    [SerializeField, Tooltip("Adds steps for more detailed transitions.")]
    private float _steps;
    [SerializeField, Range(1, 8), Tooltip("Number of threads used for heightmap calculation.")]
    private int _threadCount = 4;
    private bool _useMultithread = false;
    private int _usedThreads;
    //Save the height values for calculation in threads
    private float[] _threadedHeightValues;

    /// <summary>
    /// Will generate the individual mesh when put on an gameobject.
    /// </summary>
    [ContextMenu("Generate Mesh")]
    private void GenerateMesh()
    {
        GenerationPreperation();
    }

    [SerializeField, Tooltip("To decide if Mesh should be generated per runtime.")]
    private bool _autoGenerateInEditor = true;

    /// <summary>
    /// If wanted, user can directly see the changes that are made.
    /// </summary>
    private void OnValidate()
    {
        if (_autoGenerateInEditor && !Application.isPlaying)
        {
            GenerationPreperation();
        }
    }

    /// <summary>
    /// Logic for the geometrical structure.
    /// Prepares and clamps values, calculates vertices, UV's and triangles.
    /// </summary>
    private void GenerationPreperation()
    {
        var _watch = System.Diagnostics.Stopwatch.StartNew();

        _octaves = Mathf.Max(_octaves, 1);
        _octaves = Mathf.Min(_octaves, 14);
        _cellSize = Mathf.Max(_cellSize, 0.1f);
        _cellSize = Mathf.Min(_cellSize, 5f);
        _gridSize = Mathf.Max(_gridSize, 1);
        _gridSize = Mathf.Min(_gridSize, 250);
        _steps = Mathf.Clamp(_steps, 1f, 500f);
        _noiseScale = Mathf.Clamp(_noiseScale, 0, 4f);
        _heightMultiplier = Mathf.Clamp(_heightMultiplier, -15f, 15f);
        _persistence = Mathf.Clamp(_persistence, 0, 2f);
        _lacunarity = Mathf.Clamp(_lacunarity, 0, 3.64f);


        //Calculate total amount of edgepoints (always needs one point more, so +1)
        int _vertexCount = (_gridSize + 1) * (_gridSize + 1);
        //Saves every coordinate from points
        Vector3[] _vertices = new Vector3[_vertexCount];
        //UV coordinates for texture-mapping
        Vector2[] _uvs = new Vector2[_vertexCount];
        //Note the heightvalues
        float[] _heightValues = new float[_vertexCount];

        //For random distribution of fixed values 
        System.Random _rndm = new System.Random(_randomDistribution);
        float _offsetX = _rndm.Next(-10000, 10000);
        float _offsetZ = _rndm.Next(-10000, 10000);

        //An automatic check to see if it is more effitient to use multithreading or not 
        _useMultithread =
        (_gridSize >= 250 && _octaves >= 9 && _cellSize >= 1f) ||
        (_gridSize >= 180 && _octaves >= 12 && _cellSize >= 1f);

        //Notify user that meh was too small to make multithreading worth it
        if (_threadCount> 1 && !_useMultithread)
        {
            Debug.LogWarning(WarningOne + WarningTwo + WarningThree);
        }

        //To display to the user how many Threads were used in the end
        if (_useMultithread)
        {
            _usedThreads = _threadCount;
            MultiThreadedHeightmap(_gridSize, _offsetX, _offsetZ);
        }
        else
        {
            //Only one thread is used
            _usedThreads = 1;
            CalculateHeightMapSingleThread(_gridSize, _offsetX, _offsetZ, _heightValues);
            _threadedHeightValues = _heightValues;
        }

        //Reset counter
        int i = 0;
        for (int z = 0; z <= _gridSize; z++)
        {
            for (int x = 0; x <= _gridSize; x++)
            {
                //Gets height value, manipulates result with height-curve and scales the heights
                float _resultY = _heightCurve.Evaluate(_threadedHeightValues[i]) * _heightMultiplier;
                //Creates vertex positions with distance bewtween x-vertices height of the points and z-vertices
                _vertices[i] = new Vector3(x * _cellSize, _resultY, z * _cellSize);
                //Define the uv-coordinates for texture 
                _uvs[i] = new Vector2((float)x / _gridSize, (float)z / _gridSize);
                i++;
            }
        }

        //Creating triangle array thorugh gridsize * gridsize * indices(6)
        int[] _triangles = new int[_gridSize * _gridSize * 6];
        //Connect the created triangles
        GeneratingTriangles(_triangles);

        Mesh _mesh = new Mesh
        {
            vertices = _vertices,
            uv = _uvs,
            triangles = _triangles
        };
        _mesh.RecalculateNormals();
        //Final mesh will be set in MeshFilter

        _watch.Stop();
        Debug.Log($"{_watch.Elapsed.TotalMilliseconds} ms with {_usedThreads} thread(s)");

        GetComponent<MeshFilter>().sharedMesh = _mesh;
    }

    /// <summary>
    /// Organises the calculations of the height values 
    /// parallel in multiple threads.
    /// </summary>
    /// <param name="_gridSize">Points per axis</param>
    /// <param name="_offsetX">Random offest for perlin noise</param>
    /// <param name="_offsetZ">Random offest for perlin noise</param>
    private void MultiThreadedHeightmap(int _gridSize, float _offsetX, float _offsetZ)
    {
        //Initialize the 1D array
        _threadedHeightValues = new float[(_gridSize + 1) * (_gridSize + 1)];
        Thread[] _workers = new Thread[_threadCount];

        //Calculate how many lines in z-direction every thread should work
        int _partSize = (_gridSize + 1) / _threadCount;

        //Each thread gets its own part along the z-axis
        for (int i = 0; i < _threadCount; i++)
        {
            //First index
            int _startZ = i * _partSize;
            //Last index
            int _endZ;

            //Checks if last thread
            if (i == _threadCount - 1)
            {
                //Last thread goes till the end
                _endZ = _gridSize + 1;
            }
            else
            {
                //Other threads only get their parts
                _endZ = _startZ + _partSize;
            }

            //Create a new thread that will initiate the calculation of height chunks, parameters are transferred local per thread
            _workers[i] = new Thread(() => CalculateHeightsPart(_startZ, _endZ, _gridSize, _offsetX, _offsetZ));
            //Start each thread
            _workers[i].Start();
        }

        //Wait until the last row is ready before creating the mesh
        foreach (Thread _worker in _workers)
        {
            _worker.Join();
        }
    }

    /// <summary>
    /// Every thread will call this method. Height values for a certain part of z-axis
    /// will be calculated and saved in the joint 1D array for height values.
    /// </summary>
    /// <param name="_startZ, endZ">The area in z-direction, that should be covered by specific thread</param>
    /// <param name="_gridSize">Total size of grid (sum of quads)</param>
    /// <param name="_offsetX, offsetZ">Random offset for perlin noise</param>
    private void CalculateHeightsPart(int _startZ, int endZ, int _gridSize, float _offsetX, float offsetZ)
    {
        //Loop for all lines in z-direction for each thread
        for (int z = _startZ; z < endZ; z++)
        {
            //For all lines in x-direction
            for (int x = 0; x <= _gridSize; x++)
            {
                //Transfer 2D coordinate into index for 1D array
                int i = z * (_gridSize + 1) + x;

                //Sample coordinates for perlin noise and multiply with noise scale
                float _sampleX = (x + _offsetX) * _noiseScale;
                float _sampleZ = (z + offsetZ) * _noiseScale;

                //Calls Method to dertermine vertex height 
                float _height = GenerateComplexerTerrain(_sampleX, _sampleZ);
                //For height manipulation
                _height = ProcessNoiseValue(_height);

                //Calculated value will be saved to the fitting space 
                _threadedHeightValues[i] = _height;
            }
        }
    }

    /// <summary>
    /// The single threaded solution for the work, that automatically actiavtes when,
    /// using the 4 threaded solution would be slower.
    /// </summary>
    /// <param name="_gridSize"></param>
    /// <param name="_offsetX"></param>
    /// <param name="_offsetZ"></param>
    /// <param name="_heightArray"></param>
    private void CalculateHeightMapSingleThread(int _gridSize, float _offsetX, float _offsetZ, float[] _heightArray)
    {
        for (int z = 0; z <= _gridSize; z++)
        {
            for (int x = 0; x <= _gridSize; x++)
            {
                //Transfer 2D coordinate into index for 1D array 
                int i = z * (_gridSize + 1) + x;

                //Sample coordinates for perlin noise and multiply with noise scale
                float _sampleX = (x + _offsetX) * _noiseScale;
                float _sampleZ = (z + _offsetZ) * _noiseScale;

                //Calls Method to dertermine vertex height 
                float _height = GenerateComplexerTerrain(_sampleX, _sampleZ);
                //For height manipulation
                _height = ProcessNoiseValue(_height);

                //Save final value for vertex in array
                _heightArray[i] = _height;
            }
        }
    }
    /// <summary>
    /// A method to connect the vertices to create a mesh surface. 
    /// This method gets the prepared triangle array.
    /// </summary>
    private void GeneratingTriangles(int[] _triangles)
    {
        //Counter 
        int i = 0;

        //Go through every cell in grid
        for (int z = 0; z < _gridSize; z++)
        {
            for (int x = 0; x < _gridSize; x++)
            {
                //Calculate upper and bottom left edgepoints, converts from 2D array into 1D array
                int _upperLeft = z * (_gridSize + 1) + x;
                int _bottomLeft = (z + 1) * (_gridSize + 1) + x;

                //First Triangle
                _triangles[i++] = _upperLeft;
                _triangles[i++] = _bottomLeft;
                _triangles[i++] = _upperLeft + 1;

                //Second Triangle
                _triangles[i++] = _upperLeft + 1;
                _triangles[i++] = _bottomLeft;
                _triangles[i++] = _bottomLeft + 1;
            }
        }
    }

    /// <summary>
    /// Combines multiple Layers of Perlin Noise for more detailed and varied elevation.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <param name="_octaves"></param>
    /// <param name="_persistence"></param>
    /// <param name="_lacunarity"></param>
    /// <returns></returns>
    private float GenerateFractalBrownianMotion(float x, float z, int _octaves, float _persistence, float _lacunarity)
    {
        //Final value (the sum of all noise-layers)
        float _total = 0f;
        //Standard wave length
        float _frequency = 1f;
        //Standard height
        float _amplitude = 1f;
        //To normalise total sum
        float _max = 0f;

        //For every octave
        for (int i = 0; i < _octaves; i++)
        {
            //Calculate the Perlin Noise values for multiple layers
            _total += Mathf.PerlinNoise(x * _frequency, z * _frequency) * _amplitude;
            //Sum of all amplitudes
            _max += _amplitude;
            //Decrease amplitude for next octave
            _amplitude *= _persistence;
            //Increase frequence through lacunarity
            _frequency *= _lacunarity;
        }
        //Divide total sum with sum of all amplitudes, to normalise value
        return _total / _max;
    }

    /// <summary>
    /// A method to deform the noise to have a better contrast, 
    /// apply stepping and making the surface more uneven.
    /// </summary>
    private float ProcessNoiseValue(float _noiseValue)
    {
        //More contrast for more dynamic landscape (shift basis down a bit and multiply for higher contrast)
        _noiseValue = (_noiseValue - 0.4f) * 2.5f;
        //Ensures that values are clamped between 0-1
        _noiseValue = Mathf.Clamp01(_noiseValue);

        //Create steps for elevation to make steps more visible
        _noiseValue = Mathf.Round(_noiseValue * _steps) / _steps;

        //Clamp and multiply to emphasize highest values
        return Mathf.Clamp01(_noiseValue * 1.2f);
    }

    /// <summary>
    /// Mixes two different Noise-Frequencys to have a more varied terrain.
    /// </summary>
    private float GenerateComplexerTerrain(float x, float z)
    {
        //First noise has a low frequency = big waves
        float _baseNoise = GenerateFractalBrownianMotion(x * 0.01f, z * 0.01f, _octaves, _persistence, _lacunarity);
        //Noise has a higher frequency = small waves (less octaves, reduce persitance, raise lacunarity)
        float _detailNoise = GenerateFractalBrownianMotion
        (
            x * 0.1f,
            z * 0.1f,
            _octaves: Mathf.Max(1, _octaves - 1),
            _persistence * 0.7f,
            _lacunarity + 0.5f
        );

        //Combine noises (70% basis and 30% detail)
        return _baseNoise * 0.7f + _detailNoise * 0.3f;
    }
}
