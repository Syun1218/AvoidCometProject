using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Animations;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour,ICollision
{
    #region 変数  
    private Animator _animator = default;
	private Inputs _input = default;
    [SerializeField] private float _moveSpeed = default;
    [SerializeField] private int _maxHp = default;
    [SerializeField] private float _targetInvincibleTime = default;
    private float _nowInvicibleTime = default;
    private bool _isInvincible = false;
    private int _hp = default;
    private Vector2 _moveValue = default;
    private float _xValue = default;
    private float _yValue = default;
    private bool _isCollision = false;
    private Camera _camera = default;
    private Vector3 _viewPosition = default;
    private bool _isDead = false;
    [SerializeField] private Image _image = default;
    private float _nowDeadCount = default;
    private float _maxDeadCount = 2f;

    //定数
    private const float CAMERA_MAX_X = 0.9f;
    private const float CAMERA_MAX_Y = 0.75f;
    private const float CAMERA_MIN_X = 0.1f;
    private const float CAMERA_MIN_Y = 0f;
    private const float COLOR_RED = 0.7f;
    #endregion

    #region プロパティ
    public bool IsDead { get { return _isDead; } }
    #endregion

    #region メソッド  
    private void Start()
    {
        //インプットアクション初期化
        _input = new Inputs();
        _input.Player.Move.performed += OnMove;
        _input.Player.Move.canceled += OnMove;
        _input.Enable();

        _animator = GetComponent<Animator>();
        _hp = _maxHp;
        _camera = Camera.main;
        _image.color = Color.clear;
    }

    private void FixedUpdate()
    {
        if (_isDead)
        {
            _image.color = Color.Lerp(_image.color, Color.black, Time.deltaTime);
            _nowDeadCount += Time.deltaTime;
            if(_nowDeadCount >= _maxDeadCount)
            {
                GameDirector.Instance.SetGameOver();
            }
            return;
        }

        _xValue = _moveValue.x;
        _yValue = _moveValue.y;

        //カメラ範囲外に出そうな場合は移動に補正をかける
        _viewPosition = _camera.WorldToViewportPoint(transform.position);
        if(_viewPosition.x >= CAMERA_MAX_X && _xValue > 0 || CAMERA_MIN_X >= _viewPosition.x && 0 > _xValue)
        {
            _xValue = 0;
        }

        if(_viewPosition.y >= CAMERA_MAX_Y && _yValue > 0 || CAMERA_MIN_Y >= _viewPosition.y && 0 > _yValue)
        {
            _yValue = 0;
        }

        //移動処理
        if (_moveValue != Vector2.zero)
        {
            _animator.SetBool("isFly", true);
        }
        else
        {
            _animator.SetBool("isFly", false);
        }

        transform.position += transform.right * _xValue * _moveSpeed + transform.up * _yValue * _moveSpeed;
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);

        //衝突時にダメージ処理
        if (_isCollision && !_isInvincible)
        {
            AddDamage();
        }

        if (_isInvincible)
        {
            _nowInvicibleTime += Time.deltaTime;
            //無敵状態の解消処理
            if (_nowInvicibleTime >= _targetInvincibleTime)
            {
                _nowInvicibleTime = 0;
                _isInvincible = false;
            }
        }

        //ダメージエフェクトを透明にする
        _image.color = Color.Lerp(_image.color, Color.clear, Time.deltaTime);
    }

    /// <summary>
    /// ダメージ処理
    /// </summary>
    private void AddDamage()
    {
        _hp--;
        _image.color = new Color(COLOR_RED,0,0,COLOR_RED);
        if (_hp > 0)
        {
            _animator.SetTrigger("isDamage");
            _isInvincible = true;
        }
        else
        {
            Dead();
        }
    }

    /// <summary>
    /// 死亡処理
    /// </summary>
    private void Dead()
    {
        _isDead = true;
        _animator.SetTrigger("isDead");
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveValue = context.ReadValue<Vector2>();
    }

    public void CollisionBool(bool isCollision)
    {
        _isCollision = isCollision;
    }
    #endregion
}