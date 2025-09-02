using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ObjectPoolDirector : MonoBehaviour
{
	#region 変数  
	[SerializeField] private GameObject _instanceObject = default;
	[SerializeField] private int _instanceCount = default;
    [SerializeField] private Vector3 _instancePosition = default;
	private Queue<IPoolObj> _poolObjQueue = new Queue<IPoolObj>();
    private IPoolObj _dequeueObj = default;
    private IPoolObj _object = default;
    #endregion

    #region メソッド  
    private void Awake()
    {
        //指定回数オブジェクトを生成する
        for (int i = 0; i < _instanceCount; i++)
        {
            GameObject obj = Instantiate(_instanceObject, _instancePosition, Quaternion.identity, transform);
            obj.name = _instanceObject.name;
            _object = obj.GetComponent<IPoolObj>();
            _object.SetSelfActive(false);
            _poolObjQueue.Enqueue(_object);
        }
    }

    /// <summary>
    /// 指定された位置にオブジェクトを貸し出す処理
    /// </summary>
    public void DequeueObject(Vector3 pos)
    {
        if(_poolObjQueue.Count != 0)
        {
            _dequeueObj = _poolObjQueue.Dequeue();
            _dequeueObj.SetPosition(pos);
            _dequeueObj.SetSelfActive(true);
        }
    }

    /// <summary>
    /// オブジェクトの返却を受け付ける
    /// </summary>
    public void EnqueueObject(IPoolObj obj,string name)
    {
        //プールで扱っているオブジェクトの場合返却処理を行う
        if(_instanceObject.name == name)
        {
            obj.SetSelfActive(false);
            obj.SetPosition(_instancePosition);
            _poolObjQueue.Enqueue(obj);
        }
    }

    /// <summary>
    /// 貸し出し中のオブジェクトがあるかを返す
    /// </summary>
    public bool CheckFullQueue()
    {
        bool isFull = false;
        if(_poolObjQueue.Count == _instanceCount)
        {
            isFull = true;
        }
        return isFull;
    }
    #endregion
}