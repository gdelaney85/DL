using System;
using UnityEngine;

// Token: 0x02000CCE RID: 3278
public class RotatePlatform : MonoBehaviour
{
	// Token: 0x060060D7 RID: 24791 RVA: 0x001C20E0 File Offset: 0x001C02E0
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = base.transform;
		}
	}

	// Token: 0x060060D8 RID: 24792 RVA: 0x001C2110 File Offset: 0x001C0310
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = null;
		}
	}

	// Token: 0x060060D9 RID: 24793 RVA: 0x001C2130 File Offset: 0x001C0330
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && !other.transform.parent)
		{
			other.transform.parent = base.transform;
		}
	}

	// Token: 0x060060DA RID: 24794 RVA: 0x001C2174 File Offset: 0x001C0374
	private void FixedUpdate()
	{
		if (this._deltaTimeDelay < this.delay && this._deltaTime == -1f)
		{
			this._deltaTimeDelay += Time.deltaTime;
		}
		else if (this._deltaTimeDelay >= this.delay && this._deltaTime == -1f)
		{
			this._deltaTime = 0f;
		}
		else if (this._deltaTime >= 0f)
		{
			if (this._deltaTime >= this.timeRotation)
			{
				this._deltaTime = -1f;
				this._deltaTimeDelay = 0f;
				this.endRotation = 0f;
			}
			else
			{
				this._deltaTime += Time.deltaTime;
				float num = Time.deltaTime * 90f * (1f / this.timeRotation);
				this.endRotation += num;
				if (this.endRotation > 90f)
				{
					num = this.endRotation - 90f;
				}
				base.transform.Rotate(Vector3.forward * num * this.inverseDirection);
			}
		}
	}

	// Token: 0x04005277 RID: 21111
	public float delay = 1f;

	// Token: 0x04005278 RID: 21112
	public float timeRotation = 2f;

	// Token: 0x04005279 RID: 21113
	public float inverseDirection = 1f;

	// Token: 0x0400527A RID: 21114
	private float _deltaTimeDelay;

	// Token: 0x0400527B RID: 21115
	private float _deltaTime = -1f;

	// Token: 0x0400527C RID: 21116
	private float endRotation;
}
