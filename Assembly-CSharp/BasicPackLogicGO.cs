using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000934 RID: 2356
public class BasicPackLogicGO : MonoBehaviour
{
	// Token: 0x060043AB RID: 17323 RVA: 0x00128168 File Offset: 0x00126368
	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		base.StartCoroutine(this.BasicPackLogic());
	}

	// Token: 0x060043AC RID: 17324 RVA: 0x00128184 File Offset: 0x00126384
	private IEnumerator BasicPackLogic()
	{
		Caching.CleanCache();
		PlayerPrefs.SetInt("SaveUserStateForItems", 0);
		ServiceLocator.Instance.AllowSync(true);
		UserState.ResetUserState();
		UserState.Instance.SaveState(true);
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
		ServiceLocator.Instance.RestartApp();
		while (!HttpConnectionManager.Instance.IsLoggedIn)
		{
			yield return null;
		}
		UserState.Instance.ForceCompleteLevel(GAMEMODE.EPISODE, "episode_1", 10, true);
		UserState.Instance.AdminGiveCoins();
		UserState.Instance.AdminGiveGems();
		UserState.Instance.AdminUnlockGameModes();
		UserState.Instance.AminUnlockEpisodes();
		TutorialManager.Instance.FinishTutorial();
		UserState.Instance.EndTutorial(0);
		UserState.Instance.EndTutorial(1);
		UserState.Instance.EndTutorial(2);
		UserState.Instance.EndTutorial(3);
		UserState.Instance.EndTutorial(4);
		UserState.Instance.EndTutorial(5);
		UserState.Instance.EndTutorial(6);
		UserState.Instance.EndTutorial(7);
		UserState.Instance.EndTutorial(9);
		UserState.Instance.EndTutorial(10);
		UserState.Instance.EndTutorial(11);
		UserState.Instance.EndTutorial(12);
		UserState.Instance.EndTutorial(13);
		UserState.Instance.AdminUnlockAllDragons();
		UserState.Instance.AdminBuyAllDragons();
		TutorialManager.SkipAllTutorials = true;
		UserState.Instance.SaveState(true);
		if (UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}
}
