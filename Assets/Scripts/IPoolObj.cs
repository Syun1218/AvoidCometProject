using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public interface IPoolObj
{
	#region 変数  

	#endregion

	#region メソッド  
	public void SetSelfActive(bool isActive);

	public void SetPosition(Vector3 pos);
	#endregion
}