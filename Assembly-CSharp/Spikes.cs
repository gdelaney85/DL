using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C95 RID: 3221
public class Spikes : DamageObject
{
	// Token: 0x06005FCA RID: 24522 RVA: 0x001BB748 File Offset: 0x001B9948
	public override void Start()
	{
		if (!base.GetComponent<UnSafeZone>())
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("UnsafeZone")) as GameObject;
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localPosition += Vector3.forward * 3f;
			gameObject.transform.localPosition += Vector3.right * 3f;
			gameObject.transform.localScale = Vector3.one * 10f;
		}
		base.Start();
	}

	// Token: 0x06005FCB RID: 24523 RVA: 0x001BB808 File Offset: 0x001B9A08
	private void OnHit(DragonCharacterController dcc)
	{
		Spikes.TypeDamageSpike typeDamageSpike = this.typeDamageSkipe;
		if (typeDamageSpike != Spikes.TypeDamageSpike.Hit)
		{
			if (typeDamageSpike == Spikes.TypeDamageSpike.Respawn)
			{
				this.OnRestartPlayer(dcc);
			}
		}
		else
		{
			dcc.GetCollisionController().HitByTrap(Vector3.up, this.AttackPower, "Spikes", false, null);
		}
	}

	// Token: 0x06005FCC RID: 24524 RVA: 0x001BB860 File Offset: 0x001B9A60
	private void Update()
	{
		foreach (KeyValuePair<ProxyPlayer, Spikes.ValClass> keyValuePair in this._proxiesInside)
		{
			if (keyValuePair.Key != null && keyValuePair.Value.time >= 0f)
			{
				keyValuePair.Value.time += Time.deltaTime;
				if (keyValuePair.Value.time >= 1.6f)
				{
					if (!this._boxCollider)
					{
						this._boxCollider = base.GetComponent<BoxCollider>();
					}
					DragonCharacterController dragon = keyValuePair.Key.GetDragon();
					bool flag = this._boxCollider && this._boxCollider.bounds.Contains(dragon.transform.position);
					if (dragon != null && !dragon.GetLifePlayer().Dead && !dragon.GetCollisionController().IsInmune && flag)
					{
						this.OnHit(dragon);
						keyValuePair.Value.time = 0f;
					}
					else
					{
						keyValuePair.Value.time = -1f;
					}
				}
			}
		}
	}

	// Token: 0x06005FCD RID: 24525 RVA: 0x001BB9CC File Offset: 0x001B9BCC
	private void OnRestartPlayer(DragonCharacterController dcc)
	{
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(dcc);
		dcc.DragonMovementController.ResetSpecialAbilities();
		IGameController.IGCInstance.RestartController.RestartPlayer(proxyPlayer, false, this.AttackPower);
		if (!UserState.Instance.IsMicroSerieActive())
		{
			dcc.GetCollisionController().TemporallyInmune(5f);
		}
		dcc.Dead();
	}

	// Token: 0x06005FCE RID: 24526 RVA: 0x001BBA2C File Offset: 0x001B9C2C
	public override void OnTriggerStay(Collider other)
	{
	}

	// Token: 0x06005FCF RID: 24527 RVA: 0x001BBA30 File Offset: 0x001B9C30
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("PlayerBot"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (!this._proxiesInside.ContainsKey(proxyPlayer))
			{
				this._proxiesInside[proxyPlayer] = new Spikes.ValClass();
			}
			this._proxiesInside[proxyPlayer].time = 0f;
			if (component != null && !component.GetLifePlayer().Dead && !component.GetCollisionController().IsInmune)
			{
				this.OnHit(component);
			}
		}
		else if (other.CompareTag("Enemy"))
		{
			IEnemy component2 = other.GetComponent<IEnemy>();
			if (component2)
			{
				if (component2.Tier == IEnemy.EnemyTier.TBOSS)
				{
					component2.TakesDamage(null, IEnemy.Hit.TRAP, this.AttackPower);
				}
				else
				{
					component2.InstantDeath();
				}
			}
		}
	}

	// Token: 0x06005FD0 RID: 24528 RVA: 0x001BBB28 File Offset: 0x001B9D28
	public void DisableCollider()
	{
		foreach (KeyValuePair<ProxyPlayer, Spikes.ValClass> keyValuePair in this._proxiesInside)
		{
			keyValuePair.Value.time = -1f;
		}
	}

	// Token: 0x06005FD1 RID: 24529 RVA: 0x001BBB98 File Offset: 0x001B9D98
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("PlayerBot"))
		{
			foreach (KeyValuePair<ProxyPlayer, Spikes.ValClass> keyValuePair in this._proxiesInside)
			{
				if (keyValuePair.Key == IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>()))
				{
					keyValuePair.Value.time = -1f;
				}
			}
		}
	}

	// Token: 0x040050D1 RID: 20689
	private const float kExtraTimeCheckInsideSpikes = 0.1f;

	// Token: 0x040050D2 RID: 20690
	private const float kSizeTriggerUnsafe = 3f;

	// Token: 0x040050D3 RID: 20691
	private const float kScaleTrigger = 10f;

	// Token: 0x040050D4 RID: 20692
	public Spikes.TypeDamageSpike typeDamageSkipe;

	// Token: 0x040050D5 RID: 20693
	private Dictionary<ProxyPlayer, Spikes.ValClass> _proxiesInside = new Dictionary<ProxyPlayer, Spikes.ValClass>();

	// Token: 0x040050D6 RID: 20694
	private BoxCollider _boxCollider;

	// Token: 0x02000C96 RID: 3222
	public enum TypeDamageSpike
	{
		// Token: 0x040050D8 RID: 20696
		Hit,
		// Token: 0x040050D9 RID: 20697
		Respawn
	}

	// Token: 0x02000C97 RID: 3223
	private class ValClass
	{
		// Token: 0x040050DA RID: 20698
		public float time = -1f;
	}
}
