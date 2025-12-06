using System;

// Token: 0x02000D8B RID: 3467
public class TutorialStepTapButtonScrollView : TutorialStepTapButton
{
	// Token: 0x0600685A RID: 26714 RVA: 0x001E8D78 File Offset: 0x001E6F78
	public TutorialStepTapButtonScrollView(TutorialStepData step) : base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			this._levelToTriggered = array[0].ToInt(0);
			int num = array[1].ToInt(0);
			if (num == 0)
			{
				this._enableScrollView = TutorialStepTapButtonScrollView.StateScrollView.DISABLE;
			}
			else if (num == 1)
			{
				this._enableScrollView = TutorialStepTapButtonScrollView.StateScrollView.ENABLE;
			}
		}
	}

	// Token: 0x0600685B RID: 26715 RVA: 0x001E8DF0 File Offset: 0x001E6FF0
	public override void OnBegin()
	{
		base.OnBegin();
		if (this._enableScrollView == TutorialStepTapButtonScrollView.StateScrollView.DISABLE)
		{
			this._tutorialScreen.ChangesInContainer(this._stepData, false);
		}
	}

	// Token: 0x0600685C RID: 26716 RVA: 0x001E8E24 File Offset: 0x001E7024
	public override void OnEnd()
	{
		if (this._enableScrollView == TutorialStepTapButtonScrollView.StateScrollView.ENABLE)
		{
			this._tutorialScreen.ChangesInContainer(this._stepData, true);
		}
		base.OnEnd();
	}

	// Token: 0x04005999 RID: 22937
	private TutorialStepTapButtonScrollView.StateScrollView _enableScrollView;

	// Token: 0x02000D8C RID: 3468
	private enum StateScrollView
	{
		// Token: 0x0400599B RID: 22939
		NONE,
		// Token: 0x0400599C RID: 22940
		ENABLE,
		// Token: 0x0400599D RID: 22941
		DISABLE
	}
}
