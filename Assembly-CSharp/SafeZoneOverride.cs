using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A48 RID: 2632
public class SafeZoneOverride : MonoBehaviour
{
	// Token: 0x06004DA9 RID: 19881 RVA: 0x0015CF64 File Offset: 0x0015B164
	private void Start()
	{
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
					dragonSafePositionController.AddSafeZone(this);
				}
			}
		}
	}

	// Token: 0x06004DAA RID: 19882 RVA: 0x0015CFCC File Offset: 0x0015B1CC
	private void OnTriggerEnter(Collider other)
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (other.CompareTag("Player") && other.gameObject == dragon.gameObject)
			{
				Vector3 vector = dragon.transform.position;
				vector = PhysicsHelper.GetGroundCollision(vector, 20f, 0.25f);
				dragon.DragonSafePositionController.RestorePositionDead(vector, dragon.transform.rotation);
			}
		}
	}

	// Token: 0x04003CEC RID: 15596
	private const float kRayCastDown = 20f;
}
