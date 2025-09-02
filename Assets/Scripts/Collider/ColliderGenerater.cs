using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// コライダーの頂点リストから必要な要素のみを抽出するスクリプト
/// </summary>
public class ColliderGenerater
{
    #region 変数  
    [SerializeField] private List<Vector3> _verticsList;
    private List<Vector3> _xyAxisVerticsList = new List<Vector3>();
    private List<Vector3> _zxAxisVerticsList = new List<Vector3>();
    private List<Vector3> _zyAxisVerticsList = new List<Vector3>();
    private Vector2 _lineSegmentStartPoint = Vector2.zero;
    private Vector2 _lineSegmentEndPoint = Vector2.zero;
    private Vector2 _normalizedEndPoint = Vector2.zero;
    private Vector2 _farthestPoint = Vector2.zero;
    private CheckAxis _currentAxis = CheckAxis.AXIS_XY;
    private List<Vector3> _convexVerticesList = new List<Vector3>();

    //定数
    private const int LAST_LIST_GETTER = -1;
    #endregion

    #region メソッド  
    /// <summary>
    /// 現在処理している軸の判別用ステータス
    /// </summary>
    private enum CheckAxis
    {
        AXIS_XY, //XY軸を処理中
        AXIS_ZX, //ZX軸を処理中
        AXIS_ZY, //ZY軸を処理中
    }

    /// <summary>
    /// 必要な頂点をリストに格納する
    /// </summary>
    public int ExtractVertex(List<Vector3> ownerVerticsList)
    {
        _verticsList = new List<Vector3>(ownerVerticsList);

        if (_verticsList.Count != 0)
        {
            //頂点をX座標で並び変える
            _verticsList = _verticsList.OrderBy(value => value.x).ToList();

            //最遠点となる二点を新たなリストに格納し、もとのリストから削除
            _xyAxisVerticsList.Add(_verticsList[0]);
            _xyAxisVerticsList.Add(_verticsList[_verticsList.Count + LAST_LIST_GETTER]);
            _verticsList.RemoveAt(_verticsList.Count + LAST_LIST_GETTER);
            _verticsList.RemoveAt(0);

            //XY軸の最遠点を探索
            _currentAxis = CheckAxis.AXIS_XY;
            SearchLineSegment(_xyAxisVerticsList);
        }

        if (_verticsList.Count != 0)
        {
            //頂点をZ座標で並び変える
            _verticsList = _verticsList.OrderBy(value => value.z).ToList();

            //最遠点となる二点を新たなリストに格納し、もとのリストから削除
            _zxAxisVerticsList.Add(_verticsList[0]);
            _zxAxisVerticsList.Add(_verticsList[_verticsList.Count + LAST_LIST_GETTER]);
            _verticsList.RemoveAt(_verticsList.Count + LAST_LIST_GETTER);
            _verticsList.RemoveAt(0);

            //ZX軸の最遠点を探索
            _currentAxis = CheckAxis.AXIS_ZX;
            SearchLineSegment(_zxAxisVerticsList);
        }

        if (_verticsList.Count != 0)
        {
            //頂点をY座標で並び変える
            _verticsList = _verticsList.OrderBy(value => value.y).ToList();

            //最遠点となる二点を新たなリストに格納し、もとのリストから削除
            _zyAxisVerticsList.Add(_verticsList[0]);
            _zyAxisVerticsList.Add(_verticsList[_verticsList.Count + LAST_LIST_GETTER]);
            _verticsList.RemoveAt(_verticsList.Count + LAST_LIST_GETTER);
            if (_verticsList.Count != 0)
            {
                _verticsList.RemoveAt(0);
            }

            //ZY軸の最遠点を探索
            _currentAxis = CheckAxis.AXIS_ZY;
            SearchLineSegment(_zyAxisVerticsList);
        }

        //求めた頂点をリストに格納
        _convexVerticesList.AddRange(_xyAxisVerticsList);
        _convexVerticesList.AddRange(_zxAxisVerticsList);
        _convexVerticesList.AddRange(_zyAxisVerticsList);

        //リストの内容を一度HashSetに移し、値の重複をなくす
        HashSet<Vector3> hashList = new HashSet<Vector3>();
        foreach (Vector3 vct in _convexVerticesList)
        {
            hashList.Add(vct);
        }
        //改めて頂点をリストに格納
        _convexVerticesList.Clear();
        _convexVerticesList = hashList.ToList();

        //リストをDictionaryに登録
        return GameDirector.Instance.AddVertexDictionary(_convexVerticesList);
    }

