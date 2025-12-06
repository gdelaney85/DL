using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000951 RID: 2385
public class DebugResourcesPanel : IDebugPanel
{
	// Token: 0x06004544 RID: 17732 RVA: 0x0012E2B8 File Offset: 0x0012C4B8
	public DebugResourcesPanel()
	{
	}

	// Token: 0x06004545 RID: 17733 RVA: 0x0012E2C0 File Offset: 0x0012C4C0
	public DebugResourcesPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004546 RID: 17734 RVA: 0x0012E2CC File Offset: 0x0012C4CC
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Fill Lives", Color.white, new IDebugPanel.Function(this.FillLives), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Remove Lives", Color.white, new IDebugPanel.Function(this.RemoveLives), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Fill Coins", Color.white, new IDebugPanel.Function(this.FillCoins), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Fill Gems", Color.white, new IDebugPanel.Function(this.FillGems), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Add some keys", Color.white, new IDebugPanel.Function(this.FillKeys), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Remove keys", Color.white, new IDebugPanel.Function(this.RemoveKeys), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Fast Forward", Color.white, new IDebugPanel.Function(this.FastForward), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Add boosters", Color.white, new IDebugPanel.Function(this.AddBoosters), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Use infinite boosters", Color.white, new IDebugPanel.Function(this.ToogleUseInfiniteBoosters), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Clear resources", Color.white, new IDebugPanel.Function(this.ClearResources), 0));
	}

	// Token: 0x06004547 RID: 17735 RVA: 0x0012E46C File Offset: 0x0012C66C
	public override void OnDestroy()
	{
	}

	// Token: 0x06004548 RID: 17736 RVA: 0x0012E470 File Offset: 0x0012C670
	public override void OnEnable()
	{
	}

	// Token: 0x06004549 RID: 17737 RVA: 0x0012E474 File Offset: 0x0012C674
	public override void OnDisable()
	{
	}

	// Token: 0x0600454A RID: 17738 RVA: 0x0012E478 File Offset: 0x0012C678
	public override void Update()
	{
	}

	// Token: 0x0600454B RID: 17739 RVA: 0x0012E47C File Offset: 0x0012C67C
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600454C RID: 17740 RVA: 0x0012E49C File Offset: 0x0012C69C
	public void FillLivesMethod()
	{
		UserState.Instance.AdminGiveLives(UserState.Instance.MaxLivesToRegenerate);
	}

	// Token: 0x0600454D RID: 17741 RVA: 0x0012E4B4 File Offset: 0x0012C6B4
	private void FillLives(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.FillLivesMethod();
	}

	// Token: 0x0600454E RID: 17742 RVA: 0x0012E4BC File Offset: 0x0012C6BC
	private void RemoveLives(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminRemoveLives();
	}

	// Token: 0x0600454F RID: 17743 RVA: 0x0012E4C8 File Offset: 0x0012C6C8
	public void FillCoinsMethod()
	{
		UserState.Instance.AdminGiveCoins();
	}

	// Token: 0x06004550 RID: 17744 RVA: 0x0012E4D4 File Offset: 0x0012C6D4
	private void FillCoins(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.FillCoinsMethod();
	}

	// Token: 0x06004551 RID: 17745 RVA: 0x0012E4DC File Offset: 0x0012C6DC
	private void FillGems(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveGems();
	}

	// Token: 0x06004552 RID: 17746 RVA: 0x0012E4E8 File Offset: 0x0012C6E8
	private void FastForward(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.FastForwardTime();
	}

	// Token: 0x06004553 RID: 17747 RVA: 0x0012E4F4 File Offset: 0x0012C6F4
	private void AddBoosters(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminAddBoosters();
	}

	// Token: 0x06004554 RID: 17748 RVA: 0x0012E500 File Offset: 0x0012C700
	private void ClearResources(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearResources();
			UserState.Instance.ChangeDragon(0, true);
		}
	}

	// Token: 0x06004555 RID: 17749 RVA: 0x0012E534 File Offset: 0x0012C734
	private void FillKeys(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveKeys();
	}

	// Token: 0x06004556 RID: 17750 RVA: 0x0012E540 File Offset: 0x0012C740
	private void RemoveKeys(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AminRemoveKeys();
	}

	// Token: 0x06004557 RID: 17751 RVA: 0x0012E54C File Offset: 0x0012C74C
	private void ToogleUseInfiniteBoosters(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x040035C7 RID: 13767
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
