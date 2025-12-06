using System;
using UnityEngine;

// Token: 0x02000A2D RID: 2605
public class GiftAppearEffect : MonoBehaviour
{
	// Token: 0x06004D1F RID: 19743 RVA: 0x0015A81C File Offset: 0x00158A1C
	private void Awake()
	{
		this.DefaultScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
	}

	// Token: 0x06004D20 RID: 19744 RVA: 0x0015A84C File Offset: 0x00158A4C
	public void FinishAnimationNow()
	{
		this.UseOnlyRotating = true;
		base.transform.localScale = this.DefaultScale;
		this._timeCounter = float.MaxValue;
	}

	// Token: 0x06004D21 RID: 19745 RVA: 0x0015A874 File Offset: 0x00158A74
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		float num = this._timeCounter / this.EffectTime;
		float d = Mathf.Lerp(this.StartRotationSpeed, this.EndRotationSpeed, num * num);
		base.transform.Rotate(Vector3.up * d * Time.deltaTime);
		if (!this.UseOnlyRotating)
		{
			base.transform.localScale = Vector3.Lerp(Vector3.zero, this.DefaultScale, Mathf.Sqrt(num));
		}
		if (this._timeCounter >= this.EffectTime && !this._actionCalled)
		{
			if (this.OnFinishAction != null)
			{
				this.OnFinishAction();
			}
			this._actionCalled = true;
		}
	}

	// Token: 0x04003C7B RID: 15483
	public Vector3 DefaultScale;

	// Token: 0x04003C7C RID: 15484
	public Action OnFinishAction;

	// Token: 0x04003C7D RID: 15485
	public float StartRotationSpeed = 1000f;

	// Token: 0x04003C7E RID: 15486
	public float EndRotationSpeed = 40f;

	// Token: 0x04003C7F RID: 15487
	public float EffectTime = 1.5f;

	// Token: 0x04003C80 RID: 15488
	private bool UseOnlyRotating;

	// Token: 0x04003C81 RID: 15489
	private bool _actionCalled;

	// Token: 0x04003C82 RID: 15490
	private float _timeCounter;
}
