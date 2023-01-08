using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private Rigidbody rb;
    [SerializeField] [Range(0,6)] public float moveSpeed = 5;
    [SerializeField] private float turnSpeed = 360;
    private Vector3 moveInput;
    public bool isMoving;

    private void Update()
    {
        GatherInput();
        Look();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void GatherInput()
    {
        moveInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
    }

    private void Look()
    {
        if (moveInput == Vector3.zero) return;

        var rot = Quaternion.LookRotation(moveInput.ToIso(), Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed * Time.deltaTime);
    }

    private void Move()
    {
        if (moveInput == Vector3.zero)
        {
            isMoving = false;
            return;
        }

        rb.MovePosition(transform.position + transform.forward * moveInput.normalized.magnitude * Time.deltaTime * moveSpeed);
        isMoving = true;
        return;
    }
}

public static class Helpers
{
    private static Matrix4x4 _isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
    public static Vector3 ToIso(this Vector3 input) => _isoMatrix.MultiplyPoint3x4(input);
}