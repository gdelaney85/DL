using System;
using UnityEngine;

// Token: 0x02000A39 RID: 2617
public class SmashEnemy : MonoBehaviour
{
	// Token: 0x06004D62 RID: 19810 RVA: 0x0015BE4C File Offset: 0x0015A04C
	private void Update()
	{
		if (this._smashingDown)
		{
			this._timeCounter += Time.deltaTime;
			float y = Mathf.Lerp(this._startScale, this._destScale, this._timeCounter / this._smashTime);
			Vector3 localScale = base.transform.localScale;
			localScale.y = y;
			base.transform.localScale = localScale;
			if (this._timeCounter >= this._smashTime)
			{
				this._smashingDown = false;
				this._timeCounter = 0f;
			}
		}
		else if (this._smashingUp)
		{
			this._timeCounter += Time.deltaTime;
			float y2 = Mathf.Lerp(this._destScale, this._startScale, this._timeCounter / this._smashTime);
			Vector3 localScale2 = base.transform.localScale;
			localScale2.y = y2;
			base.transform.localScale = localScale2;
			if (this._timeCounter >= this._smashTime)
			{
				this._smashingUp = false;
				this._timeCounter = 0f;
			}
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06004D63 RID: 19811 RVA: 0x0015BF68 File Offset: 0x0015A168
	public void Smash(float seconds)
	{
		this._smashTime = seconds / 2f;
		this._startScale = base.transform.localScale.y;
		this._destScale = this._startScale * 0.3f;
		this._smashingDown = true;
		this._smashingUp = true;
	}

	// Token: 0x04003CAC RID: 15532
	private bool _smashingDown;

	// Token: 0x04003CAD RID: 15533
	private bool _smashingUp;

	// Token: 0x04003CAE RID: 15534
	private float _timeCounter;

	// Token: 0x04003CAF RID: 15535
	private float _smashTime;

	// Token: 0x04003CB0 RID: 15536
	private float _startScale;

	// Token: 0x04003CB1 RID: 15537
	private float _destScale;
}
