using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000CC5 RID: 3269
public class PlatformDisappear : Platform
{
	// Token: 0x060060A5 RID: 24741 RVA: 0x001C14D0 File Offset: 0x001BF6D0
	private void Start()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddPlatform(this);
		}
		PlatformDisappearParameters componentInParent = base.transform.GetComponentInParent<PlatformDisappearParameters>();
		if (componentInParent)
		{
			this.HaveTriggerAsigned = componentInParent.HaveTriggerAsigned;
			this.time = componentInParent.time;
			this.parentPath = componentInParent.parentPath;
			this.PlayerCanPositioned = componentInParent.PlayerCanPositioned;
			this.PlatformCollider = componentInParent.PlatformCollider;
			this.shakePosition = componentInParent.shakePosition;
			this.timeWaitingBeforeDisappearPlatform = componentInParent.timeWaitingBeforeDisappearPlatform;
			this.timeShaking = componentInParent.timeShaking;
			this.DelayTimeAppear = componentInParent.DelayTimeAppear;
		}
		this._brokenPlatformAnimator = base.GetComponentInChildren<Animator>();
		this._startPosition = base.transform.parent.position;
		this.ForceAppear();
	}

	// Token: 0x060060A6 RID: 24742 RVA: 0x001C15A4 File Offset: 0x001BF7A4
	private void Update()
	{
		this.CheckWaiting();
		base.UpdateTime();
	}

	// Token: 0x060060A7 RID: 24743 RVA: 0x001C15B4 File Offset: 0x001BF7B4
	private void OnEnable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddPlatform(this);
		}
		this.ForceAppear();
	}

	// Token: 0x060060A8 RID: 24744 RVA: 0x001C15E4 File Offset: 0x001BF7E4
	private void OnDisable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemovePlatform(this);
		}
	}

	// Token: 0x060060A9 RID: 24745 RVA: 0x001C1600 File Offset: 0x001BF800
	private void ForceAppear()
	{
		if (this.PlatformCollider != null && !this.PlatformCollider.enabled)
		{
			this.Reappear();
		}
	}

	// Token: 0x060060AA RID: 24746 RVA: 0x001C162C File Offset: 0x001BF82C
	private void Reappear()
	{
		this._brokenPlatformAnimator.SetTrigger("Recover");
		this.PlatformCollider.enabled = true;
		this.typePhaseDisappear = PlatformDisappear.TypePhaseDisappear.None;
	}

	// Token: 0x060060AB RID: 24747 RVA: 0x001C1654 File Offset: 0x001BF854
	private void DisableColliderIn(float seconds)
	{
		this._deltaTime = 0f;
		this._maxTimeWait = seconds;
		this._callback = delegate()
		{
			this.PlatformCollider.enabled = false;
			this.OnTimeAppear();
		};
	}

	// Token: 0x060060AC RID: 24748 RVA: 0x001C1688 File Offset: 0x001BF888
	private void CheckWaiting()
	{
		if (this._deltaTime >= 0f)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime > this._maxTimeWait)
			{
				this._deltaTime = -1f;
				if (this._callback != null)
				{
					this._callback();
				}
			}
		}
	}

	// Token: 0x060060AD RID: 24749 RVA: 0x001C16EC File Offset: 0x001BF8EC
	private void OnTimeAppear()
	{
		this._deltaTime = 0f;
		this._maxTimeWait = this.DelayTimeAppear;
		this._callback = delegate()
		{
			this.Reappear();
		};
	}

	// Token: 0x060060AE RID: 24750 RVA: 0x001C1718 File Offset: 0x001BF918
	private void OnTriggerEnter(Collider other)
	{
		if ((other.tag.Contains("Player") || other.tag == "Enemy") && this.typePhaseDisappear == PlatformDisappear.TypePhaseDisappear.None)
		{
			this.ActivatePlatform();
		}
	}

	// Token: 0x060060AF RID: 24751 RVA: 0x001C1760 File Offset: 0x001BF960
	public void ActivatePlatform()
	{
		this._deltaTime = 0f;
		this.typePhaseDisappear = PlatformDisappear.TypePhaseDisappear.BehivePlatform;
		this._brokenPlatformAnimator.SetTrigger("Shake");
		this.OnShakePlatform();
	}

	// Token: 0x060060B0 RID: 24752 RVA: 0x001C1798 File Offset: 0x001BF998
	private void OnDownPlatform()
	{
		this.typePhaseDisappear = PlatformDisappear.TypePhaseDisappear.DisappearPlatform;
		this._brokenPlatformAnimator.SetTrigger("Break");
		this.DisableColliderIn(0.2f);
	}

	// Token: 0x060060B1 RID: 24753 RVA: 0x001C17C8 File Offset: 0x001BF9C8
	private void OnShakePlatform()
	{
		if (this.typePhaseDisappear != PlatformDisappear.TypePhaseDisappear.None)
		{
			this.typePhaseDisappear = PlatformDisappear.TypePhaseDisappear.ShakePlatform;
			this.OnStartShake();
		}
		MasterAudio.PlaySound3DAtVector3AndForget("GPElementFallingPlatform", base.transform.position, 1f, null, 0f, null);
		this._maxTimeWait = this.timeShaking;
		this._callback = new Action(this.OnDownPlatform);
	}

	// Token: 0x060060B2 RID: 24754 RVA: 0x001C1834 File Offset: 0x001BFA34
	private void OnStartShake()
	{
		iTween.ShakePosition(this.PlatformCollider.gameObject, iTween.Hash(new object[]
		{
			"amount",
			this.shakePosition,
			"time",
			this.timeShaking,
			"oncompletetarget",
			base.gameObject,
			"easetype",
			"linear"
		}));
	}

	// Token: 0x060060B3 RID: 24755 RVA: 0x001C18AC File Offset: 0x001BFAAC
	public override bool IsSafe()
	{
		return this.PlatformCollider.enabled;
	}

	// Token: 0x04005240 RID: 21056
	private PlatformDisappear.TypePhaseDisappear typePhaseDisappear;

	// Token: 0x04005241 RID: 21057
	public BoxCollider PlatformCollider;

	// Token: 0x04005242 RID: 21058
	public Vector3 shakePosition;

	// Token: 0x04005243 RID: 21059
	public float timeWaitingBeforeDisappearPlatform;

	// Token: 0x04005244 RID: 21060
	public float timeShaking;

	// Token: 0x04005245 RID: 21061
	public float DelayTimeAppear = 2f;

	// Token: 0x04005246 RID: 21062
	private Animator _brokenPlatformAnimator;

	// Token: 0x04005247 RID: 21063
	private Action _callback;

	// Token: 0x04005248 RID: 21064
	private float _maxTimeWait;

	// Token: 0x04005249 RID: 21065
	private float _deltaTime = -1f;

	// Token: 0x02000CC6 RID: 3270
	private enum TypePhaseDisappear
	{
		// Token: 0x0400524B RID: 21067
		None,
		// Token: 0x0400524C RID: 21068
		BehivePlatform,
		// Token: 0x0400524D RID: 21069
		ShakePlatform,
		// Token: 0x0400524E RID: 21070
		DisappearPlatform
	}
}
