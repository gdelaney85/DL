using System;
using UnityEngine;

// Token: 0x02000981 RID: 2433
public class FrogBehavior : EnemyBehavior
{
	// Token: 0x06004736 RID: 18230 RVA: 0x00138944 File Offset: 0x00136B44
	protected virtual void Start()
	{
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x06004737 RID: 18231 RVA: 0x00138954 File Offset: 0x00136B54
	public bool IsQuiet()
	{
		return this._grounded;
	}

	// Token: 0x06004738 RID: 18232 RVA: 0x0013895C File Offset: 0x00136B5C
	public override float GetVerticalSpeed()
	{
		return this._ySpeed;
	}

	// Token: 0x06004739 RID: 18233 RVA: 0x00138964 File Offset: 0x00136B64
	public override Vector3 GetFrameOrientation()
	{
		return this._direction;
	}

	// Token: 0x0600473A RID: 18234 RVA: 0x0013896C File Offset: 0x00136B6C
	public override void TakesDamage(int damage)
	{
		this._currentSpeed = 0f;
		this._ySpeed = 0f;
	}

	// Token: 0x0600473B RID: 18235 RVA: 0x00138984 File Offset: 0x00136B84
	protected void UpdateDirection()
	{
		this._direction = this._goToFollow.transform.position - base.transform.position;
		this._direction.y = 0f;
		this._direction.Normalize();
	}

	// Token: 0x0600473C RID: 18236 RVA: 0x001389D4 File Offset: 0x00136BD4
	protected void CheckCurrentSpeed()
	{
		float num = PrototypeHelper.HorizontalDistance(base.transform.position, this._goToFollow.transform.position);
		float num2 = this._goToFollow.transform.position.y - base.transform.position.y;
		float jumpTime = this.GetJumpTime(this.Gravity / 2f, this.JumpSpeed, -num2);
		if (this.RoamSpeed * jumpTime > num)
		{
			this._currentSpeed = num / jumpTime;
		}
		else
		{
			this._currentSpeed = this.RoamSpeed;
		}
	}

	// Token: 0x0600473D RID: 18237 RVA: 0x00138A74 File Offset: 0x00136C74
	protected float GetJumpAverageTime()
	{
		return -2f * this.JumpSpeed / this.Gravity;
	}

	// Token: 0x0600473E RID: 18238 RVA: 0x00138A8C File Offset: 0x00136C8C
	protected float GetJumpTime(float a, float b, float c)
	{
		float num = Mathf.Sqrt(b * b - 4f * a * c);
		float a2 = (-b + num) / (2f * a);
		float b2 = (-b - num) / (2f * a);
		return Mathf.Max(a2, b2);
	}

	// Token: 0x0600473F RID: 18239 RVA: 0x00138AD0 File Offset: 0x00136CD0
	protected virtual void GroundedLogic()
	{
		this._grounded = true;
		base.GetComponent<Rigidbody>().velocity = Vector3.zero;
		this._ySpeed = 0f;
		this._timeCounter = 0f;
		this._timeBetweenJump = UnityEngine.Random.Range(this.TimeBetweenJumpsMin, this.TimeBetweenJumpsMax);
	}

	// Token: 0x06004740 RID: 18240 RVA: 0x00138B24 File Offset: 0x00136D24
	public override bool CanChangeState()
	{
		return this._grounded;
	}

	// Token: 0x06004741 RID: 18241 RVA: 0x00138B2C File Offset: 0x00136D2C
	protected void OnCollisionStay(Collision collision)
	{
		foreach (ContactPoint contactPoint in collision.contacts)
		{
			if (!collision.collider.isTrigger)
			{
				if (contactPoint.normal == Vector3.up && !this._grounded && this._ySpeed < 0f)
				{
					this.GroundedLogic();
				}
				float num = Vector3.Angle(this._direction, -contactPoint.normal);
				if (num < 90f)
				{
					Vector3 vector = Vector3.Reflect(this._direction, contactPoint.normal);
					if (Vector3.Angle(contactPoint.normal, vector) < 90f)
					{
						this._direction = vector;
						this._direction.y = 0f;
						this._direction.Normalize();
					}
				}
			}
		}
	}

	// Token: 0x04003720 RID: 14112
	public float TimeBetweenJumpsMin = 0.5f;

	// Token: 0x04003721 RID: 14113
	public float TimeBetweenJumpsMax = 1f;

	// Token: 0x04003722 RID: 14114
	public float JumpSpeed = 9f;

	// Token: 0x04003723 RID: 14115
	public float Gravity = -15f;

	// Token: 0x04003724 RID: 14116
	public float RoamSpeed = 5f;

	// Token: 0x04003725 RID: 14117
	protected float _ySpeed;

	// Token: 0x04003726 RID: 14118
	protected bool _grounded = true;

	// Token: 0x04003727 RID: 14119
	protected float _timeCounter;

	// Token: 0x04003728 RID: 14120
	protected float _timeBetweenJump;

	// Token: 0x04003729 RID: 14121
	protected Vector3 _direction;

	// Token: 0x0400372A RID: 14122
	protected float _currentSpeed;

	// Token: 0x0400372B RID: 14123
	protected Animator _animator;

	// Token: 0x0400372C RID: 14124
	protected GameObject _goToFollow;
}
