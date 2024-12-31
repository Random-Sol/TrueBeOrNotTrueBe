using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D; //아틀라스매니저쓸때 

public class SceneManager : MonoBehaviour
{
    [NonReorderable] //NonReorderable은 [Inspector 창]에서 배열 데이터의 순서를 변경할 수 없게 하는 속성
    Dictionary<string, SpriteAtlas> DicSpriteAtlas = new Dictionary<string, SpriteAtlas>();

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