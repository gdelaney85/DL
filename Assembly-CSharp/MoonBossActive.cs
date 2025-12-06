using System;
using UnityEngine;

// Token: 0x02000984 RID: 2436
public class MoonBossActive : EnemyBehavior
{
	// Token: 0x06004757 RID: 18263 RVA: 0x00138F50 File Offset: 0x00137150
	private void Start()
	{
		if (!this._rigidBody)
		{
			this._rigidBody = base.GetComponent<Rigidbody>();
		}
		this._weaponCollider = base.GetComponentInChildren<BoxCollider>();
	}

	// Token: 0x06004758 RID: 18264 RVA: 0x00138F88 File Offset: 0x00137188
	public void InitParameters(float timeDash, int numberDashes, float timeBetweenDashes, float delayDash, Action changeStateToPassiveCallback)
	{
		this._changeStateToPassiveCallback = changeStateToPassiveCallback;
		this._timeDash = timeDash;
		this._numberDashes = numberDashes;
		this._timeBetweenDashes = timeBetweenDashes;
		this._delayDash = delayDash;
		if (this._firstSet)
		{
			this._firstSet = false;
			this._initRotation = base.transform.rotation;
		}
	}

	// Token: 0x06004759 RID: 18265 RVA: 0x00138FE0 File Offset: 0x001371E0
	public void DisableCollider()
	{
		if (this._weaponCollider != null)
		{
			this._weaponCollider.enabled = false;
		}
	}

	// Token: 0x0600475A RID: 18266 RVA: 0x00139000 File Offset: 0x00137200
	public void EnableCollider()
	{
		if (this._weaponCollider != null)
		{
			this._weaponCollider.enabled = true;
		}
	}

	// Token: 0x0600475B RID: 18267 RVA: 0x00139020 File Offset: 0x00137220
	public void ResetState(bool hit)
	{
		this.ResetAsteroid();
		if (hit)
		{
			this._state = MoonBossActive.STATE.HIT;
		}
		else
		{
			this._state = MoonBossActive.STATE.PUT_ARM;
			this.SetAnimatorInitAttack();
			this._startRotation = base.transform.rotation;
		}
		this._currentDashes = 0;
		this._deltaTime = 0f;
	}

	// Token: 0x0600475C RID: 18268 RVA: 0x00139078 File Offset: 0x00137278
	private void SetAnimatorInitAttack()
	{
		this._behaviorController.SetBoolAnimator("DASHING", true);
		this._behaviorController.SetTriggerAnimator("STICK_START");
	}

	// Token: 0x0600475D RID: 18269 RVA: 0x0013909C File Offset: 0x0013729C
	private void DeattachWeapon()
	{
		this._behaviorController.SetBoolAnimator("DASHING", false);
		this._behaviorController.SetTriggerAnimator("FORCE_IDLE");
		this.Weapon.transform.SetParent(null);
	}

	// Token: 0x0600475E RID: 18270 RVA: 0x001390DC File Offset: 0x001372DC
	public void PutWeaponInHand()
	{
		this.Weapon.transform.SetParent(this.BoneHand.transform);
		this.Weapon.transform.localPosition = Vector3.zero + Vector3.right * 0.78f;
		this.Weapon.transform.localRotation = Quaternion.identity;
	}

	// Token: 0x0600475F RID: 18271 RVA: 0x00139144 File Offset: 0x00137344
	public void PutWeaponInHead()
	{
		this.Weapon.transform.SetParent(this.BoneHead.transform);
		this.Weapon.transform.localPosition = Vector3.zero;
		this.Weapon.transform.localRotation = Quaternion.identity;
	}

	// Token: 0x06004760 RID: 18272 RVA: 0x00139198 File Offset: 0x00137398
	private void ResetAsteroid()
	{
		this._behaviorController.ResetTriggerAnimator("ASTEROIDS");
	}

	// Token: 0x06004761 RID: 18273 RVA: 0x001391AC File Offset: 0x001373AC
	public void CleanAction()
	{
		this._state = MoonBossActive.STATE.FINISH_DASH;
		this._currentDashes = this._numberDashes;
		this._forceCleanAction = true;
	}

	// Token: 0x06004762 RID: 18274 RVA: 0x001391C8 File Offset: 0x001373C8
	private void Update()
	{
		this.UpdateStates();
	}

