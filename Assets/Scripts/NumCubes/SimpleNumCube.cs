using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleNumCube : NumCubeBase
{
    private SimpleCubeData _cubeData;
    private int _cubeValueIndex;

    public SimpleNumCube(SimpleCubeData simpleCubeData)
    {
        _cubeData = simpleCubeData;
        _cubeValueIndex = _cubeData.GetRandomValueIndex();
    }
    public override int CubeNum => _cubeData.GetNumByIndex(_cubeValueIndex);
    public override Material CubeMaterial => _cubeData.GetMaterialByIndex(_cubeValueIndex);
    public override bool CanMatch(NumCubeBase numCubeBase)
    {
        return numCubeBase.GetType() == typeof(SimpleNumCube) && CubeNum == numCubeBase.CubeNum;
    }
    public override void Match(NumCubeBase numCubeBase)
    {
        SoundsManager.PlaySound("Match");
        _scoreController.AddScore(_cubeData.GetScoreRewardByIndex(_cubeValueIndex));
        _cubeValueIndex++;
        onChangeValue?.Invoke();
    }
}
