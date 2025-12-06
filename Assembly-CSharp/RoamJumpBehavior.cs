using System;
using UnityEngine;

// Token: 0x02000993 RID: 2451
public class RoamJumpBehavior : FrogBehavior
{
	// Token: 0x060047BD RID: 18365 RVA: 0x0013B358 File Offset: 0x00139558
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._currentSpeed = this.RoamSpeed;
		if (this.RandomRoam)
		{
			this.GetRandomNode();
		}
		else
		{
			if (this.StartPoint != null)
			{
				this._currentRoamNode = PrototypeHelper.GetIndexOfChild(this.PathPoints, this.StartPoint);
			}
			else
			{
				this._currentRoamNode = 0;
			}
			this.GetNextRoamNode();
		}
		base.UpdateDirection();
		this._grounded = true;
		this._timeBetweenJump = 0.75f;
	}

	// Token: 0x060047BE RID: 18366 RVA: 0x0013B3E4 File Offset: 0x001395E4
	private void FixedUpdate()
	{
		if (!this._grounded && this._ySpeed <= 0f && PhysicsHelper.IsCollisionGround(base.transform, 0f))
		{
			this.GroundedLogic();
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
					this._direction = this._goToFollow.transform.position - base.transform.position;
					this._direction.y = 0f;
					this._direction.Normalize();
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

	// Token: 0x060047BF RID: 18367 RVA: 0x0013B5A4 File Offset: 0x001397A4
	protected override void GroundedLogic()
	{
		base.GroundedLogic();
		if (Vector3.Distance(base.transform.position, this._goToFollow.transform.position) < 0.5f)
		{
			if (this.RandomRoam)
			{
				this.GetRandomNode();
			}
			else
			{
				this._currentRoamNode = (this._currentRoamNode + 1) % this.PathPoints.childCount;
				this.GetNextRoamNode();
			}
		}
	}

	// Token: 0x060047C0 RID: 18368 RVA: 0x0013B618 File Offset: 0x00139818
	private void GetRandomNode()
	{
		Vector3 pivotPosition = this.GetPivotPosition();
		pivotPosition.x += UnityEngine.Random.Range(-this.RoamRadius, this.RoamRadius);
		if (IGameController.IGCInstance != null && !IGameController.IGCInstance.Is2DLevel)
		{
			pivotPosition.z += UnityEngine.Random.Range(-this.RoamRadius, this.RoamRadius);
		}
		pivotPosition.y += 5f;
		Vector3 groundCollision = PhysicsHelper.GetGroundCollision(pivotPosition);
		if (groundCollision != pivotPosition)
		{
			if (this._goToFollow)
			{
				UnityEngine.Object.Destroy(this._goToFollow);
			}
			this._goToFollow = new GameObject("Roam Position");
			this._goToFollow.transform.position = groundCollision;
		}
		else
		{
			this._randNodeIterations++;
			if (this._randNodeIterations > 5)
			{
				Debug.LogError("Could not find situable random node for jumper enemy, potentially dangerous in  performance");
				this._goToFollow = new GameObject("Roam Position");
				pivotPosition.y += 5f;
				this._goToFollow.transform.position = pivotPosition;
			}
			else
			{
				this.GetRandomNode();
			}
		}
	}

	// Token: 0x060047C1 RID: 18369 RVA: 0x0013B758 File Offset: 0x00139958
	private void GetNextRoamNode()
	{
		if (this._goToFollow != null)
		{
			UnityEngine.Object.Destroy(this._goToFollow);
		}
		this._goToFollow = new GameObject();
		this._goToFollow.name = "RoamPosition";
		this._goToFollow.transform.position = this.PathPoints.GetChild(this._currentRoamNode).position;
		this._goToFollow.transform.rotation = this.PathPoints.GetChild(this._currentRoamNode).rotation;
	}

	// Token: 0x060047C2 RID: 18370 RVA: 0x0013B7E8 File Offset: 0x001399E8
	private Vector3 GetPivotPosition()
	{
		if (this.RoamPivot != null)
		{
			return this.RoamPivot.transform.position;
		}
		return base.transform.position;
	}

	// Token: 0x060047C3 RID: 18371 RVA: 0x0013B824 File Offset: 0x00139A24
	private void OnDrawGizmosSelected()
	{
	}

	// Token: 0x040037C3 RID: 14275
	public bool RandomRoam = true;

	// Token: 0x040037C4 RID: 14276
	[Tooltip("This is the pivot of roam. Can be null")]
	public Transform RoamPivot;

	// Token: 0x040037C5 RID: 14277
	public float RoamRadius = 5f;

	// Token: 0x040037C6 RID: 14278
	[Tooltip("This is the parent of the Path: PathPoints can NOT be NULL and MUST have at LEAST 2 Childs")]
	public Transform PathPoints;

	// Token: 0x040037C7 RID: 14279
	[Tooltip("This is the starting path point. Must be one of the childs of PathPoints attribute.")]
	public Transform StartPoint;

	// Token: 0x040037C8 RID: 14280
	private int _currentRoamNode;

	// Token: 0x040037C9 RID: 14281
	private int _randNodeIterations;
}
