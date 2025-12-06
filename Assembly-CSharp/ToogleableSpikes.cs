using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000CAA RID: 3242
public class ToogleableSpikes : GenericTrapAction
{
	// Token: 0x06006015 RID: 24597 RVA: 0x001BD95C File Offset: 0x001BBB5C
	private void Start()
	{
		this._startDefaultPosition = this.MeshRenderer.transform.localPosition;
		this._endDefaultPosition = this._startDefaultPosition;
		if (this.MeshCollidersParent != null)
		{
			this.MeshColliders = this.MeshCollidersParent.GetComponentsInChildren<BoxCollider>();
		}
		this.EnableCollider(false);
		if (this.MeshColliders != null)
		{
			for (int i = 0; i < this.MeshColliders.Length; i++)
			{
				BoxCollider boxCollider = this.MeshColliders[i];
				Spikes component = boxCollider.GetComponent<Spikes>();
				if (!component && !boxCollider.GetComponent<UnSafeZone>())
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("UnsafeZone")) as GameObject;
					gameObject.transform.SetParent(boxCollider.transform);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localPosition += Vector3.forward * 3f;
					gameObject.transform.localPosition += Vector3.right * 3f;
					gameObject.transform.localScale = Vector3.one * 10f;
				}
				if (component)
				{
					this._spikes.Add(component);
				}
				Rigidbody component2 = this.MeshColliders[i].GetComponent<Rigidbody>();
				if (component2 != null)
				{
					this._rigidbodies.Add(component2);
				}
			}
		}
	}

	// Token: 0x06006016 RID: 24598 RVA: 0x001BDAE0 File Offset: 0x001BBCE0
	private void CheckMoving()
	{
		if (this._moving)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= this._targetMaxTime)
			{
				this._moving = false;
				if (this._rigidbodies.Count > 0)
				{
					for (int i = 0; i < this._rigidbodies.Count; i++)
					{
						Vector3 b = base.transform.TransformDirection(this._endPosition);
						this._rigidbodies[i].MovePosition(base.transform.position + b);
					}
				}
				else
				{
					this.MeshRenderer.transform.localPosition = this._endPosition;
				}
				this.ChangeState();
			}
			else
			{
				if (this.CheckEnableCollider())
				{
					this.EnableCollider(true);
				}
				Vector3 vector = HelperEaseCurves.GetLerpEaseInOutElastic(this._startPosition, this._endPosition, this._deltaTime, this._targetMaxTime);
				if (this._rigidbodies.Count > 0)
				{
					for (int j = 0; j < this._rigidbodies.Count; j++)
					{
						vector = base.transform.TransformDirection(vector);
						this._rigidbodies[j].MovePosition(base.transform.position + vector);
					}
				}
				else
				{
					this.MeshRenderer.transform.localPosition = vector;
				}
			}
		}
	}

	// Token: 0x06006017 RID: 24599 RVA: 0x001BDC4C File Offset: 0x001BBE4C
	private bool CheckEnableCollider()
	{
		return this._deltaTime >= 0.5f * this._targetMaxTime && this.MeshColliders.Length > 0 && !this.MeshColliders[0].enabled && this._state == ToogleableSpikes.ToogleSpikesState.GOING_UP;
	}

	// Token: 0x06006018 RID: 24600 RVA: 0x001BDC9C File Offset: 0x001BBE9C
	private void Update()
	{
		this.CheckMoving();
	}

	// Token: 0x06006019 RID: 24601 RVA: 0x001BDCA4 File Offset: 0x001BBEA4
	private void MoveTo(float displacement, float newTime, ToogleableSpikes.ToogleSpikesState newState)
	{
		this._targetMaxTime = newTime;
		this._deltaTime = 0f;
		if (newState == ToogleableSpikes.ToogleSpikesState.DOWN)
		{
			this._startPosition = this.MeshRenderer.transform.localPosition;
			this._endPosition = this._startDefaultPosition;
		}
		else
		{
			this._startPosition = this._startDefaultPosition;
			this._endPosition = this._endDefaultPosition;
			this._endPosition.y = this._endPosition.y + displacement;
		}
		this._moving = true;
		this._newState = newState;
	}

	// Token: 0x0600601A RID: 24602 RVA: 0x001BDD2C File Offset: 0x001BBF2C
	private void ChangeState()
	{
		this._state = this._newState;
		this.CheckCorrectStateSpikes();
	}

	// Token: 0x0600601B RID: 24603 RVA: 0x001BDD40 File Offset: 0x001BBF40
	private void EnableCollider(bool enable)
	{
		if (this.MeshColliders != null)
		{
			for (int i = 0; i < this.MeshColliders.Length; i++)
			{
				this.MeshColliders[i].enabled = enable;
			}
		}
	}

	// Token: 0x0600601C RID: 24604 RVA: 0x001BDD80 File Offset: 0x001BBF80
	private void CheckCorrectStateSpikes()
	{
		bool flag = this.MeshColliders != null && this.MeshColliders.Length > 0 && this.MeshColliders[0].enabled;
		if (this._getSwitchState != null && this._getSwitchState() == STATE_SWITCH.OFF && flag)
		{
			this._pendingsStates = ToogleableSpikes.ToogleSpikesState.GOING_DOWN;
		}
		else if (this._getSwitchState != null && this._getSwitchState() == STATE_SWITCH.ON && !flag)
		{
			this._pendingsStates = ToogleableSpikes.ToogleSpikesState.GOING_UP;
		}
		if (this._pendingsStates != ToogleableSpikes.ToogleSpikesState.NONE)
		{
			this.CheckPendingState();
		}
	}

	// Token: 0x0600601D RID: 24605 RVA: 0x001BDE20 File Offset: 0x001BC020
	private void CheckPendingState()
	{
		switch (this._pendingsStates)
		{
		case ToogleableSpikes.ToogleSpikesState.GOING_UP:
			this.GoUp();
			break;
		case ToogleableSpikes.ToogleSpikesState.GOING_DOWN:
			this.GoDown();
			break;
		}
		this._pendingsStates = ToogleableSpikes.ToogleSpikesState.NONE;
	}

	// Token: 0x0600601E RID: 24606 RVA: 0x001BDE6C File Offset: 0x001BC06C
	private void DisableDamageSpike()
	{
		for (int i = 0; i < this._spikes.Count; i++)
		{
			this._spikes[i].DisableCollider();
		}
	}

	// Token: 0x0600601F RID: 24607 RVA: 0x001BDEA8 File Offset: 0x001BC0A8
	private void GoDown()
	{
		this.EnableCollider(false);
		this._state = ToogleableSpikes.ToogleSpikesState.GOING_DOWN;
		this._displacementDown = -(this.MeshRenderer.transform.localPosition.y - this._startDefaultPosition.y);
		this.MoveTo(this._displacementDown, 0.3f, ToogleableSpikes.ToogleSpikesState.DOWN);
	}

	// Token: 0x06006020 RID: 24608 RVA: 0x001BDF00 File Offset: 0x001BC100
	private void GoUp()
	{
		MasterAudio.PlaySound3DAtVector3AndForget("GPElementGroundSpikes", base.transform.position, 1f, null, 0f, null);
		this._state = ToogleableSpikes.ToogleSpikesState.GOING_UP;
		this.MoveTo(this.Displacement, 0.3f, ToogleableSpikes.ToogleSpikesState.UP);
	}

	// Token: 0x06006021 RID: 24609 RVA: 0x001BDF50 File Offset: 0x001BC150
	public override void Execute(STATE_SWITCH stateSwitch)
	{
		if (this._state == ToogleableSpikes.ToogleSpikesState.DOWN && stateSwitch == STATE_SWITCH.ON)
		{
			this.GoUp();
		}
		else if (this._state == ToogleableSpikes.ToogleSpikesState.UP && stateSwitch == STATE_SWITCH.OFF)
		{
			this.GoDown();
		}
		base.Execute(stateSwitch);
	}

	// Token: 0x0400513F RID: 20799
	private const float kSizeTriggerUnsafe = 3f;

	// Token: 0x04005140 RID: 20800
	private const float kScaleTrigger = 10f;

	// Token: 0x04005141 RID: 20801
	private const float kTimeToAppearCollider = 0.5f;

	// Token: 0x04005142 RID: 20802
	private const float kTimeTranOn = 0.3f;

	// Token: 0x04005143 RID: 20803
	private const float kTimeTranOff = 0.3f;

	// Token: 0x04005144 RID: 20804
	public GameObject MeshCollidersParent;

	// Token: 0x04005145 RID: 20805
	public GameObject MeshRenderer;

	// Token: 0x04005146 RID: 20806
	public float Displacement = 3f;

	// Token: 0x04005147 RID: 20807
	private float _displacementDown;

	// Token: 0x04005148 RID: 20808
	private ToogleableSpikes.ToogleSpikesState _state = ToogleableSpikes.ToogleSpikesState.DOWN;

	// Token: 0x04005149 RID: 20809
	private ToogleableSpikes.ToogleSpikesState _newState = ToogleableSpikes.ToogleSpikesState.DOWN;

	// Token: 0x0400514A RID: 20810
	private ToogleableSpikes.ToogleSpikesState _pendingsStates;

	// Token: 0x0400514B RID: 20811
	private BoxCollider[] MeshColliders;

	// Token: 0x0400514C RID: 20812
	private float _deltaTime;

	// Token: 0x0400514D RID: 20813
	private bool _moving;

	// Token: 0x0400514E RID: 20814
	private float _targetMaxTime;

	// Token: 0x0400514F RID: 20815
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04005150 RID: 20816
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x04005151 RID: 20817
	private Vector3 _startDefaultPosition = Vector3.zero;

	// Token: 0x04005152 RID: 20818
	private Vector3 _endDefaultPosition = Vector3.zero;

	// Token: 0x04005153 RID: 20819
	private List<Rigidbody> _rigidbodies = new List<Rigidbody>();

	// Token: 0x04005154 RID: 20820
	private List<Spikes> _spikes = new List<Spikes>();

	// Token: 0x02000CAB RID: 3243
	public enum ToogleSpikesState
	{
		// Token: 0x04005156 RID: 20822
		NONE,
		// Token: 0x04005157 RID: 20823
		GOING_UP,
		// Token: 0x04005158 RID: 20824
		UP,
		// Token: 0x04005159 RID: 20825
		GOING_DOWN,
		// Token: 0x0400515A RID: 20826
		DOWN
	}
}
