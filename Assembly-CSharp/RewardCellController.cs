using System;
using UnityEngine;

// Token: 0x02000AC4 RID: 2756
public class RewardCellController : MonoBehaviour
{
	// Token: 0x06005176 RID: 20854 RVA: 0x00177314 File Offset: 0x00175514
	private void Start()
	{
		this.number.SetText("x" + PrototypeHelper.FormatValueWithPoints(this.reward.Value) + " " + GameResourcesManager.GetResourceLocalized(this.reward), false);
		string gachaPrefab = GameResourcesManager.GetGachaPrefab(this.reward.TypeResource, this.reward.Type);
		this._rewardObject = (UnityEngine.Object.Instantiate(Resources.Load(gachaPrefab)) as GameObject);
		this._rewardObject.transform.SetParent(this.dummy.transform);
		this._rewardObject.transform.localScale = Vector3.one * 160f;
		this._rewardObject.transform.localPosition = Vector3.zero;
		this._rewardObject.gameObject.SetActive(false);
		this._rewardObject.transform.ChangeLayerAndChildrens(base.gameObject.layer);
	}

	// Token: 0x06005177 RID: 20855 RVA: 0x00177404 File Offset: 0x00175604
	public void Init(float timeCoreo)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PFX_DiamondSplash_sutil"), this.dummy.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.ChangeLayerAndChildrens(this.dummy.gameObject.layer);
		gameObject.transform.localScale = Vector3.one * 0.5f;
		this._phase = RewardCellController.PhaseCoreo.WAIT_PARTICLE;
		this._startScale = base.transform.localScale;
		this._rewardObject.gameObject.SetActive(true);
		this.kTimeWaitParticle = timeCoreo * 0.01f;
		this.kTimeScalingUp = timeCoreo * 0.29f;
		this.kTimeWait = timeCoreo * 0.25f;
		this.kTimeScalingDownAndMovePosition = timeCoreo * 0.35f;
	}

	// Token: 0x06005178 RID: 20856 RVA: 0x001774D0 File Offset: 0x001756D0
	private void UpdateStateScalingUp()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > this.kTimeScalingUp)
		{
			this._deltaTime = 0f;
			this._phase = RewardCellController.PhaseCoreo.SCALING_DOWN;
			this._startScale = base.transform.localScale;
			base.GetComponent<TweenScale>().PlayForward();
		}
		else
		{
			if (this.GetAcceleration() < 2f)
			{
				this._accelerationRotation += Time.deltaTime * 2f;
			}
			float num = this._deltaTime / this.kTimeScalingUp;
			base.transform.localScale = Vector3.Lerp(this._startScale, Vector3.one * 2f, num * num * num);
			this._rewardObject.transform.Rotate(Vector3.up * Mathf.Min(this.GetAcceleration(), 2f) * 720f * Time.deltaTime);
		}
	}

	// Token: 0x06005179 RID: 20857 RVA: 0x001775D4 File Offset: 0x001757D4
	private void UpdateStateWaiting()
	{
		this._deltaTime += Time.deltaTime;
		if (this.GetAcceleration() < 2f)
		{
			this._accelerationRotation += Time.deltaTime * 2f;
		}
		this._rewardObject.transform.Rotate(Vector3.up * Mathf.Min(this.GetAcceleration(), 2f) * 720f * Time.deltaTime);
		if (this._deltaTime > this.kTimeWait)
		{
			this._deltaTime = 0f;
			this._phase = RewardCellController.PhaseCoreo.SCALING_DOWN_AND_MOVE_POSITION;
			this._localPosition = base.transform.localPosition;
			this._startScale = base.transform.localScale;
		}
	}

	// Token: 0x0600517A RID: 20858 RVA: 0x001776A0 File Offset: 0x001758A0
	private float GetAcceleration()
	{
		return this._accelerationRotation * this._accelerationRotation * this._accelerationRotation;
	}

	// Token: 0x0600517B RID: 20859 RVA: 0x001776B8 File Offset: 0x001758B8
	private void UpdateScalingDownAndMovePosition()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > this.kTimeScalingDownAndMovePosition)
		{
			this._deltaTime = 0f;
			this._phase = RewardCellController.PhaseCoreo.END;
		}
		else
		{
			float num = this._deltaTime / this.kTimeScalingDownAndMovePosition;
			base.transform.localPosition = Vector3.Lerp(this._localPosition, this.EndPosition, num * num * num);
			base.transform.localScale = Vector3.Lerp(this._startScale, Vector3.one, num * num * num);
		}
		if (this._deltaTime > this.kTimeScalingDownAndMovePosition * 0.5f)
		{
			this._accelerationRotation -= Time.deltaTime * 0.5f;
			this._rewardObject.transform.Rotate(Vector3.up * Mathf.Max(this.GetAcceleration(), 0.05f) * 720f * Time.deltaTime);
		}
		else
		{
			this._rewardObject.transform.Rotate(Vector3.up * Mathf.Min(this.GetAcceleration(), 2f) * 720f * Time.deltaTime);
		}
	}

	// Token: 0x0600517C RID: 20860 RVA: 0x00177800 File Offset: 0x00175A00
	private void UpdateRotationEndPosition()
	{
		this._accelerationRotation -= Time.deltaTime * 0.5f;
		this._rewardObject.transform.Rotate(Vector3.up * Mathf.Max(this.GetAcceleration(), 0.05f) * 720f * Time.deltaTime);
	}

	// Token: 0x0600517D RID: 20861 RVA: 0x00177864 File Offset: 0x00175A64
	private void UpdateWaitParticle()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > this.kTimeWaitParticle)
		{
			this._deltaTime = 0f;
			this._phase = RewardCellController.PhaseCoreo.SCALING_UP;
		}
	}

	// Token: 0x0600517E RID: 20862 RVA: 0x0017789C File Offset: 0x00175A9C
	private void UpdateStateScalingDown()
	{
		this._rewardObject.transform.Rotate(Vector3.up * Mathf.Min(this.GetAcceleration(), 2f) * 720f * Time.deltaTime);
	}

	// Token: 0x0600517F RID: 20863 RVA: 0x001778E8 File Offset: 0x00175AE8
	public void ChangeToMove()
	{
		this._deltaTime = 0f;
		this._phase = RewardCellController.PhaseCoreo.WAIT;
	}

	// Token: 0x06005180 RID: 20864 RVA: 0x001778FC File Offset: 0x00175AFC
	private void CheckStates()
	{
		switch (this._phase)
		{
		case RewardCellController.PhaseCoreo.WAIT_PARTICLE:
			this.UpdateWaitParticle();
			break;
		case RewardCellController.PhaseCoreo.SCALING_UP:
			this.UpdateStateScalingUp();
			break;
		case RewardCellController.PhaseCoreo.SCALING_DOWN:
			this.UpdateStateScalingDown();
			break;
		case RewardCellController.PhaseCoreo.WAIT:
			this.UpdateStateWaiting();
			break;
		case RewardCellController.PhaseCoreo.SCALING_DOWN_AND_MOVE_POSITION:
			this.UpdateScalingDownAndMovePosition();
			break;
		case RewardCellController.PhaseCoreo.END:
			this.UpdateRotationEndPosition();
			break;
		}
	}

	// Token: 0x06005181 RID: 20865 RVA: 0x00177978 File Offset: 0x00175B78
	private void Update()
	{
		this.CheckStates();
	}

	// Token: 0x040041E9 RID: 16873
	private const float kFactorWaitParticle = 0.01f;

	// Token: 0x040041EA RID: 16874
	private const float kFactorScalingUp = 0.29f;

	// Token: 0x040041EB RID: 16875
	private const float kFactorWait = 0.25f;

	// Token: 0x040041EC RID: 16876
	private const float kFactorMovement = 0.35f;

	// Token: 0x040041ED RID: 16877
	private const float kVelocityIncrement = 2f;

	// Token: 0x040041EE RID: 16878
	private const float kVelocityDecrement = 0.5f;

	// Token: 0x040041EF RID: 16879
	private const float kVelocityRotation = 720f;

	// Token: 0x040041F0 RID: 16880
	private const float kMaxAccelRotation = 2f;

	// Token: 0x040041F1 RID: 16881
	private const float kMinAccelRotation = 0.05f;

	// Token: 0x040041F2 RID: 16882
	private const float kScaleReward = 160f;

	// Token: 0x040041F3 RID: 16883
	private const float kFactorScaleStart = 2f;

	// Token: 0x040041F4 RID: 16884
	private const float kFactorScaleDown = 1.5f;

	// Token: 0x040041F5 RID: 16885
	private float kTimeWaitParticle = 0.5f;

	// Token: 0x040041F6 RID: 16886
	private float kTimeScalingUp = 0.5f;

	// Token: 0x040041F7 RID: 16887
	private float kTimeWait = 0.5f;

	// Token: 0x040041F8 RID: 16888
	private float kTimeScalingDownAndMovePosition = 0.5f;

	// Token: 0x040041F9 RID: 16889
	[HideInInspector]
	public ResourceData reward;

	// Token: 0x040041FA RID: 16890
	public UILabel number;

	// Token: 0x040041FB RID: 16891
	public UIWidget dummy;

	// Token: 0x040041FC RID: 16892
	[HideInInspector]
	public Vector3 EndPosition;

	// Token: 0x040041FD RID: 16893
	private GameObject _rewardObject;

	// Token: 0x040041FE RID: 16894
	private float _deltaTime;

	// Token: 0x040041FF RID: 16895
	private Vector3 _startScale = Vector3.zero;

	// Token: 0x04004200 RID: 16896
	private Vector3 _localPosition = Vector3.zero;

	// Token: 0x04004201 RID: 16897
	private float _accelerationRotation;

	// Token: 0x04004202 RID: 16898
	private RewardCellController.PhaseCoreo _phase;

	// Token: 0x02000AC5 RID: 2757
	private enum PhaseCoreo
	{
		// Token: 0x04004204 RID: 16900
		NONE,
		// Token: 0x04004205 RID: 16901
		WAIT_PARTICLE,
		// Token: 0x04004206 RID: 16902
		SCALING_UP,
		// Token: 0x04004207 RID: 16903
		SCALING_DOWN,
		// Token: 0x04004208 RID: 16904
		WAIT,
		// Token: 0x04004209 RID: 16905
		SCALING_DOWN_AND_MOVE_POSITION,
		// Token: 0x0400420A RID: 16906
		END
	}
}
