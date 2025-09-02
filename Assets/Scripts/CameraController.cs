using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    #region 変数  
    private Inputs _cameraInput = default;
	private Vector2 _moveValue = default;
    private float _valueX = default;
    private float _valueY = default;
    private Vector3 _followPosition = default;
    private Vector3 _movePosition = default;
    private float _rotateValueX = default;
    private float _rotateValueY = default;
    private float _clampAngle = default;
    private float _rotateAngleX = default;
    private float _rotateAngleY = default;
	[SerializeField] private float _cameraDistance = default;
    [SerializeField] private float _cameraHeight = default;
	[SerializeField] private float _rotateSpeed = default;
	[SerializeField] private GameObject _followObj = default;
    [SerializeField] private float _maxAngleY = default;
    [SerializeField] private float _minAngleY = default;
    [SerializeField] private float _firstMaxAngleX = default;
    [SerializeField] private float _firstMinAngleX = default;
    private float _maxAngleX = default;
    private float _minAngleX = default;

    //定数
    private const float CAMERA_DISTANCE_SUPPORT = 1200;
    #endregion

    #region メソッド  
    private void Start()
    {
        //インプットアクションを初期化
        _cameraInput = new Inputs();
        _cameraInput.Camera.CameraMove.performed += OnMoveMouse;
        _cameraInput.Camera.CameraMove.canceled += OnMoveMouse;
        _cameraInput.Enable();

        _maxAngleX = _firstMaxAngleX;
        _minAngleX = _firstMinAngleX;
    }

    private void Update()
    {
        //マウスの移動量をX、Y軸ごとに記録
        _valueX = _moveValue.x;
        _valueY = _moveValue.y;
        
        //カメラと追従オブジェクトの位置を記録し、追従後の座標を求める
        _followPosition = _followObj.transform.position;
        _movePosition = _followPosition + Vector3.up * _cameraHeight;

        //カメラの回転量を記録
        _rotateValueX = _valueX * _rotateSpeed;
        _rotateValueY = -_valueY * _rotateSpeed;
        
        //現在回転量が最大・最小回転量の範囲内の場合のみ回転量を加算する
        if (_clampAngle >= _maxAngleY && _rotateValueY > 0
            || _clampAngle <= _minAngleY && _rotateValueY < 0)
        {
            _rotateAngleY += 0;
        }
        else
        {
            _rotateAngleY += _rotateValueY;
        }

        _rotateAngleX += _rotateValueX;
        _maxAngleX = _firstMaxAngleX + _followObj.transform.eulerAngles.y;
        _minAngleX = _firstMinAngleX + _followObj.transform.eulerAngles.y;
        if(_rotateAngleX >= _maxAngleX)
        {
            _rotateAngleX = _maxAngleX;
        }
        else if(_rotateAngleX <= _minAngleX)
        {
            _rotateAngleX = _minAngleX;
        }
        else
        {
            _rotateAngleX += _rotateValueX;
        }

        //加算角度を制限範囲内に丸め、現在角度の超過量を求める
        _clampAngle = Mathf.Clamp(_rotateAngleY, _minAngleY, _maxAngleY);

        //円移動後を行う
        _movePosition.x += -Mathf.Sin(_rotateAngleX * Mathf.Deg2Rad) * Mathf.Cos(_clampAngle * Mathf.Deg2Rad) * _cameraDistance;
        _movePosition.z += -Mathf.Cos(_rotateAngleX * Mathf.Deg2Rad) * Mathf.Cos(_clampAngle * Mathf.Deg2Rad) * _cameraDistance;
        _movePosition.y += Mathf.Sin(_clampAngle * Mathf.Deg2Rad) * _cameraDistance;
        transform.position = _movePosition;

        //カメラを回転させる
        transform.LookAt(_followPosition + Vector3.up * _cameraHeight + Vector3.forward);
    }

    /// <summary>
    /// マウスポインタの移動を検知し、カメラ移動量に変換する
    /// </summary>
    private void OnMoveMouse(InputAction.CallbackContext context)
    {
        _moveValue = context.ReadValue<Vector2>();
    }
    #endregion
}