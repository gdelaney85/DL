using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A4A RID: 2634
public class UnSafeZone : MonoBehaviour
{
	// Token: 0x170008EE RID: 2286
	// (get) Token: 0x06004DAE RID: 19886 RVA: 0x0015D0B0 File Offset: 0x0015B2B0
	public bool DragonIsInside
	{
		get
		{
			return this._dragonIsInside;
		}
	}

	// Token: 0x170008EF RID: 2287
	// (get) Token: 0x06004DAF RID: 19887 RVA: 0x0015D0B8 File Offset: 0x0015B2B8
	public bool RespawnForward
	{
		get
		{
			return this._respawnForward;
		}
	}

	// Token: 0x06004DB0 RID: 19888 RVA: 0x0015D0C0 File Offset: 0x0015B2C0
	private void Start()
	{
		this._respawnForward = (base.transform.childCount > 0);
		List<ProxyPlayer> proxyPlayers = IGameController.IGCInstance.ProxyPlayers;
		for (int i = 0; i < proxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = proxyPlayers[i];
			DragonCharacterController dragon = proxyPlayer.GetDragon();
			if (dragon)
			{
				SafePositionDragon dragonSafePositionController = dragon.DragonSafePositionController;
				if (dragonSafePositionController)
				{
					dragonSafePositionController.AddUnsafeZone(this);
				}
			}
		}
	}

	// Token: 0x06004DB1 RID: 19889 RVA: 0x0015D13C File Offset: 0x0015B33C
	private void OnTriggerEnter(Collider other)
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			this._dragonIsInside = true;
		}
	}

	// Token: 0x06004DB2 RID: 19890 RVA: 0x0015D1A4 File Offset: 0x0015B3A4
	private void OnTriggerExit(Collider other)
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			this._dragonIsInside = false;
		}
	}

	// Token: 0x04003CEF RID: 15599
	private bool _dragonIsInside;

	// Token: 0x04003CF0 RID: 15600
	private bool _respawnForward;
}
