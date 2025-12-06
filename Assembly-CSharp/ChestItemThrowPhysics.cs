using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C4D RID: 3149
public class ChestItemThrowPhysics : MonoBehaviour
{
	// Token: 0x06005E7E RID: 24190 RVA: 0x001B3458 File Offset: 0x001B1658
	private void Start()
	{
		this.InitialPosition = base.transform.position;
		float f = UnityEngine.Random.Range(0f, 6.2831855f);
		Vector3 b = new Vector3(Mathf.Cos(f) * this.RewardRadius, this.YDelta, Mathf.Sin(f) * this.RewardRadius);
		this.FinalPosition = this.InitialPosition + b;
		base.StartCoroutine(this.SpawnInTime(this.TimeBeforeSpawning));
	}

	// Token: 0x06005E7F RID: 24191 RVA: 0x001B34D4 File Offset: 0x001B16D4
	private void FixedUpdate()
	{
		if (this._active)
		{
			Vector3 position = base.transform.position;
			if (this._timeCount < this.ThrowTime)
			{
				position = Vector3.Lerp(this.InitialPosition, this.FinalPosition, this._timeCount / this.ThrowTime);
				position.y = base.transform.position.y;
			}
			if (this._bounceCount <= 2)
			{
				float num = base.transform.position.y + this._ySpeed * Time.fixedDeltaTime;
				if (num < this.FinalPosition.y)
				{
					num = this.FinalPosition.y + (this.FinalPosition.y - num);
					this._ySpeed *= 0.5f;
					this._ySpeed = -this._ySpeed;
					this._bounceCount++;
				}
				position.y = num;
			}
			base.transform.position = position;
			this._ySpeed += this.Gravity * Time.fixedDeltaTime;
			this._timeCount += Time.fixedDeltaTime;
		}
		if (this._timeCount > this.ThrowTime && this._bounceCount > 2)
		{
			this._active = false;
		}
	}

	// Token: 0x06005E80 RID: 24192 RVA: 0x001B362C File Offset: 0x001B182C
	private IEnumerator SpawnInTime(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		this._active = true;
		yield break;
	}

	// Token: 0x04004F38 RID: 20280
	private const int MaxBounce = 2;

	// Token: 0x04004F39 RID: 20281
	public float RewardRadius = 4f;

	// Token: 0x04004F3A RID: 20282
	public float TimeBeforeSpawning;

	// Token: 0x04004F3B RID: 20283
	public float YDelta;

	// Token: 0x04004F3C RID: 20284
	private Vector3 InitialPosition;

	// Token: 0x04004F3D RID: 20285
	private Vector3 FinalPosition;

	// Token: 0x04004F3E RID: 20286
	private float ThrowTime = 2f;

	// Token: 0x04004F3F RID: 20287
	private float _timeCount;

	// Token: 0x04004F40 RID: 20288
	private float Gravity = -10f;

	// Token: 0x04004F41 RID: 20289
	private float _ySpeed = 5f;

	// Token: 0x04004F42 RID: 20290
	private int _bounceCount;

	// Token: 0x04004F43 RID: 20291
	private bool _active;
}
