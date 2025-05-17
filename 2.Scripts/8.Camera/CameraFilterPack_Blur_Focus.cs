using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu ("Camera  Filter Pack/Blur/Focus")]
public class CameraFilterPack_Blur_Focus : MonoBehaviour
{
    #region Variables
    public Shader SCShader;
    private float TimeX = 1.0f;
    private Material SCMaterial;
    [Range(-1, 1)]
    public float CenterX = 0f;
    [Range(-1, 1)]
    public float CenterY = 0f;
    [Range(0, 10)]
    public float Size = 0f;
    [Range(0.12f, 64)]
    public float Eyes = 2f;

    public static float ChangeCenterX;
    public static float ChangeCenterY;
    public static float ChangeSize;
    public static float ChangeEyes;

    ////
    //private float initialBlurTime = 2f; // 2초 동안 블러 효과가 감소
    //private float initialEyesValue = 0.12f; // 초기 블러 강도
    //private float targetEyesValue = 64f; // 최종 명확도

    //private float elapsedTime = 0f;
    ////

    Transform MyPlayer2DPos;
    #endregion

    #region Properties
    Material material
    {
        get
        {
            if(SCMaterial == null)
            {
                SCMaterial = new Material(SCShader);
                SCMaterial.hideFlags = HideFlags.HideAndDontSave;
            }
            return SCMaterial;
        }
    }
    #endregion

    private void Awake()
    {
        //MyPlayer2DPos = Shared.Zone.transform;

        ChangeCenterX = CenterX;
        ChangeCenterY = CenterY;
        ChangeSize = Size;
        ChangeEyes = Eyes;
        SCShader = Shader.Find("CameraFilterPack/Blur_Focus");

        //if (!SystemInfo.supportsImageEffects)
        //{
        //    enabled = false;
        //    return;
        //}
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (SCShader != null)
        {
            TimeX += Time.deltaTime;

            if (TimeX > 100)
                TimeX = 0;

            material.SetFloat("_TimeX", TimeX);
            material.SetFloat("_CenterX", CenterX);
            material.SetFloat("_CenterY", CenterY);

            float result = Mathf.Round(Size / 0.2f) * 0.2f;

            material.SetFloat("Size", result);
            material.SetFloat("Circle", Eyes);
            material.SetVector("_ScreenResolution", new Vector2(Screen.width, Screen.height));

            Graphics.Blit(source, destination, material);
        }
        else
        {
            Graphics.Blit(source, destination);
        }
    }

    private void DieUpdate()
    {
        CenterX = 0f;
        CenterY = 0f;
        Size = ChangeSize;
        Eyes = ChangeEyes;
    }

    private void Update()
    {
        if(Shared.SharedIngameManager.CurrentState == DefineEnums.eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            if (Shared.SharedIngameManager.PlayerObj.IsDead)
            {
                DieUpdate();
                return;
            }

            CenterX = 0f;
            CenterY = 0f;
            Size = ChangeSize;
            Eyes = ChangeEyes;
            // 게임 시작 후 2초 동안 블러 효과 감소
            //if (elapsedTime < initialBlurTime)
            //{
            //    elapsedTime += Time.deltaTime;
            //    Eyes = Mathf.Lerp(initialEyesValue, targetEyesValue, elapsedTime / initialBlurTime);
            //}
            //else
            //{
            //    // 2초 후에는 최종 명확도로 설정
            //    Eyes = targetEyesValue;
            //}

            CenterX = 0f;
            CenterY = 0f;
            Size = ChangeSize;
            Eyes = Mathf.Clamp(Eyes, 0.12f, 64f); // Eyes 값을 범위 내로 유지


#if UNITY_EDITOR
            if (Application.isPlaying != true)
            {
                SCShader = Shader.Find("CameraFilterPack/Blur_Focus");
            }
#endif
        }
    }

    private void OnDisable()
    {
        if(SCMaterial)
        {
            DestroyImmediate(SCMaterial);
        }
    }
}
