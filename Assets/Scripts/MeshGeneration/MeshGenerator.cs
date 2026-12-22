using UnityEngine;

//Gameobject needs MeshRenderer and MeshFilter
[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]

/// <summary>
/// The mesh generator allows the user to create a specific terrain,
/// with the possibility to design the looks for a realisticdly looking terrain.
/// To understand this and apply the knowledge I used the help of a lot of different
/// extremly usefull internet sites and articles I want to credit in the following:
/// https://thebookofshaders.com/13/,
/// https://catlikecoding.com/unity/tutorials/pseudorandom-noise/noise-variants/,
/// https://www.redblobgames.com/maps/terrain-from-noise/
/// and https://www.redblobgames.com/articles/noise/introduction.html
/// </summary>
public class MeshGenerator : MonoBehaviour
{
    [SerializeField, Tooltip("Size of mesh grid, controls width and depth.")]
    [Range(1, 250)]
    private int _gridSize = 50;
    [SerializeField, Tooltip("Randomizes how the fixed settings are arranged as a mesh.")]
    [Range(1, 1000)]
    private int _randomDistribution = 7;
    [SerializeField, Tooltip("Controls the strength of the noise (small value = few big hills, high value =  many small hills).")]
    [Range(0f, 4f)]
    private float _noiseScale = 3.6f;
    [SerializeField, Tooltip("Scales the height of the mesh.")]
    [Range(-15f, 15f)]
    private float _heightMultiplier = 1;
    [SerializeField, Tooltip("For non-linear manipulation of heights (more detail).")]
    private AnimationCurve _heightCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField, Tooltip("Amount of layers.")]
    [Range(1, 14)]
    private int _octaves = 7;
    [SerializeField, Tooltip("Strength of existing layers.")]
    [Range(0, 2f)]
    private float _persistence = 0.3f;
    [SerializeField, Tooltip("Frequency increase per layer.")]
    [Range(0, 3.64f)]
    private float _lacunarity = 0.2f;
    [Range(0.1f, 5f)]
    [SerializeField, Tooltip("Size of quads (vertex distance).")]
    private float _cellSize = 1;
    [Range(1f, 500f)]
    [SerializeField, Tooltip("Adds steps for more detailed transitions.")]
    private float _steps = 100f;
    [Range(1f, 1000f)]
    [SerializeField, Tooltip("For the scaling of the texture.")]
    private float _textureScale = 50f;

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

        //Array-counter
        int i = 0;

        //Go through every value front/back and left/right
        for (int z = 0; z <= _gridSize; z++)
        {
            for (int x = 0; x <= _gridSize; x++)
            {
                //Sample coordinates for perlin noise and multiply with noise scale
                float _sampleX = (x + _offsetX) * _noiseScale;
                float _sampleZ = (z + _offsetZ) * _noiseScale;

                //Calls Method to dertermine vertex height 
                float _height = GenerateComplexerTerrain(_sampleX, _sampleZ);
                //For height manipulation
                _height = ProcessNoiseValue(_height);

                //Save final value for vertex in array
                _heightValues[i] = _height;
                i++;
            }
        }

        //To get the accurate pivot point
        float _xOffset = (_gridSize * _cellSize) / 2f;
        float _zOffset = (_gridSize * _cellSize) / 2f;

        //Reset counter
        i = 0;
        for (int z = 0; z <= _gridSize; z++)
        {
            for (int x = 0; x <= _gridSize; x++)
            {
                //Gets height value, manipulates result with height-curve and scales the heights
                float _resultY = _heightCurve.Evaluate(_heightValues[i]) * _heightMultiplier;
                //Creates the Unity coordinates with distance bewtween x-vertices height of the points and z-vertices
                _vertices[i] = new Vector3(x * _cellSize - _xOffset, _resultY, z * _cellSize - _zOffset);
                //Define the uv-coordinates for texture, to be scaled by desire 
                _uvs[i] = new Vector2((float)x / _textureScale, (float)z / _textureScale);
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
        //mesh.RecalculateTangents();
        //Final mesh will be set in MeshFilter

        _watch.Stop();
        Debug.Log(_watch.Elapsed.TotalMilliseconds);

        GetComponent<MeshFilter>().sharedMesh = _mesh;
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
    /// I used this article to come up with this method: https://thebookofshaders.com/13/.
    /// </summary>
    /// <param name="x">x-coordinate</param>
    /// <param name="z">z-coordinate</param>
    /// <param name="_octaves">amount of octaves (noise layers)</param>
    /// <param name="_persistence">reduces the amplitude per ocatve</param>
    /// <param name="_lacunarity">raises the frequency per octave</param>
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
    /// These articles helped me to come up with this method 
    /// https://www.redblobgames.com/maps/terrain-from-noise/
    /// and https://www.redblobgames.com/articles/noise/introduction.html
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
    /// This method was created with the help of https://catlikecoding.com/unity/tutorials/pseudorandom-noise/noise-variants/,
    /// https://www.redblobgames.com/maps/terrain-from-noise/, 
    /// and the former mentioned https://thebookofshaders.com/13/.
    /// </summary>
    private float GenerateComplexerTerrain(float x, float z)
    {
        //First noise has a low frequency = big waves
        float baseNoise = GenerateFractalBrownianMotion(x * 0.01f, z * 0.01f, _octaves, _persistence, _lacunarity);
        //Noise has a higher frequency = small waves (less octaves, reduce persitance, raise lacunarity)
        float detailNoise = GenerateFractalBrownianMotion
        (
            x * 0.1f,
            z * 0.1f,
            _octaves: Mathf.Max(1, _octaves - 1),
            _persistence * 0.7f,
            _lacunarity + 0.5f
        );

        //Combine noises (70% basis and 30% detail)
        return baseNoise * 0.7f + detailNoise * 0.3f;
    }
}
