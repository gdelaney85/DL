using System;
using UnityEngine;

// Token: 0x02000D6F RID: 3439
public class TutorialForwardDragon : MonoBehaviour
{
	// Token: 0x0600678A RID: 26506 RVA: 0x001E50C8 File Offset: 0x001E32C8
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && !IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().IsGrounded)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.forward = base.transform.forward;
		}
	}

	// Token: 0x0600678B RID: 26507 RVA: 0x001E5124 File Offset: 0x001E3324
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
