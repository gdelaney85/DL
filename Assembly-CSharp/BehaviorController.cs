using System;
using UnityEngine;

// Token: 0x02000908 RID: 2312
[RequireComponent(typeof(Rigidbody))]
public class BehaviorController : MonoBehaviour
{
	// Token: 0x1700085D RID: 2141
	// (get) Token: 0x0600410F RID: 16655 RVA: 0x0011BFC4 File Offset: 0x0011A1C4
	// (set) Token: 0x0600410E RID: 16654 RVA: 0x0011BFB8 File Offset: 0x0011A1B8
	[HideInInspector]
	public bool CanFall { get; private set; }

	// Token: 0x06004110 RID: 16656 RVA: 0x0011BFCC File Offset: 0x0011A1CC
	private void Start()
	{
		this.ReloadFall();
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x06004111 RID: 16657 RVA: 0x0011BFE0 File Offset: 0x0011A1E0
	private void ReloadFall()
	{
	}

	// Token: 0x06004112 RID: 16658 RVA: 0x0011BFE4 File Offset: 0x0011A1E4
	public Vector3 GetFrameMovement()
	{
		if (this._currentBehavior)
		{
			return this._currentBehavior.GetFrameMovement();
		}
		return Vector3.zero;
	}

	// Token: 0x06004113 RID: 16659 RVA: 0x0011C008 File Offset: 0x0011A208
	public Vector3 GetFrameOrientation()
	{
		if (this._currentBehavior)
		{
			return this._currentBehavior.GetFrameOrientation();
		}
		return Vector3.zero;
	}

	// Token: 0x06004114 RID: 16660 RVA: 0x0011C02C File Offset: 0x0011A22C
	public float GetSpeed()
	{
		if (this._currentBehavior)
		{
			return this._currentBehavior.GetSpeed();
		}
		return 0f;
	}

	// Token: 0x06004115 RID: 16661 RVA: 0x0011C050 File Offset: 0x0011A250
	public bool CanBeHit()
	{
		return !this._currentBehavior || this._currentBehavior.CanBeHit();
	}

	// Token: 0x06004116 RID: 16662 RVA: 0x0011C070 File Offset: 0x0011A270
	public BehaviorController.BehaviorState GetBehaviorState()
	{
		return this._currentState;
	}

	// Token: 0x06004117 RID: 16663 RVA: 0x0011C078 File Offset: 0x0011A278
	public EnemyBehavior GetCurrentBehavior()
	{
		return this._currentBehavior;
	}

	// Token: 0x06004118 RID: 16664 RVA: 0x0011C080 File Offset: 0x0011A280
	public EnemyBehavior GetBehaviorForState(BehaviorController.BehaviorState state)
	{
		switch (state)
		{
		case BehaviorController.BehaviorState.None:
			return null;
		case BehaviorController.BehaviorState.Passive:
			return this.PassiveBehavior;
		case BehaviorController.BehaviorState.Active:
			return this.ActiveBehavior;
		case BehaviorController.BehaviorState.Stun:
			return this.StunnedBehavior;
		default:
			return null;
		}
	}

	// Token: 0x06004119 RID: 16665 RVA: 0x0011C0C4 File Offset: 0x0011A2C4
	public void SetBehavior(BehaviorController.BehaviorState behavior)
	{
		if (this.BlockAllStates)
		{
			return;
		}
		switch (behavior)
		{
		case BehaviorController.BehaviorState.None:
			this.DisableAllBehaviors();
			this._currentState = behavior;
			break;
		case BehaviorController.BehaviorState.Passive:
			if (this.PassiveBehavior)
			{
				this.DisableAllBehaviors();
				this.PassiveBehavior.Init(this, base.GetComponent<IEnemy>().GetPlayer());
				this.PassiveBehavior.enabled = true;
				this.CanFall = this.PassiveBehavior.CanFall;
				this._currentBehavior = this.PassiveBehavior;
				this._currentState = behavior;
			}
			break;
		case BehaviorController.BehaviorState.Active:
			if (this.ActiveBehavior && this.CanActivate)
			{
				this.DisableAllBehaviors();
				this.ActiveBehavior.Init(this, base.GetComponent<IEnemy>().GetPlayer());
				this.ActiveBehavior.enabled = true;
				this._currentBehavior = this.ActiveBehavior;
				this._currentState = behavior;
				this.CanFall = this.ActiveBehavior.CanFall;
				this.InstantiateExclamation();
			}
			break;
		case BehaviorController.BehaviorState.Stun:
			if (this.StunnedBehavior)
			{
				this.DisableAllBehaviors();
				this.StunnedBehavior.Init(this, base.GetComponent<IEnemy>().GetPlayer());
				this.StunnedBehavior.enabled = true;
				this._currentBehavior = this.StunnedBehavior;
				this._currentState = behavior;
				this.CanFall = this.StunnedBehavior.CanFall;
			}
			break;
		}
		this.ReloadFall();
	}

	// Token: 0x0600411A RID: 16666 RVA: 0x0011C250 File Offset: 0x0011A450
	private void DisableAllBehaviors()
	{
		if (this._currentBehavior)
		{
			this._currentState = BehaviorController.BehaviorState.None;
			this._currentBehavior.StopAllCoroutines();
			this._currentBehavior = null;
		}
		if (this.PassiveBehavior)
		{
			this.PassiveBehavior.enabled = false;
		}
		if (this.ActiveBehavior)
		{
			this.ActiveBehavior.enabled = false;
		}
		if (this.StunnedBehavior)
		{
			this.StunnedBehavior.enabled = false;
		}
	}

	// Token: 0x0600411B RID: 16667 RVA: 0x0011C2DC File Offset: 0x0011A4DC
	private void InstantiateExclamation()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Exclamation"), base.transform.position + Vector3.up * 1.5f * base.transform.localScale.y, base.transform.rotation) as GameObject;
		gameObject.transform.parent = base.transform;
		UnityEngine.Object.Destroy(gameObject, 1f);
	}

