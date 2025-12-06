using System;
using UnityEngine;

// Token: 0x02000A3C RID: 2620
public class StateMachineReviveDragon : MonoBehaviour
{
	// Token: 0x06004D6F RID: 19823 RVA: 0x0015C160 File Offset: 0x0015A360
	public void SetCallbackPreparation(float time, Action callback)
	{
		this._callbackPreparation = callback;
		this._timePreparation = time;
	}

	// Token: 0x06004D70 RID: 19824 RVA: 0x0015C170 File Offset: 0x0015A370
	public void SetCallbackRespawn(float time, Action callback)
	{
		this._callbackRespawn = callback;
		this._timeBeforeRespawn = time;
	}

	// Token: 0x06004D71 RID: 19825 RVA: 0x0015C180 File Offset: 0x0015A380
	public void SetCallbackPosition(float time, Action callback)
	{
		this._callbackReposition = callback;
		this._timeBeforePosition = time;
	}

	// Token: 0x06004D72 RID: 19826 RVA: 0x0015C190 File Offset: 0x0015A390
	public void SetCallbackEnd(float time, Action callback)
	{
		this._callbackEnd = callback;
		this._timeBeforeEndAnimation = time;
	}

	// Token: 0x06004D73 RID: 19827 RVA: 0x0015C1A0 File Offset: 0x0015A3A0
	private void Update()
	{
		if (this._end)
		{
			return;
		}
		this.UpdateStates();
	}

	// Token: 0x06004D74 RID: 19828 RVA: 0x0015C1B4 File Offset: 0x0015A3B4
	private void UpdateStates()
	{
		switch (this._phaseRestart)
		{
		case StateMachineReviveDragon.StateRestart.PREPARATION:
			this.UpdatePreparation();
			break;
		case StateMachineReviveDragon.StateRestart.WAIT_BEFORE_RESPAWN:
			this.UpdateWaitRespawn();
			break;
		case StateMachineReviveDragon.StateRestart.WAIT_POSITION:
			this.UpdateWaitPosition();
			break;
		case StateMachineReviveDragon.StateRestart.END:
			this.UpdateWaitEnd();
			break;
		}
	}

	// Token: 0x06004D75 RID: 19829 RVA: 0x0015C210 File Offset: 0x0015A410
	private void UpdatePreparation()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timePreparation)
		{
			this._deltaTime = 0f;
			this._phaseRestart = StateMachineReviveDragon.StateRestart.WAIT_BEFORE_RESPAWN;
			if (this._callbackPreparation != null)
			{
				this._callbackPreparation();
			}
		}
	}

	// Token: 0x06004D76 RID: 19830 RVA: 0x0015C268 File Offset: 0x0015A468
	private void UpdateWaitRespawn()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeBeforeRespawn)
		{
			this._deltaTime = 0f;
			this._phaseRestart = StateMachineReviveDragon.StateRestart.WAIT_POSITION;
			if (this._callbackRespawn != null)
			{
				this._callbackRespawn();
			}
		}
	}

	// Token: 0x06004D77 RID: 19831 RVA: 0x0015C2C0 File Offset: 0x0015A4C0
	private void UpdateWaitPosition()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeBeforePosition)
		{
			this._deltaTime = 0f;
			this._phaseRestart = StateMachineReviveDragon.StateRestart.END;
			if (this._callbackReposition != null)
			{
				this._callbackReposition();
			}
		}
	}

	// Token: 0x06004D78 RID: 19832 RVA: 0x0015C318 File Offset: 0x0015A518
	private void UpdateWaitEnd()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeBeforeEndAnimation)
		{
			this._deltaTime = 0f;
			this._end = true;
			if (this._callbackEnd != null)
			{
				this._callbackEnd();
			}
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06004D79 RID: 19833 RVA: 0x0015C378 File Offset: 0x0015A578
	private void OnDisable()
	{
		this._end = true;
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x04003CB8 RID: 15544
	private float _timePreparation = 0.3f;

	// Token: 0x04003CB9 RID: 15545
	private float _timeBeforeRespawn = 0.3f;

	// Token: 0x04003CBA RID: 15546
	private float _timeBeforePosition = 0.3f;

	// Token: 0x04003CBB RID: 15547
	private float _timeBeforeEndAnimation = 0.3f;

	// Token: 0x04003CBC RID: 15548
	private float _deltaTime;

	// Token: 0x04003CBD RID: 15549
	private Action _callbackPreparation;

	// Token: 0x04003CBE RID: 15550
	private Action _callbackRespawn;

	// Token: 0x04003CBF RID: 15551
	private Action _callbackReposition;

	// Token: 0x04003CC0 RID: 15552
	private Action _callbackEnd;

	// Token: 0x04003CC1 RID: 15553
	private bool _end;

	// Token: 0x04003CC2 RID: 15554
	private StateMachineReviveDragon.StateRestart _phaseRestart;

	// Token: 0x02000A3D RID: 2621
	private enum StateRestart
	{
		// Token: 0x04003CC4 RID: 15556
		PREPARATION,
		// Token: 0x04003CC5 RID: 15557
		WAIT_BEFORE_RESPAWN,
		// Token: 0x04003CC6 RID: 15558
		WAIT_POSITION,
		// Token: 0x04003CC7 RID: 15559
		END
	}
}
