using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000935 RID: 2357
public class DebugAchievementsPanel : IDebugPanel
{
	// Token: 0x060043AD RID: 17325 RVA: 0x001281A0 File Offset: 0x001263A0
	public DebugAchievementsPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show Achievements (Android)", Color.white, new IDebugPanel.Function(this.ShowAchievements), 0));
		for (int i = 0; i < Enum.GetValues(typeof(Achievement)).Length; i++)
		{
			this._buttons.Add(new IDebugPanel.DebugButtonInfo("Pass Achievement " + ((Achievement)i).ToString(), Color.white, new IDebugPanel.Function(this.PassAchievement), i));
		}
	}

	// Token: 0x060043AE RID: 17326 RVA: 0x00128244 File Offset: 0x00126444
	private void ShowAchievements(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		HttpConnectionManager.Instance.ShowAchievements();
	}

	// Token: 0x060043AF RID: 17327 RVA: 0x00128250 File Offset: 0x00126450
	private void PassAchievement(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		AchievementController.Instance.CompleteAchievementAdminPanel((Achievement)buttonInfo.IntParam);
	}

	// Token: 0x060043B0 RID: 17328 RVA: 0x00128264 File Offset: 0x00126464
	public override void Start()
	{
	}

	// Token: 0x060043B1 RID: 17329 RVA: 0x00128268 File Offset: 0x00126468
	public override void OnDestroy()
	{
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x0012826C File Offset: 0x0012646C
	public override void OnEnable()
	{
	}

	// Token: 0x060043B3 RID: 17331 RVA: 0x00128270 File Offset: 0x00126470
	public override void OnDisable()
	{
	}

	// Token: 0x060043B4 RID: 17332 RVA: 0x00128274 File Offset: 0x00126474
	public override void Update()
	{
	}

	// Token: 0x060043B5 RID: 17333 RVA: 0x00128278 File Offset: 0x00126478
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x04003562 RID: 13666
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
