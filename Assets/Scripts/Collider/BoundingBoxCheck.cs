using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 衝突の可能性があるオブジェクトを検出しDictionaryに登録する
/// </summary>
public class BoundingBoxCheck
{
	#region 変数  
    //衝突判定対象コライダーペア記録変数
    private Dictionary<int, List<int>> _doubtCollisionDictionary = new Dictionary<int, List<int>>();
    private List<int> _value = new List<int>();

    //バウンディングボックス定義変数
    private int _maxVerticsDictionaryKey = default;
    private Vector3 _colliderCurrentPosition = default;
    private List<DefinitionBoundingBox> _boxes = new List<DefinitionBoundingBox>();

    //簡易衝突判定変数
    private float _xCenterDistance = default;
    private float _yCenterDistance = default;
    private float _zCenterDistance = default;
    private Vector3 _distanceVector = default;

    private float _xAxisSize = default;
    private float _yAxisSize = default;
    private float _zAxisSize = default;

    //計算定数
    private const int MATHF_ABS = -1;
    private const float AXIS_SIZE = 2;
    #endregion

    #region メソッド  
    public void CheckCollision()
    {
        //コライダーの総数を取得
        _maxVerticsDictionaryKey = GameDirector.Instance.ReturnVertexCount();

        //全コライダーのバウンディングボックス定義
        for (int i = 0;i < _maxVerticsDictionaryKey; i++)
        {
            _colliderCurrentPosition = GameDirector.Instance.FindOwnerDictionary(i).transform.position;
            _boxes.Add(new DefinitionBoundingBox(i, _colliderCurrentPosition));
        }

        //衝突している可能性があるオブジェクトの組み合わせを探索する
        for (int i = 0;i < _maxVerticsDictionaryKey; i++)
        {
            for(int j = 0;j < _maxVerticsDictionaryKey; j++)
            {
                //見ているコライダーが同じものの場合、処理をスキップする
                if(i == j && !GameDirector.Instance.FindOwnerDictionary(i).CollisionTags.Contains(GameDirector.Instance.FindOwnerDictionary(i).MyTag))
                {
                    continue;
                }
                
                //バウンディングボックスが他のバウンディングボックスの内部に存在するかを確認する
                //2つのバウンディングボックスの中心距離を表すベクトルを定義
                _xCenterDistance = _boxes[i].CenterPoint.x - _boxes[j].CenterPoint.x;
                _yCenterDistance = _boxes[i].CenterPoint.y - _boxes[j].CenterPoint.y;
                _zCenterDistance = _boxes[i].CenterPoint.z - _boxes[j].CenterPoint.z;
                
                if(_xCenterDistance < 0)
                {
                    _xCenterDistance *= MATHF_ABS;
                }
                if(_yCenterDistance < 0)
                {
                    _yCenterDistance *= MATHF_ABS;
                }
                if (_zCenterDistance < 0)
                {
                    _zCenterDistance *= MATHF_ABS;
                }
                _distanceVector = new Vector3(_xCenterDistance, _yCenterDistance, _zCenterDistance);

                //2つのバウンディングボックスの各軸のサイズの和を求める
                _xAxisSize = (_boxes[i].XDistance + _boxes[j].XDistance) / AXIS_SIZE;
                _yAxisSize = (_boxes[i].YDistance + _boxes[j].YDistance) / AXIS_SIZE;
                _zAxisSize = (_boxes[i].ZDistance + _boxes[j].ZDistance) / AXIS_SIZE;
                //各軸の距離と各軸のサイズの和を比較し簡易衝突判定を行う
                if(_distanceVector.x < _xAxisSize && _distanceVector.y < _yAxisSize && _distanceVector.z < _zAxisSize)
                {
                    _value.Add(j);
                }
            }

            //Doctionaryに登録
            if(_value.Count != 0)
            {
                if (_doubtCollisionDictionary.ContainsKey(i))
                {
                    _doubtCollisionDictionary[i] = new List<int>(_value);
                }
                else
                {
                    _doubtCollisionDictionary.Add(i, new List<int>(_value));
                }
            }
            else if (_doubtCollisionDictionary.ContainsKey(i))
            {
                _doubtCollisionDictionary.Remove(i);
            }

            _value.Clear();
        }
        _boxes.Clear();
    }

    /// <summary>
    /// 渡されたキーのコライダーと衝突している可能性のあるコライダーのキーを返す
    /// </summary>
    public List<int> ReturnColliderPair(int thisKey)
    {
        if (_doubtCollisionDictionary.ContainsKey(thisKey))
        {
            return _doubtCollisionDictionary[thisKey];
        }
        return null;
    }

    public void ClearColliderPair()
    {
        _doubtCollisionDictionary.Clear();
    }
    #endregion
}