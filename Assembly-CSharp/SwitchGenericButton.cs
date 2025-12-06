using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B90 RID: 2960
public class SwitchGenericButton : MonoBehaviour
{
	// Token: 0x0600593B RID: 22843 RVA: 0x00195ED8 File Offset: 0x001940D8
	private void Start()
	{
		if (this.ground != null)
		{
			this._startPosition = this.ground.transform.position;
			this._endPosition = this._startPosition - Vector3.up * 0.075f;
			this.SwitchTrigger.CalbackEnter = new Action(this.PressButton);
			this.SwitchTrigger.CallbackRelease = new Action(this.ReleaseButton);
			Renderer component = this.ground.GetComponent<Renderer>();
			if (component != null && component.material != null)
			{
				this._renderMaterial = component.material;
			}
		}
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddSwitchButton(this);
		}
		if (this.TrapAction != null)
		{
			this.TrapAction.SetCallbackStateSwitch(new SwitchGenericButton.GetStateSwitchCallback(this.GetStateSwitch));
		}
	}

	// Token: 0x0600593C RID: 22844 RVA: 0x00195FD4 File Offset: 0x001941D4
	private void OnEnable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddSwitchButton(this);
		}
	}

	// Token: 0x0600593D RID: 22845 RVA: 0x00195FF0 File Offset: 0x001941F0
	private void OnDisable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveSwitchButton(this);
		}
	}

	// Token: 0x0600593E RID: 22846 RVA: 0x0019600C File Offset: 0x0019420C
	private void Update()
	{
		if (this._phase == SwitchGenericButton.PhaseSwitchMovement.DOWN && this.ground)
		{
			this._deltaTime += Time.deltaTime;
			this.ground.transform.position = Vector3.Lerp(this._startPosition, this._endPosition, this._deltaTime / 0.3f);
			if (this._deltaTime > 0.3f)
			{
				this._deltaTime = 0f;
				this._phase = SwitchGenericButton.PhaseSwitchMovement.NONE;
			}
		}
		else if (this._phase == SwitchGenericButton.PhaseSwitchMovement.UP && this.ground)
		{
			this._deltaTime += Time.deltaTime;
			this.ground.transform.position = Vector3.Lerp(this._endPosition, this._startPosition, this._deltaTime / 0.3f);
			if (this._deltaTime > 0.3f)
			{
				this._deltaTime = 0f;
				this._phase = SwitchGenericButton.PhaseSwitchMovement.NONE;
			}
		}
	}

	// Token: 0x0600593F RID: 22847 RVA: 0x00196118 File Offset: 0x00194318
	private STATE_SWITCH GetStateSwitch()
	{
		return this._stateSwitch;
	}

	// Token: 0x06005940 RID: 22848 RVA: 0x00196120 File Offset: 0x00194320
	private void PressButton()
	{
		MasterAudio.PlaySoundAndForget("GPEButtonSpikes", 1f, null, 0f, null);
		if (this._renderMaterial != null)
		{
			this._renderMaterial.mainTextureOffset = Vector2.right * 0.5f;
		}
		this._stateSwitch = STATE_SWITCH.ON;
		this.TrapAction.Execute(this._stateSwitch);
	}

	// Token: 0x06005941 RID: 22849 RVA: 0x00196190 File Offset: 0x00194390
	private void ReleaseButton()
	{
		if (this._renderMaterial != null)
		{
			this._renderMaterial.mainTextureOffset = Vector2.zero;
		}
		this._stateSwitch = STATE_SWITCH.OFF;
		this.TrapAction.Execute(this._stateSwitch);
	}

	// Token: 0x06005942 RID: 22850 RVA: 0x001961CC File Offset: 0x001943CC
	public void CheckEnemyInButton(GameObject enemy)
	{
		this.SwitchTrigger.CheckDeathEnemies(enemy);
	}

	// Token: 0x04004A9F RID: 19103
	private const float kMaxTimeMovement = 0.3f;

	// Token: 0x04004AA0 RID: 19104
	private const float kOffsetHeight = 0.075f;

	// Token: 0x04004AA1 RID: 19105
	private float _deltaTime;

	// Token: 0x04004AA2 RID: 19106
	public GameObject ground;

	// Token: 0x04004AA3 RID: 19107
	public SwitchGenericButtonTrigger SwitchTrigger;

	// Token: 0x04004AA4 RID: 19108
	public GenericTrapAction TrapAction;

	// Token: 0x04004AA5 RID: 19109
	private SwitchGenericButton.PhaseSwitchMovement _phase;

	// Token: 0x04004AA6 RID: 19110
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04004AA7 RID: 19111
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x04004AA8 RID: 19112
	private Material _renderMaterial;

	// Token: 0x04004AA9 RID: 19113
	private STATE_SWITCH _stateSwitch = STATE_SWITCH.OFF;

	// Token: 0x02000B91 RID: 2961
	private enum PhaseSwitchMovement
	{
		// Token: 0x04004AAB RID: 19115
		NONE,
		// Token: 0x04004AAC RID: 19116
		UP,
		// Token: 0x04004AAD RID: 19117
		DOWN
	}

	// Token: 0x02000E94 RID: 3732
	// (Invoke) Token: 0x0600700E RID: 28686
	public delegate STATE_SWITCH GetStateSwitchCallback();
}
