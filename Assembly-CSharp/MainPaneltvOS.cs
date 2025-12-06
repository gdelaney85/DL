using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200095E RID: 2398
public class MainPaneltvOS : MonoBehaviour
{
	// Token: 0x0600460A RID: 17930 RVA: 0x001319D0 File Offset: 0x0012FBD0
	private void Start()
	{
		this.scrollview.gameObject.SetActive(false);
		SharedDataDragon.Instance.adminControllertvOS = this;
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.ADMINPANEL, new Action(this.PressAdminPanel));
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x0600460B RID: 17931 RVA: 0x00131A20 File Offset: 0x0012FC20
	private void PressAdminPanel()
	{
		this._enabled = !this._enabled;
		this.EnableAdminPanel(this._enabled);
	}

	// Token: 0x0600460C RID: 17932 RVA: 0x00131A40 File Offset: 0x0012FC40
	public void ResetUserDevice()
	{
		HttpConnectionManager.Instance.AdminClearUser();
	}

	// Token: 0x0600460D RID: 17933 RVA: 0x00131A4C File Offset: 0x0012FC4C
	private void OnLevelWasLoaded(int level)
	{
		this.nameScene.SetText(SceneManager.GetActiveScene().name, false);
	}

	// Token: 0x0600460E RID: 17934 RVA: 0x00131A74 File Offset: 0x0012FC74
	private void EnableAdminPanel(bool enabled)
	{
		this.scrollview.gameObject.SetActive(enabled);
		if (enabled)
		{
			if (GameController.instance != null)
			{
				GameController.instance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = true;
			}
			ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kAdminPanel, true);
		}
		else
		{
			if (GameController.instance != null)
			{
				GameController.instance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = false;
			}
			ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		}
	}

	// Token: 0x0600460F RID: 17935 RVA: 0x00131B18 File Offset: 0x0012FD18
	public void ResetUser()
	{
		UserState.ResetUserState();
		UserState.Instance.SaveState(true);
	}

	// Token: 0x06004610 RID: 17936 RVA: 0x00131B2C File Offset: 0x0012FD2C
	public void SetProxy()
	{
		HttpConnectionManager.Instance.EnableProxy("http://192.168.117.92:8888");
	}

	// Token: 0x06004611 RID: 17937 RVA: 0x00131B40 File Offset: 0x0012FD40
	private void ProcessProxyKeyboard()
	{
		if (this._proxyKeyboard != null && this._proxyKeyboard.done)
		{
			string proxyAddress = string.Format("http://{0}:8888", this._proxyKeyboard.text);
			HttpConnectionManager.Instance.EnableProxy(proxyAddress);
			this._proxyKeyboard = null;
		}
	}

	// Token: 0x06004612 RID: 17938 RVA: 0x00131B94 File Offset: 0x0012FD94
	public void ClearProxy()
	{
		HttpConnectionManager.Instance.ClearProxy();
	}

	// Token: 0x06004613 RID: 17939 RVA: 0x00131BA0 File Offset: 0x0012FDA0
	public void CompleteEpisode1()
	{
		this.CompleteEpisode("1");
	}

	// Token: 0x06004614 RID: 17940 RVA: 0x00131BB0 File Offset: 0x0012FDB0
	public void CompleteEpisode2()
	{
		this.CompleteEpisode("2");
	}

	// Token: 0x06004615 RID: 17941 RVA: 0x00131BC0 File Offset: 0x0012FDC0
	public void CompleteEpisode3()
	{
		this.CompleteEpisode("3");
	}

	// Token: 0x06004616 RID: 17942 RVA: 0x00131BD0 File Offset: 0x0012FDD0
	public void CompleteEpisode4()
	{
		this.CompleteEpisode("4");
	}

	// Token: 0x06004617 RID: 17943 RVA: 0x00131BE0 File Offset: 0x0012FDE0
	public void CompleteEpisode5()
	{
		this.CompleteEpisode("5");
	}

	// Token: 0x06004618 RID: 17944 RVA: 0x00131BF0 File Offset: 0x0012FDF0
	public void CompleteEpisode6()
	{
		this.CompleteEpisode("6");
	}

	// Token: 0x06004619 RID: 17945 RVA: 0x00131C00 File Offset: 0x0012FE00
	public void CompleteEpisode7()
	{
		this.CompleteEpisode("7");
	}

	// Token: 0x0600461A RID: 17946 RVA: 0x00131C10 File Offset: 0x0012FE10
	private void CompleteEpisode(string id)
	{
		ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(GAMEMODE.EPISODE);
		if (containerLevel == null)
		{
			return;
		}
		Dictionary<int, LevelData> levels = containerLevel.GetLevels("episode_" + id);
		if (levels == null)
		{
			return;
		}
		foreach (KeyValuePair<int, LevelData> keyValuePair in levels)
		{
			this.CompleteLevel(keyValuePair.Key, "episode_" + id, GAMEMODE.EPISODE);
		}
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x0600461B RID: 17947 RVA: 0x00131CBC File Offset: 0x0012FEBC
	private void CompleteLevel(int id, string campaign, GAMEMODE mode)
	{
		if (UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		UserState.Instance.EndTutorial(5);
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.ForceCompleteLevel(mode, campaign, id, true);
		UIController.Instance.HideTopBlockScreen();
		UserState.Instance.SaveState(true);
	}

	// Token: 0x0600461C RID: 17948 RVA: 0x00131D28 File Offset: 0x0012FF28
	public void FillLives()
	{
		UserState.Instance.AdminGiveLives(UserState.Instance.MaxLivesToRegenerate);
	}

	// Token: 0x0600461D RID: 17949 RVA: 0x00131D40 File Offset: 0x0012FF40
	public void RemoveLives()
	{
		UserState.Instance.AdminRemoveLives();
	}

	// Token: 0x0600461E RID: 17950 RVA: 0x00131D4C File Offset: 0x0012FF4C
	public void FillCoins()
	{
		UserState.Instance.AdminGiveCoins();
	}

	// Token: 0x0600461F RID: 17951 RVA: 0x00131D58 File Offset: 0x0012FF58
	public void FillGems()
	{
		UserState.Instance.AdminGiveGems();
	}

	// Token: 0x06004620 RID: 17952 RVA: 0x00131D64 File Offset: 0x0012FF64
	public void AddSomeKeys()
	{
		UserState.Instance.AdminGiveKeys();
	}

	// Token: 0x06004621 RID: 17953 RVA: 0x00131D70 File Offset: 0x0012FF70
	public void RemoveKeys()
	{
		UserState.Instance.AminRemoveKeys();
	}

	// Token: 0x06004622 RID: 17954 RVA: 0x00131D7C File Offset: 0x0012FF7C
	public void AddBoosters()
	{
		UserState.Instance.AdminAddBoosters();
	}

	// Token: 0x06004623 RID: 17955 RVA: 0x00131D88 File Offset: 0x0012FF88
	public void ClearResources()
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearResources();
			UserState.Instance.ChangeDragon(0, true);
		}
	}

	// Token: 0x06004624 RID: 17956 RVA: 0x00131DBC File Offset: 0x0012FFBC
	public void CleanCache()
	{
		if (!Caching.CleanCache())
		{
			Debug.LogWarning("CleanCache failed.");
		}
	}

	// Token: 0x06004625 RID: 17957 RVA: 0x00131DD4 File Offset: 0x0012FFD4
	public void PassLevel()
	{
		if (UnityEngine.Object.FindObjectOfType<GUIMain>())
		{
			bool flag = UserState.Instance.LevelComplete(0, true, false, false, false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, null, 0, false);
			if (flag)
			{
				SharedDataDragon.Instance.HasMoveOn = true;
			}
			ServiceLocator.Instance.LoadInitScreen(false);
		}
	}

	// Token: 0x06004626 RID: 17958 RVA: 0x00131E2C File Offset: 0x0013002C
	public void LoseLevel()
	{
		if (GameController.instance != null)
		{
			LifePlayer component = GameController.instance.PlayerControllerProxyRef.GetDragon().GetComponent<LifePlayer>();
			if (component != null)
			{
				component.SetHP(0);
			}
		}
	}

	// Token: 0x06004627 RID: 17959 RVA: 0x00131E74 File Offset: 0x00130074
	public void PassLeveloGUI()
	{
		if (GameController.instance != null)
		{
			GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
			FinalCoin finalCoin = UnityEngine.Object.FindObjectOfType<FinalCoin>();
			if (finalCoin)
			{
				gameObject.transform.position = finalCoin.transform.position + Vector3.up * 10f - finalCoin.transform.forward * 4f;
				return;
			}
			TreasureReward treasureReward = UnityEngine.Object.FindObjectOfType<TreasureReward>();
			if (treasureReward)
			{
				gameObject.transform.position = treasureReward.transform.position + Vector3.up * 10f - treasureReward.transform.forward * 4f;
				return;
			}
			BlockedDragon blockedDragon = UnityEngine.Object.FindObjectOfType<BlockedDragon>();
			if (blockedDragon)
			{
				gameObject.transform.position = blockedDragon.transform.position + Vector3.up * 10f - blockedDragon.transform.forward * 4f;
				return;
			}
		}
	}

	// Token: 0x06004628 RID: 17960 RVA: 0x00131FA8 File Offset: 0x001301A8
	public void ClearDragons()
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearDragons();
			UserState.Instance.ChangeDragon(0, true);
		}
	}

	// Token: 0x06004629 RID: 17961 RVA: 0x00131FDC File Offset: 0x001301DC
	public void BuyAllDragons()
	{
		UserState.Instance.AdminBuyAllDragons();
	}

	// Token: 0x0600462A RID: 17962 RVA: 0x00131FE8 File Offset: 0x001301E8
	private void OnDestroy()
	{
		SharedDataDragon.Instance.adminControllertvOS = null;
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.ADMINPANEL, new Action(this.PressAdminPanel));
	}

	// Token: 0x040035FA RID: 13818
	private TouchScreenKeyboard _proxyKeyboard;

	// Token: 0x040035FB RID: 13819
	public UILabel nameScene;

	// Token: 0x040035FC RID: 13820
	public UIWidget scrollview;

	// Token: 0x040035FD RID: 13821
	private bool _enabled;
}
