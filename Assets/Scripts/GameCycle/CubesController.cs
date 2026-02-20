using System.Collections.Generic;
using UnityEngine;

public class CubesController : MonoBehaviour, ICubesController
{
    [SerializeField] private Pool _cubeViewPool;

    private LevelData _levelData;

    private IScoreController _scoreController;

    private List<NumCubeBase> _cubes = new List<NumCubeBase>();

    public void Init(LevelData levelData, IScoreController scoreController)
    {
        _scoreController = scoreController;
        _levelData = levelData;
        _cubeViewPool.Init();
    }

    public CubeObject SpawnCube()
    {
        CubeObject cubeObject = _cubeViewPool.Summon().GetComponent<CubeObject>();
        NumCubeBase numCube = _levelData.GetNumCube();

        numCube.Bind(this, _scoreController);
        cubeObject.Bind(numCube);

        _cubes.Add(numCube);

        return cubeObject;
    }
    public void RemoveCube(NumCubeBase numCube)
    {
        _cubes.Remove(numCube);
    }
    public void Clear()
    {
        _cubeViewPool.HideAll();
        _cubes.Clear();
    }
}
