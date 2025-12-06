using System;
using UnityEngine;

// Token: 0x020008E4 RID: 2276
public class CameraFade : MonoBehaviour
{
	// Token: 0x17000854 RID: 2132
	// (get) Token: 0x06004018 RID: 16408 RVA: 0x00113D70 File Offset: 0x00111F70
	private static CameraFade instance
	{
		get
		{
			if (CameraFade.mInstance == null)
			{
				CameraFade.mInstance = (UnityEngine.Object.FindObjectOfType(typeof(CameraFade)) as CameraFade);
				if (CameraFade.mInstance == null)
				{
					CameraFade.mInstance = new GameObject("CameraFade").AddComponent<CameraFade>();
				}
			}
			return CameraFade.mInstance;
		}
	}

	// Token: 0x06004019 RID: 16409 RVA: 0x00113DD0 File Offset: 0x00111FD0
	private void Awake()
	{
		if (CameraFade.mInstance == null)
		{
			CameraFade.mInstance = this;
			CameraFade.instance.init();
		}
	}

	// Token: 0x0600401A RID: 16410 RVA: 0x00113E00 File Offset: 0x00112000
	public void init()
	{
		CameraFade.instance.m_FadeTexture = new Texture2D(1, 1);
		CameraFade.instance.m_BackgroundStyle.normal.background = CameraFade.instance.m_FadeTexture;
	}

	// Token: 0x0600401B RID: 16411 RVA: 0x00113E34 File Offset: 0x00112034
	private void OnGUI()
	{
		if (Time.time > CameraFade.instance.m_FadeDelay && CameraFade.instance.m_CurrentScreenOverlayColor != CameraFade.instance.m_TargetScreenOverlayColor)
		{
			if (Mathf.Abs(CameraFade.instance.m_CurrentScreenOverlayColor.a - CameraFade.instance.m_TargetScreenOverlayColor.a) < Mathf.Abs(CameraFade.instance.m_DeltaColor.a) * Time.deltaTime)
			{
				CameraFade.instance.m_CurrentScreenOverlayColor = CameraFade.instance.m_TargetScreenOverlayColor;
				CameraFade.SetScreenOverlayColor(CameraFade.instance.m_CurrentScreenOverlayColor);
				CameraFade.instance.m_DeltaColor = new Color(0f, 0f, 0f, 0f);
				if (CameraFade.instance.m_OnFadeFinish != null)
				{
					CameraFade.instance.m_OnFadeFinish();
				}
			}
			else
			{
				CameraFade.SetScreenOverlayColor(CameraFade.instance.m_CurrentScreenOverlayColor + CameraFade.instance.m_DeltaColor * Time.deltaTime);
			}
		}
		if (this.m_CurrentScreenOverlayColor.a > 0f)
		{
			GUI.depth = CameraFade.instance.m_FadeGUIDepth;
			GUI.Label(new Rect(-10f, -10f, (float)(Screen.width + 10), (float)(Screen.height + 10)), CameraFade.instance.m_FadeTexture, CameraFade.instance.m_BackgroundStyle);
		}
	}

	// Token: 0x0600401C RID: 16412 RVA: 0x00113FA8 File Offset: 0x001121A8
	private static void SetScreenOverlayColor(Color newScreenOverlayColor)
	{
		CameraFade.instance.m_CurrentScreenOverlayColor = newScreenOverlayColor;
		CameraFade.instance.m_FadeTexture.SetPixel(0, 0, CameraFade.instance.m_CurrentScreenOverlayColor);
		CameraFade.instance.m_FadeTexture.Apply();
	}

	// Token: 0x0600401D RID: 16413 RVA: 0x00113FE0 File Offset: 0x001121E0
	public static void StartAlphaFade(Color newScreenOverlayColor, bool isFadeIn, float fadeDuration)
	{
		if (fadeDuration <= 0f)
		{
			CameraFade.SetScreenOverlayColor(newScreenOverlayColor);
		}
		else
		{
			if (isFadeIn)
			{
				CameraFade.instance.m_TargetScreenOverlayColor = new Color(newScreenOverlayColor.r, newScreenOverlayColor.g, newScreenOverlayColor.b, 0f);
				CameraFade.SetScreenOverlayColor(newScreenOverlayColor);
			}
			else
			{
				CameraFade.instance.m_TargetScreenOverlayColor = newScreenOverlayColor;
				CameraFade.SetScreenOverlayColor(new Color(newScreenOverlayColor.r, newScreenOverlayColor.g, newScreenOverlayColor.b, 0f));
			}
			CameraFade.instance.m_DeltaColor = (CameraFade.instance.m_TargetScreenOverlayColor - CameraFade.instance.m_CurrentScreenOverlayColor) / fadeDuration;
		}
	}

