using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200094D RID: 2381
public class DebugMultiplayerCheatPanel : IDebugPanel
{
	// Token: 0x06004523 RID: 17699 RVA: 0x0012DD70 File Offset: 0x0012BF70
	public DebugMultiplayerCheatPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004524 RID: 17700 RVA: 0x0012DD7C File Offset: 0x0012BF7C
	public override void Start()
	{
	}

	// Token: 0x06004525 RID: 17701 RVA: 0x0012DD80 File Offset: 0x0012BF80
	public override void OnDestroy()
	{
	}

	// Token: 0x06004526 RID: 17702 RVA: 0x0012DD84 File Offset: 0x0012BF84
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		for (int i = -1; i < 7; i++)
		{
			string text = string.Format("Use powerup : {0}", (NetworkBoosterType)i);
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(text, Color.white, new IDebugPanel.Function(this.UserMultiplayerBooster), i));
		}
	}

	// Token: 0x06004527 RID: 17703 RVA: 0x0012DDE4 File Offset: 0x0012BFE4
	public override void OnDisable()
	{
	}

	// Token: 0x06004528 RID: 17704 RVA: 0x0012DDE8 File Offset: 0x0012BFE8
	public override void Update()
	{
	}

	// Token: 0x06004529 RID: 17705 RVA: 0x0012DDEC File Offset: 0x0012BFEC
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600452A RID: 17706 RVA: 0x0012DE0C File Offset: 0x0012C00C
	private void UserMultiplayerBooster(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (NetworkGameInfo.Instance != null)
		{
			NetworkGameInfo.Instance.debugBoosterType = (NetworkBoosterType)buttonInfo.IntParam;
		}
	}

	// Token: 0x040035C2 RID: 13762
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
