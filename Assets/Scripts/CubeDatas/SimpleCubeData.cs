using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SimpleCubeData", menuName = "SimpleCubeData")]
public class SimpleCubeData : ScriptableObject
{
    [SerializeField] private CubeValue[] _cubeValues;

    public int GetNumByIndex(int index)
    {
        return (int)Mathf.Pow(2, index + 1);
    }
    public Material GetMaterialByIndex(int index)
    {
        return _cubeValues[index >= _cubeValues.Length ? _cubeValues.Length - 1 : index].Material;
    }
    public int GetScoreRewardByIndex(int index)
    {
        return (int)Mathf.Pow(2, index + 1);
    }
    public int GetRandomValueIndex()
    {
        float _rv = UnityEngine.Random.Range(0, 100);
        float _tv = 0;

        for(int i = 0; i < _cubeValues.Length; i++)
        {
            _tv += _cubeValues[i].SummonChance;

            if (_tv > _rv)
            {
                return i;
            }
        }

        return 0;
    }

    [System.Serializable]
    public class CubeValue
    {
        [field: SerializeField] public Material Material { get; private set; }
        [field: SerializeField] public float SummonChance { get; private set; }
    }
}