	// Token: 0x0600401E RID: 16414 RVA: 0x00114098 File Offset: 0x00112298
	public static void StartAlphaFade(Color newScreenOverlayColor, bool isFadeIn, float fadeDuration, float fadeDelay)
	{
		if (fadeDuration <= 0f)
		{
			CameraFade.SetScreenOverlayColor(newScreenOverlayColor);
		}
		else
		{
			CameraFade.instance.m_FadeDelay = Time.time + fadeDelay;
			if (isFadeIn)
			{
				CameraFade.instance.m_TargetScreenOverlayColor = new Color(newScreenOverlayColor.r, newScreenOverlayColor.g, newScreenOverlayColor.b, 0f);
				CameraFade.SetScreenOverlayColor(newScreenOverlayColor);
			}
			else
			{
				CameraFade.instance.m_TargetScreenOverlayColor = newScreenOverlayColor;
				CameraFade.SetScreenOverlayColor(new Color(newScreenOverlayColor.r, newScreenOverlayColor.g, newScreenOverlayColor.b, 0f));
			}
			CameraFade.instance.m_DeltaColor = (CameraFade.instance.m_TargetScreenOverlayColor - CameraFade.instance.m_CurrentScreenOverlayColor) / fadeDuration;
		}
	}

	// Token: 0x0600401F RID: 16415 RVA: 0x00114160 File Offset: 0x00112360
	public static void StartAlphaFade(Color newScreenOverlayColor, bool isFadeIn, float fadeDuration, float fadeDelay, Action OnFadeFinish)
	{
		if (fadeDuration <= 0f)
		{
			CameraFade.SetScreenOverlayColor(newScreenOverlayColor);
		}
		else
		{
			CameraFade.instance.m_OnFadeFinish = OnFadeFinish;
			CameraFade.instance.m_FadeDelay = Time.time + fadeDelay;
			if (isFadeIn)
			{
				CameraFade.instance.m_TargetScreenOverlayColor = new Color(newScreenOverlayColor.r, newScreenOverlayColor.g, newScreenOverlayColor.b, 0f);
				CameraFade.SetScreenOverlayColor(newScreenOverlayColor);
			}
			else
			{
				CameraFade.instance.m_TargetScreenOverlayColor = newScreenOverlayColor;
				CameraFade.SetScreenOverlayColor(new Color(newScreenOverlayColor.r, newScreenOverlayColor.g, newScreenOverlayColor.b, 0f));
			}
			CameraFade.instance.m_DeltaColor = (CameraFade.instance.m_TargetScreenOverlayColor - CameraFade.instance.m_CurrentScreenOverlayColor) / fadeDuration;
		}
	}

	// Token: 0x06004020 RID: 16416 RVA: 0x00114234 File Offset: 0x00112434
	private void Die()
	{
		CameraFade.mInstance = null;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06004021 RID: 16417 RVA: 0x00114248 File Offset: 0x00112448
	private void OnApplicationQuit()
	{
		CameraFade.mInstance = null;
	}

	// Token: 0x0400329B RID: 12955
	private static CameraFade mInstance;

	// Token: 0x0400329C RID: 12956
	public GUIStyle m_BackgroundStyle = new GUIStyle();

	// Token: 0x0400329D RID: 12957
	public Texture2D m_FadeTexture;

	// Token: 0x0400329E RID: 12958
	public Color m_CurrentScreenOverlayColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x0400329F RID: 12959
	public Color m_TargetScreenOverlayColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x040032A0 RID: 12960
	public Color m_DeltaColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x040032A1 RID: 12961
	public int m_FadeGUIDepth = -1000;

	// Token: 0x040032A2 RID: 12962
	public float m_FadeDelay;

	// Token: 0x040032A3 RID: 12963
	public Action m_OnFadeFinish;
}
