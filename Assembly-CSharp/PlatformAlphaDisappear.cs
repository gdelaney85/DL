using System;
using UnityEngine;

// Token: 0x02000CC3 RID: 3267
public class PlatformAlphaDisappear : ActivationItem
{
	// Token: 0x06006096 RID: 24726 RVA: 0x001C0F54 File Offset: 0x001BF154
	private void Start()
	{
		this.TimeDissapearing += 0.1f;
		this._renderer = base.GetComponentInChildren<Renderer>();
		this._fadeOutTime = this.TimeDissapearing * 0.25f;
		this._blinkTime = (this.TimeDissapearing - this._fadeOutTime) / 8f;
		this.EnableCollider(false);
		this.state = PlatformAlphaDisappear.BlinkingPlatformState.DELAY;
		if (this.TimeInitialDelay == 0f)
		{
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.APPEARING;
		}
		this._color = this._renderer.material.GetColor("_TintColor");
		this._color.a = 0f;
		this._renderer.material.SetColor("_TintColor", this._color);
	}

	// Token: 0x06006097 RID: 24727 RVA: 0x001C1018 File Offset: 0x001BF218
	private void InitParameters(float maxTime, float endAlpha)
	{
		this._maxTime = maxTime;
		this._startAlpha = this._renderer.material.GetColor("_TintColor").a;
		this._endAlpha = endAlpha;
		this._deltaTime = 0f;
	}

