using System;
using UnityEngine;

// Token: 0x02000945 RID: 2373
public class DebugInfoPanel : IDebugPanel
{
	// Token: 0x0600449D RID: 17565 RVA: 0x0012BC14 File Offset: 0x00129E14
	public DebugInfoPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x0600449E RID: 17566 RVA: 0x0012BC20 File Offset: 0x00129E20
	public override void Start()
	{
	}

	// Token: 0x0600449F RID: 17567 RVA: 0x0012BC24 File Offset: 0x00129E24
	public override void OnDestroy()
	{
	}

	// Token: 0x060044A0 RID: 17568 RVA: 0x0012BC28 File Offset: 0x00129E28
	public override void OnEnable()
	{
	}

	// Token: 0x060044A1 RID: 17569 RVA: 0x0012BC2C File Offset: 0x00129E2C
	public override void OnDisable()
	{
	}

	// Token: 0x060044A2 RID: 17570 RVA: 0x0012BC30 File Offset: 0x00129E30
	public override void Update()
	{
	}

	// Token: 0x060044A3 RID: 17571 RVA: 0x0012BC34 File Offset: 0x00129E34
	public override void OnGUI()
	{
		string text = "UserId : " + HttpConnectionManager.Instance.UserId.ToString();
		string text2 = "Device Id : " + GlobalAppData.DeviceUid;
		string text3 = "Device String : " + GlobalAppData.DeviceInfo.String;
		string text4 = "UserName : " + UserState.Instance.UserName;
		string text5 = "Build : " + GlobalAppData.Version;
		string text6 = "Version : " + GlobalAppData.ShortVersion;
		string text7 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		string text8 = "Facebook User : " + HttpConnectionManager.Instance.FacebookUser();
		string text9 = "Facebook Link : " + HttpConnectionManager.Instance.FacebookLinkUser();
		string text10 = "GameCenter User : " + HttpConnectionManager.Instance.GameCenterUser();
		string text11 = "GameCenter User Link : " + HttpConnectionManager.Instance.GameCenterLinkUser();
		string text12 = "GooglePlay User : " + HttpConnectionManager.Instance.GooglePlayUser();
		string text13 = "GooglePlay User Link : " + HttpConnectionManager.Instance.GooglePlayLinkUser();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text6, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text5, new GUILayoutOption[0]);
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
		GUILayout.Label(text4, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text8, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text9, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text10, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text11, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text12, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text13, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text7, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
	}
}
