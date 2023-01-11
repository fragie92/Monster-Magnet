using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private Vector3 _moveInput;
    private UserInput _userInput;
    private Rigidbody _rb;
    [SerializeField] private float _turnSpeed = 1440;

    public static Matrix4x4 _isoMatrix; // bununla ilgili notu oku...
    public static float maxSpeed = 10; //AnimationStateConroller' walk ve run animasyonlari arasindaki blend gecisi icin boyle bir degisken tanimlama ihtiyaci duydum.
    [Range(0, 10)] public float moveSpeed = maxSpeed *.5f; // default deger vermesi ve icin boyle birsey yaptim.
    public bool isMoving;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _userInput = new UserInput();

        //_playerInput.PlayerControls.Movement.started += OnJump;
        //_playerInput.PlayerControls.Movement.performed += OnJump;
        //_playerInput.PlayerControls.Movement.canceled += OnJump;

    }

    private void Update()
    {

        GatherInput();
        Look();
    }

    private void FixedUpdate()
    {
        Move();

        //Helpers classinin icinde taninmliydi, fakat aciyi surekli degistirmem gerektigi icin
        // buraya almak zorunda kaldim. daha dogru bir yol bulmam lazim
        _isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, CameraManager.currentCamAngle, 0));
    }
    private void OnJump(InputAction.CallbackContext context)
    {
        // Something something
    }


    private void GatherInput()
    {
        _moveInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
    }

    private void Look()
    {
        if (_moveInput == Vector3.zero) return;

        var rot = Quaternion.LookRotation(_moveInput.ToIso(), Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, _turnSpeed * Time.deltaTime);
    }

    private void Move()
    {
        if (_moveInput == Vector3.zero)
        {
            isMoving = false;
            return;
        }

        _rb.MovePosition(transform.position + transform.forward * _moveInput.normalized.magnitude * Time.deltaTime * moveSpeed);
        isMoving = true;
        return;
    }

    void OnEnable()
    {
        _userInput.PlayerControls.Enable();
    }

    void OnDisable()
    {
        _userInput.PlayerControls.Disable();
    }

}

public static class Helpers
{
    public static Vector3 ToIso(this Vector3 input) => PlayerController._isoMatrix.MultiplyPoint3x4(input);
}
