using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000928 RID: 2344
public class TutorialAttackController : MonoBehaviour
{
	// Token: 0x06004344 RID: 17220 RVA: 0x001265D0 File Offset: 0x001247D0
	private void Start()
	{
		if (UserState.Instance.CurrentLevel < UserState.Instance.MaxLevelReached)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06004345 RID: 17221 RVA: 0x00126604 File Offset: 0x00124804
	public void StartTutorial()
	{
		if (!this._started)
		{
			ServiceLocator.Instance.LoadingManager.LoadLevelAdditive("GUITutorialFire");
			UnityEngine.Object.FindObjectOfType<JoystickController>().EnableArrowTutorialFire(true);
			this._started = true;
			EventTrackerHelper.Funnel("GameEvent", 1062);
			GameController.instance.CurrentTutorial = TutorialType.ATTACK;
		}
	}

	// Token: 0x06004346 RID: 17222 RVA: 0x0012665C File Offset: 0x0012485C
	public void DragonAttacks()
	{
		UnityEngine.Object.FindObjectOfType<JoystickController>().FireButton.GetComponent<HighlightButton>().StopHighLight();
		EventTrackerHelper.Funnel("GameEvent", 1063);
		base.StartCoroutine(this.RewardAndShowTutorialComplete(1f));
	}

	// Token: 0x06004347 RID: 17223 RVA: 0x001266A0 File Offset: 0x001248A0
	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		UnityEngine.Object.FindObjectOfType<JoystickController>().EnableArrowTutorialFire(false);
		this._guiTutorialFire = UnityEngine.Object.FindObjectOfType<GUITutorialFire>();
		this._guiTutorialFire.ShowRewardForStep(1);
		yield return new WaitForSeconds(seconds);
		GameController.instance.LevelStart();
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Destroy(this._guiTutorialFire.gameObject);
		yield break;
	}

	// Token: 0x04003529 RID: 13609
	private GUITutorialFire _guiTutorialFire;

	// Token: 0x0400352A RID: 13610
	private bool _started;
}
