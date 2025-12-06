using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B61 RID: 2913
public class RenderData
{
	// Token: 0x060057F7 RID: 22519 RVA: 0x001907F0 File Offset: 0x0018E9F0
	public RenderData(string device, int targetFrameRate, float fixedTimeStep, float kfixedStep, bool hd, int processor, int dpi, float percScreenResolution, float enemyCullingDistance, float platformCullingDistance, float shadowCullingDistance, float particlesCullingDistance, float updownSampleFactor, int graphicMemory, int textureLimit)
	{
		this.Device = device;
		this.TargetFrameRate = targetFrameRate;
		this.FixedTimestep = fixedTimeStep;
		this.KFixedStep = kfixedStep;
		this.HD = hd;
		this.Processor = processor;
		this.DPI = dpi;
		this.PercScreenRes = percScreenResolution;
		this.EnemyCullingDistance = enemyCullingDistance;
		this.PlatformCullingDistance = platformCullingDistance;
		this.ShadowCullingDistance = shadowCullingDistance;
		this.ParticlesCullingDistance = particlesCullingDistance;
		this.UpdownSampleFactor = updownSampleFactor;
		this.GraphicMemory = graphicMemory;
		this.TextureLimit = textureLimit;
	}

	// Token: 0x060057F8 RID: 22520 RVA: 0x00190878 File Offset: 0x0018EA78
	public void ApplyDeviceSettings()
	{
		Application.targetFrameRate = this.TargetFrameRate;
		Time.fixedDeltaTime = this.FixedTimestep;
		RenderData.FixedStepMult = this.KFixedStep;
		if (RenderData.FixedStepMult == 0f)
		{
			RenderData.FixedStepMult = 1f;
		}
	}

	// Token: 0x060057F9 RID: 22521 RVA: 0x001908C0 File Offset: 0x0018EAC0
	public static RenderData GetCurrentRenderData(Dictionary<string, RenderData> renderData)
	{
		if (!Application.platform.Equals(RuntimePlatform.IPhonePlayer))
		{
			if (Application.platform.Equals(RuntimePlatform.Android))
			{
				int processorCount = SystemInfo.processorCount;
				float dpi = Screen.dpi;
				string text = string.Empty;
				foreach (KeyValuePair<string, RenderData> keyValuePair in renderData)
				{
					bool flag = SystemInfo.graphicsMemorySize >= keyValuePair.Value.GraphicMemory;
					bool flag2 = processorCount >= keyValuePair.Value.Processor && (int)dpi >= keyValuePair.Value.DPI;
					bool flag3 = ScreenResolution.Instance.IsTablet || ScreenResolution.Instance.IsTabletMini;
					if (keyValuePair.Value.Device.Contains("Tablet") && (flag2 || flag) && flag3)
					{
						text = keyValuePair.Value.Device;
						RenderData.IsUltraTablet = keyValuePair.Value.Device.Contains("Ultra");
						break;
					}
					if (keyValuePair.Value.Device.Contains("Android") && !keyValuePair.Value.Device.Contains("Tablet") && !flag3 && (flag || flag2))
					{
						text = keyValuePair.Value.Device;
						break;
					}
				}
				if (text == string.Empty)
				{
					text = "Android Low";
					RenderData.IsLowDevice = true;
				}
				if (!string.IsNullOrEmpty(text) && renderData.ContainsKey(text))
				{
					return renderData[text];
				}
			}
			else if (renderData.ContainsKey("Default"))
			{
				return renderData["Default"];
			}
			return null;
		}
		string empty = string.Empty;
		if (renderData.ContainsKey(empty))
		{
			return renderData[empty];
		}
		return renderData["Default"];
	}

	// Token: 0x060057FA RID: 22522 RVA: 0x00190B04 File Offset: 0x0018ED04
	public static void ApplySettings()
	{
		if (GameData.Instance.RenderData != null)
		{
			GameData.Instance.RenderData.ApplyDeviceSettings();
		}
	}

	// Token: 0x060057FB RID: 22523 RVA: 0x00190B24 File Offset: 0x0018ED24
	public static void ApplySettings(Dictionary<string, RenderData> renderData, string profile)
	{
		if (!string.IsNullOrEmpty(profile) && renderData.ContainsKey(profile))
		{
			renderData[profile].ApplyDeviceSettings();
		}
	}

	// Token: 0x060057FC RID: 22524 RVA: 0x00190B4C File Offset: 0x0018ED4C
	public static bool CheckIfHD()
	{
		return GameData.Instance.RenderData == null || GameData.Instance.RenderData.HD;
	}

	// Token: 0x060057FD RID: 22525 RVA: 0x00190B7C File Offset: 0x0018ED7C
	public static float GetSettingScreenResolution()
	{
		if (GameData.Instance.RenderData != null)
		{
			return GameData.Instance.RenderData.PercScreenRes;
		}
		return 1f;
	}

	// Token: 0x060057FE RID: 22526 RVA: 0x00190BB0 File Offset: 0x0018EDB0
	public static int GetSettingTextureLimit()
	{
		if (GameData.Instance.RenderData != null)
		{
			return GameData.Instance.RenderData.TextureLimit;
		}
		return 0;
	}

	// Token: 0x060057FF RID: 22527 RVA: 0x00190BE0 File Offset: 0x0018EDE0
	public static float GetSettingUpdownSampleFactor()
	{
		if (GameData.Instance.RenderData != null)
		{
			return GameData.Instance.RenderData.UpdownSampleFactor;
		}
		return 1f;
	}

