using System;

// Token: 0x02000D9C RID: 3484
public class TutorialStepTapSkipParticle : TutorialStepTapSkip
{
	// Token: 0x060068C4 RID: 26820 RVA: 0x001EAE00 File Offset: 0x001E9000
	public TutorialStepTapSkipParticle(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x060068C5 RID: 26821 RVA: 0x001EAE0C File Offset: 0x001E900C
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.ReloadInfoScene(this._stepData, false, base.SwitchInfoMentor(), this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		this.GenerateParticle();
	}

	// Token: 0x060068C6 RID: 26822 RVA: 0x001EAE64 File Offset: 0x001E9064
	protected virtual ResourceData[] GetResources()
	{
		return null;
	}

	// Token: 0x060068C7 RID: 26823 RVA: 0x001EAE68 File Offset: 0x001E9068
	public void GenerateParticle()
	{
		ResourceData[] resources = this.GetResources();
		if (resources == null)
		{
			return;
		}
		for (int i = 0; i < resources.Length; i++)
		{
			if (resources[i].TypeResource == GameResourcesManager.ResourceType.GEMS)
			{
				UserState.Instance.AddGems(resources[i].Value, false, false, "Tutorial", string.Empty);
			}
			else if (resources[i].TypeResource == GameResourcesManager.ResourceType.GOLD)
			{
				UserState.Instance.AddCoins(resources[i].Value, false, false, "Tutorial", string.Empty);
			}
		}
		this._tutorialScreen.ShowParticlesResources(resources);
	}

	// Token: 0x060068C8 RID: 26824 RVA: 0x001EAF00 File Offset: 0x001E9100
	private bool TriggerByEvolve(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.EVOLVE;
	}

	// Token: 0x060068C9 RID: 26825 RVA: 0x001EAF08 File Offset: 0x001E9108
	private bool CanSkipTutorialEvolve()
	{
		return true;
	}

	// Token: 0x060068CA RID: 26826 RVA: 0x001EAF0C File Offset: 0x001E910C
	public override bool CanSkipTutorial()
	{
		return this.CanSkipTutorialEvolve();
	}

	// Token: 0x060068CB RID: 26827 RVA: 0x001EAF14 File Offset: 0x001E9114
	public override void OnThrowEvent()
	{
		this._tutorialScreen.StopCoroutineParticle();
		this.OnEnd();
	}

	// Token: 0x060068CC RID: 26828 RVA: 0x001EAF28 File Offset: 0x001E9128
	public override void OnEnd()
	{
		if (this._tutorialScreen)
		{
			this._tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen(true);
			ProxyPadController.Instance.PadNavigation.UnlockPress();
			ProxyPadController.Instance.PadNavigation.UnlockMovement();
		}
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
