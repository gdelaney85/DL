using System;
using System.Collections.Generic;

// Token: 0x02000D87 RID: 3463
public class TutorialStepRemoveComplementary : TutorialStep
{
	// Token: 0x06006845 RID: 26693 RVA: 0x001E88E8 File Offset: 0x001E6AE8
	public TutorialStepRemoveComplementary(TutorialStepData step) : base(step)
	{
		this._tutorialsToRemove = new List<int>();
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				this._tutorialsToRemove.Add(array[i].ToInt(0));
			}
		}
	}

	// Token: 0x06006846 RID: 26694 RVA: 0x001E8958 File Offset: 0x001E6B58
	public override void OnBegin()
	{
		this.OnEnd();
	}

	// Token: 0x06006847 RID: 26695 RVA: 0x001E8960 File Offset: 0x001E6B60
	private void RemoveComplementaryTutorials()
	{
		for (int i = 0; i < this._tutorialsToRemove.Count; i++)
		{
			TutorialManager.Instance.SkipTutorial(this._tutorialsToRemove[i]);
		}
	}

	// Token: 0x06006848 RID: 26696 RVA: 0x001E89A0 File Offset: 0x001E6BA0
	public override void OnEnd()
	{
		this.RemoveComplementaryTutorials();
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x04005995 RID: 22933
	private List<int> _tutorialsToRemove;
}
