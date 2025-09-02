using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;

[CustomEditor(typeof(ColliderOwner))]
public class VerticsSetter : Editor
{
    #region 変数  
    private static ColliderOwner _colliderInstance = null;
    private const int REMOVE_POINTER = -1;
    [SerializeField] private List<Vector3> _coppyList = new List<Vector3>();
    private Vector3 _nowPos = default;
    #endregion

    #region メソッド  
    private void OnEnable()
    {
        _colliderInstance = target as ColliderOwner;
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    /// <summary>
    /// コライダーの頂点をシーンビュー上で編集するエディタ拡張
    /// </summary>
    public void OnSceneGUI(SceneView scene)
    {
        _coppyList = _colliderInstance.VerticsList;
        //頂点リストに要素を追加するボタン
        Handles.BeginGUI();
        if (GUILayout.Button("Add",GUILayout.Width(120)))
        {
            Undo.RecordObject(this, "Add");
            _coppyList.Add(Vector3.zero);
            EditorUtility.SetDirty(_colliderInstance);
        }
        Handles.EndGUI();

        //頂点リストから選択している要素を削除するボタン
        Handles.BeginGUI();
        if (GUILayout.Button("Delete", GUILayout.Width(120)) && _coppyList.Count != 0)
        {
            Undo.RecordObject(this, "Delete");
            _coppyList.RemoveAt(_coppyList.Count + REMOVE_POINTER);
            EditorUtility.SetDirty(_colliderInstance);
        }
        Handles.EndGUI();

        //リストの座標を変更する処理
        for(int i = 0; i < _coppyList.Count; i++)
        {
            _nowPos = _coppyList[i];

            //リストを保持しているオブジェクトとの相対座標を変更している
            EditorGUI.BeginChangeCheck();
            _nowPos = Handles.PositionHandle(_nowPos + _colliderInstance.transform.position, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(this, "Move");
                _coppyList[i] = _nowPos - _colliderInstance.transform.position;
                EditorUtility.SetDirty(_colliderInstance);
            }
        }
    }
    #endregion
}