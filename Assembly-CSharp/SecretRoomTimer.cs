using System;
using UnityEngine;

// Token: 0x02000BE9 RID: 3049
public class SecretRoomTimer : MonoBehaviour
{
	// Token: 0x06005B9B RID: 23451 RVA: 0x001A0898 File Offset: 0x0019EA98
	private void Start()
	{
		GUIMain.Instance.EnableInfoHiddenRoom(true);
	}

	// Token: 0x06005B9C RID: 23452 RVA: 0x001A08A8 File Offset: 0x0019EAA8
	private float SwitchTime()
	{
		switch (this._phase)
		{
		case SecretRoomTimer.PhaseTimer.COUNTDOWN_START:
			return 0f;
		case SecretRoomTimer.PhaseTimer.COUNTDOWN_TO_FINISH:
			return this.TimeRoom;
		case SecretRoomTimer.PhaseTimer.FINISH:
			return 2f;
		default:
			return 0.5f;
		}
	}

	// Token: 0x06005B9D RID: 23453 RVA: 0x001A08EC File Offset: 0x0019EAEC
	private void Update()
	{
		if (this._phase == SecretRoomTimer.PhaseTimer.DONE)
		{
			return;
		}
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > this.SwitchTime())
		{
			this.ChangeState();
		}
		else
		{
			this.UpdateState();
		}
	}

	// Token: 0x06005B9E RID: 23454 RVA: 0x001A093C File Offset: 0x0019EB3C
	public void StopTimer()
	{
		GUIMain.Instance.EnableInfoHiddenRoom(false);
		GUIMain.Instance.EnableInfoCountDownHiddenRoom(false);
		GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f);
		UnityEngine.Object.DestroyImmediate(this);
	}

	// Token: 0x06005B9F RID: 23455 RVA: 0x001A096C File Offset: 0x0019EB6C
	private void ChangeState()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		switch (this._phase)
		{
		case SecretRoomTimer.PhaseTimer.COUNTDOWN_START:
			this._phase = SecretRoomTimer.PhaseTimer.COUNTDOWN_TO_FINISH;
			GUIMain.Instance.EnableInfoCountDownHiddenRoom(true);
			this._deltaTime = 0f;
			dragon.GetInputController().IgnoreInput = false;
			break;
		case SecretRoomTimer.PhaseTimer.COUNTDOWN_TO_FINISH:
		{
			this._phase = SecretRoomTimer.PhaseTimer.FINISH;
			this._deltaTime = 0f;
			GUIMain.Instance.EnableInfoHiddenRoom(true);
			GUIMain.Instance.EnableInfoCountDownHiddenRoom(false);
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_secret_room_finish_countdown", null);
			GUIMain.Instance.UpdateLabelInfoHiddenRoom(word);
			break;
		}
		case SecretRoomTimer.PhaseTimer.FINISH:
			this._phase = SecretRoomTimer.PhaseTimer.DONE;
			this._deltaTime = 0f;
			GUIMain.Instance.EnableInfoHiddenRoom(false);
			GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f);
			dragon.GetInputController().IgnoreInput = true;
			if (this.cT)
			{
				this.cT.FadeSprite();
			}
			else if (this.hRC)
			{
				this.hRC.ExitRoom();
			}
			break;
		}
	}

	// Token: 0x06005BA0 RID: 23456 RVA: 0x001A0A9C File Offset: 0x0019EC9C
	private void UpdateState()
	{
		switch (this._phase)
		{
		case SecretRoomTimer.PhaseTimer.COUNTDOWN_START:
			GUIMain.Instance.UpdateLabelInfoHiddenRoom(((int)(0f - this._deltaTime)).ToString());
			break;
		case SecretRoomTimer.PhaseTimer.COUNTDOWN_TO_FINISH:
			if (this._deltaTime > 1f)
			{
				GUIMain.Instance.EnableInfoHiddenRoom(false);
			}
			else
			{
				string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_race_countdown_go", null);
				GUIMain.Instance.UpdateLabelInfoHiddenRoom(word);
				GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f - this._deltaTime);
			}
			GUIMain.Instance.UpdateCountDownHiddenRoom(((int)Mathf.Min(10f, this.TimeRoom - this._deltaTime)).ToString());
			break;
		case SecretRoomTimer.PhaseTimer.FINISH:
			GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f - this._deltaTime / 2f);
			break;
		}
	}

	// Token: 0x04004C26 RID: 19494
	private const float kCountDownStart = 0f;

	// Token: 0x04004C27 RID: 19495
	private const float kCountEnd = 2f;

	// Token: 0x04004C28 RID: 19496
	public float TimeRoom = 12f;

	// Token: 0x04004C29 RID: 19497
	private float _deltaTime;

	// Token: 0x04004C2A RID: 19498
	public CameraTeleport cT;

	// Token: 0x04004C2B RID: 19499
	public HiddenRoomController hRC;

	// Token: 0x04004C2C RID: 19500
	private SecretRoomTimer.PhaseTimer _phase;

	// Token: 0x02000BEA RID: 3050
	private enum PhaseTimer
	{
		// Token: 0x04004C2E RID: 19502
		COUNTDOWN_START,
		// Token: 0x04004C2F RID: 19503
		COUNTDOWN_TO_FINISH,
		// Token: 0x04004C30 RID: 19504
		FINISH,
		// Token: 0x04004C31 RID: 19505
		DONE
	}
}
