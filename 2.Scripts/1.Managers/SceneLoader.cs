using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private UILoaddingWindow LoaddingWindow;

    [Header("Loading Settings")]
    [SerializeField] private float FakeLoadingMinTime = 2f;
    [SerializeField] private float additiveSceneWeight = 0.3f;

    private AsyncOperation MainSceneAsync;
    private AsyncOperation AdditiveSceneAsync;
    private string NextScene;
    private string AdditiveScene;
    private float StartTime;

	private void Awake()
	{
		DontDestroyOnLoad(this);
	}
	void Start()
    {
		NextScene = SceneLoadData.NextScene;
        AdditiveScene = SceneLoadData.AdditiveScene;
        StartCoroutine(LoadingProcess());
    }

    IEnumerator LoadingProcess()
    {
		StartTime = Time.realtimeSinceStartup;
		LoaddingWindow.Open();

		// 비동기로 메인 씬 로드
		AsyncOperation mainSceneAsync = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(NextScene);

		// 실시간 로드 진행률 표시 (옵션)
		while (!mainSceneAsync.isDone)
		{
			LoaddingWindow.SetBarRate(mainSceneAsync.progress);
			yield return null;
		}

		// 추가 씬 로드 (Additive)
		AsyncOperation additiveAsync = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(AdditiveScene, LoadSceneMode.Additive);

		while (!additiveAsync.isDone)
		{
			LoaddingWindow.SetBarRate(additiveAsync.progress);
			yield return null;
		}

		// 중요: 모든 씬 로드 후 한 프레임 더 기다려 초기화 완료 보장
		yield return null;

		// 씬이 완전히 로드되고 초기화된 후 포톤 초기화
		if (Shared.SharedPhotonMgr != null)
		{
			Shared.SharedPhotonMgr.InitSet();
		}
		else
		{
			Debug.LogError("SharedPhotonMgr is null!");
		}


		LoaddingWindow.Close();
		
		//StartTime = Time.realtimeSinceStartup;
		//LoaddingWindow.Open();

		//UnityEngine.SceneManagement.SceneManager.LoadScene(NextScene);
		//UnityEngine.SceneManagement.SceneManager.LoadScene(AdditiveScene, LoadSceneMode.Additive);
		//Shared.SharedPhotonMgr.InitSet();
		//LoaddingWindow.Close();
		//yield return null;

		/////

		//MainSceneAsync = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(NextScene);
		//MainSceneAsync.allowSceneActivation = false;

		//      if (!string.IsNullOrEmpty(AdditiveScene))
		//      {
		//	AdditiveSceneAsync = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(AdditiveScene, LoadSceneMode.Additive);
		//	AdditiveSceneAsync.allowSceneActivation = false;
		//      }

		//      while (!AllScenesLoaded())
		//      {
		//          UpdateProgressUI();
		//          yield return null;
		//      }

		//      float elapsed = Time.realtimeSinceStartup - StartTime;
		//      if (elapsed < FakeLoadingMinTime)
		//          yield return new WaitForSeconds(FakeLoadingMinTime - elapsed);

		//MainSceneAsync.allowSceneActivation = true;
		//      if (AdditiveSceneAsync != null)
		//	AdditiveSceneAsync.allowSceneActivation = true;


	}

    private bool AllScenesLoaded()
    {
        return MainSceneAsync.progress >= 0.9f && 
              (AdditiveSceneAsync == null || AdditiveSceneAsync.progress >= 0.9f);
    }

    private void UpdateProgressUI()
    {
        float mainProgress = Mathf.Clamp01(MainSceneAsync.progress / 0.9f);
        float additiveProgress = AdditiveSceneAsync != null ? Mathf.Clamp01(AdditiveSceneAsync.progress / 0.9f) * additiveSceneWeight : 0f;

        float totalProgress = Mathf.Clamp01(mainProgress + additiveProgress);
		LoaddingWindow.SetBarRate(totalProgress);
    }
}