    /// <summary>
    /// 最遠点を結ぶ線分を探し、別の処理メソッドに情報を渡す
    /// </summary>
    private void SearchLineSegment(List<Vector3> nowCheckList)
    {
        //最大探索回数指定カウンター
        int counter = 0;
        const int MAX_COUNTER = 500;
        const int END_POINT_SUPPORTER = 1;

        while (counter < MAX_COUNTER)
        {
            for (int i = 0; i < nowCheckList.Count - END_POINT_SUPPORTER; i++)
            {
                //線分の開始地点と終了地点をVector2に変換して取得
                switch (_currentAxis)
                {
                    case CheckAxis.AXIS_XY:
                        _lineSegmentStartPoint = new Vector2(_xyAxisVerticsList[i].x, _xyAxisVerticsList[i].y);
                        _lineSegmentEndPoint = new Vector2(_xyAxisVerticsList[i + END_POINT_SUPPORTER].x, _xyAxisVerticsList[i + END_POINT_SUPPORTER].y);
                        break;

                    case CheckAxis.AXIS_ZX:
                        _lineSegmentStartPoint = new Vector2(_zxAxisVerticsList[i].z, _zxAxisVerticsList[i].x);
                        _lineSegmentEndPoint = new Vector2(_zxAxisVerticsList[i + END_POINT_SUPPORTER].z, _zxAxisVerticsList[i + END_POINT_SUPPORTER].x);
                        break;

                    case CheckAxis.AXIS_ZY:
                        _lineSegmentStartPoint = new Vector2(_zyAxisVerticsList[i].z, _zyAxisVerticsList[i].y);
                        _lineSegmentEndPoint = new Vector2(_zyAxisVerticsList[i + END_POINT_SUPPORTER].z, _zyAxisVerticsList[i + END_POINT_SUPPORTER].y);
                        break;
                }
                _normalizedEndPoint = (_lineSegmentEndPoint - _lineSegmentStartPoint).normalized;

                //最遠点が存在する場合添え字をひとつ戻す
                if (DetectFarthestPoint(i))
                {
                    i--;
                }
            }
            counter++;
        }
    }

