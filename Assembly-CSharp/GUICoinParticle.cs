using System;
using UnityEngine;

// Token: 0x02000A72 RID: 2674
public class GUICoinParticle : MonoBehaviour
{
	// Token: 0x06004E87 RID: 20103 RVA: 0x00162720 File Offset: 0x00160920
	public GUICoinParticle Init(Camera uiCamera, float zoomFactor, Vector3 origin, Vector3 target)
	{
		this._2dCamera = uiCamera;
		this._origin = this._2dCamera.WorldToViewportPoint(origin);
		this._target = this._2dCamera.WorldToViewportPoint(target);
		this._zoomFactor = zoomFactor;
		return this;
	}

	// Token: 0x06004E88 RID: 20104 RVA: 0x00162764 File Offset: 0x00160964
	private void Update()
	{
		switch (this.state)
		{
		case GUICoinParticle.State.APPEAR:
			this.AppearBehaviour();
			break;
		case GUICoinParticle.State.IDLE:
			this.IdleBehaviour();
			break;
		case GUICoinParticle.State.MOVING:
			this.MovingBehaviour();
			break;
		}
	}

	// Token: 0x06004E89 RID: 20105 RVA: 0x001627BC File Offset: 0x001609BC
	private void Destroy()
	{
		base.gameObject.Destroy();
	}

	// Token: 0x06004E8A RID: 20106 RVA: 0x001627CC File Offset: 0x001609CC
	private void SetAppear()
	{
		this.state = GUICoinParticle.State.APPEAR;
		this.Sprite.enabled = true;
	}

	// Token: 0x06004E8B RID: 20107 RVA: 0x001627E4 File Offset: 0x001609E4
	private void SetMoving()
	{
		this.state = GUICoinParticle.State.MOVING;
		this._currentTime = 1f;
		float num = 1f * UnityEngine.Random.Range(0.6f, 1.4f);
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"islocal",
			false,
			"position",
			this._target,
			"time",
			num,
			"easetype",
			iTween.EaseType.easeInOutSine,
			"oncomplete",
			"Destroy"
		}));
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			Vector3.one * UnityEngine.Random.Range(0.8f, 1.2f),
			"time",
			num,
			"easetype",
			iTween.EaseType.easeInOutSine
		}));
	}

	// Token: 0x06004E8C RID: 20108 RVA: 0x001628F0 File Offset: 0x00160AF0
	private void AppearBehaviour()
	{
		this._currentTime = UnityEngine.Random.Range(0f, 0.3f);
		base.transform.position = this._2dCamera.ViewportToWorldPoint(new Vector3(this._origin.x + UnityEngine.Random.Range(-this._moveFactor / this._zoomFactor, this._moveFactor / this._zoomFactor), this._origin.y + UnityEngine.Random.Range(-this._moveFactor / this._zoomFactor, this._moveFactor / this._zoomFactor), 0f));
		this._target = this._2dCamera.ViewportToWorldPoint(this._target);
		Vector3 normalized = (this._target - base.transform.position).normalized;
		this._curve.x = -normalized.y;
		this._curve.y = normalized.x;
		this._curve *= UnityEngine.Random.Range(-1f, 1f);
		base.transform.localScale = Vector3.zero;
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			Vector3.one * UnityEngine.Random.Range(this._scaleFactor / this._zoomFactor * 0.8f, this._scaleFactor / this._zoomFactor * 1.2f),
			"time",
			UnityEngine.Random.Range(0f, 0.3f),
			"easetype",
			iTween.EaseType.easeInOutSine,
			"oncomplete",
			"SetMoving"
		}));
		this.state = GUICoinParticle.State.WAIT;
	}

	// Token: 0x06004E8D RID: 20109 RVA: 0x00162AB8 File Offset: 0x00160CB8
	private void IdleBehaviour()
	{
		this._currentTime -= Time.deltaTime;
		if (this._currentTime <= 0f)
		{
			this.SetAppear();
		}
	}

	// Token: 0x06004E8E RID: 20110 RVA: 0x00162AF0 File Offset: 0x00160CF0
	private void MovingBehaviour()
	{
	}

	// Token: 0x04003DFF RID: 15871
	private const float kAppearTime = 0.3f;

	// Token: 0x04003E00 RID: 15872
	private const float kIdleTime = 1f;

	// Token: 0x04003E01 RID: 15873
	private const float kMovingTime = 1f;

	// Token: 0x04003E02 RID: 15874
	private const float kScaleMin = 0.8f;

	// Token: 0x04003E03 RID: 15875
	private const float kScaleMax = 1.2f;

	// Token: 0x04003E04 RID: 15876
	private const float kTimeMin = 0f;

	// Token: 0x04003E05 RID: 15877
	private const float kTimeMax = 0.3f;

	// Token: 0x04003E06 RID: 15878
	private const float kMoveMin = 0.6f;

	// Token: 0x04003E07 RID: 15879
	private const float kMoveMax = 1.4f;

	// Token: 0x04003E08 RID: 15880
	private const float kBlendFactor = 0.95f;

	// Token: 0x04003E09 RID: 15881
	private GUICoinParticle.State state = GUICoinParticle.State.IDLE;

	// Token: 0x04003E0A RID: 15882
	private float _currentTime;

	// Token: 0x04003E0B RID: 15883
	private float _zoomFactor;

	// Token: 0x04003E0C RID: 15884
	private Vector3 _origin;

	// Token: 0x04003E0D RID: 15885
	private Vector3 _target;

	// Token: 0x04003E0E RID: 15886
	private Vector3 _curve;

	// Token: 0x04003E0F RID: 15887
	private Camera _2dCamera;

	// Token: 0x04003E10 RID: 15888
	public UI2DSprite Sprite;

	// Token: 0x04003E11 RID: 15889
	private float _moveFactor = 0.25f;

	// Token: 0x04003E12 RID: 15890
	private float _scaleFactor = 2f;

	// Token: 0x02000A73 RID: 2675
	private enum State
	{
		// Token: 0x04003E14 RID: 15892
		APPEAR,
		// Token: 0x04003E15 RID: 15893
		IDLE,
		// Token: 0x04003E16 RID: 15894
		MOVING,
		// Token: 0x04003E17 RID: 15895
		WAIT
	}
}
