using UnityEngine;

public class CubeLauncher : MonoBehaviour
{
    [SerializeField] private float _minPower;
    [SerializeField] private float _maxPower;

    public void Launch(CubeObject cubeObject, float powerT)
    {
        SoundsManager.PlaySound("Launch");
        float power = _minPower + powerT * (_maxPower - _minPower);
        cubeObject.AddForce(Vector3.forward * power);
    }
}
