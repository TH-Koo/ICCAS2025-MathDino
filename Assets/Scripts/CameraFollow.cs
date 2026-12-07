using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    private Vector3 offset;

    void Start()
    {
        offset = transform.position - target.position;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            // X축은 고정하고, YZ만 따라가기
            transform.position = new Vector3(transform.position.x, desiredPosition.y, desiredPosition.z);
        }
    }
}
