using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200095A RID: 2394
public class DebugVersionLegacyPanel : IDebugPanel
{
	// Token: 0x060045E7 RID: 17895 RVA: 0x00131398 File Offset: 0x0012F598
	public DebugVersionLegacyPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060045E8 RID: 17896 RVA: 0x001313A4 File Offset: 0x0012F5A4
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		for (int i = 1; i <= 10; i++)
		{
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(("Force Max Level Legacy to :" + i).ToString(), Color.white, new IDebugPanel.Function(this.ForceMaxLevelLegacy), i));
		}
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Force Version to 1.6", Color.white, new IDebugPanel.Function(this.ForceUserStateVersionLegacy), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Force Version to 2.0 ", Color.white, new IDebugPanel.Function(this.ForceUserStateNewVersion), 0));
	}

	// Token: 0x060045E9 RID: 17897 RVA: 0x00131454 File Offset: 0x0012F654
	public override void OnDestroy()
	{
	}

	// Token: 0x060045EA RID: 17898 RVA: 0x00131458 File Offset: 0x0012F658
	public override void OnEnable()
	{
	}

	// Token: 0x060045EB RID: 17899 RVA: 0x0013145C File Offset: 0x0012F65C
	public override void OnDisable()
	{
	}

	// Token: 0x060045EC RID: 17900 RVA: 0x00131460 File Offset: 0x0012F660
	public override void Update()
	{
	}

	// Token: 0x060045ED RID: 17901 RVA: 0x00131464 File Offset: 0x0012F664
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060045EE RID: 17902 RVA: 0x00131484 File Offset: 0x0012F684
	private void ForceMaxLevelLegacy(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminForceMaxLevelLegacy(buttonInfo.IntParam);
	}

	// Token: 0x060045EF RID: 17903 RVA: 0x00131498 File Offset: 0x0012F698
	private void ForceUserStateVersionLegacy(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminForceUserStateVersionLegacy();
	}

	// Token: 0x060045F0 RID: 17904 RVA: 0x001314A4 File Offset: 0x0012F6A4
	private void ForceUserStateNewVersion(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminForceUserStateNewVersion();
	}

	// Token: 0x040035F2 RID: 13810
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
