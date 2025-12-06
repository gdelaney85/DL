using System;
using UnityEngine;

// Token: 0x02000B80 RID: 2944
public class FireRing : DamageObject
{
	// Token: 0x17000AE1 RID: 2785
	// (get) Token: 0x060058EE RID: 22766 RVA: 0x00194094 File Offset: 0x00192294
	public FireRing.PhaseRing Phase
	{
		get
		{
			return this._phase;
		}
	}

	// Token: 0x060058EF RID: 22767 RVA: 0x0019409C File Offset: 0x0019229C
	public override void Start()
	{
		base.Start();
		this._dummyScale = base.transform.FindChild("DummyFireRing").gameObject;
		this._dummyScale.GetComponent<FireRingTrigger>().Damage = this.AttackPower;
		this._renderObject = this._dummyScale.transform.FindChild("PFX_FireRing_A_01").GetComponent<Renderer>();
		this.TimeIdle -= 1f;
		this._sphere = base.GetComponentInChildren<SphereCollider>();
		this._startRadius = this._sphere.radius;
		this._endRadius = this._startRadius * this.FactoryRing;
		this._localScaleStart = this._dummyScale.transform.localScale;
		this._localScaleEnd = this._localScaleStart * this.FactoryRing;
		this._localScaleEnd.y = this._localScaleStart.y;
		this._renderObject.GetComponent<ParticleSystem>().Stop();
		this._particleRing = base.transform.FindChild("PFX_FireRing_A_02").gameObject;
		this._particleRing.GetComponent<ParticleSystem>().Stop();
	}

	// Token: 0x060058F0 RID: 22768 RVA: 0x001941C0 File Offset: 0x001923C0
	private void CheckStateIdle()
	{
		if (this._deltaTime > this.TimeIdle)
		{
			this._deltaTime = 0f;
			this._phase = FireRing.PhaseRing.SHAKING;
			base.transform.GetComponent<Animator>().SetTrigger("Fire");
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.5f;
			waitForSecondsUpdate.Callback = delegate()
			{
				this._particleRing.GetComponent<ParticleSystem>().Play();
			};
		}
	}

	// Token: 0x060058F1 RID: 22769 RVA: 0x00194230 File Offset: 0x00192430
	private void CheckStateShaking()
	{
		if (this._deltaTime > 1f)
		{
			this._deltaTime = 0f;
			this._phase = FireRing.PhaseRing.THROWING;
			this._renderObject.GetComponent<ParticleSystem>().Play();
			this._sphere.enabled = true;
			this._sphere.radius = this._startRadius;
			this._sphere.transform.localScale = this._localScaleStart;
			this._particleRing.GetComponent<ParticleSystem>().Stop();
		}
	}

	// Token: 0x060058F2 RID: 22770 RVA: 0x001942B4 File Offset: 0x001924B4
	private void CheckStateThrowing()
	{
		if (this._deltaTime < this.TimeShockWave)
		{
			this._sphere.radius = Mathf.Lerp(this._startRadius, this._endRadius, this._deltaTime / this.TimeShockWave);
			this._dummyScale.transform.localScale = Vector3.Lerp(this._localScaleStart, this._localScaleEnd, this._deltaTime / this.TimeShockWave);
		}
		else
		{
			this._renderObject.GetComponent<ParticleSystem>().Stop();
			this._dummyScale.transform.localScale = this._localScaleStart;
			this._sphere.radius = this._startRadius;
			this._deltaTime = 0f;
			this._phase = FireRing.PhaseRing.IDLE;
		}
	}

	// Token: 0x060058F3 RID: 22771 RVA: 0x00194378 File Offset: 0x00192578
	private void CheckStateRing()
	{
		switch (this._phase)
		{
		case FireRing.PhaseRing.IDLE:
			this.CheckStateIdle();
			break;
		case FireRing.PhaseRing.SHAKING:
			this.CheckStateShaking();
			break;
		case FireRing.PhaseRing.THROWING:
			this.CheckStateThrowing();
			break;
		}
	}

	// Token: 0x060058F4 RID: 22772 RVA: 0x001943C8 File Offset: 0x001925C8
	private void Update()
	{
		this._deltaTime += Time.deltaTime;
		if (this._phase == FireRing.PhaseRing.DELAY)
		{
			if (this._deltaTime < this.Delay)
			{
				return;
			}
			this._phase = FireRing.PhaseRing.IDLE;
			this._deltaTime = 0f;
		}
		this.CheckStateRing();
	}

	// Token: 0x04004A17 RID: 18967
	private const float kTimeShaking = 1f;

	// Token: 0x04004A18 RID: 18968
	public float TimeIdle = 2f;

	// Token: 0x04004A19 RID: 18969
	public float Delay = 2f;

	// Token: 0x04004A1A RID: 18970
	public float FactoryRing = 4f;

	// Token: 0x04004A1B RID: 18971
	public float TimeShockWave = 3f;

	// Token: 0x04004A1C RID: 18972
	public float DamageZone = 1f;

	// Token: 0x04004A1D RID: 18973
	private Renderer _renderObject;

	// Token: 0x04004A1E RID: 18974
	private SphereCollider _sphere;

	// Token: 0x04004A1F RID: 18975
	private GameObject _dummyScale;

	// Token: 0x04004A20 RID: 18976
	private float _startRadius = 1.66f;

	// Token: 0x04004A21 RID: 18977
	private float _endRadius = 1.66f;

	// Token: 0x04004A22 RID: 18978
	private FireRing.PhaseRing _phase;

	// Token: 0x04004A23 RID: 18979
	private float _deltaTime;

	// Token: 0x04004A24 RID: 18980
	private Vector3 _localScaleStart = Vector3.one;

	// Token: 0x04004A25 RID: 18981
	private Vector3 _localScaleEnd = Vector3.one;

	// Token: 0x04004A26 RID: 18982
	private GameObject _particleRing;

	// Token: 0x02000B81 RID: 2945
	public enum PhaseRing
	{
		// Token: 0x04004A28 RID: 18984
		DELAY,
		// Token: 0x04004A29 RID: 18985
		IDLE,
		// Token: 0x04004A2A RID: 18986
		SHAKING,
		// Token: 0x04004A2B RID: 18987
		THROWING
	}
}
