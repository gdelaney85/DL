using System;
using UnityEngine;

// Token: 0x020008E3 RID: 2275
public class CameraDragonLandVolume : MonoBehaviour
{
	// Token: 0x06004014 RID: 16404 RVA: 0x00113CCC File Offset: 0x00111ECC
	public virtual void RestoreParameters()
	{
	}

	// Token: 0x06004015 RID: 16405 RVA: 0x00113CD0 File Offset: 0x00111ED0
	protected DragonCharacterController GetDragon()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}
}
