using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200093C RID: 2364
public class DebugDragonChangeBySkill : IDebugPanel
{
	// Token: 0x06004428 RID: 17448 RVA: 0x00129DAC File Offset: 0x00127FAC
	public DebugDragonChangeBySkill(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004429 RID: 17449 RVA: 0x00129DB8 File Offset: 0x00127FB8
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("GLIDE", Color.white, new IDebugPanel.Function(this.ChangeDragon), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("WALL CLIMB", Color.white, new IDebugPanel.Function(this.ChangeDragon), 1));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("DASH", Color.white, new IDebugPanel.Function(this.ChangeDragon), 3));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("STOMP", Color.white, new IDebugPanel.Function(this.ChangeDragon), 6));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("FLAP", Color.white, new IDebugPanel.Function(this.ChangeDragon), 8));
	}

	// Token: 0x0600442A RID: 17450 RVA: 0x00129E94 File Offset: 0x00128094
	public override void OnDestroy()
	{
	}

	// Token: 0x0600442B RID: 17451 RVA: 0x00129E98 File Offset: 0x00128098
	public override void OnEnable()
	{
	}

	// Token: 0x0600442C RID: 17452 RVA: 0x00129E9C File Offset: 0x0012809C
	public override void OnDisable()
	{
	}

	// Token: 0x0600442D RID: 17453 RVA: 0x00129EA0 File Offset: 0x001280A0
	public override void Update()
	{
	}

	// Token: 0x0600442E RID: 17454 RVA: 0x00129EA4 File Offset: 0x001280A4
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600442F RID: 17455 RVA: 0x00129EC4 File Offset: 0x001280C4
	private void ChangeDragon(IDebugPanel.DebugButtonInfo dbi)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(dbi.IntParam, true);
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
		}
		if (GameController.instance != null)
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			ChangeDragonEffect changeDragonEffect = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
			changeDragonEffect.IdNewDragon = dbi.IntParam;
			GUIMain.Instance.UpdateDragon(dbi.IntParam);
			GameController.instance.UseDragon(dbi.IntParam);
		}
	}

	// Token: 0x04003572 RID: 13682
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
