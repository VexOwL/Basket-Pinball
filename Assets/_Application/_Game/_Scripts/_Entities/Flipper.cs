using UnityEngine;

public class Flipper : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private Side _side;

    private enum Side{Left,  Right}

    private Rigidbody2D _rigidbody;
    private Input _input;
    private float _inputValue;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        _input = new Input();
        _input.Enable();
    }

    private void Update()
    {
        if (_side == Side.Left)
        {
            _inputValue = _input.Touch.FlipLeft.ReadValue<float>();
        }
        else if (_side == Side.Right)
        {
            _inputValue = _input.Touch.FlipRight.ReadValue<float>();
        }

        if (_inputValue > 0)
        {
            _rigidbody.AddTorque(_inputValue * _rotateSpeed * Time.deltaTime);
        }
    }

    private void OnDisable()
    {
        _input.Disable();
    }
}