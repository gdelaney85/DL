using System;
using UnityEngine;

// Token: 0x02000B6E RID: 2926
public class BlockedBox : Box
{
	// Token: 0x0600587F RID: 22655 RVA: 0x00191DDC File Offset: 0x0018FFDC
	protected override void OnHit()
	{
		base.Init();
		iTween.ShakePosition(base.transform.parent.gameObject, iTween.Hash(new object[]
		{
			"amount",
			this.vectorOffsetRebount,
			"time",
			this.timeRebount,
			"isLocal",
			true,
			"oncomplete",
			"ResetHit",
			"oncompletetarget",
			base.gameObject
		}));
		this._hit = true;
	}

	// Token: 0x06005880 RID: 22656 RVA: 0x00191E78 File Offset: 0x00190078
	private void ResetHit()
	{
		this._hit = false;
	}

	// Token: 0x06005881 RID: 22657 RVA: 0x00191E84 File Offset: 0x00190084
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !this._hit)
		{
			this.OnHit();
		}
	}

	// Token: 0x06005882 RID: 22658 RVA: 0x00191EA8 File Offset: 0x001900A8
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.ImpactForceHeight(0f, true);
		}
	}

	// Token: 0x040049C1 RID: 18881
	public Vector3 vectorOffsetRebount = Vector3.one;
}
