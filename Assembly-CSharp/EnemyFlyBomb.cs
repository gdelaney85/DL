using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009E1 RID: 2529
public class EnemyFlyBomb : EnemyFly
{
	// Token: 0x06004AA5 RID: 19109 RVA: 0x0014CFA4 File Offset: 0x0014B1A4
	protected override void Start()
	{
		this.FlyingBombAni = this.EnemyVisual.GetComponent<Animator>();
		base.Start();
		if (this.StartWithBomb)
		{
			this.InstantiateBomb();
			this._canRespawn = false;
		}
	}

	// Token: 0x06004AA6 RID: 19110 RVA: 0x0014CFD8 File Offset: 0x0014B1D8
	protected override void Update()
	{
		base.Update();
		if (!this.IsDead())
		{
			if (GameController.instance && GameController.instance.LevelStarted)
			{
				this._deltaTimeToExplosion += Time.deltaTime;
			}
			if (this._deltaTimeToExplosion >= this.Timings[this._indexToThrow % this.Timings.Count] && this._bomb)
			{
				this._indexToThrow++;
				this._bomb.transform.parent = null;
				EnemyBomb component = this._bomb.GetComponent<EnemyBomb>();
				component.DetachShadow();
				component.Owner = base.GetComponent<IEnemy>();
				component.expensiveShadow = this.ExpensiveShadow;
				this._deltaTimeToExplosion = 0f;
				this._canRespawn = true;
				UnityEngine.Object.Destroy(this._bomb, 2f);
				this._bomb = null;
				this.FlyingBombAni.SetBool("Attack", true);
			}
			if (this._deltaTimeToExplosion >= this.TimeToRespawn && !this._bomb && this._canRespawn)
			{
				this._canRespawn = false;
				this.InstantiateBomb();
				this.FlyingBombAni.SetBool("Attack", false);
			}
		}
	}

	// Token: 0x06004AA7 RID: 19111 RVA: 0x0014D12C File Offset: 0x0014B32C
	private void InstantiateBomb()
	{
		if (this.IsDead() || string.IsNullOrEmpty(this.bombResource))
		{
			return;
		}
		this._bomb = UnityEngine.Object.Instantiate<GameObject>(Resources.Load(ResourcesFolderPathHelper.GetFullPath(this.bombResource, ResourcesFolderPathHelper.PROJECTILES)) as GameObject);
		this._bomb.transform.parent = this.HelperBomb.transform;
		this._bomb.GetComponent<EnemyBomb>().ExplosionArea = this.ExplosionAreaBomb;
		this._bomb.transform.localPosition = Vector3.down * 0.5f;
		this._bomb.transform.localRotation = this.HelperBomb.rotation;
	}

	// Token: 0x06004AA8 RID: 19112 RVA: 0x0014D1E8 File Offset: 0x0014B3E8
	public override EnemyType GetEnemyType()
	{
		return EnemyType.BOMBER;
	}

	// Token: 0x04003A58 RID: 14936
	public string bombResource;

	// Token: 0x04003A59 RID: 14937
	public Transform HelperBomb;

	// Token: 0x04003A5A RID: 14938
	public float ExplosionAreaBomb = 3f;

	// Token: 0x04003A5B RID: 14939
	private Animator FlyingBombAni;

	// Token: 0x04003A5C RID: 14940
	public bool StartWithBomb = true;

	// Token: 0x04003A5D RID: 14941
	public List<float> Timings = new List<float>();

	// Token: 0x04003A5E RID: 14942
	public float TimeToRespawn = 2f;

	// Token: 0x04003A5F RID: 14943
	private bool _canRespawn = true;

	// Token: 0x04003A60 RID: 14944
	private float _deltaTimeToExplosion;

	// Token: 0x04003A61 RID: 14945
	private GameObject _bomb;

	// Token: 0x04003A62 RID: 14946
	private int _indexToThrow;
}
