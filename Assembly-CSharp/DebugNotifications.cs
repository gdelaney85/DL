using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200094E RID: 2382
public class DebugNotifications : IDebugPanel
{
	// Token: 0x0600452B RID: 17707 RVA: 0x0012DE28 File Offset: 0x0012C028
	public DebugNotifications(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x0600452C RID: 17708 RVA: 0x0012DE34 File Offset: 0x0012C034
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Enable receive notifications", Color.white, new IDebugPanel.Function(this.EnableReceiveAllNotifications), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Disable receive notifications", Color.white, new IDebugPanel.Function(this.DisableReceiveAllNotifications), 0));
	}

	// Token: 0x0600452D RID: 17709 RVA: 0x0012DE9C File Offset: 0x0012C09C
	public override void OnDestroy()
	{
	}

	// Token: 0x0600452E RID: 17710 RVA: 0x0012DEA0 File Offset: 0x0012C0A0
	public override void Start()
	{
	}

	// Token: 0x0600452F RID: 17711 RVA: 0x0012DEA4 File Offset: 0x0012C0A4
	public override void OnDisable()
	{
	}

	// Token: 0x06004530 RID: 17712 RVA: 0x0012DEA8 File Offset: 0x0012C0A8
	public override void Update()
	{
	}

	// Token: 0x06004531 RID: 17713 RVA: 0x0012DEAC File Offset: 0x0012C0AC
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x06004532 RID: 17714 RVA: 0x0012DECC File Offset: 0x0012C0CC
	private void EnableReceiveAllNotifications(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (ServiceLocator.IsValid && ServiceLocator.Instance.Notification != null)
		{
			ServiceLocator.Instance.Notification.TestNotifications = true;
			ServiceLocator.Instance.AppEvents.TriggerWillGoBackground();
		}
	}

	// Token: 0x06004533 RID: 17715 RVA: 0x0012DF14 File Offset: 0x0012C114
	private void DisableReceiveAllNotifications(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (ServiceLocator.IsValid && ServiceLocator.Instance.Notification != null)
		{
			ServiceLocator.Instance.Notification.TestNotifications = false;
		}
	}

	// Token: 0x040035C3 RID: 13763
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
