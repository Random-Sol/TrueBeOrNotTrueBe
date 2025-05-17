using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("BGM")]
    [SerializeField] AudioSource BgmPlayer;
	[Header("SFX")]
	[SerializeField] AudioSource SfxPlayer;

	private bool IsBGMMute;
	private bool IsSFXMute;

	void Awake()
    {
        if (Shared.SoundManager == null)
            Shared.SoundManager = this;
        DontDestroyOnLoad(gameObject);

    }

    void Start()
    {
        initManager();
		IsBGMMute = false;
		IsSFXMute = false;
	}

    public void initManager()
    {
        BgmPlayer = gameObject.AddComponent<AudioSource>();
        SfxPlayer = gameObject.AddComponent<AudioSource>();
    }

    public void PlayBGM(eBGMCLIPNAME name, float volue = 1, bool loop = true)
    {
        AudioClip clip = Shared.SharedResPoolManager.GetBGMClipFromName(name);
        if (clip != null)
        {
            BgmPlayer.clip = clip;
            BgmPlayer.volume = volue;
            BgmPlayer.loop = loop;

            BgmPlayer.Play();
        }
    }

    public void PlaySFX(eSFXCCLIPNAME name, float volue = 1, bool loop = false)
    {
        AudioClip clip = Shared.SharedResPoolManager.GetSFXClipFromName(name);
        if (clip != null)
        {

            SfxPlayer.volume = volue;
            SfxPlayer.loop = loop;

            //_sfxPlayer.Play();
            SfxPlayer.PlayOneShot(clip);
        }
    }

    //public
}
