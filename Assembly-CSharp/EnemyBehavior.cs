using System;
using UnityEngine;

// Token: 0x0200097D RID: 2429
public class EnemyBehavior : MonoBehaviour
{
	// Token: 0x06004718 RID: 18200 RVA: 0x00138628 File Offset: 0x00136828
	public virtual void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		this._player = player;
		this._behaviorController = behaviorController;
		this._baseEnemy = base.GetComponent<IEnemy>();
	}

	// Token: 0x06004719 RID: 18201 RVA: 0x00138644 File Offset: 0x00136844
	public virtual Vector3 GetFrameMovement()
	{
		return this._movement;
	}

	// Token: 0x0600471A RID: 18202 RVA: 0x0013864C File Offset: 0x0013684C
	public virtual bool CanAttack()
	{
		return !this._player.GetDragon().GetInputController().IgnoreInput;
	}

	// Token: 0x0600471B RID: 18203 RVA: 0x00138674 File Offset: 0x00136874
	public virtual Vector3 GetFrameOrientation()
	{
		return this._movement;
	}

	// Token: 0x0600471C RID: 18204 RVA: 0x0013867C File Offset: 0x0013687C
	public virtual float GetSpeed()
	{
		return this._movement.magnitude;
	}

	// Token: 0x0600471D RID: 18205 RVA: 0x0013868C File Offset: 0x0013688C
	public virtual bool CanBeHit()
	{
		return true;
	}

	// Token: 0x0600471E RID: 18206 RVA: 0x00138690 File Offset: 0x00136890
	public virtual bool CanChangeState()
	{
		return true;
	}

	// Token: 0x0600471F RID: 18207 RVA: 0x00138694 File Offset: 0x00136894
	public virtual bool ShouldPlaySurpriseAnimation()
	{
		return true;
	}

	// Token: 0x06004720 RID: 18208 RVA: 0x00138698 File Offset: 0x00136898
	public virtual void TakesDamage(int damage)
	{
	}

	// Token: 0x06004721 RID: 18209 RVA: 0x0013869C File Offset: 0x0013689C
	public virtual void Death()
	{
	}

	// Token: 0x06004722 RID: 18210 RVA: 0x001386A0 File Offset: 0x001368A0
	public virtual float GetVerticalSpeed()
	{
		return 0f;
	}

	// Token: 0x06004723 RID: 18211 RVA: 0x001386A8 File Offset: 0x001368A8
	protected void PerformBaseExternalMotion()
	{
		Vector3 andResetExternalMovement = this._baseEnemy.GetAndResetExternalMovement();
		if (andResetExternalMovement != Vector3.zero)
		{
			base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + andResetExternalMovement);
		}
	}

	// Token: 0x06004724 RID: 18212 RVA: 0x001386F0 File Offset: 0x001368F0
	private bool GamePaused()
	{
		return TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) || IGameController.GameTimeScale == 0f;
	}

	// Token: 0x06004725 RID: 18213 RVA: 0x00138714 File Offset: 0x00136914
	protected bool CanMove()
	{
		return !this._baseEnemy.IsDead() && (!GameController.instance || (GameController.instance && GameController.instance.LevelStarted)) && !this.GamePaused() && this._baseEnemy.CanAffectWater;
	}

	// Token: 0x04003713 RID: 14099
	public bool CanFall;

	// Token: 0x04003714 RID: 14100
	[HideInInspector]
	public bool IsEnemyAngry;

	// Token: 0x04003715 RID: 14101
	protected BehaviorController _behaviorController;

	// Token: 0x04003716 RID: 14102
	protected IEnemy _baseEnemy;

	// Token: 0x04003717 RID: 14103
	protected ProxyPlayer _player;

	// Token: 0x04003718 RID: 14104
	protected Vector3 _movement;
}
