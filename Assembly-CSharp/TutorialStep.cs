using System;

// Token: 0x02000D7E RID: 3454
public class TutorialStep
{
	// Token: 0x0600680F RID: 26639 RVA: 0x001E7E20 File Offset: 0x001E6020
	public TutorialStep(TutorialStepData stepData)
	{
		this._stepData = stepData;
	}

	// Token: 0x06006810 RID: 26640 RVA: 0x001E7E38 File Offset: 0x001E6038
	public TutorialStep.TypeButton GetTypeButton()
	{
		return this._typeButton;
	}

	// Token: 0x06006811 RID: 26641 RVA: 0x001E7E40 File Offset: 0x001E6040
	public virtual bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	// Token: 0x06006812 RID: 26642 RVA: 0x001E7E44 File Offset: 0x001E6044
	public virtual void OnBegin()
	{
	}

	// Token: 0x06006813 RID: 26643 RVA: 0x001E7E48 File Offset: 0x001E6048
	public virtual bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006814 RID: 26644 RVA: 0x001E7E4C File Offset: 0x001E604C
	public virtual void OnUpdate()
	{
	}

	// Token: 0x06006815 RID: 26645 RVA: 0x001E7E50 File Offset: 0x001E6050
	public virtual void OnEnd()
	{
	}

	// Token: 0x06006816 RID: 26646 RVA: 0x001E7E54 File Offset: 0x001E6054
	public virtual void OnThrowEvent()
	{
	}

	// Token: 0x06006817 RID: 26647 RVA: 0x001E7E58 File Offset: 0x001E6058
	public virtual void OnLevelCompleteEvent()
	{
	}

	// Token: 0x06006818 RID: 26648 RVA: 0x001E7E5C File Offset: 0x001E605C
	public virtual void OnLevelWasLoaded()
	{
	}

	// Token: 0x06006819 RID: 26649 RVA: 0x001E7E60 File Offset: 0x001E6060
	public virtual bool CanPressButton()
	{
		return true;
	}

	// Token: 0x0600681A RID: 26650 RVA: 0x001E7E64 File Offset: 0x001E6064
	public virtual bool CanThrowCallback()
	{
		return false;
	}

	// Token: 0x0600681B RID: 26651 RVA: 0x001E7E68 File Offset: 0x001E6068
	public virtual void SetCallback(TutorialManager.CallBackEndTutorial callback)
	{
		this._callbackEndTutorialEvent = (TutorialManager.CallBackEndTutorial)Delegate.Combine(this._callbackEndTutorialEvent, callback);
	}

	// Token: 0x0600681C RID: 26652 RVA: 0x001E7E84 File Offset: 0x001E6084
	public TutorialManager.Tutorials GetTypeTutorial()
	{
		return this._stepData.TypeTutorial;
	}

	// Token: 0x0600681D RID: 26653 RVA: 0x001E7E94 File Offset: 0x001E6094
	public bool isFinished()
	{
		return this._finished;
	}

	// Token: 0x0600681E RID: 26654 RVA: 0x001E7E9C File Offset: 0x001E609C
	protected void finish()
	{
		this._finished = true;
		if (!string.IsNullOrEmpty(this._stepData.FunnelId))
		{
			EventTrackerHelper.Funnel("GameEvent", this._stepData.FunnelId);
		}
	}

	// Token: 0x04005988 RID: 22920
	private bool _finished;

	// Token: 0x04005989 RID: 22921
	protected TutorialStepData _stepData;

	// Token: 0x0400598A RID: 22922
	protected TutorialManager.CallBackEndTutorial _callbackEndTutorialEvent;

	// Token: 0x0400598B RID: 22923
	protected TutorialScreen _tutorialScreen;

	// Token: 0x0400598C RID: 22924
	protected int _levelToTriggered = -1;

	// Token: 0x0400598D RID: 22925
	protected TutorialManager.TypeTutorial _typeTutorial;

	// Token: 0x0400598E RID: 22926
	protected TutorialStep.TypeButton _typeButton;

	// Token: 0x02000D7F RID: 3455
	public enum TypeButton
	{
		// Token: 0x04005990 RID: 22928
		DEFAULT,
		// Token: 0x04005991 RID: 22929
		BACK,
		// Token: 0x04005992 RID: 22930
		CHANGEDRAGON,
		// Token: 0x04005993 RID: 22931
		ATTACK
	}
}
