using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200095C RID: 2396
public abstract class IDebugPanel
{
	// Token: 0x060045FD RID: 17917 RVA: 0x00131880 File Offset: 0x0012FA80
	public IDebugPanel()
	{
		this._rootPanel = null;
		this._parentPanel = null;
	}

	// Token: 0x060045FE RID: 17918 RVA: 0x00131898 File Offset: 0x0012FA98
	protected IDebugPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
	{
		this._rootPanel = rootPanel;
		this._parentPanel = parentPanel;
	}

	// Token: 0x060045FF RID: 17919
	public abstract void Start();

	// Token: 0x06004600 RID: 17920
	public abstract void OnDestroy();

	// Token: 0x06004601 RID: 17921
	public abstract void OnEnable();

	// Token: 0x06004602 RID: 17922
	public abstract void OnDisable();

	// Token: 0x06004603 RID: 17923
	public abstract void Update();

	// Token: 0x06004604 RID: 17924
	public abstract void OnGUI();

	// Token: 0x06004605 RID: 17925 RVA: 0x001318B0 File Offset: 0x0012FAB0
	public virtual bool RequiresScrollView()
	{
		return true;
	}

	// Token: 0x06004606 RID: 17926 RVA: 0x001318B4 File Offset: 0x0012FAB4
	public void Back()
	{
		if (this._rootPanel != null && this._parentPanel != null)
		{
			this._rootPanel.SetCurrentPanel(this._parentPanel);
		}
	}

	// Token: 0x06004607 RID: 17927 RVA: 0x001318E4 File Offset: 0x0012FAE4
	protected static void OnGUIButtonList(List<IDebugPanel.DebugButtonInfo> buttons, AdminPanel rootPanel, IDebugPanel parentPanel, int width = 200, int height = 40)
	{
		foreach (IDebugPanel.DebugButtonInfo debugButtonInfo in buttons)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUI.color = debugButtonInfo.Color;
			if (GUILayout.Button(debugButtonInfo.Text, new GUILayoutOption[]
			{
				GUILayout.Width((float)width),
				GUILayout.Height((float)height)
			}))
			{
				debugButtonInfo.Func(debugButtonInfo);
			}
			GUI.color = Color.white;
			GUILayout.EndHorizontal();
		}
	}

	// Token: 0x040035F4 RID: 13812
	protected AdminPanel _rootPanel;

	// Token: 0x040035F5 RID: 13813
	protected IDebugPanel _parentPanel;

	// Token: 0x0200095D RID: 2397
	protected class DebugButtonInfo
	{
		// Token: 0x06004608 RID: 17928 RVA: 0x001319A0 File Offset: 0x0012FBA0
		public DebugButtonInfo(string text, Color color, IDebugPanel.Function function, int param = 0)
		{
			this.Text = text;
			this.Color = color;
			this.Func = function;
			this.IntParam = param;
		}

		// Token: 0x040035F6 RID: 13814
		public string Text;

		// Token: 0x040035F7 RID: 13815
		public Color Color;

		// Token: 0x040035F8 RID: 13816
		public IDebugPanel.Function Func;

		// Token: 0x040035F9 RID: 13817
		public int IntParam;
	}

	// Token: 0x02000E75 RID: 3701
	// (Invoke) Token: 0x06006F92 RID: 28562
	protected delegate void Function(IDebugPanel.DebugButtonInfo buttonInfo);
}
