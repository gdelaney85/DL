using System;
using UnityEngine;

// Token: 0x02000C5F RID: 3167
public class DeleteBlocked : MonoBehaviour
{
	// Token: 0x06005ECE RID: 24270 RVA: 0x001B48A0 File Offset: 0x001B2AA0
	private void Update()
	{
		if (!this._startCallback)
		{
			TutorialController instance = TutorialController.instance;
			if (instance)
			{
				GUITutorial tutorialScreen = instance.GetTutorialScreen();
				if (tutorialScreen && tutorialScreen.TutorialText.gameObject.activeSelf)
				{
					this._startCallback = true;
					tutorialScreen.OnDissapear += this.OnDisappear;
				}
			}
		}
		if (!this.enemy && !this._destroy)
		{
			TutorialController.instance.TutorialEventComplete();
			this._destroy = true;
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06005ECF RID: 24271 RVA: 0x001B4940 File Offset: 0x001B2B40
	private bool OnDisappear()
	{
		if (!this._disableTutorial)
		{
			float num = Vector3.SqrMagnitude(GameController.instance.PlayerControllerProxyRef.GetDragon().transform.position - this.enemy.transform.position);
			if (num < GameData.Instance.GetGlobalsEnemyByKey("distance_sqrt_delete_enemy", 100f))
			{
				this._disableTutorial = true;
				return true;
			}
		}
		return false;
	}

	// Token: 0x04004F83 RID: 20355
	public GameObject enemy;

	// Token: 0x04004F84 RID: 20356
	private bool _destroy;

	// Token: 0x04004F85 RID: 20357
	private bool _disableTutorial;

	// Token: 0x04004F86 RID: 20358
	private bool _startCallback;
}
