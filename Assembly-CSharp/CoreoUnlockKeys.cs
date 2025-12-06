using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A5D RID: 2653
public class CoreoUnlockKeys : MonoBehaviour
{
	// Token: 0x06004DFE RID: 19966 RVA: 0x0015EAAC File Offset: 0x0015CCAC
	private void Start()
	{
		UIController.Instance.ShowTopBlockScreen();
		if (base.transform.childCount > 0 && base.transform.GetComponentInChildren<RotateYScript>())
		{
			UnityEngine.Object.Destroy(base.transform.GetComponentInChildren<RotateYScript>());
		}
		this._startScale = this.key.transform.localScale;
	}

	// Token: 0x06004DFF RID: 19967 RVA: 0x0015EB10 File Offset: 0x0015CD10
	private float GetAcceleration()
	{
		return Mathf.Min(this._acceleration * this._acceleration * this._acceleration, 5f);
	}

	// Token: 0x06004E00 RID: 19968 RVA: 0x0015EB30 File Offset: 0x0015CD30
	private float GetAccelerationScale()
	{
		float num = this._time / 1.5f;
		return num * num * num;
	}

	// Token: 0x06004E01 RID: 19969 RVA: 0x0015EB50 File Offset: 0x0015CD50
	private void UpdateStateRotation()
	{
		this._time += Time.deltaTime;
		if (this._time > 1f)
		{
			this._phase = CoreoUnlockKeys.PhaseCoreo.SCALING_UP;
			this._time = 0f;
			this._startScale = this.key.transform.localScale;
		}
		this._acceleration += Time.deltaTime;
		this.key.transform.Rotate(360f * this.GetAcceleration() * Time.deltaTime * Vector3.up);
	}

	// Token: 0x06004E02 RID: 19970 RVA: 0x0015EBE8 File Offset: 0x0015CDE8
	private void UpdateStateScalingUp()
	{
		this._time += Time.deltaTime;
		if (this._time > 1.5f)
		{
			this._phase = CoreoUnlockKeys.PhaseCoreo.WAIT;
			this._time = 0f;
			this.key.transform.localScale = this._startScale * 2f;
		}
		else
		{
			this._acceleration += Time.deltaTime;
			this.key.transform.Rotate(360f * this.GetAcceleration() * Time.deltaTime * Vector3.up);
			this.key.transform.localScale = Vector3.Lerp(this._startScale, this._startScale * 2f, this.GetAccelerationScale());
		}
	}

	// Token: 0x06004E03 RID: 19971 RVA: 0x0015ECC0 File Offset: 0x0015CEC0
	private void UpdateWait()
	{
		if (this._time > 0.5f)
		{
			this._phase = CoreoUnlockKeys.PhaseCoreo.FLASH;
			this._time = 0f;
			this.key.gameObject.SetActive(false);
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PFX_NormalWellRaysExplode"), this.key.transform.position, Quaternion.identity) as GameObject;
			gameObject.transform.ChangeLayerAndChildrens(this.key.layer);
			this.ContainerDisappear.gameObject.SetActive(false);
			this.ContainerAppear.gameObject.SetActive(true);
			this.flare.Show(0.16f);
			MasterAudio.PlaySoundAndForget("EFGatchaPrize", 1f, null, 0f, null);
			TweenScale[] components = this.ContainerAppear.GetComponents<TweenScale>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].PlayForward();
			}
			if (this.CallbackEnd != null)
			{
				this.CallbackEnd();
			}
		}
		this._time += Time.deltaTime;
		this._acceleration += Time.deltaTime;
		this.key.transform.Rotate(360f * this.GetAcceleration() * Time.deltaTime * Vector3.up);
	}

	// Token: 0x06004E04 RID: 19972 RVA: 0x0015EE20 File Offset: 0x0015D020
	private void UpdateFlash()
	{
		this._time += Time.deltaTime;
		if (this._time > 0.5f)
		{
			this._time = 0f;
			this._phase = CoreoUnlockKeys.PhaseCoreo.APPEAR;
		}
	}

	// Token: 0x06004E05 RID: 19973 RVA: 0x0015EE64 File Offset: 0x0015D064
	private void UpdateAppear()
	{
		this._phase = CoreoUnlockKeys.PhaseCoreo.END;
		UnityEngine.Object.Destroy(this);
		UIController.Instance.UnLockBackButton();
		UIController.Instance.HideTopBlockScreen();
	}

	// Token: 0x06004E06 RID: 19974 RVA: 0x0015EE88 File Offset: 0x0015D088
	private void UpdateState()
	{
		switch (this._phase)
		{
		case CoreoUnlockKeys.PhaseCoreo.START_ROTATION:
			this.UpdateStateRotation();
			break;
		case CoreoUnlockKeys.PhaseCoreo.SCALING_UP:
			this.UpdateStateScalingUp();
			break;
		case CoreoUnlockKeys.PhaseCoreo.WAIT:
			this.UpdateWait();
			break;
		case CoreoUnlockKeys.PhaseCoreo.FLASH:
			this.UpdateFlash();
			break;
		case CoreoUnlockKeys.PhaseCoreo.APPEAR:
			this.UpdateAppear();
			break;
		}
	}

	// Token: 0x06004E07 RID: 19975 RVA: 0x0015EEF4 File Offset: 0x0015D0F4
	private void Update()
	{
		this.UpdateState();
	}

	// Token: 0x04003D45 RID: 15685
	private const float kTimeRotation = 1f;

	// Token: 0x04003D46 RID: 15686
	private const float kTimeScale = 1.5f;

	// Token: 0x04003D47 RID: 15687
	private const float kTimeWait = 0.5f;

	// Token: 0x04003D48 RID: 15688
	private const float kTimeFlash = 0.5f;

	// Token: 0x04003D49 RID: 15689
	private const float kTimeAppear = 0f;

	// Token: 0x04003D4A RID: 15690
	private const float kMaxVelocityRotation = 5f;

	// Token: 0x04003D4B RID: 15691
	private const float kTimeVelocity = 360f;

	// Token: 0x04003D4C RID: 15692
	public GameObject key;

	// Token: 0x04003D4D RID: 15693
	public GameObject ContainerAppear;

	// Token: 0x04003D4E RID: 15694
	public UILabel textRecommended;

	// Token: 0x04003D4F RID: 15695
	public GameObject ContainerDisappear;

	// Token: 0x04003D50 RID: 15696
	public UIFlare flare;

	// Token: 0x04003D51 RID: 15697
	public Action CallbackEnd;

	// Token: 0x04003D52 RID: 15698
	private Vector3 _startScale = Vector3.zero;

	// Token: 0x04003D53 RID: 15699
	private float _time;

	// Token: 0x04003D54 RID: 15700
	private float _acceleration;

	// Token: 0x04003D55 RID: 15701
	private CoreoUnlockKeys.PhaseCoreo _phase;

	// Token: 0x02000A5E RID: 2654
	private enum PhaseCoreo
	{
		// Token: 0x04003D57 RID: 15703
		START_ROTATION,
		// Token: 0x04003D58 RID: 15704
		SCALING_UP,
		// Token: 0x04003D59 RID: 15705
		WAIT,
		// Token: 0x04003D5A RID: 15706
		FLASH,
		// Token: 0x04003D5B RID: 15707
		APPEAR,
		// Token: 0x04003D5C RID: 15708
		END
	}
}
