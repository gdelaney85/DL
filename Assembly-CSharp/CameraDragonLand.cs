using System;
using UnityEngine;

// Token: 0x020008E2 RID: 2274
public class CameraDragonLand : MonoBehaviour
{
	// Token: 0x0600400F RID: 16399 RVA: 0x00113C94 File Offset: 0x00111E94
	protected DragonCharacterController GetDragon()
	{
		if (this.GetProxyDragon() == null)
		{
			return null;
		}
		return this.GetProxyDragon().GetDragon();
	}

	// Token: 0x06004010 RID: 16400 RVA: 0x00113CB0 File Offset: 0x00111EB0
	protected ProxyPlayer GetProxyDragon()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef;
	}

	// Token: 0x06004011 RID: 16401 RVA: 0x00113CBC File Offset: 0x00111EBC
	public virtual void RestoreParameters()
	{
	}

	// Token: 0x06004012 RID: 16402 RVA: 0x00113CC0 File Offset: 0x00111EC0
	public virtual void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
	}
}
