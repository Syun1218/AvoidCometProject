using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// コライダーの頂点リストを管理するスクリプト
/// </summary>
public class ConvexVertexDictionary
{
    #region 変数  
    private Dictionary<int, List<Vector3>> _convexVertexListsDictionary = new Dictionary<int, List<Vector3>>();
    private int _dictionaryKey = 0;
    #endregion

    #region メソッド
    /// <summary>
    /// 渡された頂点リストをDictionaryに登録し、キーとなる整数を返す
    /// </summary>
    public int AddVertexList(List<Vector3> verticsList)
    {
        bool isSearch = false;

        //存在しないキーを探索し、見つけたら新たな要素のキーとして使う
        for(_dictionaryKey = 0; _dictionaryKey < _convexVertexListsDictionary.Count; _dictionaryKey++)
        {
            if(_convexVertexListsDictionary[_dictionaryKey] is null)
            {
                _convexVertexListsDictionary.Add(_dictionaryKey, verticsList);
                isSearch = true;
                break;
            }
        }

        //要素数までの全ての番号がキーの場合、新たにキーを追加する
        if (!isSearch)
        {
            _convexVertexListsDictionary.Add(_convexVertexListsDictionary.Count, verticsList);
        }

        return _dictionaryKey;
    }

    /// <summary>
    /// 渡されたキーに対応する頂点リストを渡す
    /// </summary>
    public List<Vector3> ReturnVertexList(int key)
    {
        return _convexVertexListsDictionary[key];
    }

    /// <summary>
    /// 頂点Dictionaryの要素数を返す
    /// </summary>
    public int ReturnVertexCount()
    {
        return _convexVertexListsDictionary.Count;
    }

    public void ClearVertexList()
    {
        _convexVertexListsDictionary.Clear();
    }
    #endregion
}