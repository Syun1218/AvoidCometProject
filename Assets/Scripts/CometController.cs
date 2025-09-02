using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CometController : MonoBehaviour,ICollision,IPoolObj
{
	#region 変数  
	[SerializeField] private CometStatus _status = default;
    private ObjectPoolDirector _poolParent = default;
    private bool _isCollision = default;
    private bool _isActive = false;
    #endregion

    #region メソッド  
    private void Start()
    {
        //プール元を取得
        _poolParent = transform.root.GetComponent<ObjectPoolDirector>();
    }

    private void FixedUpdate()
    {
        if (!_isActive)
        {
            return;
        }

        //プレイヤー方向に移動する処理
        transform.position += Vector3.forward * _status.Speed;

        //一定ラインまで進んだらプールに返す処理
        if(transform.position.z <= _status.DestroyPosZ)
        {
            _poolParent.EnqueueObject(this,transform.name);
        }
    }

    /// <summary>
    /// 衝突判定
    /// </summary>
    public void CollisionBool(bool isCollision)
    {
        _isCollision = isCollision;
    }

    public void SetSelfActive(bool isActive)
    {
        _isActive = isActive;
    }

    public void SetPosition(Vector3 pos)
    {
        transform.position = pos;
    }
    #endregion
}