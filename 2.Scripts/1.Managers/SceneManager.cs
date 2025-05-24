using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D; //아틀라스매니저쓸때 

public class SceneManager : MonoBehaviour
{
    [NonReorderable] //NonReorderable은 [Inspector 창]에서 배열 데이터의 순서를 변경할 수 없게 하는 속성
    Dictionary<string, SpriteAtlas> DicSpriteAtlas = new Dictionary<string, SpriteAtlas>();
    AsyncOperation AOper;
    AsyncOperation MapOp;

    string NextScene { get; set; }
    string AdditiveScene { get; set; }

	bool IsFirst = true;

    public eINGAMESTATE CurrentScene{ get; set;}

    void Awake()
    {
        if (Shared.SceneManager == null)
            Shared.SceneManager = this;
        DontDestroyOnLoad(this);
    }

    public Sprite GetSpriteAtlas(string _Atlas, string _Name)
    {
        if (!DicSpriteAtlas.ContainsKey(_Atlas))  // 아틀라스가 이미 로드되어 있는지 확인
        {
            LoadAtlas(_Atlas);
        }

        if (DicSpriteAtlas.ContainsKey(_Atlas))
        {
            Sprite sprite = DicSpriteAtlas[_Atlas].GetSprite(_Name);
            if (sprite == null)
            {
                Debug.LogError("Sprite not found: Atlas = " + _Atlas + " Sprite =" + _Name);
            }
            return sprite;
        }

        return null;
    }

    private void LoadAtlas(string _Atlas)
    {
        SpriteAtlas atlas = Resources.Load<SpriteAtlas>($"Atlas/{_Atlas}");
        if (atlas != null)
        {
            DicSpriteAtlas.Add(_Atlas, atlas);
        }
        else
        {
            Debug.LogError("Failed to load atlas : " + _Atlas);
        }
    }

    public void StartLobbyScene()
    {
        //SceneManager.LoadScene("TitleScene"); // 이렇게 쓰는경우는 진짜진짜 간단한 경우
        //SceneManager.LoadSceneAsync("TitleScene");
        //_aOper = SceneManager.LoadSceneAsync("TitleScene"); // 계속해서 확인해줘야 하기때문에 업데이트에서 확인해줘야 한다.
        //StartCoroutine(LoaddingScene("TitleScene"));
    }

    public void StartIngameScene(int selectStageNum)
    {
        CurrentScene = eINGAMESTATE.eINGAMESTATE_INITIALIZE;
		//      NextScene = "IngameScene";
		//      AdditiveScene = string.Format("Map" + selectStageNum);

		//StartCoroutine(LoaddingScene("IngameScene", selectStageNum)); // 스타트 코루틴은 나간다음 다음 프레임에서 다시 나간곳으로 들어와서 실행한다. 끝까지 가야지만 없어진다. IEnumerator - yield return
		//
		StartGame(1);
    }

	public void StartGame(int selectStageNum)
	{
		SceneLoadData.NextScene = "IngameScene";
		SceneLoadData.AdditiveScene = string.Format("Map" + selectStageNum);
		UnityEngine.SceneManagement.SceneManager.LoadScene("LoaddingScene");
	}

	//  IEnumerator LoaddingScene(string sceneName, int stage = 0)
	//  {
	//      UILoaddingWindow wnd = Shared.SharedUIManager.Get<UILoaddingWindow>(eINGAMEUINAME.eINGAMEUINAME_UILOADDINGWINDOW);
	//      wnd.Open();
	//UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("LoaddingScene");
	//      AOper = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);


	//if (sceneName == "IngameScene")
	//	MapOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Map1", LoadSceneMode.Additive);


	//// 진행률 계산
	//float mainProgress = 0f;
	//float additiveProgress = 0f;

	//      if (MapOp == null)
	//      {
	//	while (!AOper.isDone )
	//	{
	//		mainProgress = Mathf.Clamp01(AOper.progress / 1f);
	//		wnd.SetBarRate(mainProgress);
	//		yield return null;
	//	}
	//}
	//      else
	//      {
	//          while (!AOper.isDone || !MapOp.isDone)
	//          {
	//              mainProgress = Mathf.Clamp01(AOper.progress / 0.5f);

	//              additiveProgress = Mathf.Clamp01(MapOp.progress / 0.5f);

	//              float totalProgress = mainProgress + additiveProgress;
	//              wnd.SetBarRate(totalProgress);

	//              yield return null;
	//          }
	//      }

	//yield return new WaitForSeconds(1);
	//      wnd.SetBarRate(AOper.progress);
	//      yield return new WaitForSeconds(1);

	//      if (CurrentScene == eINGAMESTATE.eINGAMESTATE_INITIALIZE)
	//      {
	//          //SoundManager._instance.PlayBGM(BGMClipName.GamePlay);
	//          TableStageInfo.Info info = Shared.SharedTableManager.StageInfo.Get(1); 

	//          yield return StartCoroutine(Shared.SharedIngameManager.InitializeGame(info.Index));
	//          if (info.Index == 0)
	//          {
	//              Debug.Log("Stage Number가 Stage정보에 없습니다. 확인하세요!![1]");
	//          }
	//          else
	//          {
	//              while (!Shared.SharedIngameManager.IsInit)
	//                  yield return null;
	//              Shared.SharedIngameManager.MapExamineCamera();
	//          }
	//          yield return new WaitForSeconds(0.5f);
	//      }
	//      else
	//      {
	//          //SoundManager._instance.PlayBGM(BGMClipName.TitleIntro);
	//          //TitleSceneManager._instance.Initialize();
	//          yield return new WaitForSeconds(0.5f); // 대기하게 만들 수 있느 코드
	//      }
	//      wnd.Close();

	//      if (IsFirst)
	//      {
	//          IsFirst = false; // 첫번째 로딩때는 로딩창이 안뜨게 만들기 위한 작업
	//      }

	//      yield return null;
	//  }

	//public void UnloadAtlas(string _AtlasName) // 메모리 관리를 위한 아틀라스 언로드
	//{
	//    if (DicSpriteAtlas.ContainsKey(_AtlasName))
	//    {
	//        DicSpriteAtlas.Remove(_AtlasName);
	//        Resources.UnloadUnusedAssets();
	//    }
	//}
}
// 아틀라스에서 스프라이트 가져오기
//Sprite sprite = Shared.ShardSceneManager.GetSpriteAtlas("UIAtlas", "ButtonSprite");
//if (sprite != null)
//{
//    image.sprite = sprite;
//}
//    public Sprite GetSpriteAtlas(string _Atlas, string _Name)
//{
//    if (DicSpriteAtlas.ContainsKey(_Atlas)) // 아틀라스가 이미 로드되어 있는지 확인
//        return DicSpriteAtlas[_Atlas].GetSprite(_Name);

//    UnityEngine.Object obj = null;

//    obj = Resources.Load("Atlas/" + _Atlas);

//    if (null == obj)
//    {
//        Debug.Log("Atlas load fail =" + _Atlas);
//        return null;
//    }
//    SpriteAtlas sa = obj as SpriteAtlas;
//    if (null != sa)
//    {
//        DicSpriteAtlas.Add(_Atlas, sa);

//        return sa.GetSprite(_Name);
//    }
//    return null;
//}