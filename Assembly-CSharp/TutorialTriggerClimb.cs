using System;
using UnityEngine;

// Token: 0x02000DA8 RID: 3496
public class TutorialTriggerClimb : MonoBehaviour
{
	// Token: 0x060068FC RID: 26876 RVA: 0x001EBB54 File Offset: 0x001E9D54
	private void Start()
	{
	}

	// Token: 0x060068FD RID: 26877 RVA: 0x001EBB58 File Offset: 0x001E9D58
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter)
		{
			this._firstEnter = false;
			if (this.NeedChangeDragon())
			{
				if (this.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || this.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND)
				{
					TutorialClimbController tutorialClimbController = base.gameObject.AddComponent<TutorialClimbController>();
					tutorialClimbController.MaxHeight = this.MaxHeight;
					tutorialClimbController.invisibleWall = this.InvisibleWall;
					if (this.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH)
					{
						tutorialClimbController.jumpTracker = EventsIds.EventClimbTutorialJumpFirst;
						tutorialClimbController.climbTracker = EventsIds.EventClimbTutorialClimbFirst;
					}
					else
					{
						tutorialClimbController.jumpTracker = EventsIds.EventClimbTutorialJumpSecond;
						tutorialClimbController.climbTracker = EventsIds.EventClimbTutorialClimbSecond;
					}
				}
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
		}
	}

	// Token: 0x060068FE RID: 26878 RVA: 0x001EBC30 File Offset: 0x001E9E30
	private bool NeedChangeDragon()
	{
		return this.NeedChangeDragonToEarth() || this.NeedChangeDragonToFire();
	}

	// Token: 0x060068FF RID: 26879 RVA: 0x001EBC48 File Offset: 0x001E9E48
	private void DisableIgnoreInput()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = false;
	}

	// Token: 0x06006900 RID: 26880 RVA: 0x001EBC8C File Offset: 0x001E9E8C
	private bool NeedChangeDragonToEarth()
	{
		int num = 0;
		TutorialManager.Instance.skipTutorialChangeDragon = (((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num)) ? UserState.Instance.CurrentDragonID : num) == 1);
		bool flag = this.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || this.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND;
		return flag && TutorialManager.Instance.CheckIsLoadTutorials(true, this.TypeTutorial, new TutorialManager.CallBackEndTutorial(this.DisableIgnoreInput));
	}

	// Token: 0x06006901 RID: 26881 RVA: 0x001EBD10 File Offset: 0x001E9F10
	private bool NeedChangeDragonToFire()
	{
		int num = 0;
		bool flag = this.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE || this.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE_SECOND;
		return flag && ((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num)) ? UserState.Instance.CurrentDragonID : num) != 0 && TutorialManager.Instance.CheckIsLoadTutorials(true, this.TypeTutorial, new TutorialManager.CallBackEndTutorial(this.DisableIgnoreInput));
	}

	// Token: 0x040059AA RID: 22954
	public GameObject MaxHeight;

	// Token: 0x040059AB RID: 22955
	public TutorialManager.Tutorials TypeTutorial = TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH;

	// Token: 0x040059AC RID: 22956
	public Collider InvisibleWall;

	// Token: 0x040059AD RID: 22957
	private bool _firstEnter = true;
}
