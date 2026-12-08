using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Transform _transform;
    private Rigidbody2D _rigidbody;

    [SerializeField]
    private Transform _groundCheck;
    [SerializeField]
    private LayerMask _groundLayer;
    [SerializeField]
    private float _jumpForce;

    private void Start()
    {
        _transform = transform;
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        bool onGround = Physics2D.Raycast(_groundCheck.position, Vector3.down, 0.5f, _groundLayer);

        if (Input.GetMouseButtonDown(0) && onGround)
        {

            _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, _jumpForce);
        }
    }
}