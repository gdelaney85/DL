using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008D3 RID: 2259
public class TriggerActivationGamePlayElements : MonoBehaviour
{
	// Token: 0x06003FBB RID: 16315 RVA: 0x00112178 File Offset: 0x00110378
	private void EnableItems(bool enabled)
	{
		for (int i = 0; i < this.activation.Count; i++)
		{
			if (this.activation[i] != null)
			{
				if (enabled)
				{
					this.activation[i].ActivateItem();
				}
				else
				{
					this.activation[i].DeactivateItem();
				}
			}
		}
	}

	// Token: 0x06003FBC RID: 16316 RVA: 0x001121E8 File Offset: 0x001103E8
	public void AddActivateItem(ActivationBaseItem item)
	{
		this.activation.Add(item);
	}

	// Token: 0x06003FBD RID: 16317 RVA: 0x001121F8 File Offset: 0x001103F8
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			this.EnableItems(true);
		}
	}

	// Token: 0x06003FBE RID: 16318 RVA: 0x00112248 File Offset: 0x00110448
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			this.EnableItems(false);
		}
	}

	// Token: 0x04003235 RID: 12853
	private List<ActivationBaseItem> activation = new List<ActivationBaseItem>();
}
