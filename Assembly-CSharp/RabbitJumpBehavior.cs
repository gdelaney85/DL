using System;
using UnityEngine;

// Token: 0x0200098B RID: 2443
public class RabbitJumpBehavior : FrogBehavior
{
	// Token: 0x06004793 RID: 18323 RVA: 0x0013A1B8 File Offset: 0x001383B8
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._currentSpeed = this.RoamSpeed;
		this.GetNewDestination();
		base.UpdateDirection();
		this._grounded = true;
		this._timeBetweenJump = 0.75f;
	}

	// Token: 0x06004794 RID: 18324 RVA: 0x0013A1F8 File Offset: 0x001383F8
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

	// Token: 0x06004795 RID: 18325 RVA: 0x0013A384 File Offset: 0x00138584
	private void GetNewDestination()
	{
		if (this._goToFollow)
		{
			UnityEngine.Object.Destroy(this._goToFollow);
		}
		this._goToFollow = new GameObject();
		Vector3 a = base.transform.position - this._player.GetDragon().transform.position;
		a.y = 0f;
		a.Normalize();
		Vector3 point = a * this.RoamSpeed * base.GetJumpAverageTime();
		Vector3 pos = base.transform.position + Quaternion.AngleAxis((float)UnityEngine.Random.Range(-30, 30), Vector3.up) * point;
		this._goToFollow.transform.position = PhysicsHelper.GetGroundCollision(pos);
	}
}
