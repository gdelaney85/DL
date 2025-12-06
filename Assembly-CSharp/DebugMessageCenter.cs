using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200094C RID: 2380
public class DebugMessageCenter : IDebugPanel
{
	// Token: 0x06004518 RID: 17688 RVA: 0x0012DC34 File Offset: 0x0012BE34
	public DebugMessageCenter(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004519 RID: 17689 RVA: 0x0012DC40 File Offset: 0x0012BE40
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Receive all type of messages", Color.white, new IDebugPanel.Function(this.ReceiveAllMessages), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Clear all messages", Color.white, new IDebugPanel.Function(this.ClearMessageCenterMessages), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Force receive messages", Color.white, new IDebugPanel.Function(this.ForceReceiveMessages), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Disable message center testing", Color.white, new IDebugPanel.Function(this.DisableMessageCenterMessagesTesting), 0));
	}

	// Token: 0x0600451A RID: 17690 RVA: 0x0012DCF4 File Offset: 0x0012BEF4
	public override void OnDestroy()
	{
	}

	// Token: 0x0600451B RID: 17691 RVA: 0x0012DCF8 File Offset: 0x0012BEF8
	public override void Start()
	{
	}

	// Token: 0x0600451C RID: 17692 RVA: 0x0012DCFC File Offset: 0x0012BEFC
	public override void OnDisable()
	{
	}

	// Token: 0x0600451D RID: 17693 RVA: 0x0012DD00 File Offset: 0x0012BF00
	public override void Update()
	{
	}

	// Token: 0x0600451E RID: 17694 RVA: 0x0012DD04 File Offset: 0x0012BF04
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600451F RID: 17695 RVA: 0x0012DD24 File Offset: 0x0012BF24
	private void ReceiveAllMessages(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x06004520 RID: 17696 RVA: 0x0012DD28 File Offset: 0x0012BF28
	private void ForceReceiveMessages(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (InboxMessageCenter.Instance)
		{
			InboxMessageCenter.Instance.ForceGetMessagesFromServer();
			InboxMessageCenter.Instance.ForceShowNewEmergentNotifications();
		}
	}

	// Token: 0x06004521 RID: 17697 RVA: 0x0012DD50 File Offset: 0x0012BF50
	private void ClearMessageCenterMessages(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (GameData.Instance != null)
		{
			GameData.Instance.GetMessageData().AdminPanelClearAllMessages(false);
		}
	}

	// Token: 0x06004522 RID: 17698 RVA: 0x0012DD6C File Offset: 0x0012BF6C
	private void DisableMessageCenterMessagesTesting(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x040035C1 RID: 13761
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
