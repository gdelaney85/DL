using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200092E RID: 2350
public class TutorialFireController : MonoBehaviour
{
	// Token: 0x0600437C RID: 17276 RVA: 0x001276DC File Offset: 0x001258DC
	private void Start()
	{
		if (UserState.Instance.CurrentLevel < UserState.Instance.MaxLevelReached)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600437D RID: 17277 RVA: 0x00127710 File Offset: 0x00125910
	public void StartTutorial()
	{
		if (!this._started)
		{
			ServiceLocator.Instance.LoadingManager.LoadLevelAdditive("GUITutorialFire");
			UnityEngine.Object.FindObjectOfType<JoystickController>().EnableArrowTutorialFire(true);
			this._started = true;
			GameController.instance.CurrentTutorial = TutorialType.ATTACK;
		}
	}

	// Token: 0x0600437E RID: 17278 RVA: 0x0012775C File Offset: 0x0012595C
	public void DragonFires()
	{
		UnityEngine.Object.FindObjectOfType<JoystickController>().FireButton.GetComponent<HighlightButton>().StopHighLight();
		base.StartCoroutine(this.RewardAndShowTutorialComplete(1f));
	}

	// Token: 0x0600437F RID: 17279 RVA: 0x00127790 File Offset: 0x00125990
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

	// Token: 0x0400354E RID: 13646
	private GUITutorialFire _guiTutorialFire;

	// Token: 0x0400354F RID: 13647
	private bool _started;
}
