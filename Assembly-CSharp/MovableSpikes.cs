using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C7E RID: 3198
public class MovableSpikes : MonoBehaviour
{
	// Token: 0x06005F71 RID: 24433 RVA: 0x001B92EC File Offset: 0x001B74EC
	private void Start()
	{
		this._wfSU = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		this._wfSU.PauseStart();
		this._displacementDown = -(this._displacementWarning + this._displacementUp);
		this.EnableCollider(false);
		if (MultiplayerGameController.instance == null)
		{
			this.state = MovableSpikes.MovingSpikesState.DELAY;
		}
		if (this.MeshCollider != null)
		{
			Spikes component = this.MeshCollider.GetComponent<Spikes>();
			if (!component && !this.MeshCollider.GetComponent<UnSafeZone>())
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("UnsafeZone")) as GameObject;
				gameObject.transform.SetParent(base.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localPosition += Vector3.forward * 3f;
				gameObject.transform.localPosition += Vector3.right * 3f;
				gameObject.transform.localScale = Vector3.one * 10f;
			}
			else if (component)
			{
				this.MeshCollider.GetComponent<Spikes>();
			}
			this._rigidbody = this.MeshCollider.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x06005F72 RID: 24434 RVA: 0x001B944C File Offset: 0x001B764C
	private void CheckMoving()
	{
		if (this._moving)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= this._targetMaxTime)
			{
				this._moving = false;
				this.MeshRenderer.transform.localPosition = this._endPosition;
			}
			else
			{
				Vector3 vector = HelperEaseCurves.GetLerpEaseInOutElastic(this._startPosition, this._endPosition, this._deltaTime, this._targetMaxTime);
				if (this._rigidbody)
				{
					vector = base.transform.TransformDirection(vector);
					this._rigidbody.MovePosition(base.transform.position + vector);
				}
				else
				{
					this.MeshRenderer.transform.localPosition = vector;
				}
			}
		}
	}

	// Token: 0x06005F73 RID: 24435 RVA: 0x001B9518 File Offset: 0x001B7718
	private void Update()
	{
		if (!this._changeState && MultiplayerGameController.instance != null && IGameController.IGCInstance.LevelStarted)
		{
			this._changeState = true;
		}
		if (this._changeState)
		{
			this._changeState = false;
			switch (this.state)
			{
			case MovableSpikes.MovingSpikesState.DELAY:
				this.Pause(this.TimeInitialDelay, MovableSpikes.MovingSpikesState.GOING_UP_WARNING);
				break;
			case MovableSpikes.MovingSpikesState.GOING_UP_WARNING:
				this.MoveTo(this._displacementWarning, this.TimeTranWarning, MovableSpikes.MovingSpikesState.WARNING, this.AnimationTranWarning);
				break;
			case MovableSpikes.MovingSpikesState.WARNING:
				this.Pause(this.TimeWarning, MovableSpikes.MovingSpikesState.GOING_UP);
				break;
			case MovableSpikes.MovingSpikesState.GOING_UP:
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementGroundSpikes", base.transform.position, 1f, null, 0f, null);
				this.EnableCollider(true);
				this.MoveTo(this._displacementUp, this.TimeTranOn, MovableSpikes.MovingSpikesState.UP, this.AnimationTranOn);
				break;
			case MovableSpikes.MovingSpikesState.UP:
				this.Pause(this.TimeOn, MovableSpikes.MovingSpikesState.GOING_DOWN);
				break;
			case MovableSpikes.MovingSpikesState.GOING_DOWN:
				this.MoveTo(this._displacementDown, this.TimeTranOff, MovableSpikes.MovingSpikesState.DOWN, this.AnimationTranOff);
				this.EnableCollider(false);
				this.DisableDamageSpike();
				break;
			case MovableSpikes.MovingSpikesState.DOWN:
				this.Pause(this.TimeOff, MovableSpikes.MovingSpikesState.GOING_UP_WARNING);
				break;
			}
		}
		this.CheckMoving();
	}

	// Token: 0x06005F74 RID: 24436 RVA: 0x001B967C File Offset: 0x001B787C
	private void MoveTo(float displacement, float newTime, MovableSpikes.MovingSpikesState newState, iTween.EaseType ease = iTween.EaseType.linear)
	{
		this._targetMaxTime = newTime;
		this._deltaTime = 0f;
		this._startPosition = this.MeshRenderer.transform.localPosition;
		this._endPosition = this.MeshRenderer.transform.localPosition;
		this._moving = true;
		this._endPosition.y = this._endPosition.y + displacement;
		this._wfSU.Callback = delegate()
		{
			this.ChangeState(newState);
		};
		this._wfSU.MaxTime = newTime;
		this._wfSU.Restart();
	}

	// Token: 0x06005F75 RID: 24437 RVA: 0x001B9724 File Offset: 0x001B7924
	private void Pause(float time, MovableSpikes.MovingSpikesState newState)
	{
		this._wfSU.Callback = delegate()
		{
			this.ChangeState(newState);
		};
		this._wfSU.MaxTime = time;
		this._wfSU.Restart();
	}

	// Token: 0x06005F76 RID: 24438 RVA: 0x001B9774 File Offset: 0x001B7974
	private void ChangeState(MovableSpikes.MovingSpikesState newState)
	{
		this.state = newState;
		this._changeState = true;
	}

	// Token: 0x06005F77 RID: 24439 RVA: 0x001B9784 File Offset: 0x001B7984
	private void EnableCollider(bool enable)
	{
		this.MeshCollider.enabled = enable;
	}

	// Token: 0x06005F78 RID: 24440 RVA: 0x001B9794 File Offset: 0x001B7994
	private void DisableDamageSpike()
	{
		if (!this._spikes)
		{
			this._spikes = this.MeshCollider.GetComponent<Spikes>();
		}
		if (this._spikes)
		{
			this._spikes.DisableCollider();
		}
	}

	// Token: 0x04005042 RID: 20546
	private const float kSizeTriggerUnsafe = 3f;

	// Token: 0x04005043 RID: 20547
	private const float kScaleTrigger = 10f;

	// Token: 0x04005044 RID: 20548
	public BoxCollider MeshCollider;

	// Token: 0x04005045 RID: 20549
	public GameObject MeshRenderer;

	// Token: 0x04005046 RID: 20550
	public float TimeInitialDelay;

	// Token: 0x04005047 RID: 20551
	public float TimeTranWarning = 0.1f;

	// Token: 0x04005048 RID: 20552
	public float TimeWarning = 0.6f;

	// Token: 0x04005049 RID: 20553
	public float TimeTranOn = 0.3f;

	// Token: 0x0400504A RID: 20554
	public float TimeOn = 2f;

	// Token: 0x0400504B RID: 20555
	public float TimeTranOff = 1f;

	// Token: 0x0400504C RID: 20556
	public float TimeOff = 2f;

	// Token: 0x0400504D RID: 20557
	public iTween.EaseType AnimationTranWarning = iTween.EaseType.linear;

	// Token: 0x0400504E RID: 20558
	public iTween.EaseType AnimationTranOn = iTween.EaseType.linear;

	// Token: 0x0400504F RID: 20559
	public iTween.EaseType AnimationTranOff = iTween.EaseType.linear;

	// Token: 0x04005050 RID: 20560
	private bool _changeState = true;

	// Token: 0x04005051 RID: 20561
	public float _displacementWarning = 1f;

	// Token: 0x04005052 RID: 20562
	public float _displacementUp = 1.5f;

	// Token: 0x04005053 RID: 20563
	public float _displacementDown;

	// Token: 0x04005054 RID: 20564
	private MovableSpikes.MovingSpikesState state;

	// Token: 0x04005055 RID: 20565
	private WaitForSecondsUpdate _wfSU;

	// Token: 0x04005056 RID: 20566
	private float _deltaTime;

	// Token: 0x04005057 RID: 20567
	private bool _moving;

	// Token: 0x04005058 RID: 20568
	private float _targetMaxTime;

	// Token: 0x04005059 RID: 20569
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x0400505A RID: 20570
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x0400505B RID: 20571
	private Rigidbody _rigidbody;

	// Token: 0x0400505C RID: 20572
	private Spikes _spikes;

	// Token: 0x02000C7F RID: 3199
	public enum MovingSpikesState
	{
		// Token: 0x0400505E RID: 20574
		DELAY,
		// Token: 0x0400505F RID: 20575
		GOING_UP_WARNING,
		// Token: 0x04005060 RID: 20576
		WARNING,
		// Token: 0x04005061 RID: 20577
		GOING_UP,
		// Token: 0x04005062 RID: 20578
		UP,
		// Token: 0x04005063 RID: 20579
		GOING_DOWN,
		// Token: 0x04005064 RID: 20580
		DOWN
	}
}
