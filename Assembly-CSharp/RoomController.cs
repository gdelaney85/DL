using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000BE8 RID: 3048
public class RoomController : MonoBehaviour
{
	// Token: 0x06005B88 RID: 23432 RVA: 0x001A00E8 File Offset: 0x0019E2E8
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.PUFFS);
		if (this.ReturnPoint == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		this.ReturnPoint.gameObject.SetActive(false);
		if (!this.Reward && this.RewardToExit)
		{
			this.Reward = this.RewardToExit;
		}
		else if (!this.RewardToExit)
		{
			this.RewardToExit = this.Reward;
		}
		this._haveAssignElementsToDestroy = (this.ElementsDestroy != null);
		if (this.Reward && this._haveAssignElementsToDestroy)
		{
			this.Reward.gameObject.SetActive(false);
		}
		this._existReward = this.Reward;
		this.HideElementsInWaves();
		if (this.ElementsDestroy != null)
		{
			this.TintElementsToDestroy();
		}
		base.gameObject.AddComponent<UnSafeZone>();
	}

	// Token: 0x06005B89 RID: 23433 RVA: 0x001A01F0 File Offset: 0x0019E3F0
	protected void TintElementsToDestroy()
	{
		this._childrenWaves = this.ElementsDestroy.childCount;
		IEnemy[] componentsInChildren = this.ElementsDestroy.GetComponentsInChildren<IEnemy>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.AddComponent<EnemyPuffAuras>();
		}
		CherryPrefab[] componentsInChildren2 = this.ElementsDestroy.GetComponentsInChildren<CherryPrefab>(true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].ChangeMaterialToPuff();
		}
	}

	// Token: 0x06005B8A RID: 23434 RVA: 0x001A0268 File Offset: 0x0019E468
	private void HideElementsInWaves()
	{
		if (this.UseWavesEnemies && this.ElementsDestroy != null)
		{
			for (int i = 1; i < this.ElementsDestroy.childCount; i++)
			{
				this.ElementsDestroy.GetChild(i).gameObject.SetActive(false);
				int num = 0;
				while (this.CascadeSpawner && num < this.ElementsDestroy.GetChild(i).childCount)
				{
					this.ElementsDestroy.GetChild(i).GetChild(num).gameObject.SetActive(false);
					num++;
				}
			}
		}
	}

	// Token: 0x06005B8B RID: 23435 RVA: 0x001A0310 File Offset: 0x0019E510
	protected void SpawnParticle(Transform spawner)
	{
		if (spawner.GetComponent<CherryPrefab>())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_COIN, spawner.position, -1);
		}
		else if (spawner.GetComponent<IEnemy>())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_ENEMY, spawner.position, -1);
		}
		else
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, spawner.position, -1);
		}
	}

	// Token: 0x06005B8C RID: 23436 RVA: 0x001A0384 File Offset: 0x0019E584
	private IEnumerator SpawnObjectsInWaves(Transform parentSpawn)
	{
		if (parentSpawn == null)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.1f);
		if (parentSpawn == null)
		{
			yield return null;
		}
		bool needRespawn = false;
		for (int i = 0; i < parentSpawn.childCount; i++)
		{
			if (!parentSpawn.GetChild(i).gameObject.activeSelf)
			{
				needRespawn = true;
				parentSpawn.GetChild(i).gameObject.SetActive(true);
				this.SpawnParticle(parentSpawn.GetChild(i));
				break;
			}
		}
		if (needRespawn)
		{
			yield return base.StartCoroutine(this.SpawnObjectsInWaves(parentSpawn));
		}
		else
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06005B8D RID: 23437 RVA: 0x001A03B0 File Offset: 0x0019E5B0
	private void CheckSpawn(Transform parentSpawn)
	{
		if (this.CascadeSpawner)
		{
			base.StartCoroutine(this.SpawnObjectsInWaves(parentSpawn));
		}
		else
		{
			for (int i = 0; i < this.ElementsDestroy.GetChild(0).childCount; i++)
			{
				this.SpawnParticle(this.ElementsDestroy.GetChild(0).GetChild(i));
			}
		}
	}

	// Token: 0x06005B8E RID: 23438 RVA: 0x001A0418 File Offset: 0x0019E618
	private void CheckDestroyWaves()
	{
		if (this._haveAssignElementsToDestroy && this.UseWavesEnemies && this.ElementsDestroy.childCount > 0 && this.ElementsDestroy != null && this.ElementsDestroy.GetChild(0).childCount == 0)
		{
			UnityEngine.Object.DestroyImmediate(this.ElementsDestroy.GetChild(0).gameObject);
		}
		if (this._haveAssignElementsToDestroy && this.ElementsDestroy != null && this.ElementsDestroy.childCount < this._childrenWaves && this.ElementsDestroy.childCount > 0)
		{
			this._childrenWaves = this.ElementsDestroy.childCount;
			this.ElementsDestroy.GetChild(0).gameObject.SetActive(true);
			this.CheckSpawn(this.ElementsDestroy.GetChild(0));
		}
		if (this.ElementsDestroy != null && this.ElementsDestroy.childCount == 0 && this._childrenWaves > 0)
		{
			this._childrenWaves = 0;
		}
	}

	// Token: 0x06005B8F RID: 23439 RVA: 0x001A053C File Offset: 0x0019E73C
	private bool ExitReward()
	{
		return (this._endRoom || !this._haveAssignElementsToDestroy) && this._existReward && this.RewardToExit == null;
	}

	// Token: 0x06005B90 RID: 23440 RVA: 0x001A057C File Offset: 0x0019E77C
	public virtual void ExitRoom()
	{
		if (this._srT && !this._timerStopped)
		{
			this.StopTimer();
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		this.ReturnPoint.FadeSprite();
		this._existReward = false;
		IGameController.IGCInstance.RestartController.TeleportReturnRevive = null;
	}

	// Token: 0x06005B91 RID: 23441 RVA: 0x001A05E8 File Offset: 0x0019E7E8
	private void ReloadChildren()
	{
		this._childrenWaves = this.ElementsDestroy.childCount;
		if (this._childrenWaves == 0)
		{
			this._endRoom = true;
			if (this.Reward)
			{
				if (this._srT)
				{
					this.StopTimer();
				}
				this.Reward.gameObject.SetActive(true);
				this.SpawnParticle(this.Reward);
			}
			else if (this._srT)
			{
				this.StopTimer();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				this.ReturnPoint.FadeSprite();
			}
			else
			{
				this.ReturnPoint.gameObject.SetActive(true);
				this.SpawnParticle(this.ReturnPoint.transform);
			}
		}
	}

	// Token: 0x06005B92 RID: 23442 RVA: 0x001A06C4 File Offset: 0x0019E8C4
	private void UpdateElementsToDestroy()
	{
		if (this.UseWavesEnemies)
		{
			this.CheckDestroyWaves();
		}
		if (this._haveAssignElementsToDestroy && (this._childrenWaves > this.ElementsDestroy.childCount || this.ElementsDestroy.childCount == 0))
		{
			this.ReloadChildren();
		}
	}

	// Token: 0x06005B93 RID: 23443 RVA: 0x001A071C File Offset: 0x0019E91C
	private void Update()
	{
		if (this.ExitReward())
		{
			this.ExitRoom();
		}
		if (this._endRoom)
		{
			return;
		}
		this.UpdateElementsToDestroy();
	}

	// Token: 0x06005B94 RID: 23444 RVA: 0x001A0744 File Offset: 0x0019E944
	public virtual void ResetRoomByDead()
	{
		this.ExitRoom();
	}

	// Token: 0x06005B95 RID: 23445 RVA: 0x001A074C File Offset: 0x0019E94C
	public void StopTimer()
	{
		this._timerStopped = true;
		if (this._srT != null)
		{
			this._srT.StopTimer();
		}
	}

	// Token: 0x06005B96 RID: 23446 RVA: 0x001A0774 File Offset: 0x0019E974
	protected virtual void ActivateTimerRoom()
	{
		this._srT = base.gameObject.AddComponent<SecretRoomTimer>();
		this._srT.cT = this.ReturnPoint;
		this._srT.TimeRoom = this.TimeRoom;
	}

	// Token: 0x06005B97 RID: 23447 RVA: 0x001A07AC File Offset: 0x0019E9AC
	private void ActivateTimer()
	{
		if (this.UseTime)
		{
			this.ActivateTimerRoom();
		}
	}

	// Token: 0x06005B98 RID: 23448 RVA: 0x001A07C0 File Offset: 0x0019E9C0
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._isFirst && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			IGameController.IGCInstance.RestartController.TeleportReturnRevive = this;
			this._isFirst = false;
			this.ActivateTimer();
		}
	}

	// Token: 0x06005B99 RID: 23449 RVA: 0x001A0830 File Offset: 0x0019EA30
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = false;
		}
	}

	// Token: 0x04004C17 RID: 19479
	public bool UseTime = true;

	// Token: 0x04004C18 RID: 19480
	public bool UseWavesEnemies;

	// Token: 0x04004C19 RID: 19481
	public bool CascadeSpawner;

	// Token: 0x04004C1A RID: 19482
	public CameraTeleport ReturnPoint;

	// Token: 0x04004C1B RID: 19483
	[Tooltip("If Time is 0 , room doesn't have countdown")]
	public float TimeRoom = 15f;

	// Token: 0x04004C1C RID: 19484
	public Transform ElementsDestroy;

	// Token: 0x04004C1D RID: 19485
	public Transform Reward;

	// Token: 0x04004C1E RID: 19486
	public Transform RewardToExit;

	// Token: 0x04004C1F RID: 19487
	protected bool _haveAssignElementsToDestroy;

	// Token: 0x04004C20 RID: 19488
	protected bool _endRoom;

	// Token: 0x04004C21 RID: 19489
	protected SecretRoomTimer _srT;

	// Token: 0x04004C22 RID: 19490
	protected bool _existReward;

	// Token: 0x04004C23 RID: 19491
	protected bool _timerStopped;

	// Token: 0x04004C24 RID: 19492
	private int _childrenWaves;

	// Token: 0x04004C25 RID: 19493
	protected bool _isFirst = true;
}
