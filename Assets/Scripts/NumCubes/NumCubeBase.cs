using System;
using Unity.VisualScripting;
using UnityEngine;

public abstract class NumCubeBase
{
    public Action onRemove;
    public Action onChangeValue;
    protected ICubesController _cubesController;
    protected IScoreController _scoreController;
    public void Bind(ICubesController cubesController, IScoreController scoreController)
    {
        _cubesController = cubesController;
        _scoreController = scoreController;
    }
    public void Remove()
    {
        onRemove?.Invoke();
        onRemove = null;
        _cubesController.RemoveCube(this);
    }
    public abstract int CubeNum { get; }
    public abstract Material CubeMaterial { get; }
    public abstract bool CanMatch(NumCubeBase numCubeBase);
    public abstract void Match(NumCubeBase numCubeBase);

}
