using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu]
public class CometStatus : ScriptableObject
{
	#region 変数  
	[SerializeField] private float _speed = default;
	[SerializeField] private float _destroyPosZ = default;
	#endregion

	#region メソッド  
	public float Speed { get { return _speed; } }
	public float DestroyPosZ { get { return _destroyPosZ; } }
	#endregion
}