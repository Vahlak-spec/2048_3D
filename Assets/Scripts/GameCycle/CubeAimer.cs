using System.Collections;
using UnityEngine;

public class CubeAimer : MonoBehaviour
{
    [SerializeField] private Transform _minCubeLaunchPos;
    [SerializeField] private Transform _maxCubeLaunchPos;
    [Space]
    [SerializeField] private float _maxOffsetZ;
    [SerializeField] private float _minLaunchPowerT;

    private float _xt = 0.5f;
    private float _powerT;
    private bool _isFocusing;

    public float PowerT => _powerT;

    public void OnChangeX(float t)
    {
        _xt = t;
    }

    public void OnChangePower(float powerT)
    {
        _powerT = powerT;
    }

    public void TryLaunch()
    {
        if (_powerT > _minLaunchPowerT)
            _isFocusing = false;
    }

    public IEnumerator AimRoutine(CubeObject cubeObject)
    {
        _xt = 0.5f;
        _powerT = 0f;
        _isFocusing = true;

        while (_isFocusing)
        {
            Vector3 pos = _minCubeLaunchPos.position
                + _xt * (_maxCubeLaunchPos.position - _minCubeLaunchPos.position);
            pos.z += _maxOffsetZ * _powerT;

            cubeObject.Position = pos;
            yield return null;
        }
    }
}
