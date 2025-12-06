using System;
using UnityEngine;

// Token: 0x020009EA RID: 2538
public class EnemySplitterBoss : IEnemy
{
	// Token: 0x06004AEB RID: 19179 RVA: 0x0014EAE0 File Offset: 0x0014CCE0
	protected override void Awake()
	{
		this._behaviorController = base.GetComponent<BehaviorController>();
	}

	// Token: 0x06004AEC RID: 19180 RVA: 0x0014EAF0 File Offset: 0x0014CCF0
	protected override void Start()
	{
		base.Start();
		this._bigDaddy = (UnityEngine.Object.Instantiate(this.BigDaddyPrefab, base.transform.position, base.transform.rotation) as IEnemy);
		this._mediumDaddy_1 = (UnityEngine.Object.Instantiate(this.MediumDaddyPrefab, base.transform.position + base.transform.right * 3f, base.transform.rotation) as IEnemy);
		this._mediumDaddy_2 = (UnityEngine.Object.Instantiate(this.MediumDaddyPrefab, base.transform.position - base.transform.right * 3f, base.transform.rotation) as IEnemy);
		this._smallDaddy_1_1 = (UnityEngine.Object.Instantiate(this.SmallDaddyPrefab, base.transform.position + base.transform.right * 3f, base.transform.rotation) as IEnemy);
		this._smallDaddy_1_2 = (UnityEngine.Object.Instantiate(this.SmallDaddyPrefab, base.transform.position - base.transform.right * 3f, base.transform.rotation) as IEnemy);
		this._smallDaddy_2_1 = (UnityEngine.Object.Instantiate(this.SmallDaddyPrefab, base.transform.position + base.transform.right * 3f, base.transform.rotation) as IEnemy);
		this._smallDaddy_2_2 = (UnityEngine.Object.Instantiate(this.SmallDaddyPrefab, base.transform.position - base.transform.right * 3f, base.transform.rotation) as IEnemy);
		this._bigDaddy.name = this.BigDaddyPrefab.name;
		this._mediumDaddy_1.name = this.MediumDaddyPrefab.name;
		this._mediumDaddy_2.name = this.MediumDaddyPrefab.name;
		this._smallDaddy_1_1.name = this.SmallDaddyPrefab.name;
		this._smallDaddy_1_2.name = this.SmallDaddyPrefab.name;
		this._smallDaddy_2_1.name = this.SmallDaddyPrefab.name;
		this._smallDaddy_2_2.name = this.SmallDaddyPrefab.name;
		this.MaxHP = this._bigDaddy.HP + this._mediumDaddy_1.HP + this._mediumDaddy_2.HP + this._smallDaddy_1_1.HP + this._smallDaddy_1_2.HP + this._smallDaddy_2_1.HP + this._smallDaddy_2_2.HP;
		this.HP = this.MaxHP;
		this._bigDaddy.EventDeath += this.BigDaddyDies;
		this._mediumDaddy_1.EventDeath += this.MediumDaddyOneDies;
		this._mediumDaddy_2.EventDeath += this.MediumDaddyTwoDies;
		this._bigDaddy.gameObject.SetActive(true);
		this._mediumDaddy_1.gameObject.SetActive(false);
		this._mediumDaddy_2.gameObject.SetActive(false);
		this._smallDaddy_1_1.gameObject.SetActive(false);
		this._smallDaddy_1_2.gameObject.SetActive(false);
		this._smallDaddy_2_1.gameObject.SetActive(false);
		this._smallDaddy_2_2.gameObject.SetActive(false);
		this._bigDaddy.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		this._mediumDaddy_1.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		this._mediumDaddy_2.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		this._smallDaddy_1_1.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		this._smallDaddy_1_2.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		this._smallDaddy_2_1.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		this._smallDaddy_2_2.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
	}

	// Token: 0x06004AED RID: 19181 RVA: 0x0014EF88 File Offset: 0x0014D188
	protected override void OnEnable()
	{
		base.OnEnable();
	}

	// Token: 0x06004AEE RID: 19182 RVA: 0x0014EF90 File Offset: 0x0014D190
	protected override void OnDisable()
	{
		base.OnDisable();
	}

	// Token: 0x06004AEF RID: 19183 RVA: 0x0014EF98 File Offset: 0x0014D198
	protected override void Update()
	{
		base.Update();
		int num = 0;
		if (this._bigDaddy)
		{
			num += this._bigDaddy.HP;
		}
		if (this._mediumDaddy_1)
		{
			num += this._mediumDaddy_1.HP;
		}
		if (this._mediumDaddy_2)
		{
			num += this._mediumDaddy_2.HP;
		}
		if (this._smallDaddy_1_1)
		{
			num += this._smallDaddy_1_1.HP;
		}
		if (this._smallDaddy_1_2)
		{
			num += this._smallDaddy_1_2.HP;
		}
		if (this._smallDaddy_2_1)
		{
			num += this._smallDaddy_2_1.HP;
		}
		if (this._smallDaddy_2_2)
		{
			num += this._smallDaddy_2_2.HP;
		}
		this.HP = num;
		if (this.HP <= 0 && !this._dead)
		{
			this._killer = IGameController.IGCInstance.PlayerControllerProxyRef;
			if (this._killer != null)
			{
				this._killer.GetDragon().GetComponent<DragonCollisionController>().EnemyKilled(base.gameObject, IEnemy.Hit.PHYSIC, 0, this.GetEnemyType());
			}
			this._dead = true;
			this.Death();
		}
	}

