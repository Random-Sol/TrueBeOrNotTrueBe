using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICoolDown : MonoBehaviour
{
    [SerializeField] GameObject HideImg;
    [SerializeField] GameObject HideCircle;
    [SerializeField] eButton ButtonType;
    private float HideImgFill;
    private float HideCircleFill;
    private bool IsUseSkill = false;
    private float CoolTime = 0;
    private float StarTime = 0;

    public bool IsCoolDown { get { return IsUseSkill; } }

	void Start()
    {
        HideImgFill = HideImg.GetComponent<Image>().fillAmount;
        HideCircleFill = HideCircle.GetComponent<Image>().fillAmount;
        CoolTime = SetCoolDown(ButtonType);
        StarTime = CoolTime;
        HideImg.SetActive(false);
        HideCircle.SetActive(false);
    }

    public void StartCoolTime()
    {
        HideImg.SetActive(true);
        HideCircle.SetActive(true);
        IsUseSkill = true;
        Debug.Log(CoolTime);
        StartCoroutine(SkillTimeChk());
    }

    IEnumerator SkillTimeChk()
    {
        while (IsUseSkill)
        {
            StarTime -= Time.deltaTime;

            if (StarTime < 0)
            {
                StarTime = CoolTime;
                IsUseSkill = false;
                HideImg.SetActive(false);
                HideCircle.SetActive(false);
            }

            float time = StarTime / CoolTime;
            HideImgFill = time;
            HideCircleFill = time;

            HideImg.GetComponent<Image>().fillAmount = HideImgFill;
            HideCircle.GetComponent<Image>().fillAmount = HideCircleFill;

            yield return null;
        }
    }

    private float SetCoolDown(eButton _ButtonType)
    {
        float CoolDwon = 0f;
        switch(_ButtonType)
        {
            case eButton.AttackButton:
                CoolDwon = (float)(Shared.SharedTableManager.WeaponItemInfo.Get((int)(Shared.SharedIngameManager.PlayerWeaponManager.NowWeaPonType)).AttCoolDown);
                break;
            case eButton.Skill1Button:
                CoolDwon = (float)(Shared.SharedTableManager.WeaponItemInfo.Get((int)(Shared.SharedIngameManager.PlayerWeaponManager.NowWeaPonType)).SkillCoolDown);
                break;
            case eButton.JumpButton:
                CoolDwon = 2f;
                break;
            case eButton.RunButton:
                CoolDwon = 2f;
                break;
            case eButton.PotionButton:
                CoolDwon = 5f;
                break;
        }

        return CoolDwon;
    }
}
