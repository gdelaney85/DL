using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000959 RID: 2393
public class DebugUnityPanel : IDebugPanel
{
	// Token: 0x060045D6 RID: 17878 RVA: 0x00130FF8 File Offset: 0x0012F1F8
	public DebugUnityPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060045D7 RID: 17879 RVA: 0x00131010 File Offset: 0x0012F210
	public override void Start()
	{
		this._originalSize = new Vector2((float)Screen.width, (float)Screen.height);
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Clean Cache", Color.white, new IDebugPanel.Function(this.CleanCache), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Force Crash", Color.white, new IDebugPanel.Function(this.ForceCrash), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Force Exception", Color.white, new IDebugPanel.Function(this.ForceException), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Delete Player Prefs", Color.white, new IDebugPanel.Function(this.DeletePlayerPrefs), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Trigger Will Go Background", Color.white, new IDebugPanel.Function(this.TriggerWillGoBackground), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Texture Quality FullRes", Color.white, new IDebugPanel.Function(this.TextureQualityFullRes), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Texture Quality HalfRes", Color.white, new IDebugPanel.Function(this.TextureQualityHalfRes), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Texture Quality QuarterRes", Color.white, new IDebugPanel.Function(this.TextureQualityQuarterRes), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Texture Quality EightRes", Color.white, new IDebugPanel.Function(this.TextureQualityEightRes), 0));
	}

	// Token: 0x060045D8 RID: 17880 RVA: 0x001311A0 File Offset: 0x0012F3A0
	public override void OnDestroy()
	{
	}

	// Token: 0x060045D9 RID: 17881 RVA: 0x001311A4 File Offset: 0x0012F3A4
	public override void OnEnable()
	{
	}

	// Token: 0x060045DA RID: 17882 RVA: 0x001311A8 File Offset: 0x0012F3A8
	public override void OnDisable()
	{
	}

	// Token: 0x060045DB RID: 17883 RVA: 0x001311AC File Offset: 0x0012F3AC
	public override void Update()
	{
	}

	// Token: 0x060045DC RID: 17884 RVA: 0x001311B0 File Offset: 0x0012F3B0
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
		GUILayout.Label("Screen Resolution", new GUIStyle(GUI.skin.label)
		{
			fontSize = 14,
			fontStyle = FontStyle.Bold
		}, new GUILayoutOption[0]);
		float num = GUILayout.HorizontalSlider(this._resValue, 0.1f, 1f, new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button(string.Format("+{0}%", 5), new GUILayoutOption[0]))
		{
			num += 0.05f;
		}
		if (GUILayout.Button(string.Format("-{0}%", 5), new GUILayoutOption[0]))
		{
			num -= 0.05f;
		}
		GUILayout.EndHorizontal();
		num = Mathf.Clamp(num, 0.1f, 1f);
		int num2 = (int)(this._originalSize.x * this._resValue);
		int num3 = (int)(this._originalSize.y * this._resValue);
		GUILayout.Label(string.Format("{0}% {1}x{2}", (int)(num * 100f), num2, num3), new GUILayoutOption[0]);
		if (num != this._resValue)
		{
			Screen.SetResolution(num2, num3, true);
			this._resValue = num;
		}
	}

	// Token: 0x060045DD RID: 17885 RVA: 0x0013130C File Offset: 0x0012F50C
	private void CleanCache(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (!Caching.CleanCache())
		{
			Debug.LogWarning("CleanCache failed.");
		}
	}

	// Token: 0x060045DE RID: 17886 RVA: 0x00131324 File Offset: 0x0012F524
	private void ForceCrash(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.CrashReporter.ForceCrash();
	}

	// Token: 0x060045DF RID: 17887 RVA: 0x00131338 File Offset: 0x0012F538
	private void ForceException(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = null;
		gameObject.name = string.Empty;
	}

	// Token: 0x060045E0 RID: 17888 RVA: 0x00131354 File Offset: 0x0012F554
	private void DeletePlayerPrefs(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		PlayerPrefs.DeleteAll();
		PlayerPrefs.Save();
	}

	// Token: 0x060045E1 RID: 17889 RVA: 0x00131360 File Offset: 0x0012F560
	private void DeleteEditorPrefs(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060045E2 RID: 17890 RVA: 0x00131364 File Offset: 0x0012F564
	private void TriggerWillGoBackground(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.AppEvents.TriggerWillGoBackground();
	}

	// Token: 0x060045E3 RID: 17891 RVA: 0x00131378 File Offset: 0x0012F578
	private void TextureQualityFullRes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 0;
	}

	// Token: 0x060045E4 RID: 17892 RVA: 0x00131380 File Offset: 0x0012F580
	private void TextureQualityHalfRes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 1;
	}

	// Token: 0x060045E5 RID: 17893 RVA: 0x00131388 File Offset: 0x0012F588
	private void TextureQualityQuarterRes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 2;
	}

	// Token: 0x060045E6 RID: 17894 RVA: 0x00131390 File Offset: 0x0012F590
	private void TextureQualityEightRes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 3;
	}

	// Token: 0x040035ED RID: 13805
	private const float _resMin = 0.1f;

	// Token: 0x040035EE RID: 13806
	private const float _resStep = 0.05f;

	// Token: 0x040035EF RID: 13807
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x040035F0 RID: 13808
	private Vector2 _originalSize;

	// Token: 0x040035F1 RID: 13809
	private float _resValue = 1f;
}
