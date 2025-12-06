using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200099D RID: 2461
public class SpikyRoamBehavior : EnemyBehavior
{
	// Token: 0x06004820 RID: 18464 RVA: 0x0013DB48 File Offset: 0x0013BD48
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._animator = base.GetComponentInChildren<Animator>();
		if (this.RoamPositions == null)
		{
			this.RoamPositions = new GameObject("Route").transform;
		}
		if (this.RoamPositions.childCount == 0)
		{
			this.RoamPositions = new GameObject
			{
				transform = 
				{
					position = this.RoamPositions.transform.position,
					rotation = this.RoamPositions.transform.rotation,
					parent = this.RoamPositions.transform.parent,
					name = this.RoamPositions.transform.name + "_" + base.gameObject.name
				}
			}.transform;
			this._randomRoam = true;
			if (this.RoamArround)
			{
				this.RoamArround.transform.SetParent(this.RoamPositions.transform);
			}
			else
			{
				GameObject gameObject = new GameObject("Roam Position");
				if (behaviorController.transform.parent != null)
				{
					gameObject.transform.parent = behaviorController.transform.parent;
				}
				gameObject.transform.position = base.transform.position;
				gameObject.transform.SetParent(this.RoamPositions);
			}
		}
	}

	// Token: 0x06004821 RID: 18465 RVA: 0x0013DCC8 File Offset: 0x0013BEC8
	public override bool CanBeHit()
	{
		return !this._spikesOn;
	}

	// Token: 0x06004822 RID: 18466 RVA: 0x0013DCD4 File Offset: 0x0013BED4
	private void OnEnable()
	{
		this._waiting = false;
		if (!this._animator)
		{
			this._animator = base.GetComponentInChildren<Animator>();
		}
		if (this._animator)
		{
			this._animator.SetTrigger("Spikes_OUT");
		}
		this._spikesOn = true;
	}

	// Token: 0x06004823 RID: 18467 RVA: 0x0013DD2C File Offset: 0x0013BF2C
	private void FixedUpdate()
	{
		Vector3 vector = this._baseEnemy.GetAndResetExternalMovement();
		this._movement = Vector3.zero;
		if (!this._waiting)
		{
			if (!this._goToFollow)
			{
				this.GetRoamPointToFollow();
			}
			if (this._goToFollow)
			{
				vector += this.GoToNextPosition();
				this.CheckDestination();
			}
		}
		if (vector != Vector3.zero)
		{
			base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + vector);
		}
	}

	// Token: 0x06004824 RID: 18468 RVA: 0x0013DDC0 File Offset: 0x0013BFC0
	private Vector3 GoToNextPosition()
	{
		if (this._goToFollow)
		{
			Vector3 a = this._goToFollow.transform.position - base.transform.position;
			a.y = 0f;
			a.Normalize();
			this._movement = a * this.RoamSpeed;
			return this._movement * Time.fixedDeltaTime * this._baseEnemy.GetSpeedModifierFactor();
		}
		return Vector3.zero;
	}

	// Token: 0x06004825 RID: 18469 RVA: 0x0013DE4C File Offset: 0x0013C04C
	private void CheckDestination()
	{
		if ((double)Vector3.SqrMagnitude(base.transform.position - this._goToFollow.transform.position) < 0.1)
		{
			base.StartCoroutine(this.WaitAndGetNextPoint(this.WaitTime));
		}
	}

	// Token: 0x06004826 RID: 18470 RVA: 0x0013DEA0 File Offset: 0x0013C0A0
	private IEnumerator WaitAndGetNextPoint(float seconds)
	{
		this._waiting = true;
		this._animator.SetTrigger("Spikes_IN");
		yield return new WaitForSeconds(0.5f);
		this._spikesOn = false;
		yield return new WaitForSeconds(seconds);
		this._animator.SetTrigger("Spikes_OUT");
		yield return new WaitForSeconds(0.5f);
		this._spikesOn = true;
		this.GetRoamPointToFollow();
		this._waiting = false;
		yield break;
	}

	// Token: 0x06004827 RID: 18471 RVA: 0x0013DECC File Offset: 0x0013C0CC
	private void GetRandomNode()
	{
		if (this._goToFollow != null)
		{
			UnityEngine.Object.Destroy(this._goToFollow);
		}
		this._goToFollow = new GameObject("Roam Position");
		Vector3 position = this.RoamPositions.GetChild(0).position;
		position.x += UnityEngine.Random.Range(-this.RoamDistance, this.RoamDistance);
		if (!IGameController.IGCInstance.Is2DLevel)
		{
			position.z += UnityEngine.Random.Range(-this.RoamDistance, this.RoamDistance);
		}
		this._goToFollow.transform.position = position;
		this._goToFollow.transform.parent = this.RoamPositions.transform;
	}

	// Token: 0x06004828 RID: 18472 RVA: 0x0013DF94 File Offset: 0x0013C194
	private void GetRoamPointToFollow()
	{
		if (this._randomRoam || this.RoamPositions.childCount == 1)
		{
			this.GetRandomNode();
		}
		else if (this.RoamPositions.childCount > 1)
		{
			if (!this.RandomPath)
			{
				this._goToFollow = this.RoamPositions.GetChild(this._currentRoamDest++ % this.RoamPositions.childCount).gameObject;
			}
			else
			{
				this._goToFollow = this.RoamPositions.GetChild(UnityEngine.Random.Range(0, this.RoamPositions.childCount)).gameObject;
			}
		}
		else
		{
			Debug.LogError("Couldn't get a ROAM path to follow");
			this._goToFollow = null;
		}
	}

	// Token: 0x06004829 RID: 18473 RVA: 0x0013E05C File Offset: 0x0013C25C
	private void OnDrawGizmosSelected()
	{
		if (this.RoamPositions == null)
		{
			return;
		}
		if (this.RoamPositions.childCount == 0)
		{
			Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
			Gizmos.DrawSphere(base.transform.position, this.RoamDistance);
		}
		else if (this.RoamPositions.childCount >= 2)
		{
			Gizmos.color = Color.blue;
			for (int i = 0; i < this.RoamPositions.childCount - 1; i++)
			{
				if (this.RoamPositions.GetChild(i) && this.RoamPositions.GetChild(i + 1))
				{
					Gizmos.DrawLine(this.RoamPositions.GetChild(i).transform.position, this.RoamPositions.GetChild(i + 1).transform.position);
				}
			}
		}
		if (this._goToFollow != null)
		{
			Gizmos.color = Color.black;
			Gizmos.DrawSphere(this._goToFollow.transform.position, 0.5f);
		}
	}

	// Token: 0x04003834 RID: 14388
	public Transform RoamPositions;

	// Token: 0x04003835 RID: 14389
	public bool RandomPath;

	// Token: 0x04003836 RID: 14390
	public float RoamSpeed = 1.5f;

	// Token: 0x04003837 RID: 14391
	public float WaitTime = 1f;

	// Token: 0x04003838 RID: 14392
	public GameObject RoamArround;

	// Token: 0x04003839 RID: 14393
	public float RoamDistance = 3f;

	// Token: 0x0400383A RID: 14394
	private bool _waiting;

	// Token: 0x0400383B RID: 14395
	private bool _spikesOn;

	// Token: 0x0400383C RID: 14396
	private int _currentRoamDest;

	// Token: 0x0400383D RID: 14397
	private GameObject _goToFollow;

	// Token: 0x0400383E RID: 14398
	private Animator _animator;

	// Token: 0x0400383F RID: 14399
	private bool _randomRoam;
}
