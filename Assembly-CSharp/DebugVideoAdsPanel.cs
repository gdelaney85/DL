using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200095B RID: 2395
public class DebugVideoAdsPanel : IDebugPanel
{
	// Token: 0x060045F1 RID: 17905 RVA: 0x001314B0 File Offset: 0x0012F6B0
	public DebugVideoAdsPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Request Video Ad", Color.white, new IDebugPanel.Function(DebugVideoAdsPanel.RequestVideoAd), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show Video Ad", Color.white, new IDebugPanel.Function(DebugVideoAdsPanel.ShowVideoAd), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Reset Video Ad Lives", Color.white, new IDebugPanel.Function(DebugVideoAdsPanel.ResetVideoAdLives), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Reset Video Ad Resources", Color.white, new IDebugPanel.Function(DebugVideoAdsPanel.ResetVideoAdResources), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Reset Video Ad All", Color.white, new IDebugPanel.Function(DebugVideoAdsPanel.ResetVideoAd), 0));
	}

	// Token: 0x060045F2 RID: 17906 RVA: 0x00131594 File Offset: 0x0012F794
	public override void Start()
	{
	}

	// Token: 0x060045F3 RID: 17907 RVA: 0x00131598 File Offset: 0x0012F798
	public override void OnDestroy()
	{
	}

	// Token: 0x060045F4 RID: 17908 RVA: 0x0013159C File Offset: 0x0012F79C
	public override void OnEnable()
	{
	}

	// Token: 0x060045F5 RID: 17909 RVA: 0x001315A0 File Offset: 0x0012F7A0
	public override void OnDisable()
	{
	}

	// Token: 0x060045F6 RID: 17910 RVA: 0x001315A4 File Offset: 0x0012F7A4
	public override void Update()
	{
	}

	// Token: 0x060045F7 RID: 17911 RVA: 0x001315A8 File Offset: 0x0012F7A8
	public override void OnGUI()
	{
		string text = "Current Daily Count : " + UserState.Instance.GetVideoAdsUserState().DailyCountRewardLive;
		string text2 = "Config Max Daily Count : " + GameData.Instance.GetVideoAdsData().DailyMaxLive;
		string text3 = "Current Last Video TS : " + UserState.Instance.GetVideoAdsUserState().LastVideoTSRewardLive;
		string text4 = "Config Cooldown : " + GameData.Instance.GetVideoAdsData().CooldownLive;
		string text5 = "Video For Reward Life Available : " + ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives);
		string text6 = "Video For Reward Resource Index : " + UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
		string text7 = "Video For Reward Resource Count : " + GameData.Instance.GetVideoAdsData().RewardResources.Count;
		string text8 = "Video For Reward Resource TS : " + UserState.Instance.GetVideoAdsUserState().FirstVideoTSRewardResource;
		string text9 = "Video For Reward Resource Available : " + ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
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
		GUILayout.Label(text4, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text5, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text6, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text7, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text8, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text9, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060045F8 RID: 17912 RVA: 0x00131800 File Offset: 0x0012FA00
	private static void RequestVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
	}

	// Token: 0x060045F9 RID: 17913 RVA: 0x00131814 File Offset: 0x0012FA14
	private static void ShowVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("LivesPlus");
	}

	// Token: 0x060045FA RID: 17914 RVA: 0x0013182C File Offset: 0x0012FA2C
	private static void ResetVideoAdLives(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.GetVideoAdsUserState().ResetLive();
		UserState.Instance.AdminSave();
	}

	// Token: 0x060045FB RID: 17915 RVA: 0x00131848 File Offset: 0x0012FA48
	private static void ResetVideoAdResources(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.GetVideoAdsUserState().ResetResource();
		UserState.Instance.AdminSave();
	}

	// Token: 0x060045FC RID: 17916 RVA: 0x00131864 File Offset: 0x0012FA64
	private static void ResetVideoAd(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.GetVideoAdsUserState().Reset();
		UserState.Instance.AdminSave();
	}

	// Token: 0x040035F3 RID: 13811
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