	// Token: 0x0600411C RID: 16668 RVA: 0x0011C35C File Offset: 0x0011A55C
	public void SetTriggerAnimator(string name)
	{
		if (this._animator != null)
		{
			this._animator.SetTrigger(name);
		}
		else
		{
			this._animator = base.GetComponentInChildren<Animator>();
			if (this._animator != null)
			{
				this._animator.SetTrigger(name);
			}
		}
	}

	// Token: 0x0600411D RID: 16669 RVA: 0x0011C3B4 File Offset: 0x0011A5B4
	public void SetSpeedAnimator(float speed)
	{
		if (this._animator != null)
		{
			this._animator.speed = speed;
		}
		else
		{
			this._animator = base.GetComponentInChildren<Animator>();
			if (this._animator != null)
			{
				this._animator.speed = speed;
			}
		}
	}

	// Token: 0x0600411E RID: 16670 RVA: 0x0011C40C File Offset: 0x0011A60C
	public void SetBoolAnimator(string name, bool value)
	{
		if (this._animator != null)
		{
			this._animator.SetBool(name, value);
		}
		else
		{
			this._animator = base.GetComponentInChildren<Animator>();
			if (this._animator != null)
			{
				this._animator.SetBool(name, value);
			}
		}
	}

	// Token: 0x0600411F RID: 16671 RVA: 0x0011C468 File Offset: 0x0011A668
	public void ResetTriggerAnimator(string name)
	{
		if (this._animator != null)
		{
			this._animator.ResetTrigger(name);
		}
		else
		{
			this._animator = base.GetComponentInChildren<Animator>();
			if (this._animator != null)
			{
				this._animator.ResetTrigger(name);
			}
		}
	}

	// Token: 0x06004120 RID: 16672 RVA: 0x0011C4C0 File Offset: 0x0011A6C0
	public void SetFloatAnimator(string name, float value)
	{
		if (this._animator != null)
		{
			this._animator.SetFloat(name, value);
		}
		else
		{
			this._animator = base.GetComponentInChildren<Animator>();
			if (this._animator != null)
			{
				this._animator.SetFloat(name, value);
			}
		}
	}

	// Token: 0x040033ED RID: 13293
	public EnemyBehavior PassiveBehavior;

	// Token: 0x040033EE RID: 13294
	public EnemyBehavior ActiveBehavior;

	// Token: 0x040033EF RID: 13295
	public EnemyBehavior StunnedBehavior;

	// Token: 0x040033F0 RID: 13296
	[HideInInspector]
	public GameObject enVisual;

	// Token: 0x040033F1 RID: 13297
	private BehaviorController.BehaviorState _currentState;

	// Token: 0x040033F2 RID: 13298
	private EnemyBehavior _currentBehavior;

	// Token: 0x040033F3 RID: 13299
	[HideInInspector]
	public bool CanActivate = true;

	// Token: 0x040033F4 RID: 13300
	[HideInInspector]
	public bool BlockAllStates;

	// Token: 0x040033F5 RID: 13301
	private Animator _animator;

	// Token: 0x02000909 RID: 2313
	public enum BehaviorState
	{
		// Token: 0x040033F8 RID: 13304
		None,
		// Token: 0x040033F9 RID: 13305
		Passive,
		// Token: 0x040033FA RID: 13306
		Active,
		// Token: 0x040033FB RID: 13307
		Stun
	}
}
