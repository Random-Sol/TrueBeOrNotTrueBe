using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICharInfoWindow : MonoBehaviour
{
    [SerializeField] Text PlayerNameText;
    [SerializeField] Slider EXPRate;
    [SerializeField] Text LevelText;
    [SerializeField] Text LevelPercentText;
    [SerializeField] Text ATTValue;
    [SerializeField] Text DEFValue;
    [SerializeField] Text RangeValue;
    [SerializeField] Text HPValue;
    [SerializeField] Image WeaponImage;

    private Player PlayerObj;
    
    private void Start()
    {
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
    }
    public void Open()
    {
        if (PlayerObj == null) 
        { PlayerObj = Shared.SharedIngameManager.PlayerObj;}
        gameObject.SetActive(true);
        PlayerNameText.text = PlayerObj.MyName;
        EXPRate.value = PlayerObj.XpRate;
        LevelText.text = PlayerObj.GetLevle();
        LevelPercentText.text = string.Format( PlayerObj.GetNowExp() + " / " + PlayerObj.GetTotalExp() + " (  {0:F2} %)", PlayerObj.XpRate * 100  );
        ATTValue.text = string.Format(PlayerObj.GetATTValue() + " + "  + Shared.SharedIngameManager.AIPlayerObj.WeaponDamage);
        DEFValue.text = PlayerObj.GetDEFValue();
        RangeValue.text = PlayerObj.GetRangeValue();
        HPValue.text = PlayerObj.GetHPValue();
        WeaponImage.sprite = 
        Shared.SharedSceneManager.GetSpriteAtlas("ItemAtlas", Shared.SharedTableManager.ItemInfo.Get((int)Shared.SharedIngameManager.PlayerWeaponManager.NowWeaPonType).IconName);
    }


    public void Close ()
    {
        gameObject.SetActive(false);
    }
}
