using UnityEngine;

public class NPCWalker : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    public float rotationSpeed = 5f;

    private Transform target;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        target = pointB;

        if (animator != null)
        {
            animator.SetBool("Walking", true);
        }
    }

    void Update()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0;

        // Rotation vers la destination
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Déplacement
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Changer de direction
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            target = target == pointB ? pointA : pointB;
        }
    }
}