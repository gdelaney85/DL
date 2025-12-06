using System;
using UnityEngine;

// Token: 0x020008C5 RID: 2245
public class PlayerTriggerZone : MonoBehaviour
{
	// Token: 0x1700084C RID: 2124
	// (get) Token: 0x06003F80 RID: 16256 RVA: 0x001103EC File Offset: 0x0010E5EC
	public bool IsPlayerInside
	{
		get
		{
			return this._isPLayerInside;
		}
	}

	// Token: 0x06003F81 RID: 16257 RVA: 0x001103F4 File Offset: 0x0010E5F4
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && other.GetComponent<DragonCharacterController>() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			this._isPLayerInside = true;
		}
	}

	// Token: 0x06003F82 RID: 16258 RVA: 0x00110438 File Offset: 0x0010E638
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && other.GetComponent<DragonCharacterController>() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			this._isPLayerInside = false;
		}
	}

	// Token: 0x040031F1 RID: 12785
	private bool _isPLayerInside;
}
