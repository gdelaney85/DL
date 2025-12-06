using System;
using UnityEngine;

// Token: 0x02000961 RID: 2401
public class AngryJumperBehavior : FrogBehavior
{
	// Token: 0x06004635 RID: 17973 RVA: 0x00132328 File Offset: 0x00130528
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._currentSpeed = this.RoamSpeed;
		this.GetNewDestination();
		base.UpdateDirection();
		this._grounded = true;
		this._timeBetweenJump = 0.75f;
	}

	// Token: 0x06004636 RID: 17974 RVA: 0x00132368 File Offset: 0x00130568
	private void FixedUpdate()
	{
		if (!this._grounded && this._ySpeed <= 0f && PhysicsHelper.IsCollisionGround(base.transform, 0f))
		{
			this.GroundedLogic();
			this.GetNewDestination();
		}
		bool flag = true;
		if (this._goToFollow)
		{
			this._timeCounter += Time.deltaTime;
			if (this._grounded)
			{
				if (this._timeCounter < this._timeBetweenJump)
				{
					flag = false;
				}
				else
				{
					this._grounded = false;
					this._ySpeed = this.JumpSpeed;
					this._animator.SetTrigger("Jump");
					base.UpdateDirection();
					base.CheckCurrentSpeed();
				}
			}
			if (flag)
			{
				this._ySpeed += this.Gravity * Time.deltaTime;
				this._movement = this._direction * this._currentSpeed;
				this._movement.y = this._ySpeed;
				float d = (!(this._baseEnemy != null)) ? 1f : this._baseEnemy.GetSpeedModifierFactor();
				base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + this._movement * Time.deltaTime * d);
			}
		}
		this._animator.SetBool("Grounded", this._grounded);
		this._animator.SetFloat("VerticalSpeed", this._ySpeed);
	}

	// Token: 0x06004637 RID: 17975 RVA: 0x001324F4 File Offset: 0x001306F4
	private void GetNewDestination()
	{
		if (this._goToFollow)
		{
			UnityEngine.Object.Destroy(this._goToFollow);
		}
		this._goToFollow = new GameObject();
		this._goToFollow.transform.position = PhysicsHelper.GetGroundCollision(this._player.GetDragon().transform.position);
	}
}
