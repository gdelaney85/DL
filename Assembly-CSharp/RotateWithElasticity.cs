using System;
using UnityEngine;

// Token: 0x02000C88 RID: 3208
public class RotateWithElasticity : MonoBehaviour
{
	// Token: 0x06005F93 RID: 24467 RVA: 0x001BA08C File Offset: 0x001B828C
	private void Start()
	{
		this.UpdateChangeDirection();
	}

	// Token: 0x06005F94 RID: 24468 RVA: 0x001BA094 File Offset: 0x001B8294
	private void Update()
	{
		this.UpdateState();
		this.firstObject.transform.Rotate(this.direction * RotateWithElasticity.kvelocity * this._accel * Time.deltaTime);
		Vector3 a = this.direction;
		float x = a.x;
		a.x = a.y;
		a.y = x;
		this.secondObject.transform.Rotate(a * RotateWithElasticity.kvelocity * this._accel * Time.deltaTime);
	}

	// Token: 0x06005F95 RID: 24469 RVA: 0x001BA134 File Offset: 0x001B8334
	private void UpdateState()
	{
		switch (this._phase)
		{
		case RotateWithElasticity.Phase.ACCELERATE:
			this.UpdateAccelerate();
			break;
		case RotateWithElasticity.Phase.MAX_VELOCITY:
			this.UpdateMaxVelocity();
			break;
		case RotateWithElasticity.Phase.DECELERATE:
			this.UpdateDecelerate();
			break;
		case RotateWithElasticity.Phase.CHANGE_DIRECTION:
			this.UpdateChangeDirection();
			break;
		}
	}

	// Token: 0x06005F96 RID: 24470 RVA: 0x001BA190 File Offset: 0x001B8390
	private void UpdateAccelerate()
	{
		this._time += Time.deltaTime;
		this._accel += Time.deltaTime * this._timeToChange;
		this._accel = Mathf.Min(this._accel, this._timeToChange);
		if (this._time >= this._timeToChange / 3f)
		{
			this._time = 0f;
			this._phase = RotateWithElasticity.Phase.MAX_VELOCITY;
		}
	}

	// Token: 0x06005F97 RID: 24471 RVA: 0x001BA208 File Offset: 0x001B8408
	private void UpdateMaxVelocity()
	{
		this._time += Time.deltaTime;
		if (this._time >= this._timeToChange / 3f)
		{
			this._time = 0f;
			this._phase = RotateWithElasticity.Phase.DECELERATE;
		}
	}

	// Token: 0x06005F98 RID: 24472 RVA: 0x001BA248 File Offset: 0x001B8448
	private void UpdateDecelerate()
	{
		this._time += Time.deltaTime;
		this._accel -= Time.deltaTime * this._timeToChange;
		this._accel = Mathf.Max(this._accel, 0f);
		if (this._time >= this._timeToChange / 3f)
		{
			this._time = 0f;
			this._phase = RotateWithElasticity.Phase.CHANGE_DIRECTION;
		}
	}

	// Token: 0x06005F99 RID: 24473 RVA: 0x001BA2C0 File Offset: 0x001B84C0
	private void UpdateChangeDirection()
	{
		this._time = 0f;
		this._timeToChange = UnityEngine.Random.Range(RotateWithElasticity.kTimeToChange * 0.8f, RotateWithElasticity.kTimeToChange * 1.2f);
		this._phase = RotateWithElasticity.Phase.ACCELERATE;
		UnityEngine.Random.seed = TimeEx.GetTimeStamp();
		this.direction = new Vector3((float)UnityEngine.Random.Range(-1, 1) * Mathf.Sin((float)UnityEngine.Random.Range(121, 240) * 3.1415927f / 180f), (float)UnityEngine.Random.Range(-1, 1) * Mathf.Sin((float)UnityEngine.Random.Range(0, 120) * 3.1415927f / 180f), (float)UnityEngine.Random.Range(-1, 1) * Mathf.Sin((float)UnityEngine.Random.Range(241, 360) * 3.1415927f / 180f));
		Debug.Log("La direction es " + this.direction);
		this.direction = this.direction.normalized;
	}

	// Token: 0x0400508B RID: 20619
	private static readonly float kvelocity = 30f;

	// Token: 0x0400508C RID: 20620
	private static readonly float kTimeToChange = 8f;

	// Token: 0x0400508D RID: 20621
	public GameObject firstObject;

	// Token: 0x0400508E RID: 20622
	public GameObject secondObject;

	// Token: 0x0400508F RID: 20623
	private Vector3 direction;

	// Token: 0x04005090 RID: 20624
	private RotateWithElasticity.Phase _phase;

	// Token: 0x04005091 RID: 20625
	private float _timeToChange = 3f;

	// Token: 0x04005092 RID: 20626
	private float _accel;

	// Token: 0x04005093 RID: 20627
	private float _time;

	// Token: 0x02000C89 RID: 3209
	private enum Phase
	{
		// Token: 0x04005095 RID: 20629
		ACCELERATE,
		// Token: 0x04005096 RID: 20630
		MAX_VELOCITY,
		// Token: 0x04005097 RID: 20631
		DECELERATE,
		// Token: 0x04005098 RID: 20632
		CHANGE_DIRECTION
	}
}
