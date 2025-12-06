using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A03 RID: 2563
public class KickingBombParameters : MonoBehaviour
{
	// Token: 0x06004BEE RID: 19438 RVA: 0x001549CC File Offset: 0x00152BCC
	private void Start()
	{
		this.InitKickBomb();
	}

	// Token: 0x06004BEF RID: 19439 RVA: 0x001549D4 File Offset: 0x00152BD4
	private void RemoveKickBombUsed(EnemyKickingBomb kick)
	{
		kick.gameObject.SetActive(false);
		this._kickbombsInUse.Remove(kick);
		this._kickbombRecycled.Add(kick);
	}

	// Token: 0x06004BF0 RID: 19440 RVA: 0x00154A08 File Offset: 0x00152C08
	public void SetPlayerIsInside(bool playerIsInside)
	{
		this._playerIsInsideVolume = playerIsInside;
	}

	// Token: 0x06004BF1 RID: 19441 RVA: 0x00154A14 File Offset: 0x00152C14
	private void InitKickBomb()
	{
		if (this._kickbombRecycled.Count > 0)
		{
			this._enemyKickingBomb = this._kickbombRecycled[0];
			this._enemyKickingBomb.gameObject.SetActive(true);
			this._kickbombRecycled.Remove(this._enemyKickingBomb);
		}
		else
		{
			if (this.KickingBombPrefab == string.Empty)
			{
				this.KickingBombPrefab = "Kicking_Bomb";
			}
			this.KickingBombPrefab = ResourcesFolderPathHelper.GetFullPath(this.KickingBombPrefab, ResourcesFolderPathHelper.ENEMY);
			UnityEngine.Object @object = Resources.Load(this.KickingBombPrefab);
			if (@object == null)
			{
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(@object, this.InitPoint.transform.position, this.InitPoint.transform.rotation) as GameObject;
			this._enemyKickingBomb = gameObject.GetComponent<EnemyKickingBomb>();
		}
		this._kickbombsInUse.Add(this._enemyKickingBomb);
		CherryPrefab[] coins = null;
		if (this.ParentCoins != null)
		{
			coins = this.ParentCoins.GetComponentsInChildren<CherryPrefab>();
		}
		this._enemyKickingBomb.Init(this.TimeMovement, this.Height, this.AngleCurve, this.BlastRadius, this.Target.transform.position, this.InitPoint.transform.position, this.VisionAngle, coins, new EnemyKickingBomb.RemoveKickingBall(this.RemoveKickBombUsed), false);
	}

	// Token: 0x06004BF2 RID: 19442 RVA: 0x00154B7C File Offset: 0x00152D7C
	private bool CanRespawn()
	{
		return this.NumRespawned < 0 || this._currentRespawn < this.NumRespawned;
	}

	// Token: 0x06004BF3 RID: 19443 RVA: 0x00154B9C File Offset: 0x00152D9C
	private void Update()
	{
		if (this.NeedsRespawn && this.CanRespawn() && (!this._enemyKickingBomb || this._enemyKickingBomb.IsKicked) && this.Target)
		{
			this._delta += Time.deltaTime;
			if (this._delta >= this.RespawnDelay && !this._playerIsInsideVolume)
			{
				this._currentRespawn++;
				this._delta = 0f;
				this.InitKickBomb();
			}
		}
	}

	// Token: 0x04003B87 RID: 15239
	public GameObject ParentCoins;

	// Token: 0x04003B88 RID: 15240
	public GameObject Target;

	// Token: 0x04003B89 RID: 15241
	public GameObject InitPoint;

	// Token: 0x04003B8A RID: 15242
	public float TimeMovement = 2f;

	// Token: 0x04003B8B RID: 15243
	public bool NeedsRespawn;

	// Token: 0x04003B8C RID: 15244
	public float RespawnDelay;

	// Token: 0x04003B8D RID: 15245
	public float BlastRadius = 3f;

	// Token: 0x04003B8E RID: 15246
	public float Height = 5f;

	// Token: 0x04003B8F RID: 15247
	public float AngleCurve;

	// Token: 0x04003B90 RID: 15248
	public float VisionAngle = 60f;

	// Token: 0x04003B91 RID: 15249
	public int NumRespawned = -1;

	// Token: 0x04003B92 RID: 15250
	public int NumberGizmos = 3;

	// Token: 0x04003B93 RID: 15251
	public string KickingBombPrefab = "Kicking_Bomb";

	// Token: 0x04003B94 RID: 15252
	private int _currentRespawn;

	// Token: 0x04003B95 RID: 15253
	private float _delta;

	// Token: 0x04003B96 RID: 15254
	private EnemyKickingBomb _enemyKickingBomb;

	// Token: 0x04003B97 RID: 15255
	private bool _playerIsInsideVolume;

	// Token: 0x04003B98 RID: 15256
	[HideInInspector]
	public bool Simulate;

	// Token: 0x04003B99 RID: 15257
	public List<EnemyKickingBomb> _kickbombsInUse = new List<EnemyKickingBomb>();

	// Token: 0x04003B9A RID: 15258
	public List<EnemyKickingBomb> _kickbombRecycled = new List<EnemyKickingBomb>();
}