	// Token: 0x06004763 RID: 18275 RVA: 0x001391D0 File Offset: 0x001373D0
	private void UpdateStates()
	{
		switch (this._state)
		{
		case MoonBossActive.STATE.HIT:
			this.HitState();
			break;
		case MoonBossActive.STATE.DELAY:
			this.DelayState();
			break;
		case MoonBossActive.STATE.PUT_ARM:
			this.DelayPuttingArm();
			break;
		case MoonBossActive.STATE.PREPARE_DASH:
			this.PrepareDashState();
			break;
		case MoonBossActive.STATE.DASHING:
			this.DashingState();
			break;
		case MoonBossActive.STATE.FINISH_DASH:
			this.FinishDashState();
			break;
		case MoonBossActive.STATE.WAIT:
			this.WaitState();
			break;
		case MoonBossActive.STATE.LOOK_AT:
			this.LookAt();
			break;
		case MoonBossActive.STATE.THROW_SWORD:
			this.ThrowingSword();
			break;
		}
	}

	// Token: 0x06004764 RID: 18276 RVA: 0x0013927C File Offset: 0x0013747C
	private void DelayPuttingArm()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 0.5f)
		{
			this._state = MoonBossActive.STATE.DELAY;
		}
		else
		{
			this._rigidBody.MoveRotation(Quaternion.Slerp(this._startRotation, this._initRotation, HelperEaseCurves.GetLerpEaseOut(this._deltaTime, this._delayDash)));
		}
	}

	// Token: 0x06004765 RID: 18277 RVA: 0x001392E4 File Offset: 0x001374E4
	private void ThrowingSword()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > 1f)
		{
			this._state = MoonBossActive.STATE.LOOK_AT;
			this._deltaTime = 0f;
			this.PutWeaponInHead();
		}
		else
		{
			this.Weapon.transform.position = Vector3.Lerp(this.BoneHand.transform.position, this.BoneHead.transform.position, HelperEaseCurves.GetLerpEaseOut(this._deltaTime, 1f)) + Mathf.Sin(3.1415927f * HelperEaseCurves.GetLerpEaseOut(this._deltaTime, 1f)) * 20f * Vector3.up;
			this.Weapon.transform.rotation = Quaternion.Slerp(this.Weapon.transform.rotation, this.BoneHead.transform.rotation, 6.25f * Time.deltaTime);
		}
	}

	// Token: 0x06004766 RID: 18278 RVA: 0x001393E8 File Offset: 0x001375E8
	private void LookAt()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 1.2f)
		{
			this._deltaTime = 0f;
			this._state = MoonBossActive.STATE.NONE;
			if (this._changeStateToPassiveCallback != null)
			{
				this._changeStateToPassiveCallback();
			}
		}
		this._rigidBody.MoveRotation(Quaternion.Slerp(this._rigidBody.rotation, this._initRotation, 0.9f));
	}

	// Token: 0x06004767 RID: 18279 RVA: 0x00139468 File Offset: 0x00137668
	private void HitState()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 2f)
		{
			this._deltaTime = 0f;
			this._state = MoonBossActive.STATE.PUT_ARM;
			this.SetAnimatorInitAttack();
		}
		this._startRotation = base.transform.rotation;
	}

	// Token: 0x06004768 RID: 18280 RVA: 0x001394C0 File Offset: 0x001376C0
	public void SetSpeed()
	{
		this._behaviorController.SetSpeedAnimator(5.6f / (this._timeDash - 0.5f));
	}

	// Token: 0x06004769 RID: 18281 RVA: 0x001394E0 File Offset: 0x001376E0
	public void SetInitSpeed()
	{
		this._behaviorController.SetSpeedAnimator(1f);
	}

	// Token: 0x0600476A RID: 18282 RVA: 0x001394F4 File Offset: 0x001376F4
	public void FinishAnimation()
	{
		this._behaviorController.SetBoolAnimator("DASHING", false);
	}

	// Token: 0x0600476B RID: 18283 RVA: 0x00139508 File Offset: 0x00137708
	public bool CanFinishAnimation()
	{
		return this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active && this._currentDashes >= this._numberDashes;
	}

	// Token: 0x0600476C RID: 18284 RVA: 0x00139530 File Offset: 0x00137730
	public void IncrementDash()
	{
		this._currentDashes++;
	}

	// Token: 0x0600476D RID: 18285 RVA: 0x00139540 File Offset: 0x00137740
	private void DelayState()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._delayDash)
		{
			this._deltaTime = 0f;
			this._state = MoonBossActive.STATE.PREPARE_DASH;
			this._rigidBody.MoveRotation(this._initRotation);
		}
		else
		{
			this._rigidBody.MoveRotation(Quaternion.Slerp(this._startRotation, this._initRotation, HelperEaseCurves.GetLerpEaseOut(this._deltaTime, this._delayDash)));
		}
	}

	// Token: 0x0600476E RID: 18286 RVA: 0x001395C8 File Offset: 0x001377C8
	private void DashingState()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeDash - 0.5f)
		{
			this._deltaTime = 0f;
			this._state = MoonBossActive.STATE.FINISH_DASH;
		}
	}

	// Token: 0x0600476F RID: 18287 RVA: 0x00139608 File Offset: 0x00137808
	private void FinishDashState()
	{
		if (this._currentDashes >= this._numberDashes)
		{
			this._currentDashes = 0;
			if (!this._forceCleanAction)
			{
				this._state = MoonBossActive.STATE.LOOK_AT;
			}
			else
			{
				this._state = MoonBossActive.STATE.THROW_SWORD;
				this.DeattachWeapon();
			}
			this._forceCleanAction = false;
		}
		else if (this._timeBetweenDashes > 0f)
		{
			this._state = MoonBossActive.STATE.WAIT;
		}
		else
		{
			this._deltaTime = 0f;
			this._state = MoonBossActive.STATE.PREPARE_DASH;
		}
		this._deltaTime = 0f;
	}

	// Token: 0x06004770 RID: 18288 RVA: 0x00139698 File Offset: 0x00137898
	private void PrepareDashState()
	{
		this._state = MoonBossActive.STATE.DASHING;
	}

	// Token: 0x06004771 RID: 18289 RVA: 0x001396A4 File Offset: 0x001378A4
	private void WaitState()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeBetweenDashes)
		{
			this._deltaTime = 0f;
			this._state = MoonBossActive.STATE.PREPARE_DASH;
		}
	}

	// Token: 0x04003741 RID: 14145
	private const float kOffsetBoneHand = 0.78f;

	// Token: 0x04003742 RID: 14146
	private const float kTimePutWeapon = 0.5f;

	// Token: 0x04003743 RID: 14147
	private const float kFactorLerp = 6.25f;

	// Token: 0x04003744 RID: 14148
	private const float kTimeToThrowSword = 1f;

	// Token: 0x04003745 RID: 14149
	private const float kNormalSpeed = 1f;

	// Token: 0x04003746 RID: 14150
	private const float kTimeAnimationAttack = 5.6f;

	// Token: 0x04003747 RID: 14151
	private const float kHitTime = 2f;

	// Token: 0x04003748 RID: 14152
	private const float kHeightSword = 20f;

	// Token: 0x04003749 RID: 14153
	private const float kTimeInitAnimationStick = 0.5f;

	// Token: 0x0400374A RID: 14154
	private const float kMaxDistanceContinueDragon = 5f;

	// Token: 0x0400374B RID: 14155
	private const float kLookAtCenter = 1.2f;

	// Token: 0x0400374C RID: 14156
	private const float kMaxDegreesRotation = 45f;

	// Token: 0x0400374D RID: 14157
	public GameObject Weapon;

	// Token: 0x0400374E RID: 14158
	public GameObject BoneHead;

	// Token: 0x0400374F RID: 14159
	public GameObject BoneHand;

	// Token: 0x04003750 RID: 14160
	private bool _forceCleanAction;

	// Token: 0x04003751 RID: 14161
	private float _timeDash;

	// Token: 0x04003752 RID: 14162
	private int _numberDashes = 1;

	// Token: 0x04003753 RID: 14163
	private float _timeBetweenDashes = 1f;

	// Token: 0x04003754 RID: 14164
	private float _delayDash;

	// Token: 0x04003755 RID: 14165
	private float _deltaTime;

	// Token: 0x04003756 RID: 14166
	private int _currentDashes;

	// Token: 0x04003757 RID: 14167
	private MoonBossActive.STATE _state;

	// Token: 0x04003758 RID: 14168
	private Action _changeStateToPassiveCallback;

	// Token: 0x04003759 RID: 14169
	private Rigidbody _rigidBody;

	// Token: 0x0400375A RID: 14170
	private Quaternion _initRotation = Quaternion.identity;

	// Token: 0x0400375B RID: 14171
	private Quaternion _startRotation = Quaternion.identity;

	// Token: 0x0400375C RID: 14172
	private Collider _weaponCollider;

	// Token: 0x0400375D RID: 14173
	private bool _firstSet = true;

	// Token: 0x02000985 RID: 2437
	private enum STATE
	{
		// Token: 0x0400375F RID: 14175
		NONE,
		// Token: 0x04003760 RID: 14176
		HIT,
		// Token: 0x04003761 RID: 14177
		DELAY,
		// Token: 0x04003762 RID: 14178
		PUT_ARM,
		// Token: 0x04003763 RID: 14179
		PREPARE_DASH,
		// Token: 0x04003764 RID: 14180
		DASHING,
		// Token: 0x04003765 RID: 14181
		FINISH_DASH,
		// Token: 0x04003766 RID: 14182
		CHECK_BOOLEAN_DASH,
		// Token: 0x04003767 RID: 14183
		WAIT,
		// Token: 0x04003768 RID: 14184
		LOOK_AT,
		// Token: 0x04003769 RID: 14185
		THROW_SWORD
	}
}
