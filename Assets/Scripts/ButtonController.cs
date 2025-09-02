using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    #region 変数
    [SerializeField] private GameObject _loadUI = default;
    [SerializeField] private Slider _slider = default;
    private AsyncOperation _async = default;
    private float _sliderValue = default;

    //定数
    private const float VALUE = 0.9f;
    #endregion

    #region メソッド  
    /// <summary>
    /// メインシーンをロード
    /// </summary>
    public void Continue()
    {
        StartCoroutine("LoadScene");
        _loadUI.SetActive(true);
    }

    /// <summary>
    /// ゲーム終了
    /// </summary>
	public void Exit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    /// <summary>
    /// ロード処理
    /// </summary>
    public IEnumerator LoadScene()
    {
        _async = SceneManager.LoadSceneAsync("Main");

        while (!_async.isDone)
        {
            _sliderValue = Mathf.Clamp01(_async.progress / VALUE);
            _slider.value = _sliderValue;
            yield return null;
        }
        _loadUI.SetActive(false);
    }
	#endregion
}