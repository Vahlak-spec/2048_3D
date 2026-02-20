using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "LevelData")]
public class LevelData : ScriptableObject
{
    [SerializeField] private CubeBinderData[] _cubeBinderDatas;

    public NumCubeBase GetNumCube()
    {
        float _rv = UnityEngine.Random.Range(0, 100);
        float _tv = 0;

        for(int i = 0; i  <_cubeBinderDatas.Length; i++)
        {
            _tv += _cubeBinderDatas[i].summonChance;
            if(_tv > _rv)
                return _cubeBinderDatas[i].CubeBinder.GetNumCube();
        }

        return _cubeBinderDatas[0].CubeBinder.GetNumCube();
    }

    [System.Serializable]
    private class CubeBinderData
    {
        [field: SerializeField] public CubeNumBinderBase CubeBinder;
        [field: SerializeField] public float summonChance;
    }
}
