using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SimpleCubeNumBinder", menuName = "SimpleCubeNumBinder")]
public class SimpleCubeNumBinder : CubeNumBinderBase
{
    [SerializeField] private SimpleCubeData simpleCubeData;
    public override NumCubeBase GetNumCube()
    {
        return new SimpleNumCube(simpleCubeData);
    }
}
