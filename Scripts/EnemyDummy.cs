using UnityEngine;

/// <summary>
/// Minimal dummy behavior for testing damage/death.
/// </summary>
[RequireComponent(typeof(HealthSystem))]
public class EnemyDummy : MonoBehaviour
{
    [SerializeField] private bool rotate = true;
    [SerializeField] private float rotateSpeed = 45f;

    private void Update()
    {
        if (rotate)
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }
    }
}
