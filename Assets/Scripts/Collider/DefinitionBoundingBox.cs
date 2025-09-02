using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// バウンディングボックスを定義する
/// </summary>
public class DefinitionBoundingBox
{
	#region 変数  
	private float _xMax = float.MinValue;
	private float _xMin = float.MaxValue;
	private float _yMax = float.MinValue;
	private float _yMin = float.MaxValue;
	private float _zMax = float.MinValue;
	private float _zMin = float.MaxValue;

	private float _xDistance = default;
	private float _yDistance = default;
	private float _zDistance = default;

	private Vector3 _centerPoint = default;

	private List<Vector3> _vertexList = default;
	private Vector3 _currentPosition = default;

	private const float CENTER_SUPPORT = 2;
    #endregion

    #region プロパティ
	public float XMax { get { return _xMax; } }
	public float XMin { get { return _xMin; } }
	public float YMax { get { return _yMax; } }
	public float yMin { get { return _yMin; } }
	public float ZMax { get { return _zMax; } }
	public float ZMin { get { return _zMin; } }
	public float XDistance { get { return _xDistance; } }
	public float YDistance { get { return _yDistance; } }
	public float ZDistance { get { return _zDistance; } }
	public Vector3 CenterPoint { get { return _centerPoint; } }
    #endregion

    #region メソッド  
	/// <summary>
	/// バウンディングボックス定義
	/// </summary>
	public DefinitionBoundingBox(int vertexListKey,Vector3 currentposition)
    {
		//渡された頂点リストのキーから頂点リストを呼ぶ
		_vertexList = new List<Vector3>(GameDirector.Instance.FindVertexDictionary(vertexListKey));

		//頂点リストからX、Y、Z座標の最大、最小を抽出する
		for(int i = 0;i < _vertexList.Count; i++)
        {
			_currentPosition = _vertexList[i] + currentposition;

			if(_currentPosition.x > _xMax)
            {
				_xMax = _currentPosition.x;
            }
			if (_currentPosition.x < _xMin)
			{
				_xMin = _currentPosition.x;
			}
			if (_currentPosition.y > _yMax)
			{
				_yMax = _currentPosition.y;
			}
			if (_currentPosition.y < _yMin)
			{
				_yMin = _currentPosition.y;
			}
			if (_currentPosition.z > _zMax)
			{
				_zMax = _currentPosition.z;
			}
			if (_currentPosition.z < _zMin)
			{
				_zMin = _currentPosition.z;
			}
		}

		//抽出したデータをもとに軸の長さ、中心点を求める
		_xDistance = _xMax - _xMin;
		_yDistance = _yMax - _yMin;
		_zDistance = _zMax - _zMin;

		_centerPoint = new Vector3(_xMax - _xDistance / CENTER_SUPPORT,_yMax - _yDistance / CENTER_SUPPORT,_zMax - _zDistance / CENTER_SUPPORT);
	}
    #endregion
}