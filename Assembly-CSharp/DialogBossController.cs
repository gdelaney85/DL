using System;
using UnityEngine;

// Token: 0x0200090A RID: 2314
public class DialogBossController : MonoBehaviour
{
	// Token: 0x06004122 RID: 16674 RVA: 0x0011C530 File Offset: 0x0011A730
	protected void InitDialog(DialogsLevelBossesData dLBSD)
	{
		this._maxSteps = dLBSD.CountDialogsBoss;
		this._dialogRoot.ChangeScaleBoss(this.ScaleBoss * dLBSD.ScaleFactor, ResourcesFolderPathHelper.GetFullPath(dLBSD.NameBoss, ResourcesFolderPathHelper.ENEMY));
		this._dialogRoot.SetDialogBossController(this);
		this._dLBSD = dLBSD;
	}

	// Token: 0x06004123 RID: 16675 RVA: 0x0011C588 File Offset: 0x0011A788
	private void Start()
	{
		if (ServiceLocator.IsValid)
		{
			this._dialogRoot = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnDialogBossPrefab();
		}
		GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick(false);
		if (UserState.Instance.CurrentLevel == -1)
		{
			Debug.LogError("Level is not correct");
			GameController.instance.JoystickControllerRef.ActivateCurrentJoystick(false);
			this._endDialog = true;
			this.EndDialogCallback();
			UnityEngine.Object.Destroy(this._dialogRoot.gameObject);
			UnityEngine.Object.Destroy(this);
			return;
		}
		DialogsLevelBossesData dialogBossByLevel = GameData.Instance.GetDialogBossByLevel(UserState.Instance.CurrentLevel);
		if (dialogBossByLevel != null)
		{
			this.InitDialog(dialogBossByLevel);
		}
		else
		{
			Debug.LogError("Level is not correct");
			this._endDialog = true;
			this.EndDialogCallback();
			this._dialogRoot.EndDialog(null);
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06004124 RID: 16676 RVA: 0x0011C66C File Offset: 0x0011A86C
	protected virtual void InitFirstStep()
	{
		this._step++;
		this._deltaTime = 0f;
	}

	// Token: 0x06004125 RID: 16677 RVA: 0x0011C688 File Offset: 0x0011A888
	public void ForceChangeStep()
	{
		if (!this._endDialog)
		{
			this.UpdateStep();
		}
	}

	// Token: 0x06004126 RID: 16678 RVA: 0x0011C69C File Offset: 0x0011A89C
	public void CanStart()
	{
		this._canStart = true;
		this.InitFirstStep();
	}

	// Token: 0x06004127 RID: 16679 RVA: 0x0011C6AC File Offset: 0x0011A8AC
	public int GetStep()
	{
		return this._step;
	}

	// Token: 0x06004128 RID: 16680 RVA: 0x0011C6B4 File Offset: 0x0011A8B4
	protected virtual void UpdateStep()
	{
		this._deltaTime = 0f;
		if (this._step < this._maxSteps)
		{
			this._dialogRoot.ChangeStep(this._step);
		}
		this._step++;
		if (this._step == this._maxSteps + 1)
		{
			this._endDialog = true;
			this._dialogRoot.EndDialog(new Action(this.EndDialog));
		}
	}

	// Token: 0x06004129 RID: 16681 RVA: 0x0011C730 File Offset: 0x0011A930
	protected virtual void EndDialog()
	{
		GameController.instance.JoystickControllerRef.ActivateCurrentJoystick(false);
		this.EndDialogCallback();
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x0600412A RID: 16682 RVA: 0x0011C754 File Offset: 0x0011A954
	private void Update()
	{
		this.UpdateStepDialog();
	}

	// Token: 0x0600412B RID: 16683 RVA: 0x0011C75C File Offset: 0x0011A95C
	protected virtual void UpdateStepDialog()
	{
		if (this._endDialog || !this._canStart)
		{
			return;
		}
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > 3f)
		{
			this.UpdateStep();
		}
	}

	// Token: 0x040033FC RID: 13308
	protected const float kMaxTimeBetweenDialog = 3f;

	// Token: 0x040033FD RID: 13309
	public Action EndDialogCallback;

	// Token: 0x040033FE RID: 13310
	public Vector3 ScaleBoss = Vector3.zero;

	// Token: 0x040033FF RID: 13311
	protected float _deltaTime;

	// Token: 0x04003400 RID: 13312
	protected int _step;

	// Token: 0x04003401 RID: 13313
	protected int _maxSteps;

	// Token: 0x04003402 RID: 13314
	protected bool _endDialog;

	// Token: 0x04003403 RID: 13315
	protected bool _canStart;

	// Token: 0x04003404 RID: 13316
	protected DialogsLevelBossesData _dLBSD;

	// Token: 0x04003405 RID: 13317
	protected GUIDialogBoss _dialogRoot;

	// Token: 0x04003406 RID: 13318
	protected float _delayOffsetTime;
}
