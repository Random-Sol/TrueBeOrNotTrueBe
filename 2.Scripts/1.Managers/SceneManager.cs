using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D; //아틀라스매니저쓸때 

public class SceneManager : MonoBehaviour
{
    [NonReorderable] //NonReorderable은 [Inspector 창]에서 배열 데이터의 순서를 변경할 수 없게 하는 속성
    Dictionary<string, SpriteAtlas> DicSpriteAtlas = new Dictionary<string, SpriteAtlas>();

    public Sprite GetSpriteAtlas(string Atlas, string Name)
    {
        if (DicSpriteAtlas.ContainsKey(Atlas))
            return DicSpriteAtlas[Atlas].GetSprite(Name);

        UnityEngine.Object obj = null;

        obj = Resources.Load("Atlas/" + Atlas);

        if (null == obj)
        {
            Debug.Log("Atlas load fail =" + Atlas);
            return null;
        }
        SpriteAtlas sa = obj as SpriteAtlas;
        if (null != sa)
        {
            DicSpriteAtlas.Add(Atlas, sa);

            return sa.GetSprite(Name);
        }
        return null;
    }
}
