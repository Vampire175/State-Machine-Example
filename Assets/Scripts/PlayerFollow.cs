using UnityEngine;

[ExecuteAlways]
public class PlayerFollow : MonoBehaviour
{
    [SerializeField]private Transform playerTransform;
    [SerializeField]private Vector3 offset;
    private void Update()
    {
        gameObject.transform.position=playerTransform.position+offset;
    }
}
