using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

/// <summary>
/// コライダーオーナースクリプトを登録、管理するスクリプト
/// </summary>
public class ColliderOwnerDictionary
{
	#region 変数  
	private Dictionary<int, ColliderOwner> _ownerDictionary = new Dictionary<int, ColliderOwner>();
    #endregion

    #region メソッド  
    /// <summary>
    /// コライダーオーナースクリプトをDirectionaryに追加
    /// </summary>
    public void AddColliderOwner(int key,ColliderOwner value)
    {
        _ownerDictionary.Add(key, value);
    }

    /// <summary>
    /// 渡されたキーに対応したコライダーオーナースクリプトを返す
    /// </summary>
    public ColliderOwner ReturnColliderOwner(int key)
    {
        return _ownerDictionary[key];
    }

    public void ClearOwnerList()
    {
        _ownerDictionary.Clear();
    }
    #endregion
}