	// Token: 0x06006098 RID: 24728 RVA: 0x001C1064 File Offset: 0x001BF264
	private void UpdateWaitingInitialDelay()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.TimeInitialDelay)
		{
			this._deltaTime = 0f;
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.APPEARING;
		}
	}

	// Token: 0x06006099 RID: 24729 RVA: 0x001C109C File Offset: 0x001BF29C
	private void UpdateWaitingTimeAppearing()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._maxTime)
		{
			this._deltaTime = 0f;
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.DISSAPEARING;
		}
	}

	// Token: 0x0600609A RID: 24730 RVA: 0x001C10D4 File Offset: 0x001BF2D4
	private void UpdateWaitingTimeDisappearing()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._maxTime)
		{
			this._deltaTime = 0f;
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.APPEARING;
		}
	}

	// Token: 0x0600609B RID: 24731 RVA: 0x001C110C File Offset: 0x001BF30C
	private void UpdateFade()
	{
		this._deltaTime += Time.deltaTime;
		this._color.a = Mathf.Lerp(this._startAlpha, this._endAlpha, HelperEaseCurves.GetLerpEaseIn(this._deltaTime, this._maxTime));
		this._renderer.material.SetColor("_TintColor", this._color);
		if (this._deltaTime >= this._maxTime)
		{
			this._deltaTime = 0f;
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.ON;
		}
	}

	// Token: 0x0600609C RID: 24732 RVA: 0x001C1198 File Offset: 0x001BF398
	private void UpdateChangeState(PlatformAlphaDisappear.BlinkingPlatformState newState, float maxTime)
	{
		this._deltaTime = 0f;
		this._maxTime = maxTime;
		this.state = newState;
	}

	// Token: 0x0600609D RID: 24733 RVA: 0x001C11B4 File Offset: 0x001BF3B4
	private void Update()
	{
		this.CheckPhasePlatform();
	}

	// Token: 0x0600609E RID: 24734 RVA: 0x001C11BC File Offset: 0x001BF3BC
	private void CheckPhasePlatform()
	{
		switch (this.state)
		{
		case PlatformAlphaDisappear.BlinkingPlatformState.DELAY:
			this.UpdateWaitingInitialDelay();
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.OFF:
			this.EnableCollider(false);
			this.UpdateChangeState(PlatformAlphaDisappear.BlinkingPlatformState.WAITING_DISAPPEAR, this.TimeOff);
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.APPEARING:
			this.AlphaPlatform(this.TimeAppearing, true);
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.ON:
			this.UpdateChangeState(PlatformAlphaDisappear.BlinkingPlatformState.WAITING_APPEAR, this.TimeOn);
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.DISSAPEARING:
			this.AlphaPlatform(this.TimeDissapearing, false);
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.WAITING_APPEAR:
			this.UpdateWaitingTimeAppearing();
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.WAITING_DISAPPEAR:
			this.UpdateWaitingTimeDisappearing();
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.BLINKING:
			this.UpdateBlinking();
			break;
		case PlatformAlphaDisappear.BlinkingPlatformState.FADE:
			this.UpdateFade();
			break;
		}
	}

	// Token: 0x0600609F RID: 24735 RVA: 0x001C1288 File Offset: 0x001BF488
	private void UpdateBlinking()
	{
		this._deltaTime += Time.deltaTime;
		this._color.a = Mathf.Lerp(this._startAlpha, this._endAlpha, HelperEaseCurves.GetLerpEaseIn(this._deltaTime, this._maxTime));
		this._renderer.material.SetColor("_TintColor", this._color);
		if (this._deltaTime >= this._maxTime)
		{
			this._deltaTime = 0f;
			this.CheckAlphaPlatform();
		}
	}

	// Token: 0x060060A0 RID: 24736 RVA: 0x001C1314 File Offset: 0x001BF514
	private void CheckAlphaPlatform()
	{
		this._step++;
		float endAlpha = 0f;
		bool flag = this._step < 9;
		if (this._step == 1)
		{
			endAlpha = 0.3f;
		}
		else if (this._step == 2)
		{
			endAlpha = 0.15f;
		}
		else if (this._step == 3)
		{
			endAlpha = 0.3f;
		}
		else if (this._step == 4)
		{
			endAlpha = 0.1f;
		}
		else if (this._step == 5)
		{
			endAlpha = 0.3f;
		}
		else if (this._step == 6)
		{
			endAlpha = 0.05f;
		}
		else if (this._step == 7)
		{
			endAlpha = 0.3f;
		}
		else if (this._step == 8)
		{
			endAlpha = 0f;
		}
		else if (this._step == 9)
		{
			this._step = 0;
			this._deltaTime = 0f;
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.OFF;
		}
		if (flag)
		{
			this.InitParameters(this._blinkTime, endAlpha);
		}
	}

	// Token: 0x060060A1 RID: 24737 RVA: 0x001C1434 File Offset: 0x001BF634
	private void AlphaPlatform(float newTime, bool show)
	{
		if (show)
		{
			this.EnableCollider(true);
			this.InitParameters(newTime, 0.8f);
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.FADE;
		}
		else
		{
			this.InitParameters(this._fadeOutTime, 0f);
			this.state = PlatformAlphaDisappear.BlinkingPlatformState.BLINKING;
		}
	}

	// Token: 0x060060A2 RID: 24738 RVA: 0x001C1474 File Offset: 0x001BF674
	private void EnableCollider(bool enable)
	{
		if (this.PlatformCollider != null)
		{
			this.PlatformCollider.enabled = enable;
		}
	}

	// Token: 0x060060A3 RID: 24739 RVA: 0x001C1494 File Offset: 0x001BF694
	public override bool IsSafe()
	{
		return this.state == PlatformAlphaDisappear.BlinkingPlatformState.APPEARING || this.state == PlatformAlphaDisappear.BlinkingPlatformState.ON;
	}

	// Token: 0x04005222 RID: 21026
	private const float kAlphaEndFirstTime = 0f;

	// Token: 0x04005223 RID: 21027
	private const float kAlphaStart = 0.8f;

	// Token: 0x04005224 RID: 21028
	private const float kAlphaEnd = 0f;

	// Token: 0x04005225 RID: 21029
	private const float kMaxTimeAlpha = 0.1f;

	// Token: 0x04005226 RID: 21030
	public BoxCollider PlatformCollider;

	// Token: 0x04005227 RID: 21031
	public Renderer _renderer;

	// Token: 0x04005228 RID: 21032
	public float TimeInitialDelay;

	// Token: 0x04005229 RID: 21033
	public float TimeOff = 3f;

	// Token: 0x0400522A RID: 21034
	public float TimeAppearing = 0.5f;

	// Token: 0x0400522B RID: 21035
	public float TimeOn = 1.5f;

	// Token: 0x0400522C RID: 21036
	public float TimeDissapearing = 0.5f;

	// Token: 0x0400522D RID: 21037
	private PlatformAlphaDisappear.BlinkingPlatformState state;

	// Token: 0x0400522E RID: 21038
	private Color _color = Color.white;

	// Token: 0x0400522F RID: 21039
	private float _fadeOutTime;

	// Token: 0x04005230 RID: 21040
	private float _blinkTime;

	// Token: 0x04005231 RID: 21041
	private float _deltaTime;

	// Token: 0x04005232 RID: 21042
	private float _maxTime;

	// Token: 0x04005233 RID: 21043
	private float _startAlpha;

	// Token: 0x04005234 RID: 21044
	private float _endAlpha;

	// Token: 0x04005235 RID: 21045
	private int _step;

	// Token: 0x02000CC4 RID: 3268
	public enum BlinkingPlatformState
	{
		// Token: 0x04005237 RID: 21047
		DELAY,
		// Token: 0x04005238 RID: 21048
		OFF,
		// Token: 0x04005239 RID: 21049
		APPEARING,
		// Token: 0x0400523A RID: 21050
		ON,
		// Token: 0x0400523B RID: 21051
		DISSAPEARING,
		// Token: 0x0400523C RID: 21052
		WAITING_APPEAR,
		// Token: 0x0400523D RID: 21053
		WAITING_DISAPPEAR,
		// Token: 0x0400523E RID: 21054
		BLINKING,
		// Token: 0x0400523F RID: 21055
		FADE
	}
}