	// Token: 0x06004AF0 RID: 19184 RVA: 0x0014F0E8 File Offset: 0x0014D2E8
	protected override void Death()
	{
		base.Death();
		base.StartCoroutine(base.WaitAndRewardAndDestroy(3f));
	}

	// Token: 0x06004AF1 RID: 19185 RVA: 0x0014F104 File Offset: 0x0014D304
	public void ActivateBigDaddy()
	{
		this._bigDaddy.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		this.MaxHP = this._bigDaddy.HP + this._mediumDaddy_1.HP + this._mediumDaddy_2.HP + this._smallDaddy_1_1.HP + this._smallDaddy_1_2.HP + this._smallDaddy_2_1.HP + this._smallDaddy_2_2.HP;
	}

	// Token: 0x06004AF2 RID: 19186 RVA: 0x0014F180 File Offset: 0x0014D380
	private void BigDaddyDies(object sender, HitInfo args)
	{
		this._bigDaddy.EventDeath -= this.BigDaddyDies;
		this._mediumDaddy_1.transform.position = PhysicsHelper.GetGroundCollision(this._bigDaddy.transform.position);
		this._mediumDaddy_2.transform.position = PhysicsHelper.GetGroundCollision(this._bigDaddy.transform.position);
		this._mediumDaddy_1.gameObject.SetActive(true);
		this._mediumDaddy_2.gameObject.SetActive(true);
		this._mediumDaddy_1.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		this._mediumDaddy_2.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
	}

	// Token: 0x06004AF3 RID: 19187 RVA: 0x0014F23C File Offset: 0x0014D43C
	private void MediumDaddyOneDies(object sender, HitInfo args)
	{
		this._mediumDaddy_1.EventDeath -= this.MediumDaddyOneDies;
		this._smallDaddy_1_1.transform.position = PhysicsHelper.GetGroundCollision(this._mediumDaddy_1.transform.position);
		this._smallDaddy_1_2.transform.position = PhysicsHelper.GetGroundCollision(this._mediumDaddy_1.transform.position);
		this._smallDaddy_1_1.gameObject.SetActive(true);
		this._smallDaddy_1_2.gameObject.SetActive(true);
		this._smallDaddy_1_1.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		this._smallDaddy_1_2.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
	}

	// Token: 0x06004AF4 RID: 19188 RVA: 0x0014F2F8 File Offset: 0x0014D4F8
	private void MediumDaddyTwoDies(object sender, HitInfo args)
	{
		this._mediumDaddy_2.EventDeath -= this.MediumDaddyTwoDies;
		this._smallDaddy_2_1.transform.position = PhysicsHelper.GetGroundCollision(this._mediumDaddy_2.transform.position);
		this._smallDaddy_2_2.transform.position = PhysicsHelper.GetGroundCollision(this._mediumDaddy_2.transform.position);
		this._smallDaddy_2_1.gameObject.SetActive(true);
		this._smallDaddy_2_2.gameObject.SetActive(true);
		this._smallDaddy_2_1.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		this._smallDaddy_2_2.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
	}

	// Token: 0x06004AF5 RID: 19189 RVA: 0x0014F3B4 File Offset: 0x0014D5B4
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(base.transform.position, 0.5f);
	}

	// Token: 0x04003A97 RID: 14999
	public IEnemy BigDaddyPrefab;

	// Token: 0x04003A98 RID: 15000
	public IEnemy MediumDaddyPrefab;

	// Token: 0x04003A99 RID: 15001
	public IEnemy SmallDaddyPrefab;

	// Token: 0x04003A9A RID: 15002
	private IEnemy _bigDaddy;

	// Token: 0x04003A9B RID: 15003
	private IEnemy _mediumDaddy_1;

	// Token: 0x04003A9C RID: 15004
	private IEnemy _mediumDaddy_2;

	// Token: 0x04003A9D RID: 15005
	private IEnemy _smallDaddy_1_1;

	// Token: 0x04003A9E RID: 15006
	private IEnemy _smallDaddy_1_2;

	// Token: 0x04003A9F RID: 15007
	private IEnemy _smallDaddy_2_1;

	// Token: 0x04003AA0 RID: 15008
	private IEnemy _smallDaddy_2_2;
}
