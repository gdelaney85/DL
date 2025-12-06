using System;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x0200094A RID: 2378
public class DebugLogPanel : IDebugPanel
{
	// Token: 0x060044E6 RID: 17638 RVA: 0x0012CE34 File Offset: 0x0012B034
	public DebugLogPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060044E7 RID: 17639 RVA: 0x0012CE4C File Offset: 0x0012B04C
	public override void Start()
	{
		LogCallbackHandler.RegisterLogCallback(new Application.LogCallback(this.HandleLog));
		this._size = new Vector2(640f, 640f * ((float)Screen.height / (float)Screen.width));
	}

	// Token: 0x060044E8 RID: 17640 RVA: 0x0012CE90 File Offset: 0x0012B090
	public override void OnDestroy()
	{
		LogCallbackHandler.UnregisterLogCallback(new Application.LogCallback(this.HandleLog));
	}

	// Token: 0x060044E9 RID: 17641 RVA: 0x0012CEA4 File Offset: 0x0012B0A4
	public override void OnEnable()
	{
	}

	// Token: 0x060044EA RID: 17642 RVA: 0x0012CEA8 File Offset: 0x0012B0A8
	public override void OnDisable()
	{
	}

	// Token: 0x060044EB RID: 17643 RVA: 0x0012CEAC File Offset: 0x0012B0AC
	public override void Update()
	{
	}

	// Token: 0x060044EC RID: 17644 RVA: 0x0012CEB0 File Offset: 0x0012B0B0
	public override bool RequiresScrollView()
	{
		return false;
	}

	// Token: 0x060044ED RID: 17645 RVA: 0x0012CEB4 File Offset: 0x0012B0B4
	public override void OnGUI()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Clean", new GUILayoutOption[0]))
		{
			this._log = string.Empty;
		}
		GUILayout.EndHorizontal();
		this._scroll = GUILayout.BeginScrollView(this._scroll, new GUILayoutOption[]
		{
			GUILayout.Width(this._size.x - 24f),
			GUILayout.Height(this._size.y - 80f)
		});
		GUILayout.Label(this._log, new GUILayoutOption[0]);
		GUILayout.EndScrollView();
	}

	// Token: 0x060044EE RID: 17646 RVA: 0x0012CF50 File Offset: 0x0012B150
	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		switch (type)
		{
		case LogType.Error:
			this._log += "<color=#ff0000ff>Error: ";
			break;
		case LogType.Assert:
			this._log += "<color=#ff0000ff>Assert: ";
			break;
		case LogType.Warning:
			this._log += "<color=#ffff00ff>Warning: ";
			break;
		case LogType.Log:
			this._log += "<color=#ffffffff>Log: ";
			break;
		case LogType.Exception:
			this._log += "<color=#ff0000ff>Exception: ";
			break;
		}
		this._log += logString;
		if (type != LogType.Warning && type != LogType.Log)
		{
			this._log = this._log + "\n StackTrace: " + stackTrace;
		}
		this._log += "</color> \n";
		while (this._log.Length > 16384)
		{
			int num = this._log.IndexOf('\n') + 1;
			if (num != -1)
			{
				this._log = this._log.Remove(0, num);
			}
			else
			{
				this._log = string.Empty;
			}
		}
	}

	// Token: 0x040035A7 RID: 13735
	private Vector2 _size;

	// Token: 0x040035A8 RID: 13736
	private Vector2 _scroll = Vector2.zero;

	// Token: 0x040035A9 RID: 13737
	private string _log;
}
