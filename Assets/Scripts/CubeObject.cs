using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CubeObject : PoolObject
{
    public Vector3 Position
    {
        get
        {
            return transform.position;
        }
        set
        {
            transform.position = value;
        }
    }
    public NumCubeBase CubeData => _cubeData;
    public bool Interactive
    {
        get
        {
            return _collider.enabled;
        }
        set
        {
            _collider.enabled = value;
        }
    }

    [SerializeField] private TextMeshProUGUI[] _numText;
    [SerializeField] private MeshRenderer _renderer;
    [Space]
    [SerializeField] private Rigidbody _body;
    [SerializeField] private Collider _collider;
    [Space]
    [SerializeField] private TriggerCollider _cubeTrigger;

    private NumCubeBase _cubeData;
    private Coroutine _moveCoroutine;

    private const float _moveTime = 0.2f;
    private const float _minMatchMagnitude = 2f;
    private const float _minMatchDot = 0.75f;
    private const float _matchScale = 0.5f;

    public override void Summon()
    {
        base.Summon();
        transform.localScale = Vector3.one;
        transform.eulerAngles = Vector3.zero;
        Interactive = true;
        _body.isKinematic = false;

        _cubeTrigger.SetEnterAction<CubeObject>(CatchCube);
    }
    public override void Hide()
    {
        base.Hide();
        _body.isKinematic = true;
    }

    public void Bind(NumCubeBase cube)
    {
        _cubeData = cube;
        _cubeData.onRemove = Hide;
        _cubeData.onChangeValue = UpdateView;

        UpdateView();
    }
    public void AddForce(Vector3 velocity)
    {
        _body.AddForce(velocity);
    }
    private void CatchCube(GameObject GO)
    {
        if (!Interactive) return;
        if (_body.velocity.magnitude < _minMatchMagnitude) return;

        CubeObject cube = GO.GetComponent<CubeObject>();

        Vector3 directionToCube = (cube.transform.position - transform.position).normalized;
        Vector3 moveDirection = _body.velocity.normalized;

        float dot = Vector3.Dot(moveDirection, directionToCube);

        if (dot <= _minMatchDot) return;

        if (_cubeData.CanMatch(cube.CubeData))
        {
            _cubeData.Match(cube.CubeData);
            cube.Interactive = false;
            cube.MatchIt(transform, () =>
            {
                cube.CubeData.Remove();
            });
        }
    }

    public void MatchIt(Transform transform, Action onComplete)
    {
        if (_moveCoroutine != null)
            StopCoroutine(_moveCoroutine);

        _moveCoroutine = StartCoroutine(MoveToCor(transform, onComplete));
    }

    private IEnumerator MoveToCor(Transform target, Action onComplete)
    {
        float t = 0;

        Vector3 oldPos = transform.position;
        Vector3 oldRotate = transform.eulerAngles;

        while (t <= 1)
        {
            t += Time.deltaTime / _moveTime;
            transform.position = Vector3.Lerp(oldPos, target.position, t);
            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * _matchScale, t);
            yield return new WaitForEndOfFrame();
        }
        onComplete?.Invoke();
    }

    private void UpdateView()
    {
        _renderer.material = _cubeData.CubeMaterial;
        for (int i = 0; i < _numText.Length; i++)
        {
            _numText[i].text = _cubeData.CubeNum.ToString();
        }
    }
}
