using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000949 RID: 2377
public class DebugLocalizePanel : IDebugPanel
{
	// Token: 0x060044DA RID: 17626 RVA: 0x0012CC6C File Offset: 0x0012AE6C
	public DebugLocalizePanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
		this._changeLanguagePanel = new DebugChangeLanguagePanel(rootPanel, this);
		this._showPopupsPanel = new DebugShowPopups(rootPanel, this);
		this._messageCenterPanel = new DebugMessageCenter(rootPanel, this);
		this._notificationsPanel = new DebugNotifications(rootPanel, this);
		this._tidsPanel = new DebugTids(rootPanel, this);
	}

	// Token: 0x060044DB RID: 17627 RVA: 0x0012CCC4 File Offset: 0x0012AEC4
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change language", Color.white, new IDebugPanel.Function(this.ChangeLanguage), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show Popups", Color.white, new IDebugPanel.Function(this.ShowPopups), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Check message center", Color.white, new IDebugPanel.Function(this.CheckMessages), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Check notifications", Color.white, new IDebugPanel.Function(this.CheckNotifications), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Check tids", Color.white, new IDebugPanel.Function(this.CheckTIDs), 0));
	}

	// Token: 0x060044DC RID: 17628 RVA: 0x0012CDA0 File Offset: 0x0012AFA0
	public override void OnDestroy()
	{
	}

	// Token: 0x060044DD RID: 17629 RVA: 0x0012CDA4 File Offset: 0x0012AFA4
	public override void Start()
	{
	}

	// Token: 0x060044DE RID: 17630 RVA: 0x0012CDA8 File Offset: 0x0012AFA8
	public override void OnDisable()
	{
	}

	// Token: 0x060044DF RID: 17631 RVA: 0x0012CDAC File Offset: 0x0012AFAC
	public override void Update()
	{
	}

	// Token: 0x060044E0 RID: 17632 RVA: 0x0012CDB0 File Offset: 0x0012AFB0
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060044E1 RID: 17633 RVA: 0x0012CDD0 File Offset: 0x0012AFD0
	private void ChangeLanguage(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._changeLanguagePanel);
	}

	// Token: 0x060044E2 RID: 17634 RVA: 0x0012CDE4 File Offset: 0x0012AFE4
	private void ShowPopups(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._showPopupsPanel);
	}

	// Token: 0x060044E3 RID: 17635 RVA: 0x0012CDF8 File Offset: 0x0012AFF8
	private void CheckMessages(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._messageCenterPanel);
	}

	// Token: 0x060044E4 RID: 17636 RVA: 0x0012CE0C File Offset: 0x0012B00C
	private void CheckTIDs(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._tidsPanel);
	}

	// Token: 0x060044E5 RID: 17637 RVA: 0x0012CE20 File Offset: 0x0012B020
	private void CheckNotifications(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._notificationsPanel);
	}

	// Token: 0x040035A1 RID: 13729
	private DebugChangeLanguagePanel _changeLanguagePanel;

	// Token: 0x040035A2 RID: 13730
	private DebugShowPopups _showPopupsPanel;

	// Token: 0x040035A3 RID: 13731
	private DebugMessageCenter _messageCenterPanel;

	// Token: 0x040035A4 RID: 13732
	private DebugNotifications _notificationsPanel;

	// Token: 0x040035A5 RID: 13733
	private DebugTids _tidsPanel;

	// Token: 0x040035A6 RID: 13734
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
