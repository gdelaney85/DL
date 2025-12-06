using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000940 RID: 2368
public class DebugEnvironmentPanel : IDebugPanel
{
	// Token: 0x06004456 RID: 17494 RVA: 0x0012A9DC File Offset: 0x00128BDC
	public DebugEnvironmentPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004457 RID: 17495 RVA: 0x0012A9E8 File Offset: 0x00128BE8
	public override void Start()
	{
	}

	// Token: 0x06004458 RID: 17496 RVA: 0x0012A9EC File Offset: 0x00128BEC
	public override void OnDestroy()
	{
	}

	// Token: 0x06004459 RID: 17497 RVA: 0x0012A9F0 File Offset: 0x00128BF0
	public override void OnEnable()
	{
	}

	// Token: 0x0600445A RID: 17498 RVA: 0x0012A9F4 File Offset: 0x00128BF4
	public override void OnDisable()
	{
	}

	// Token: 0x0600445B RID: 17499 RVA: 0x0012A9F8 File Offset: 0x00128BF8
	public override void Update()
	{
	}

	// Token: 0x0600445C RID: 17500 RVA: 0x0012A9FC File Offset: 0x00128BFC
	public override void OnGUI()
	{
		GUI.color = Color.white;
		string text = "UserId : " + HttpConnectionManager.Instance.UserId.ToString();
		string text2 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		List<string> environments = HttpConnectionManager.Instance.GetEnvironments();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(text2, new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (string text3 in environments)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (GUILayout.Button(text3, new GUILayoutOption[0]))
			{
				HttpConnectionManager.Instance.ResetUrl(text3);
				this._rootPanel.RestartApp(1f);
			}
			GUILayout.EndHorizontal();
		}
	}
}
