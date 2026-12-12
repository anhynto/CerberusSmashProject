using UnityEngine;

public class DestroyAfterAnimation : MonoBehaviour
{

    [SerializeField] private float duration = 0.5f;

    private void Start()
    {
        Destroy(gameObject, duration);
    }
}