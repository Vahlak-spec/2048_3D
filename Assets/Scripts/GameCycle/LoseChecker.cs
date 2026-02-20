using UnityEngine;

public class LoseChecker : MonoBehaviour
{
    [SerializeField] private Collider _loseCollider;

    public bool IsLose()
    {
        Collider[] hits = Physics.OverlapBox(
            _loseCollider.bounds.center,
            _loseCollider.bounds.extents,
            _loseCollider.transform.rotation
        );

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<CubeObject>(out _))
                return true;
        }

        return false;
    }
}