	// Token: 0x06005800 RID: 22528 RVA: 0x00190C14 File Offset: 0x0018EE14
	public static void SetupCameraCulling(Camera camera)
	{
		camera.cullingMask = (1 << LayerMask.NameToLayer("Default") | 1 << LayerMask.NameToLayer("TransparentFX") | 1 << LayerMask.NameToLayer("Ignore Raycast") | 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Obstacles") | 1 << LayerMask.NameToLayer("Platform") | 1 << LayerMask.NameToLayer("Player") | 1 << LayerMask.NameToLayer("Projectile") | 1 << LayerMask.NameToLayer("Triggers") | 1 << LayerMask.NameToLayer("Wall") | 1 << LayerMask.NameToLayer("Shadow") | 1 << LayerMask.NameToLayer("CharacterControllerHit"));
		if (GameData.Instance.RenderData != null)
		{
			float[] array = new float[32];
			array[LayerMask.NameToLayer("Enemy")] = GameData.Instance.RenderData.EnemyCullingDistance;
			array[LayerMask.NameToLayer("Platform")] = GameData.Instance.RenderData.PlatformCullingDistance;
			array[LayerMask.NameToLayer("Shadow")] = GameData.Instance.RenderData.ShadowCullingDistance;
			array[LayerMask.NameToLayer("TransparentFX")] = GameData.Instance.RenderData.ParticlesCullingDistance;
			camera.layerCullDistances = array;
		}
	}

	// Token: 0x06005801 RID: 22529 RVA: 0x00190D80 File Offset: 0x0018EF80
	private static float GetDefaultResolutionDownscalePerc()
	{
		int processorCount = SystemInfo.processorCount;
		float dpi = Screen.dpi;
		if (processorCount >= 2 && (int)dpi >= 280)
		{
			return 0.6f;
		}
		return 0.75f;
	}

	// Token: 0x06005802 RID: 22530 RVA: 0x00190DB8 File Offset: 0x0018EFB8
	public static void SetResolutionScreen()
	{
		float defaultResolutionDownscalePerc = RenderData.GetDefaultResolutionDownscalePerc();
		float @float = PlayerPrefs.GetFloat("PrefQualityPercResolution");
		float num = (@float <= 0f) ? defaultResolutionDownscalePerc : @float;
		int width = (int)((float)Screen.width * num);
		int height = (int)((float)Screen.height * num);
		Screen.SetResolution(width, height, true);
	}

	// Token: 0x06005803 RID: 22531 RVA: 0x00190E08 File Offset: 0x0018F008
	private static int GetDefaultTextureLimit()
	{
		int graphicsMemorySize = SystemInfo.graphicsMemorySize;
		if (graphicsMemorySize < 256)
		{
			return 2;
		}
		if (graphicsMemorySize < 512)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06005804 RID: 22532 RVA: 0x00190E38 File Offset: 0x0018F038
	public static void SetTextureQuality()
	{
		int masterTextureLimit;
		if (PlayerPrefs.HasKey("PrefQualityTextureLimit"))
		{
			masterTextureLimit = PlayerPrefs.GetInt("PrefQualityTextureLimit");
		}
		else
		{
			masterTextureLimit = RenderData.GetDefaultTextureLimit();
		}
		QualitySettings.masterTextureLimit = masterTextureLimit;
	}

	// Token: 0x06005805 RID: 22533 RVA: 0x00190E74 File Offset: 0x0018F074
	public static void SetupDistanceFieldVariants()
	{
		if (SystemInfo.graphicsDeviceName.Contains("PowerVR"))
		{
			Shader.EnableKeyword("DISTANCE_FIELD_VARIANTS_DISABLED");
		}
		else
		{
			Shader.EnableKeyword("DISTANCE_FIELD_VARIANTS_ENABLED");
		}
	}

	// Token: 0x06005806 RID: 22534 RVA: 0x00190EA4 File Offset: 0x0018F0A4
	public static void ProcessConfigQualitySettings()
	{
		float settingScreenResolution = RenderData.GetSettingScreenResolution();
		PlayerPrefs.SetFloat("PrefQualityPercResolution", settingScreenResolution);
		int settingTextureLimit = RenderData.GetSettingTextureLimit();
		PlayerPrefs.SetInt("PrefQualityTextureLimit", settingTextureLimit);
		PlayerPrefs.Save();
	}

	// Token: 0x04004968 RID: 18792
	private const string PrefResolutionDownscalePerc = "PrefQualityPercResolution";

	// Token: 0x04004969 RID: 18793
	private const string PrefTextureLimit = "PrefQualityTextureLimit";

	// Token: 0x0400496A RID: 18794
	public static float FixedStepMult;

	// Token: 0x0400496B RID: 18795
	public static bool IsUltraTablet;

	// Token: 0x0400496C RID: 18796
	public static bool IsLowDevice;

	// Token: 0x0400496D RID: 18797
	public string Device;

	// Token: 0x0400496E RID: 18798
	public int TargetFrameRate;

	// Token: 0x0400496F RID: 18799
	public float FixedTimestep;

	// Token: 0x04004970 RID: 18800
	public float KFixedStep;

	// Token: 0x04004971 RID: 18801
	public bool HD;

	// Token: 0x04004972 RID: 18802
	public int Processor;

	// Token: 0x04004973 RID: 18803
	public int DPI;

	// Token: 0x04004974 RID: 18804
	public int GraphicMemory;

	// Token: 0x04004975 RID: 18805
	public float PercScreenRes;

	// Token: 0x04004976 RID: 18806
	public float EnemyCullingDistance;

	// Token: 0x04004977 RID: 18807
	public float PlatformCullingDistance;

	// Token: 0x04004978 RID: 18808
	public float ShadowCullingDistance;

	// Token: 0x04004979 RID: 18809
	public float ParticlesCullingDistance;

	// Token: 0x0400497A RID: 18810
	public float UpdownSampleFactor;

	// Token: 0x0400497B RID: 18811
	public int TextureLimit;
}
