using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B8C RID: 2956
public class SwitchButton : MonoBehaviour
{
	// Token: 0x06005932 RID: 22834 RVA: 0x00195C0C File Offset: 0x00193E0C
	private void Start()
	{
		this.ground = base.transform.GetChild(0).GetComponent<Collider>();
		this._startPosition = base.transform.GetChild(0).transform.position;
		this._endPosition = this._startPosition - Vector3.up * 0.075f;
	}

	// Token: 0x06005933 RID: 22835 RVA: 0x00195C6C File Offset: 0x00193E6C
	private void FixedUpdate()
	{
		if (this._phase == SwitchButton.PhaseSwitchMovement.DOWN)
		{
			this._deltaTime += Time.deltaTime;
			this.ground.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(this._startPosition, this._endPosition, this._deltaTime / 0.3f));
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<CharacterController>().Move(Vector3.down * Time.deltaTime);
			if (this._deltaTime > 0.3f)
			{
				this._deltaTime = 0f;
				this._phase = SwitchButton.PhaseSwitchMovement.NONE;
			}
		}
		else if (this._phase == SwitchButton.PhaseSwitchMovement.UP)
		{
			this._deltaTime += Time.deltaTime;
			this.ground.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(this._endPosition, this._startPosition, this._deltaTime / 0.3f));
			if (this._deltaTime > 0.3f)
			{
				this._deltaTime = 0f;
				this._phase = SwitchButton.PhaseSwitchMovement.NONE;
			}
		}
	}

	// Token: 0x06005934 RID: 22836 RVA: 0x00195D84 File Offset: 0x00193F84
	public void OnTriggerEnterButton(Collider other)
	{
		this._pressed = !this._pressed;
		if (this._pressed)
		{
			this.ground.GetComponent<Renderer>().material.mainTextureOffset = new Vector2(0.5f, 0f);
			EventDelegate.Execute(this.OnToggleDown);
		}
		else
		{
			this.ground.GetComponent<Renderer>().material.mainTextureOffset = Vector2.zero;
			EventDelegate.Execute(this.OnToggleUp);
		}
		this._phase = SwitchButton.PhaseSwitchMovement.DOWN;
	}

	// Token: 0x06005935 RID: 22837 RVA: 0x00195E0C File Offset: 0x0019400C
	public void OnTriggerExitButton(Collider other)
	{
		this._phase = SwitchButton.PhaseSwitchMovement.UP;
	}

	// Token: 0x04004A8D RID: 19085
	private const float kMaxTimeMovement = 0.3f;

	// Token: 0x04004A8E RID: 19086
	private const float kOffsetHeight = 0.075f;

	// Token: 0x04004A8F RID: 19087
	private float _deltaTime;

	// Token: 0x04004A90 RID: 19088
	private bool _pressed;

	// Token: 0x04004A91 RID: 19089
	private Collider ground;

	// Token: 0x04004A92 RID: 19090
	public List<EventDelegate> OnToggleDown;

	// Token: 0x04004A93 RID: 19091
	public List<EventDelegate> OnToggleUp;

	// Token: 0x04004A94 RID: 19092
	private SwitchButton.PhaseSwitchMovement _phase;

	// Token: 0x04004A95 RID: 19093
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04004A96 RID: 19094
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x02000B8D RID: 2957
	private enum PhaseSwitchMovement
	{
		// Token: 0x04004A98 RID: 19096
		NONE,
		// Token: 0x04004A99 RID: 19097
		UP,
		// Token: 0x04004A9A RID: 19098
		DOWN
	}
}
