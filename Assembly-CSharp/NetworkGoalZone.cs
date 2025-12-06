using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C09 RID: 3081
public class NetworkGoalZone : MonoBehaviour
{
	// Token: 0x06005C2E RID: 23598 RVA: 0x001A3774 File Offset: 0x001A1974
	private void Start()
	{
		this._dragonsGoalReached = new List<ProxyPlayer>();
	}

	// Token: 0x06005C2F RID: 23599 RVA: 0x001A3784 File Offset: 0x001A1984
	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponent<DragonCharacterController>())
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (MultiplayerGameController.instance != null)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
				if (!this._dragonsGoalReached.Contains(proxyPlayer))
				{
					this._dragonsGoalReached.Add(proxyPlayer);
					MultiplayerGameController.instance.PlayerReachesGoalZone(proxyPlayer);
				}
			}
		}
	}

	// Token: 0x04004CE8 RID: 19688
	private List<ProxyPlayer> _dragonsGoalReached;
}
