using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008B3 RID: 2227
public class ActivationTrigger : MonoBehaviour
{
	// Token: 0x06003F3A RID: 16186 RVA: 0x0010E800 File Offset: 0x0010CA00
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && this._firstEnter)
		{
			this._firstEnter = false;
			for (int i = 0; i < this.ActivationItems.Count; i++)
			{
				base.StartCoroutine(this.OnActivation(this.ActivationItems[i].delayActivation, this.ActivationItems[i].objectActivate));
			}
		}
	}

	// Token: 0x06003F3B RID: 16187 RVA: 0x0010E87C File Offset: 0x0010CA7C
	private IEnumerator OnActivation(float time, ActivationItem objectActivate)
	{
		yield return new WaitForSeconds(time);
		objectActivate.Activation = true;
		yield break;
	}

	// Token: 0x04003167 RID: 12647
	private bool _firstEnter = true;

	// Token: 0x04003168 RID: 12648
	public List<ActivationTrigger.ActivationItemTrigger> ActivationItems;

	// Token: 0x020008B4 RID: 2228
	[Serializable]
	public class ActivationItemTrigger
	{
		// Token: 0x04003169 RID: 12649
		public ActivationItem objectActivate;

		// Token: 0x0400316A RID: 12650
		public float delayActivation;
	}
}
