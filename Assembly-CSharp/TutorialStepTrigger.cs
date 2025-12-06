using System;
using UnityEngine;

// Token: 0x02000DA5 RID: 3493
public class TutorialStepTrigger : MonoBehaviour
{
	// Token: 0x060068F0 RID: 26864 RVA: 0x001EB89C File Offset: 0x001E9A9C
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (this.TutorialToTrigger == TutorialManager.Tutorials.BOOSTER_STORAGE && TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.BOOSTER_STORAGE, new TutorialManager.CallBackEndTutorial(this.UnlockDragon)))
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x060068F1 RID: 26865 RVA: 0x001EB904 File Offset: 0x001E9B04
	private void UnlockDragon()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		if (TutorialManager.Instance.ExistTutorial(TutorialManager.Tutorials.BOOSTER_ATTACK))
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = true;
		}
	}

	// Token: 0x040059A9 RID: 22953
	public TutorialManager.Tutorials TutorialToTrigger = TutorialManager.Tutorials.BOOSTER_STORAGE;
}
