using System;
using UnityEngine;

// Token: 0x02000D70 RID: 3440
public class TutorialInsideTriggerClimb : MonoBehaviour
{
	// Token: 0x0600678D RID: 26509 RVA: 0x001E5154 File Offset: 0x001E3354
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter)
		{
			this._firstEnter = false;
			if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
			{
				TutorialManager.Instance.DestroyScreenBlocked();
				TutorialClimbController tutorialClimbController = UnityEngine.Object.FindObjectOfType<TutorialClimbController>();
				tutorialClimbController.StartTutorial();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.forward = base.transform.forward;
			}
		}
	}

	// Token: 0x0400591E RID: 22814
	private bool _firstEnter = true;
}
