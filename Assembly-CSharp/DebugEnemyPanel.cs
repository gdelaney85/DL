using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200093E RID: 2366
public class DebugEnemyPanel : IDebugPanel
{
	// Token: 0x0600444B RID: 17483 RVA: 0x0012A6B0 File Offset: 0x001288B0
	public DebugEnemyPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x0600444C RID: 17484 RVA: 0x0012A6BC File Offset: 0x001288BC
	public override void Start()
	{
	}

	// Token: 0x0600444D RID: 17485 RVA: 0x0012A6C0 File Offset: 0x001288C0
	public override void OnDestroy()
	{
	}

	// Token: 0x0600444E RID: 17486 RVA: 0x0012A6C4 File Offset: 0x001288C4
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Walker Tier1", Color.white, new IDebugPanel.Function(this.SpawnEnemyEarth), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Walker Tier2", Color.white, new IDebugPanel.Function(this.SpawnEnemyEarth), 1));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Shooter Tier1", Color.white, new IDebugPanel.Function(this.SpawnEnemyEarth), 2));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Shooter Tier2", Color.white, new IDebugPanel.Function(this.SpawnEnemyEarth), 3));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Chain", Color.white, new IDebugPanel.Function(this.SpawnEnemyEarth), 4));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Fly", Color.white, new IDebugPanel.Function(this.SpawnEnemyFly), 5));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Fly Bomb", Color.white, new IDebugPanel.Function(this.SpawnEnemyFly), 6));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Kamikaze", Color.white, new IDebugPanel.Function(this.SpawnEnemyEarth), 7));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Spawn Walker Spikes", Color.white, new IDebugPanel.Function(this.SpawnEnemyEarth), 8));
	}

	// Token: 0x0600444F RID: 17487 RVA: 0x0012A83C File Offset: 0x00128A3C
	public override void OnDisable()
	{
	}

	// Token: 0x06004450 RID: 17488 RVA: 0x0012A840 File Offset: 0x00128A40
	public override void Update()
	{
	}

	// Token: 0x06004451 RID: 17489 RVA: 0x0012A844 File Offset: 0x00128A44
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x06004452 RID: 17490 RVA: 0x0012A864 File Offset: 0x00128A64
	private string GetNameByEnemy(DebugEnemyPanel.TypeEnemy enemy)
	{
		switch (enemy)
		{
		case DebugEnemyPanel.TypeEnemy.WALKER_TIER1:
			return "Enemy_Walker_Tier2";
		case DebugEnemyPanel.TypeEnemy.WALKER_TIER2:
			return "Enemy_Walker_Tier1";
		case DebugEnemyPanel.TypeEnemy.SHOOTER_TIER1:
			return "Enemy_Shooter_Tier1";
		case DebugEnemyPanel.TypeEnemy.SHOOTER_TIER2:
			return "Enemy_Shooter_Tier2";
		case DebugEnemyPanel.TypeEnemy.WALKER_CHAIN:
			return "Enemy_Chained_Tier1";
		case DebugEnemyPanel.TypeEnemy.FLYER_TIER1:
			return "Enemy_Fly_Bomb_Tier1_Path";
		case DebugEnemyPanel.TypeEnemy.FLYER_BOMB:
			return "Enemy_Fly_Bomb_Tier1";
		case DebugEnemyPanel.TypeEnemy.KAMIKAZE:
			return "Enemy_Walker_Bomb_Tier1";
		case DebugEnemyPanel.TypeEnemy.WALKER_SPIKES:
			return "Enemy_Spiky_Tier1";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06004453 RID: 17491 RVA: 0x0012A8E0 File Offset: 0x00128AE0
	private void SpawnEnemy(string name, float height)
	{
		Quaternion rotation = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.rotation;
		rotation.SetLookRotation(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, Vector3.up);
		UnityEngine.Object.Instantiate(Resources.Load(name), IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.forward * 10f + Vector3.up * height, rotation);
	}

	// Token: 0x06004454 RID: 17492 RVA: 0x0012A98C File Offset: 0x00128B8C
	private void SpawnEnemyFly(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (IGameController.IGCInstance)
		{
			this.SpawnEnemy(this.GetNameByEnemy((DebugEnemyPanel.TypeEnemy)buttonInfo.IntParam), 3f);
		}
	}

	// Token: 0x06004455 RID: 17493 RVA: 0x0012A9C0 File Offset: 0x00128BC0
	private void SpawnEnemyEarth(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.SpawnEnemy(this.GetNameByEnemy((DebugEnemyPanel.TypeEnemy)buttonInfo.IntParam), 0f);
	}

	// Token: 0x04003574 RID: 13684
	private const string WalkerTier1 = "Enemy_Walker_Tier1";

	// Token: 0x04003575 RID: 13685
	private const string WalkerTier2 = "Enemy_Walker_Tier2";

	// Token: 0x04003576 RID: 13686
	private const string ShooterTier1 = "Enemy_Shooter_Tier1";

	// Token: 0x04003577 RID: 13687
	private const string ShooterTier2 = "Enemy_Shooter_Tier2";

	// Token: 0x04003578 RID: 13688
	private const string WalkerChain = "Enemy_Chained_Tier1";

	// Token: 0x04003579 RID: 13689
	private const string FlyerTier1 = "Enemy_Fly_Bomb_Tier1_Path";

	// Token: 0x0400357A RID: 13690
	private const string FlyerBomb = "Enemy_Fly_Bomb_Tier1";

	// Token: 0x0400357B RID: 13691
	private const string Kamikaze = "Enemy_Walker_Bomb_Tier1";

	// Token: 0x0400357C RID: 13692
	private const string WalkerSpikes = "Enemy_Spiky_Tier1";

	// Token: 0x0400357D RID: 13693
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x0200093F RID: 2367
	private enum TypeEnemy
	{
		// Token: 0x0400357F RID: 13695
		WALKER_TIER1,
		// Token: 0x04003580 RID: 13696
		WALKER_TIER2,
		// Token: 0x04003581 RID: 13697
		SHOOTER_TIER1,
		// Token: 0x04003582 RID: 13698
		SHOOTER_TIER2,
		// Token: 0x04003583 RID: 13699
		WALKER_CHAIN,
		// Token: 0x04003584 RID: 13700
		FLYER_TIER1,
		// Token: 0x04003585 RID: 13701
		FLYER_BOMB,
		// Token: 0x04003586 RID: 13702
		KAMIKAZE,
		// Token: 0x04003587 RID: 13703
		WALKER_SPIKES
	}
}
