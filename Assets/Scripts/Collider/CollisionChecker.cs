using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 主コライダーとターゲットコライダーが衝突しているかの判定スクリプト
/// </summary>
public class CollisionChecker
{
    #region 変数
    //サポート写像探索用変数
    private ColliderOwner _thisOwner = default;
    private Transform _thisTransform = default;
    private Transform _targetTransform = default;
    private List<Vector3> _thisVerticesList = default;
    private List<Vector3> _targetVerticesList = default;
    private Vector3 _searchDirection = default;
    private Vector3 _distanceTargetToThis = default;

    //回転行列指定定数
    private const int COLUMN_FOWARD_ROTATE = 2;

    //最大探索数定数
    private const int MAX_COUNT = 30;
    
    //内外判定に移行するために最低限必要なサポート写像数指定定数
    private const int NEED_SIMPLEX_COUNT = 4;

    //内外判定時に使用する直近の4点の指定定数
    private const int FIRST_VECTOR_SELECTOR = 3;
    private const int SUPPORT_MINUS_ONE = 1;
    private const int SUPPORT_MINUS_TWO = 2;
    private const int SUPPORT_MINUS_THREE = 3;

    //現在のサポート写像の数の比較定数
    private const int SUPPORT_COUNT_ONE = 1;
    private const int SUPPORT_COUNT_TWO = 2;
    private const int SUPPORT_COUNT_THREE = 3;
    #endregion

