using System;
using UnityEngine;

// Token: 0x0200094F RID: 2383
public class DebugOnlinePanel : IDebugPanel
{
	// Token: 0x06004534 RID: 17716 RVA: 0x0012DF4C File Offset: 0x0012C14C
	public DebugOnlinePanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004535 RID: 17717 RVA: 0x0012DF58 File Offset: 0x0012C158
	public override void Start()
	{
		this._environmentPanel = new DebugEnvironmentPanel(this._rootPanel, this);
		this._environmentPanel.Start();
		this._commandPanel = new DebugCommandPanel(this._rootPanel, this);
		this._commandPanel.Start();
	}

	// Token: 0x06004536 RID: 17718 RVA: 0x0012DFA0 File Offset: 0x0012C1A0
	public override void OnDestroy()
	{
	}

	// Token: 0x06004537 RID: 17719 RVA: 0x0012DFA4 File Offset: 0x0012C1A4
	public override void OnEnable()
	{
	}

	// Token: 0x06004538 RID: 17720 RVA: 0x0012DFA8 File Offset: 0x0012C1A8
	public override void OnDisable()
	{
	}

	// Token: 0x06004539 RID: 17721 RVA: 0x0012DFAC File Offset: 0x0012C1AC
	public override void Update()
	{
		this.ProcessProxyKeyboard();
	}

	// Token: 0x0600453A RID: 17722 RVA: 0x0012DFB4 File Offset: 0x0012C1B4
	private void ProcessProxyKeyboard()
	{
		if (this._proxyKeyboard != null && this._proxyKeyboard.done)
		{
			string proxyAddress = string.Format("http://{0}:8888", this._proxyKeyboard.text);
			HttpConnectionManager.Instance.EnableProxy(proxyAddress);
			this._proxyKeyboard = null;
		}
	}

	// Token: 0x0600453B RID: 17723 RVA: 0x0012E008 File Offset: 0x0012C208
	public override void OnGUI()
	{
		GUI.color = Color.white;
		string text = "UserId : " + HttpConnectionManager.Instance.UserId.ToString();
		string text2 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text2, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Reset User", new GUILayoutOption[0]))
		{
			UserState.ResetUserState();
			UserState.Instance.SaveState(true);
			this._rootPanel.RestartApp(1f);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Reset User Id On Device ( Before Clean Install )", new GUILayoutOption[0]))
		{
			HttpConnectionManager.Instance.AdminClearUser();
			base.Back();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("New User", new GUILayoutOption[0]))
		{
			HttpConnectionManager.Instance.AdminNewUser();
			UserState.ResetUserState();
			UserState.Instance.SaveState(true);
			this._rootPanel.RestartApp(1f);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Expire Session", new GUILayoutOption[0]))
		{
			this.ExpireSession();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Proxy : " + HttpConnectionManager.Instance.GetCurrentProxy(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Set Device Proxy", new GUILayoutOption[0]))
		{
			this._proxyKeyboard = TouchScreenKeyboard.Open(string.Empty, TouchScreenKeyboardType.Default, false, false, false, false);
			this.ProcessProxyKeyboard();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Clear Proxy", new GUILayoutOption[0]))
		{
			HttpConnectionManager.Instance.ClearProxy();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Environment Selector", new GUILayoutOption[0]))
		{
			this._rootPanel.SetCurrentPanel(this._environmentPanel);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Command Selector", new GUILayoutOption[0]))
		{
			this._rootPanel.SetCurrentPanel(this._commandPanel);
		}
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600453C RID: 17724 RVA: 0x0012E288 File Offset: 0x0012C488
	private void ExpireSession()
	{
		HttpConnectionManager.Instance.ExpireSession();
	}

	// Token: 0x040035C4 RID: 13764
	private TouchScreenKeyboard _proxyKeyboard;

	// Token: 0x040035C5 RID: 13765
	private DebugEnvironmentPanel _environmentPanel;

	// Token: 0x040035C6 RID: 13766
	private DebugCommandPanel _commandPanel;
}
