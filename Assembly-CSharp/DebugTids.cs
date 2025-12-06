using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000957 RID: 2391
public class DebugTids : IDebugPanel
{
	// Token: 0x060045B9 RID: 17849 RVA: 0x00130BAC File Offset: 0x0012EDAC
	public DebugTids(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060045BA RID: 17850 RVA: 0x00130BB8 File Offset: 0x0012EDB8
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Start checking localized keys", Color.white, new IDebugPanel.Function(this.StartNotUsedLocalizeKeys), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Continue checking localized keys", Color.white, new IDebugPanel.Function(this.ContinueNotUsedLocalizeKeys), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Stop checking localized keys", Color.white, new IDebugPanel.Function(this.StopNotUsedLocalizeKeys), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Save Localized keys", Color.white, new IDebugPanel.Function(this.SaveNotUsedLocalizeKeys), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Share Localized keys", Color.white, new IDebugPanel.Function(this.GetNotUsedLocalizeKeys), 0));
	}

	// Token: 0x060045BB RID: 17851 RVA: 0x00130C94 File Offset: 0x0012EE94
	public override void OnDestroy()
	{
	}

	// Token: 0x060045BC RID: 17852 RVA: 0x00130C98 File Offset: 0x0012EE98
	public override void Start()
	{
	}

	// Token: 0x060045BD RID: 17853 RVA: 0x00130C9C File Offset: 0x0012EE9C
	public override void OnDisable()
	{
	}

	// Token: 0x060045BE RID: 17854 RVA: 0x00130CA0 File Offset: 0x0012EEA0
	public override void Update()
	{
	}

	// Token: 0x060045BF RID: 17855 RVA: 0x00130CA4 File Offset: 0x0012EEA4
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060045C0 RID: 17856 RVA: 0x00130CC4 File Offset: 0x0012EEC4
	private void StartNotUsedLocalizeKeys(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060045C1 RID: 17857 RVA: 0x00130CC8 File Offset: 0x0012EEC8
	private void StopNotUsedLocalizeKeys(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060045C2 RID: 17858 RVA: 0x00130CCC File Offset: 0x0012EECC
	private void SaveNotUsedLocalizeKeys(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060045C3 RID: 17859 RVA: 0x00130CD0 File Offset: 0x0012EED0
	private void GetNotUsedLocalizeKeys(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060045C4 RID: 17860 RVA: 0x00130CD4 File Offset: 0x0012EED4
	private void SaveFile()
	{
	}

	// Token: 0x060045C5 RID: 17861 RVA: 0x00130CD8 File Offset: 0x0012EED8
	private void ContinueNotUsedLocalizeKeys(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x040035EA RID: 13802
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