    /// <summary>
    /// 与えられた線分から最遠点を探索する処理
    /// </summary>
    private bool DetectFarthestPoint(int index)
    {
        //外積計算用の変数を初期化
        int farthestPointIndex = 0;
        float farhestDistance = 0;
        Vector2 targetVertics = Vector2.zero;
        float currentDistance = 0;

        const int INSERT_INDEX = 1;
        const int X_POINT = 0;
        const int Y_POINT = 0;
        const int Z_POINT = 0;

        for (int i = 0; i < _verticsList.Count; i++)
        {
            //最遠点計算用座標を算出
            switch (_currentAxis)
            {
                case CheckAxis.AXIS_XY:
                    targetVertics = new Vector2(_verticsList[i].x - _lineSegmentStartPoint.x,
                                        _verticsList[i].y - _lineSegmentStartPoint.y);
                    break;

                case CheckAxis.AXIS_ZX:
                    targetVertics = new Vector2(_verticsList[i].z - _lineSegmentStartPoint.x,
                                        _verticsList[i].x - _lineSegmentStartPoint.y);
                    break;

                case CheckAxis.AXIS_ZY:
                    targetVertics = new Vector2(_verticsList[i].z - _lineSegmentStartPoint.x,
                                        _verticsList[i].y - _lineSegmentStartPoint.y);
                    break;
            }

            if (VectorCross(_normalizedEndPoint, targetVertics) < 0)
            {
                //内積を利用して現在の最遠点と距離を比較する
                currentDistance = Vector2.Dot(_normalizedEndPoint, targetVertics);
                if (farhestDistance < currentDistance)
                {
                    //現在の最遠点を更新する
                    farhestDistance = currentDistance;
                    _farthestPoint = targetVertics;
                    farthestPointIndex = i;
                }
            }
        }

        //最遠点が見つからなかった場合失敗を返す
        if (farhestDistance == 0)
        {
            return false;
        }

        //最遠点をそれぞれの軸の最遠点リストに記入する
        switch (_currentAxis)
        {
            case CheckAxis.AXIS_XY:
                _xyAxisVerticsList.Insert(index + INSERT_INDEX, _verticsList[farthestPointIndex]);
                _verticsList.RemoveAt(farthestPointIndex);
                RemoveVerticsInTriangle(X_POINT, Y_POINT);
                break;

            case CheckAxis.AXIS_ZX:
                _zxAxisVerticsList.Insert(index + INSERT_INDEX, _verticsList[farthestPointIndex]);
                _verticsList.RemoveAt(farthestPointIndex);
                RemoveVerticsInTriangle(Z_POINT, X_POINT);
                break;

            case CheckAxis.AXIS_ZY:
                _zyAxisVerticsList.Insert(index + INSERT_INDEX, _verticsList[farthestPointIndex]);
                _verticsList.RemoveAt(farthestPointIndex);
                RemoveVerticsInTriangle(Z_POINT, Y_POINT);
                break;
        }

        return true;
    }

    /// <summary>
    /// 線分とその最遠点からなる三角形内部の頂点を最遠点候補から外す処理
    /// </summary>
    private void RemoveVerticsInTriangle(int xyzPointOne, int xyzPointTwo)
    {
        Vector2 targetVertics = Vector2.zero;
        Vector2 minusEndFarthest = Vector2.zero;
        Vector2 minusTargetEnd = Vector2.zero;
        Vector2 minusStartTarget = Vector2.zero;

        //三角形の各点と任意の点の外積をそれぞれ求め、全て負の数なら任意の点を三角形内部の点とする
        for (int i = 0; i < _verticsList.Count; i++)
        {
            targetVertics = new Vector2(_verticsList[i][xyzPointOne] - _lineSegmentStartPoint.x,
                                        _verticsList[i][xyzPointTwo] - _lineSegmentStartPoint.y);
            minusEndFarthest = _lineSegmentEndPoint - _farthestPoint;

            if (VectorCross(minusEndFarthest, targetVertics) < 0)
            {
                targetVertics = new Vector2(_verticsList[i][xyzPointOne] - _lineSegmentEndPoint.x,
                                        _verticsList[i][xyzPointTwo] - _lineSegmentEndPoint.y);
                minusTargetEnd = targetVertics - _lineSegmentEndPoint;

                if (VectorCross(minusTargetEnd, targetVertics) < 0)
                {
                    targetVertics = new Vector2(_verticsList[i][xyzPointOne] - _farthestPoint.x,
                                        _verticsList[i][xyzPointTwo] - _farthestPoint.y);
                    minusStartTarget = _lineSegmentStartPoint - targetVertics;

                    if (VectorCross(minusStartTarget, targetVertics) < 0)
                    {
                        _verticsList.RemoveAt(i);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Vector2の外積計算処理
    /// </summary>
    private float VectorCross(Vector2 vctOne, Vector2 vctTwo)
    {
        return vctOne.x * vctTwo.y - vctTwo.x * vctOne.y;
    }
    #endregion
}