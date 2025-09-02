using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
	#region 変数  
	private static GameDirector _instance = default;
    private ConvexVertexDictionary _vertexDictionary = default;
    private ColliderOwnerDictionary _ownerDictionary = default;
    private BoundingBoxCheck _boxCheck = default;
    [SerializeField] private GameObject _gameoverObj = default;
    #endregion

    #region プロパティ
    public static GameDirector Instance { get { return _instance; } }
    #endregion

    #region メソッド  
    private void Awake()
    {
        //シングルトンに登録
        if(_instance is null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        //クラスインスタンス作成
        _vertexDictionary = new ConvexVertexDictionary();
        _ownerDictionary = new ColliderOwnerDictionary();
        _boxCheck = new BoundingBoxCheck();

        _gameoverObj.SetActive(false);
        SceneManager.sceneUnloaded += SceneUnLoad;
    }

    /// <summary>
    /// 頂点辞書の追加
    /// </summary>
    public int AddVertexDictionary(List<Vector3> list)
    {
        return _vertexDictionary.AddVertexList(list);
    }

    /// <summary>
    /// 頂点辞書の検索
    /// </summary>
    public List<Vector3> FindVertexDictionary(int key)
    {
        return _vertexDictionary.ReturnVertexList(key);
    }

    /// <summary>
    /// 頂点辞書の要素数
    /// </summary>
    public int ReturnVertexCount()
    {
        return _vertexDictionary.ReturnVertexCount();
    }

    /// <summary>
    /// オーナー辞書の追加
    /// </summary>
    public void AddOwnerDictionary(int key, ColliderOwner value)
    {
        _ownerDictionary.AddColliderOwner(key, value);
    }

    /// <summary>
    /// オーナー辞書の検索
    /// </summary>
    public ColliderOwner FindOwnerDictionary(int key)
    {
        return _ownerDictionary.ReturnColliderOwner(key);
    }

    private void FixedUpdate()
    {
        //簡易的な衝突検査
        _boxCheck.CheckCollision();
    }

    public List<int> ReturnPair(int key)
    {
        return _boxCheck.ReturnColliderPair(key);
    }

    public void SetGameOver()
    {
        _gameoverObj.SetActive(true);
    }

    private void SceneUnLoad(Scene scene)
    {
        _vertexDictionary.ClearVertexList();
        _ownerDictionary.ClearOwnerList();
        _boxCheck.ClearColliderPair();
        _gameoverObj.SetActive(false);
    }
    #endregion
}