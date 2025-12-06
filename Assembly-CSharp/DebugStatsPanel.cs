using System;
using UnityEngine;

// Token: 0x02000955 RID: 2389
public class DebugStatsPanel : IDebugPanel
{
	// Token: 0x060045AA RID: 17834 RVA: 0x0013068C File Offset: 0x0012E88C
	public DebugStatsPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
		this._frameRate = 0;
		this._count = 0;
		this._fps = new float[30];
	}

	// Token: 0x060045AB RID: 17835 RVA: 0x001306B4 File Offset: 0x0012E8B4
	public override void Start()
	{
	}

	// Token: 0x060045AC RID: 17836 RVA: 0x001306B8 File Offset: 0x0012E8B8
	public override void OnDestroy()
	{
	}

	// Token: 0x060045AD RID: 17837 RVA: 0x001306BC File Offset: 0x0012E8BC
	public override void OnEnable()
	{
	}

	// Token: 0x060045AE RID: 17838 RVA: 0x001306C0 File Offset: 0x0012E8C0
	public override void OnDisable()
	{
	}

	// Token: 0x060045AF RID: 17839 RVA: 0x001306C4 File Offset: 0x0012E8C4
	public override void Update()
	{
		if (this._count >= 30)
		{
			float num = 0f;
			foreach (float num2 in this._fps)
			{
				num += num2;
			}
			this._frameRate = (int)(num / (float)this._fps.Length);
			this._count = 0;
		}
		else
		{
			this._fps[this._count] = 1f / Time.deltaTime;
			this._count++;
		}
	}

	// Token: 0x060045B0 RID: 17840 RVA: 0x0013074C File Offset: 0x0012E94C
	public override void OnGUI()
	{
		string text = "Device Size : " + ScreenResolution.Instance.DeviceSize;
		string text2 = "Screen Height Size : " + ScreenResolution.Instance.DeviceHeight;
		string text3 = "Aspect Ratio : " + ScreenResolution.Instance.AspectRatio;
		string text4 = "Num Processors :" + SystemInfo.processorCount;
		string text5 = "DPI :" + ScreenResolution.Instance.GetScreenDPI;
		string text6 = "HD :" + (!ScreenResolution.Instance.IsLowResolution).ToString();
		string text7 = "System Memory : " + SystemInfo.systemMemorySize + " MB";
		string text8 = "Graphics Memory : " + SystemInfo.graphicsMemorySize + " MB";
		string text9 = "Texture Mip Maps Level : " + QualitySettings.masterTextureLimit;
		string text10 = "Graphics Card : " + SystemInfo.graphicsDeviceName;
		string text11 = "Graphics Vendor : " + SystemInfo.graphicsDeviceVendor;
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		string text12 = "FPS : " + this._frameRate.ToString();
		GUILayout.Label(text12, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		string text13 = "Percentage resolution : " + PlayerPrefs.GetFloat("PercResolution");
		GUILayout.Label(text13, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text7, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text10, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text11, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text8, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text9, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		string text14 = "Total Disc Space : " + GlobalAppData.DeviceInfo.StorageInfo.TotalStorage.ToString();
		GUILayout.Label(text14, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		string text15 = "Free Disc Space : " + GlobalAppData.DeviceInfo.StorageInfo.FreeStorage.ToString();
		GUILayout.Label(text15, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text2, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text3, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text6, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text4, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text5, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
	}

	// Token: 0x040035E6 RID: 13798
	private int _frameRate;

	// Token: 0x040035E7 RID: 13799
	private int _count;

	// Token: 0x040035E8 RID: 13800
	private float[] _fps;
}
