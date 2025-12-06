using System;
using UnityEngine;

// Token: 0x02000A41 RID: 2625
public class UnlockChapterCardEffect : MonoBehaviour
{
	// Token: 0x06004D8A RID: 19850 RVA: 0x0015C5C0 File Offset: 0x0015A7C0
	public void InitCardIn(float time, int rolls)
	{
		this.EffectTime = time;
		this.Rolls = rolls;
		this._time = 0f;
		this._cardInEffect = true;
	}

	// Token: 0x06004D8B RID: 19851 RVA: 0x0015C5F0 File Offset: 0x0015A7F0
	public void InitCardOut(float time, Transform outDest)
	{
		this.EffectTime = time;
		this.OutDest = outDest;
		this._initialPosition = base.transform.position;
		this._time = 0f;
		this._cardOutEffect = true;
	}

	// Token: 0x06004D8C RID: 19852 RVA: 0x0015C624 File Offset: 0x0015A824
	private void Update()
	{
		this._time += Time.deltaTime;
		if (this._cardInEffect)
		{
			float t = Mathf.Pow(this._time / this.EffectTime, 0.4f);
			base.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
			base.transform.rotation = Quaternion.Euler(Vector3.Lerp(Vector3.zero, (float)this.Rolls * Vector3.forward * 360f, t));
			if (this._time >= this.EffectTime)
			{
				this._cardInEffect = false;
				if (this.OnCardInFinished != null)
				{
					this.OnCardInFinished();
				}
			}
		}
		if (this._cardOutEffect)
		{
			float t2 = Mathf.Pow(this._time / this.EffectTime, 0.5f);
			base.transform.position = Vector3.Lerp(this._initialPosition, this.OutDest.position, t2);
			base.transform.localScale = Vector3.Lerp(Vector3.one, this.OutDest.localScale, t2);
			if (this._time >= this.EffectTime)
			{
				this._cardOutEffect = false;
				if (this.OnCardOutFinished != null)
				{
					this.OnCardOutFinished();
				}
			}
		}
	}

	// Token: 0x04003CD0 RID: 15568
	public Action OnCardInFinished;

	// Token: 0x04003CD1 RID: 15569
	public Action OnCardOutFinished;

	// Token: 0x04003CD2 RID: 15570
	private int Rolls;

	// Token: 0x04003CD3 RID: 15571
	private Transform OutDest;

	// Token: 0x04003CD4 RID: 15572
	private Vector3 _initialPosition;

	// Token: 0x04003CD5 RID: 15573
	private float EffectTime;

	// Token: 0x04003CD6 RID: 15574
	private float _time;

	// Token: 0x04003CD7 RID: 15575
	private bool _cardInEffect;

	// Token: 0x04003CD8 RID: 15576
	private bool _cardOutEffect;
}
