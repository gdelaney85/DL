using System;
using UnityEngine;

// Token: 0x02000A02 RID: 2562
public class KickBombTrigger : MonoBehaviour
{
	// Token: 0x06004BEB RID: 19435 RVA: 0x0015491C File Offset: 0x00152B1C
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			this.KickBombParameters.SetPlayerIsInside(true);
		}
	}

	// Token: 0x06004BEC RID: 19436 RVA: 0x0015493C File Offset: 0x00152B3C
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			this.KickBombParameters.SetPlayerIsInside(false);
		}
	}

	// Token: 0x04003B86 RID: 15238
	public KickingBombParameters KickBombParameters;
}
