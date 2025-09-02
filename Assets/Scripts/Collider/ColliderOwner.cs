using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 各コライダースクリプトのインスタンスを保持し、指示を出すスクリプト
/// </summary>
public class ColliderOwner : MonoBehaviour
{
	#region 変数  
	private CollisionChecker _collisionChecker = default;
    private ColliderGenerater _colliderGenerater = default;

    private List<int> _keis = default;
    private int _thisColliderKey = 0;
    [SerializeField] private List<Vector3> _verticsList = new List<Vector3>();
    private List<Vector3> _meshVerticesList = default;
    [SerializeField] private bool _isCheck = false;
    [SerializeField] private bool _isUseMesh = false;

    private ICollision _iCollsion = default;
    private bool _isCollsion = false;

    private Mesh _myMesh = default;
    [SerializeField] private Tags _myTag = default;
    [SerializeField] private List<Tags> _collisionTags = new List<Tags>();
    private ColliderOwner _otherOwner = default;

    //定数
    private const float GIZMO_CIRCLE_RADIUS = 0.015f;
    #endregion

    #region プロパティ
    public List<Vector3> VerticsList { get { return _verticsList; } }

    public Tags MyTag { get { return _myTag; } }

    public List<Tags> CollisionTags { get { return _collisionTags; } }
    #endregion

    #region メソッド  
    /// <summary>
    /// コライダーのタグ
    /// </summary>
    public enum Tags
    {
        Player,
        Damage,
    }

    public void Start()
    {
        _collisionChecker = new CollisionChecker();
        _colliderGenerater = new ColliderGenerater();

        //メッシュ頂点を利用するかどうか
        if (_isUseMesh)
        {
            //メッシュ頂点から必要な頂点のみをリストにし、Dictionaryに登録
            _myMesh = GetComponent<MeshFilter>().mesh;
            _meshVerticesList = new List<Vector3>(_myMesh.vertices.ToList());
            _thisColliderKey = _colliderGenerater.ExtractVertex(_meshVerticesList);
        }
        else
        {
            //頂点リストをDictionaryに登録
            _thisColliderKey = GameDirector.Instance.AddVertexDictionary(_verticsList);
        }

        //頂点リストと同じキーで自身をOwnerDictionaryに登録
        GameDirector.Instance.AddOwnerDictionary(_thisColliderKey, this);

        if (_isCheck)
        {
            _iCollsion = transform.GetComponent<ICollision>();
        }
    }

    private void FixedUpdate()
    {
        if (_isCheck)
        {
            //他オブジェクトとの衝突判定を行う
            _keis = GameDirector.Instance.ReturnPair(_thisColliderKey);
            if(_keis is not null && _keis.Count != 0)
            {
                for (int i = 0; i < _keis.Count; i++)
                {
                    _otherOwner = GameDirector.Instance.FindOwnerDictionary(_keis[i]);
                    if (_keis[i] != _thisColliderKey && _collisionTags.Contains(_otherOwner.MyTag))
                    {
                        _isCollsion = _collisionChecker.CheckCollision(_thisColliderKey, _keis[i]);
                    }
                }
            }
            else
            {
                _isCollsion = false;
            }

            //衝突の有無を渡す
            _iCollsion.CollisionBool(_isCollsion);
        }
    }

    /// <summary>
    /// 頂点を可視化
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        foreach (Vector3 vct in _verticsList)
        {
            Gizmos.DrawSphere(vct + transform.position, GIZMO_CIRCLE_RADIUS);
        }
    }
    #endregion
}