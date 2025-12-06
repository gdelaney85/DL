using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000944 RID: 2372
public class DebugGiveCrystalsPanel : IDebugPanel
{
	// Token: 0x06004493 RID: 17555 RVA: 0x0012BAFC File Offset: 0x00129CFC
	public DebugGiveCrystalsPanel()
	{
	}

	// Token: 0x06004494 RID: 17556 RVA: 0x0012BB04 File Offset: 0x00129D04
	public DebugGiveCrystalsPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004495 RID: 17557 RVA: 0x0012BB10 File Offset: 0x00129D10
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
	}

	// Token: 0x06004496 RID: 17558 RVA: 0x0012BB20 File Offset: 0x00129D20
	public override void OnDestroy()
	{
	}

	// Token: 0x06004497 RID: 17559 RVA: 0x0012BB24 File Offset: 0x00129D24
	public override void OnEnable()
	{
		List<string> list = new List<string>(GameData.Instance.Episodes.Keys);
		foreach (string text in list)
		{
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(text, Color.white, new IDebugPanel.Function(this.GiveCrystals), 0));
		}
	}

	// Token: 0x06004498 RID: 17560 RVA: 0x0012BBB8 File Offset: 0x00129DB8
	public override void OnDisable()
	{
	}

	// Token: 0x06004499 RID: 17561 RVA: 0x0012BBBC File Offset: 0x00129DBC
	public override void Update()
	{
	}

	// Token: 0x0600449A RID: 17562 RVA: 0x0012BBC0 File Offset: 0x00129DC0
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600449B RID: 17563 RVA: 0x0012BBE0 File Offset: 0x00129DE0
	private void GiveCrystals(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		string text = buttonInfo.Text;
		UserState.Instance.AdminGiveCrystalsForEpisode(text);
	}

	// Token: 0x0600449C RID: 17564 RVA: 0x0012BC00 File Offset: 0x00129E00
	public void GiveCrystalsForEpisode1()
	{
		UserState.Instance.AdminGiveCrystalsForEpisode("episode_1");
	}

	// Token: 0x04003592 RID: 13714
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
