using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//横13縦7の二次元配列の空間に避ける隙間がある程度に隕石を召喚する
public class SummonerController : MonoBehaviour
{
	#region 変数  
	private Vector3[,] _sumonnPoints = new Vector3[VERTICAL_COUNT, HORIZONTAL_COUNT];
	private ObjectPoolDirector _pool = default;
    private int _level = 1;
    private float _nowVerticsPoint = default;
    private float _nowHorizontalPoint = default;
    [SerializeField] private float _firstMaxSummonCool = default;
    private float _maxSummonCool = default;
    private float _nowSummonCool = default;
    private bool _canSummon = true;
    private int _summonVerticalPoint = default;
    private int _summonHorizontalPoint = default;
    private List<Vector3> _nowSummonList = new List<Vector3>();
    private bool _isRandom = true;
    private int _halfLevel = 0;
    [SerializeField] private GameObject _player = default;
    private PlayerController _playerController = default;

	//定数
	private const int VERTICAL_COUNT = 6;
	private const int HORIZONTAL_COUNT = 11;
    private const float OBJECT_SCALE = 1;
    private readonly Vector3 _minPoint = new Vector3(-5,2,10);
    private readonly Vector3 _centerPoint = new Vector3(0, 0, 10);
    private const int MAX_LEVEL = 64;
    private const int MAX_COUNT = 150;
    private const int HALF_LEVEL = 2;
    private const int ADD_LEVEL = 2;
    #endregion

    #region メソッド  
    private void Start()
    {
        //プールオブジェクトを取得
        _pool = transform.root.gameObject.GetComponent<ObjectPoolDirector>();

        //配列に位置を格納
        _nowVerticsPoint = _minPoint.y;
        for(int i = 0;i < VERTICAL_COUNT; i++)
        {
            _nowHorizontalPoint = _minPoint.x;
            for (int j = 0;j < HORIZONTAL_COUNT; j++)
            {
                _sumonnPoints[i, j] = new Vector3(_nowHorizontalPoint, _nowVerticsPoint, _minPoint.z);
                _nowHorizontalPoint += OBJECT_SCALE;
            }
            _nowVerticsPoint -= OBJECT_SCALE;
        }
        _maxSummonCool = _firstMaxSummonCool;

        _halfLevel = MAX_LEVEL / HALF_LEVEL;
        _playerController = _player.GetComponent<PlayerController>();
    }

    private void FixedUpdate()
    {
        //プレイヤーが死亡した場合召喚をしない
        if (_playerController.IsDead)
        {
            return;
        }

        //召喚できるかの判定
        if (!_canSummon)
        {
            _canSummon = _pool.CheckFullQueue();
            return;
        }
        else
        {
            _nowSummonCool += Time.deltaTime;
            if(_nowSummonCool >= _maxSummonCool)
            {
                _nowSummonCool = 0;
                _canSummon = false;
            }
            else
            {
                return;
            }
        }


        //レベルに応じて隕石を召喚する
        if(_level == 0)
        {
            _pool.DequeueObject(_centerPoint);
        }
        else
        {
            int counter = 0;
            //召喚座標を決定
            for(int i = 0;i < _level; i++)
            {
                do
                {
                    _summonVerticalPoint = Random.Range(0,VERTICAL_COUNT);
                    _summonHorizontalPoint = Random.Range(0,HORIZONTAL_COUNT);
                    if(_nowSummonList.Count == 0)
                    {
                        break;
                    }

                    counter++;
                    if(counter >= MAX_COUNT)
                    {
                        _isRandom = false;
                        break;
                    }
                }
                while (_nowSummonList.Contains(_sumonnPoints[_summonVerticalPoint, _summonHorizontalPoint]));
                
                //ランダムで座標を求められなかったら空いている枠を探索して埋める
                if (!_isRandom)
                {
                    for(int q = 0;q < VERTICAL_COUNT; q++)
                    {
                        for(int p = 0;p < HORIZONTAL_COUNT; p++)
                        {
                            if (!_nowSummonList.Contains(_sumonnPoints[q, p]))
                            {
                                _summonVerticalPoint = q;
                                _summonHorizontalPoint = p;
                            }
                        }
                    }
                }
                _nowSummonList.Add(_sumonnPoints[_summonVerticalPoint, _summonHorizontalPoint]);
                _isRandom = true;
            }

            //召喚を行う
            for(int i = 0;i < _nowSummonList.Count; i++)
            {
                _pool.DequeueObject(_nowSummonList[i]);
            }
            _nowSummonList.Clear();
        }

        //レベルを上げる処理
        if(_level < _halfLevel)
        {
            _level += ADD_LEVEL;
        }
        else if(_level < MAX_LEVEL)
        {
            _level++;
        }
    }
    #endregion
}