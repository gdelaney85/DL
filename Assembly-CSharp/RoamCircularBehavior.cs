using System;
using UnityEngine;

// Token: 0x02000992 RID: 2450
public class RoamCircularBehavior : EnemyBehavior
{
	// Token: 0x060047B6 RID: 18358 RVA: 0x0013AEFC File Offset: 0x001390FC
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._timeCount = 0f;
		if (this.Center == null)
		{
			this.Center = new GameObject();
			this.Center.transform.position = base.transform.position;
		}
	}

	// Token: 0x060047B7 RID: 18359 RVA: 0x0013AF54 File Offset: 0x00139154
	public override Vector3 GetFrameOrientation()
	{
		return this._orientation;
	}

	// Token: 0x060047B8 RID: 18360 RVA: 0x0013AF5C File Offset: 0x0013915C
	protected void UpdateMovement()
	{
		if (this.Center)
		{
			this._timeCount += Time.fixedDeltaTime * this._baseEnemy.GetSpeedModifierFactor();
			float f = (this.InitialAngle + this._timeCount * this.AngularSpeed) * 0.017453292f;
			Vector3 vector = Vector3.zero;
			if (this.direction == RoamCircularDirection.HORIZONTAL)
			{
				vector = this.Center.transform.position + this.Center.transform.right * Mathf.Sin(f) * this.radius + this.Center.transform.forward * Mathf.Cos(f) * this.radius;
				this._orientation = vector - base.transform.position;
			}
			else
			{
				vector = this.Center.transform.position + base.transform.up * Mathf.Sin(f) * this.radius + -base.transform.forward * Mathf.Cos(f) * this.radius;
				this._orientation = base.transform.forward;
			}
			base.GetComponent<Rigidbody>().MovePosition(vector);
		}
	}

	// Token: 0x060047B9 RID: 18361 RVA: 0x0013B0C8 File Offset: 0x001392C8
	private void FixedUpdate()
	{
		this.UpdateMovement();
	}

	// Token: 0x060047BA RID: 18362 RVA: 0x0013B0D0 File Offset: 0x001392D0
	protected void DrawGizmosSelect()
	{
		Gizmos.color = Color.yellow;
		for (int i = 0; i < 360; i += 10)
		{
			if (this.Center)
			{
				if (this.direction == RoamCircularDirection.HORIZONTAL)
				{
					float f = (float)i * 0.017453292f;
					Vector3 vector = this.Center.transform.position;
					vector += this.Center.transform.right * Mathf.Sin(f) * this.radius;
					vector += this.Center.transform.forward * Mathf.Cos(f) * this.radius;
					Gizmos.DrawSphere(vector, 0.2f);
				}
				else
				{
					float f2 = (float)i * 0.017453292f;
					Vector3 vector2 = this.Center.transform.position;
					vector2 += this.Center.transform.up * Mathf.Sin(f2) * this.radius;
					vector2 += -this.Center.transform.forward * Mathf.Cos(f2) * this.radius;
					Gizmos.DrawSphere(vector2, 0.2f);
				}
			}
			else if (this.direction == RoamCircularDirection.HORIZONTAL)
			{
				float f3 = (float)i * 0.017453292f;
				Vector3 vector3 = base.transform.position;
				vector3 += base.transform.right * Mathf.Sin(f3) * this.radius;
				vector3 += base.transform.forward * Mathf.Cos(f3) * this.radius;
				Gizmos.DrawSphere(vector3, 0.2f);
			}
			else
			{
				float f4 = (float)i * 0.017453292f;
				Vector3 vector4 = base.transform.position;
				vector4 += base.transform.up * Mathf.Sin(f4) * this.radius;
				vector4 += -base.transform.forward * Mathf.Cos(f4) * this.radius;
				Gizmos.DrawSphere(vector4, 0.2f);
			}
		}
	}

	// Token: 0x060047BB RID: 18363 RVA: 0x0013B334 File Offset: 0x00139534
	private void OnDrawGizmosSelected()
	{
		this.DrawGizmosSelect();
	}

	// Token: 0x040037BC RID: 14268
	public RoamCircularDirection direction;

	// Token: 0x040037BD RID: 14269
	public GameObject Center;

	// Token: 0x040037BE RID: 14270
	public float radius = 3f;

	// Token: 0x040037BF RID: 14271
	public float InitialAngle;

	// Token: 0x040037C0 RID: 14272
	public float AngularSpeed = 360f;

	// Token: 0x040037C1 RID: 14273
	private float _timeCount;

	// Token: 0x040037C2 RID: 14274
	private Vector3 _orientation;
}
