using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B7C RID: 2940
public class DynamicBoxColumn : DynamicBox
{
	// Token: 0x060058D1 RID: 22737 RVA: 0x00193800 File Offset: 0x00191A00
	private void Start()
	{
		this.WoodenBox.SetActive(true);
		this.BlockedBox.SetActive(false);
	}

	// Token: 0x060058D2 RID: 22738 RVA: 0x0019381C File Offset: 0x00191A1C
	protected override IEnumerator OnDestroyBox()
	{
		yield return new WaitForSeconds(this.timeRebount);
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak", 1f, null, 0f, null);
		MasterAudio.PlaySoundAndForget("EFSmoke", 1f, null, 0f, null);
		if (this.typeDestruction == BoxDestruction.BlockedBox)
		{
			if (this.BlockedBox != null)
			{
				this.BlockedBox.SetActive(true);
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle Kindling"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			}
			if (this.WoodenBox != null)
			{
				this.WoodenBox.SetActive(false);
			}
			base.enabled = false;
		}
		else
		{
			if (base.IsStackEnemy())
			{
				this.StackableEnemy.DestroyElement(base.transform.parent.gameObject);
			}
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle box break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			UnityEngine.Object.Destroy(base.transform.parent.gameObject);
		}
		yield break;
	}

	// Token: 0x04004A01 RID: 18945
	public GameObject WoodenBox;

	// Token: 0x04004A02 RID: 18946
	public GameObject BlockedBox;
}
