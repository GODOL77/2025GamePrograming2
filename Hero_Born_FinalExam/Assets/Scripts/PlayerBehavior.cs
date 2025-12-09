using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerBehavior : MonoBehaviour
{
    [Header("Movement")]
    public float MoveSpeed = 10f;
    private float _vInput;
    private float _hInput;
    private Rigidbody _rb;

    [Header("Jumping")]
    public float JumpVelocity = 5f;
    private bool _isJumping;
    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;
    private CapsuleCollider _col;

    [Header("Shooting")]
    public GameObject Bullet;
    public float BulletSpeed = 100f;
    private GameBehavior _gameManager;
    private bool _isShooting;

    [Header("Camera Settings")]
    public float MouseSensitivity = 200f;   // 마우스 감도
    private float _cameraPitch = 0f;        // 카메라 위/아래 각도
    public Transform playerCamera;          // 카메라 Transform

    private bool isCursorMode = false;    // 커서 토글 변수

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<CapsuleCollider>();
        _gameManager = GameObject.Find("Game_Manager").GetComponent<GameBehavior>();

        SetCursorMode(false); // 처음은 FPS 모드
    }

    void Update()
    {
        // 커서 모드일 때 FPS 입력 끊기
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetCursorMode(!isCursorMode);
        }

        // 커서(일시정지) 모드이면 이하 입력 처리 중단
        if (isCursorMode)
            return;

        // 이동
        _vInput = Input.GetAxis("Vertical") * MoveSpeed;
        _hInput = Input.GetAxis("Horizontal") * MoveSpeed;

        // 점프
        _isJumping |= Input.GetKeyDown(KeyCode.Space);

        // 마우스 회전 입력
        float mouseX = Input.GetAxis("Mouse X") * MouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * MouseSensitivity * Time.deltaTime;

        // 플레이어 Y축 회전
        transform.Rotate(Vector3.up * mouseX);

        // 카메라 X축 회전
        _cameraPitch -= mouseY;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -85f, 85f);
        playerCamera.transform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);

        // 총알발사
        if (Input.GetMouseButtonDown(0))
        {
            if (_gameManager.Bullets > 0)
            {
                _isShooting = true;
                _gameManager.Bullets--;
            }
            else
            {
                _gameManager.ProgressText.text = "You don't have bullet";
            }
        }
    }

    void FixedUpdate()
    {
        if (isCursorMode)
            return;

        // WASD 작동
        Vector3 move = (transform.forward * _vInput) + (transform.right * _hInput);
        _rb.MovePosition(transform.position + move * Time.fixedDeltaTime);

        if (IsGrounded() && _isJumping)
        {
            
            _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.Impulse);
            _isJumping = false;
        }

        if (_isShooting)
        {
            GameObject newBullet = Instantiate(Bullet, this.transform.position + new Vector3(0, 0, 1), this.transform.rotation);
            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
            BulletRB.linearVelocity = this.transform.forward * BulletSpeed;
        }

        _isShooting = false;
    }

    private bool IsGrounded()
    {
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, _col.bounds.min.y, _col.bounds.center.z);

        bool grounded = Physics.CheckCapsule(_col.bounds.center, capsuleBottom, DistanceToGround, GroundLayer, QueryTriggerInteraction.Ignore);

        return grounded;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Enemy")
        {
            _gameManager.HP -= 1;
        }
    }

    // ★ 커서 토글 기능
    public void SetCursorMode(bool active)
    {
        isCursorMode = active;
        if (active)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
        }
    }

}