    #region メソッド
    /// <summary>
    /// 2つのオブジェクト（this,target）の頂点リストから凸包体の衝突判定を行う
    /// </summary>
    public bool CheckCollision(int thisKey,int targetKey)
    {
        //頂点リストとオブジェクトの情報取得し、最初のサポート写像探索方向を決定
        _thisOwner = GameDirector.Instance.FindOwnerDictionary(thisKey);
        _thisTransform = _thisOwner.transform;
        _targetTransform = GameDirector.Instance.FindOwnerDictionary(targetKey).transform;
        _thisVerticesList = new List<Vector3>(GameDirector.Instance.FindVertexDictionary(thisKey));
        _targetVerticesList = new List<Vector3>(GameDirector.Instance.FindVertexDictionary(targetKey));
        _distanceTargetToThis = _thisTransform.position - _targetTransform.position;

        //回転量取得用4*4行列取得
        Matrix4x4 thisMatrix = new Matrix4x4();
        Matrix4x4 targetMatrix = new Matrix4x4();
        thisMatrix.SetTRS(_thisTransform.position, _thisTransform.rotation, _thisTransform.localScale);
        targetMatrix.SetTRS(_targetTransform.position, _targetTransform.rotation, _targetTransform.localScale);

        //各頂点に移動と回転を適用
        Quaternion thisRotate = Quaternion.FromToRotation(Vector3.forward, thisMatrix.GetColumn(COLUMN_FOWARD_ROTATE));
        Quaternion targetRotate = Quaternion.FromToRotation(Vector3.forward, thisMatrix.GetColumn(COLUMN_FOWARD_ROTATE));
        for(int i = 0; i < _thisVerticesList.Count; i++)
        {
            _thisVerticesList[i] += _thisTransform.position;
            _thisVerticesList[i] = thisRotate * _thisVerticesList[i];
        }
        for (int i = 0; i < _targetVerticesList.Count; i++)
        {
            _targetVerticesList[i] += _targetTransform.position;
            _targetVerticesList[i] = targetRotate * _targetVerticesList[i];
        }

        //サポート写像探索用変数宣言
        int counter = 0;
        List<Vector3> minkowskiDiff = new List<Vector3>();
        List<Vector3> thisSupportPoint = new List<Vector3>();
        List<Vector3> targetSupportPoint = new List<Vector3>();
        float maxDot = default;
        float currentDot = default;
        int thisSupportIndex = default;
        int targetSupportIndex = default;
        int vectorSelector = FIRST_VECTOR_SELECTOR;
        _searchDirection = _distanceTargetToThis;

        //サポート写像探索
        while(counter < MAX_COUNT)
        {
            //探索方向ベクトルにあるthisオブジェクトの最遠点を求める
            maxDot = float.MinValue;
            thisSupportIndex = 0;
            for(int i = 0; i < _thisVerticesList.Count; i++)
            {
                currentDot = Vector3.Dot(_thisVerticesList[i], _searchDirection);
                if(currentDot > maxDot)
                {
                    maxDot = currentDot;
                    thisSupportIndex = i;
                }
            }
            thisSupportPoint.Add(_thisVerticesList[thisSupportIndex]);

            //探索方向の逆ベクトルにあるtargetオブジェクトの最遠点を求める
            maxDot = float.MinValue;
            targetSupportIndex = 0;
            for (int i = 0; i < _targetVerticesList.Count; i++)
            {
                currentDot = Vector3.Dot(_targetVerticesList[i], -_searchDirection);
                if (currentDot > maxDot)
                {
                    maxDot = currentDot;
                    targetSupportIndex = i;
                }
            }
            targetSupportPoint.Add(_targetVerticesList[targetSupportIndex]);

            //thisオブジェクトのサポート写像とtargetオブジェクトのサポート写像からミンコフスキー差のサポート写像を求める
            minkowskiDiff.Add(_thisVerticesList[thisSupportIndex] - _targetVerticesList[targetSupportIndex]);

            //サポート写像が単体作成に必要な量求められたら原点がミンコフスキー差の内外どちらにあるかを判定する
            if(minkowskiDiff.Count >= NEED_SIMPLEX_COUNT)
            {
                //直近4つのサポート写像が重複しているなら非衝突を返す
                if(minkowskiDiff[vectorSelector] == minkowskiDiff[vectorSelector - SUPPORT_MINUS_ONE] ||
                    minkowskiDiff[vectorSelector] == minkowskiDiff[vectorSelector - SUPPORT_MINUS_TWO] ||
                    minkowskiDiff[vectorSelector] == minkowskiDiff[vectorSelector - SUPPORT_MINUS_THREE])
                {
                    return false;
                }

                int minusThree = vectorSelector - SUPPORT_MINUS_THREE;
                int minusTwo = vectorSelector - SUPPORT_MINUS_TWO;
                int minusOne = vectorSelector - SUPPORT_MINUS_ONE;

                //原点がミンコフスキー差の内外どちらにあるかを判定する
                if(JudgeOriginInside(minkowskiDiff[minusThree],minkowskiDiff[minusTwo],minkowskiDiff[minusOne],minkowskiDiff[vectorSelector]) &&
                    JudgeOriginInside(minkowskiDiff[vectorSelector],minkowskiDiff[minusThree],minkowskiDiff[minusTwo],minkowskiDiff[minusOne]) &&
                    JudgeOriginInside(minkowskiDiff[minusOne],minkowskiDiff[vectorSelector],minkowskiDiff[minusThree],minkowskiDiff[minusTwo]) &&
                    JudgeOriginInside(minkowskiDiff[minusTwo], minkowskiDiff[minusOne], minkowskiDiff[vectorSelector], minkowskiDiff[minusThree]))
                {
                    //接触している場合Trueを返す
                    return true;
                }

                //原点が外側にある場合次の判定に向けて値を更新する
                vectorSelector++;
            }

            //現在のサポート写像の量に応じて次の探索方向を変更する
            if(minkowskiDiff.Count == SUPPORT_COUNT_ONE)
            {
                //現在のサポート写像が1つの場合、次の探索方向にtargetのサポート写像からthisのサポート写像に向けたベクトルを設定する
                _searchDirection = targetSupportPoint[0] - thisSupportPoint[0];
            }
            else if(minkowskiDiff.Count == SUPPORT_COUNT_TWO)
            {
                //現在のサポート写像が2つの場合、次の探索方向に1つ目と2つ目のサポート写像を結ぶ線分へ原点から下とされた垂線の逆ベクトルを設定する
                Vector3 line = minkowskiDiff[SUPPORT_COUNT_ONE] - minkowskiDiff[0];
                _searchDirection = -(Vector3.Dot(line, -minkowskiDiff[0]) / line.sqrMagnitude * line + minkowskiDiff[0]);
            }
            else if(minkowskiDiff.Count >= SUPPORT_COUNT_THREE)
            {
                //現在のサポート写像が3以上つの場合、次の探索方向に直近3つのサポート写像で作られた平面の法線ベクトルを設定する
                int lastPoint = minkowskiDiff.Count - SUPPORT_MINUS_ONE;
                Vector3 normalLine = Vector3.Cross(minkowskiDiff[lastPoint - SUPPORT_MINUS_TWO] - minkowskiDiff[lastPoint], 
                            minkowskiDiff[lastPoint - SUPPORT_MINUS_ONE] - minkowskiDiff[lastPoint]);
                //原点の内外判定の際のため、法線が原点を向くように補正する
                if(Vector3.Dot(normalLine,-minkowskiDiff[lastPoint]) < 0)
                {
                    normalLine = -normalLine;
                }
                _searchDirection = normalLine;
            }

            counter++;
        }
        return false;
    }

    /// <summary>
    /// 原点の内外判定を行うメソッド
    /// </summary>
    private bool JudgeOriginInside(Vector3 vZero,Vector3 vOne,Vector3 vTwo,Vector3 vThree)
    {
        Vector3 normalLine = Vector3.Cross(vOne - vZero, vTwo - vZero);

        //法線との内積から原点の内外を判定する
        if(Vector3.Dot(-vZero,normalLine) >= 0 && 0 >= Vector3.Dot(vThree - vZero, normalLine))
        {
            return false;
        }
        else if(0 >=Vector3.Dot(-vZero,normalLine) && Vector3.Dot(vThree - vZero,normalLine) >= 0)
        {
            return false;
        }

        return true;
    }
    #endregion
}