using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleInputComponent : InputComponentBase, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float _minX;
    [SerializeField] private float _maxX;
    [Space]
    [SerializeField] private float _minY;
    [SerializeField] private float _maxY;
    [Space]
    [SerializeField] private RectTransform _canvasRect;
    [SerializeField] private Camera _camera;

    private Coroutine _procces;

    private float _tempX;
    private float _tempY;

    public void OnPointerDown(PointerEventData eventData)
    {
        _procces = StartCoroutine(WatchProcces());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_procces != null)
            StopCoroutine(_procces);

        onTryLaunch.Invoke();
    }

    private IEnumerator WatchProcces()
    {
        while (true)
        {
            Vector2 localPoint;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect,
                Input.mousePosition,
                _camera,
                out localPoint
            );

            _tempX = Mathf.Clamp(localPoint.x, _minX, _maxX);
            onChangeX.Invoke((_tempX - _minX) / (_maxX - _minX));

            _tempY = Mathf.Clamp(localPoint.y, _minY, _maxY);
            onChangePower.Invoke(1 - ((_tempY - _minY) / (_maxY - _minY)));

            yield return new WaitForEndOfFrame();

        }
    }
}
