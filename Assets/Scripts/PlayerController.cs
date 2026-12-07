using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float minX = -3f;
    public float maxX = 3f;
    public float followSpeed = 10f;

    private Animator animator;
    private bool canMove = true;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.Play("run");
        }
    }

    void Update()
    {
        if (!canMove) return;

        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

#if UNITY_EDITOR
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Input.mousePosition;
            MoveToTouchPosition(mousePos);
        }
#else
        if (Input.touchCount > 0)
        {
            Vector3 touchPos = Input.GetTouch(0).position;
            MoveToTouchPosition(touchPos);
        }
#endif
    }

    void MoveToTouchPosition(Vector3 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 worldPos = ray.GetPoint(distance);
            float clampedX = Mathf.Clamp(worldPos.x, minX, maxX);
            Vector3 targetPos = new Vector3(clampedX, transform.position.y, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);
        }
    }

    public void PlaySadAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger("GameOver");
        }

        canMove = false; // 이동 정지
    }

    public void StopMoving()
    {
        canMove = false;
    }
}
