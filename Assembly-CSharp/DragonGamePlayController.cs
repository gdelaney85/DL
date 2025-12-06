using System;
using System.Collections;
using UnityEngine;

// Token: 0x020009BA RID: 2490
public class DragonGamePlayController : MonoBehaviour
{
	// Token: 0x170008B5 RID: 2229
	// (get) Token: 0x06004934 RID: 18740 RVA: 0x00144044 File Offset: 0x00142244
	// (set) Token: 0x06004935 RID: 18741 RVA: 0x0014404C File Offset: 0x0014224C
	public bool ForceJumpApply
	{
		get
		{
			return this._forceJumpApply;
		}
		set
		{
			this._forceJumpApply = value;
		}
	}

	// Token: 0x170008B6 RID: 2230
	// (get) Token: 0x06004936 RID: 18742 RVA: 0x00144058 File Offset: 0x00142258
	public bool ApplyThirdJump
	{
		get
		{
			return this._applyThirdJump;
		}
	}

	// Token: 0x170008B7 RID: 2231
	// (get) Token: 0x06004937 RID: 18743 RVA: 0x00144060 File Offset: 0x00142260
	// (set) Token: 0x06004938 RID: 18744 RVA: 0x00144068 File Offset: 0x00142268
	public Vector3 DesiredMovementGamePlay
	{
		get
		{
			return this._desiredDirectionGamePlay;
		}
		set
		{
			this._desiredDirectionGamePlay = value;
		}
	}

	// Token: 0x06004939 RID: 18745 RVA: 0x00144074 File Offset: 0x00142274
	private void Awake()
	{
		this._dragonCharacterController = base.GetComponent<DragonCharacterController>();
	}

	// Token: 0x0600493A RID: 18746 RVA: 0x00144084 File Offset: 0x00142284
	private void Start()
	{
		this._applyThirdJump = false;
		this._desiredDirectionGamePlay = Vector3.zero;
	}

	// Token: 0x0600493B RID: 18747 RVA: 0x00144098 File Offset: 0x00142298
	private void Update()
	{
		if (this.IgnoreJumpUntilFallingDownFlag && this._dragonCharacterController.DragonMovementController.GetMovementVector().y <= 0.1f)
		{
			this.IgnoreJumpUntilFallingDownFlag = false;
			this._dragonCharacterController.GetInputController().IgnoreJump = false;
		}
	}

	// Token: 0x0600493C RID: 18748 RVA: 0x001440EC File Offset: 0x001422EC
	public void SpringJump(Vector3 force)
	{
		this.typeEffectGamePlay = DragonGamePlayController.TypeEffectGamePlay.Spring;
		this._dragonCharacterController.DragonMovementController.ImpactForce(1.75f * force);
		this._dragonCharacterController.DragonMovementController.ChangeElasticityJump(0.05f);
		this._dragonCharacterController.SetAnimatorTrigger("Jump");
		this._dragonCharacterController.DragonMovementController.ResetJumpCounterAir();
	}

	// Token: 0x0600493D RID: 18749 RVA: 0x00144154 File Offset: 0x00142354
	public void ElasticJump(float jumpForce)
	{
		this.typeEffectGamePlay = DragonGamePlayController.TypeEffectGamePlay.Spring;
		this._dragonCharacterController.DragonMovementController.ImpactForceHeight(jumpForce, false);
		this._dragonCharacterController.SetAnimatorTrigger("Jump");
		this._dragonCharacterController.DragonMovementController.ResetJumpCounterAir();
		this.IgnoreJumpUntilFallingDownFlag = true;
		this._dragonCharacterController.GetInputController().IgnoreJump = true;
	}

	// Token: 0x0600493E RID: 18750 RVA: 0x001441B4 File Offset: 0x001423B4
	public void ThrowCannon(Vector3 direction, float forceForward, float ElasticityCurve, float elasticity, float velocity, float gravityV)
	{
		this._dragonCharacterController.DragonMovementController.Apply2DMovementInDepth = false;
		this.typeEffectGamePlay = DragonGamePlayController.TypeEffectGamePlay.Cannon;
		Vector3 a = this._dragonCharacterController.DragonMovementController.ImpactForce(direction * forceForward);
		this.velocityDragon = velocity;
		this.gravity = gravityV;
		this._desiredDirectionGamePlay = a * elasticity;
		this._forceJumpApply = true;
		this._dragonCharacterController.DragonMovementController.ChangeElasticityJump(ElasticityCurve);
		this._dragonCharacterController.SetAnimatorTrigger("Jump");
		this._dragonCharacterController.DragonMovementController.ResetJumpCounterAir();
	}

	// Token: 0x0600493F RID: 18751 RVA: 0x00144248 File Offset: 0x00142448
	public void DisableForce()
	{
		this._forceJumpApply = false;
		this._desiredDirectionGamePlay = Vector3.zero;
	}

	// Token: 0x06004940 RID: 18752 RVA: 0x0014425C File Offset: 0x0014245C
	public void EnableThirdJump(bool enable)
	{
		this._applyThirdJump = enable;
	}

	// Token: 0x06004941 RID: 18753 RVA: 0x00144268 File Offset: 0x00142468
	public void EnableThirdJump(bool enable, float time)
	{
		if (enable)
		{
			base.StartCoroutine(this.OnEnableThirdJump(time));
		}
		else
		{
			this._applyThirdJump = enable;
		}
	}

	// Token: 0x06004942 RID: 18754 RVA: 0x00144298 File Offset: 0x00142498
	public void PauseParticleDust()
	{
		if (this._dustParticle)
		{
			this._dustParticle.GetComponent<ParticleSystem>().Stop();
			UnityEngine.Object.Destroy(this._dustParticle);
		}
	}

	// Token: 0x06004943 RID: 18755 RVA: 0x001442C8 File Offset: 0x001424C8
	private IEnumerator OnEnableThirdJump(float time)
	{
		this._applyThirdJump = true;
		yield return new WaitForSeconds(time);
		this._applyThirdJump = false;
		yield break;
	}

	// Token: 0x04003953 RID: 14675
	private const float kJumpSpeedMax = 1.75f;

	// Token: 0x04003954 RID: 14676
	private const float kMovementElasticityJump = 0.05f;

	// Token: 0x04003955 RID: 14677
	private DragonCharacterController _dragonCharacterController;

	// Token: 0x04003956 RID: 14678
	private bool _applyThirdJump;

	// Token: 0x04003957 RID: 14679
	private Vector3 _desiredDirectionGamePlay;

	// Token: 0x04003958 RID: 14680
	private GameObject _dustParticle;

	// Token: 0x04003959 RID: 14681
	private bool _forceJumpApply;

	// Token: 0x0400395A RID: 14682
	public bool IgnoreJumpUntilFallingDownFlag;

	// Token: 0x0400395B RID: 14683
	[HideInInspector]
	public float velocityDragon = 7f;

	// Token: 0x0400395C RID: 14684
	[HideInInspector]
	public float gravity = -16f;

	// Token: 0x0400395D RID: 14685
	[HideInInspector]
	public DragonGamePlayController.TypeEffectGamePlay typeEffectGamePlay;

	// Token: 0x020009BB RID: 2491
	public enum TypeEffectGamePlay
	{
		// Token: 0x0400395F RID: 14687
		Cannon,
		// Token: 0x04003960 RID: 14688
		Spring
	}
}
