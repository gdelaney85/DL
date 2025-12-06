using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000941 RID: 2369
public class DebugFacebookPanel : IDebugPanel
{
	// Token: 0x0600445D RID: 17501 RVA: 0x0012AB14 File Offset: 0x00128D14
	public DebugFacebookPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x0600445E RID: 17502 RVA: 0x0012AB20 File Offset: 0x00128D20
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Login", Color.white, new IDebugPanel.Function(this.Login), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Logout", Color.white, new IDebugPanel.Function(this.Logout), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Clear friends", Color.white, new IDebugPanel.Function(this.ClearFriends), 0));
	}

	// Token: 0x0600445F RID: 17503 RVA: 0x0012ABB0 File Offset: 0x00128DB0
	public override void OnDestroy()
	{
	}

	// Token: 0x06004460 RID: 17504 RVA: 0x0012ABB4 File Offset: 0x00128DB4
	public override void OnEnable()
	{
	}

	// Token: 0x06004461 RID: 17505 RVA: 0x0012ABB8 File Offset: 0x00128DB8
	public override void OnDisable()
	{
	}

	// Token: 0x06004462 RID: 17506 RVA: 0x0012ABBC File Offset: 0x00128DBC
	public override void Update()
	{
	}

	// Token: 0x06004463 RID: 17507 RVA: 0x0012ABC0 File Offset: 0x00128DC0
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x06004464 RID: 17508 RVA: 0x0012ABE0 File Offset: 0x00128DE0
	private void Login(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		HttpConnectionManager.Instance.FacebookLogin(null, true, null, null);
	}

	// Token: 0x06004465 RID: 17509 RVA: 0x0012ABF0 File Offset: 0x00128DF0
	private void Logout(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		HttpConnectionManager.Instance.FacebookLogout();
	}

	// Token: 0x06004466 RID: 17510 RVA: 0x0012ABFC File Offset: 0x00128DFC
	private void ClearFriends(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminClearFriends();
	}

	// Token: 0x04003588 RID: 13704
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
