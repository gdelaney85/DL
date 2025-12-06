using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A61 RID: 2657
public class DragonBookBottomSelector : MonoBehaviour
{
	// Token: 0x170008F0 RID: 2288
	// (get) Token: 0x06004E0F RID: 19983 RVA: 0x0015F0BC File Offset: 0x0015D2BC
	public bool CanPress
	{
		get
		{
			return this._canPress;
		}
	}

	// Token: 0x06004E10 RID: 19984 RVA: 0x0015F0C4 File Offset: 0x0015D2C4
	private void Awake()
	{
		this.scrollPanel = this.scroll.GetComponent<UIPanel>();
	}

	// Token: 0x06004E11 RID: 19985 RVA: 0x0015F0D8 File Offset: 0x0015D2D8
	private void FillScroll()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.RemoveAndClose), false);
		}
		this.DestroyListCells();
		this.cellPrefab.SetActive(false);
		bool flag = IGameController.IGCInstance != null;
		bool flag2 = UnityEngine.Object.FindObjectOfType<PopUpEffectPlay>() != null;
		bool flag3 = NodemapScenesController.Instance != null && NodemapScenesController.Instance.MultiplayerIsValid && NodemapScenesController.Instance.MultiPlayerRankingUI.isActiveAndEnabled;
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		UserState instance = UserState.Instance;
		List<DragonUserState> list;
		if (flag && levelById != null && levelById.DragonRequirements.IsSkillRequirement())
		{
			list = instance.GetOwnedDragonsBySpecialSkill(levelById);
		}
		else
		{
			list = new List<DragonUserState>(instance.GetDragonsOwned.Values);
		}
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.cellPrefab);
			gameObject.SetActive(true);
			DragonUserState dragonUserState = list[i];
			DragonBookCellController component = gameObject.GetComponent<DragonBookCellController>();
			component.name = "DragonBookCellController" + dragonUserState.Id.ToString();
			if (flag2)
			{
				int currentLevel = instance.CurrentLevel;
				LevelData levelById2 = GameData.Instance.GetLevelById(currentLevel);
				component.InitInPopupPlay(i, dragonUserState, this, levelById2.DragonRequirements);
			}
			else if (flag)
			{
				component.InitInGame(i, dragonUserState, this);
			}
			else if (flag3)
			{
				component.InitInTournamentController(i, dragonUserState, this);
			}
			else
			{
				component.Init(i, dragonUserState, dragonUserState.SelectedSkin, this);
			}
			if (dragonUserState.Id == instance.CurrentDragonID)
			{
				this.selectedCell = component;
			}
			this.listCells.Add(component);
		}
		if (!flag && !flag2)
		{
			GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.cellPrefab);
			gameObject.SetActive(true);
			DragonBookCellController component2 = gameObject.GetComponent<DragonBookCellController>();
			component2.Init(-1, null, 0, this);
			this.listCells.Add(component2);
		}
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			this.AddSupportPad();
		}
		this.grid.sorting = UIGrid.Sorting.None;
		this.grid.pivot = ((this.listCells.Count > 3) ? UIWidget.Pivot.Left : UIWidget.Pivot.Center);
		this.ResetScrollPosition();
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	// Token: 0x06004E12 RID: 19986 RVA: 0x0015F38C File Offset: 0x0015D58C
	private void AddSupportPad()
	{
		UICenterOnChild component = this.grid.GetComponent<UICenterOnChild>();
		if (this.listCells.Count < 4)
		{
			UnityEngine.Object.Destroy(component);
		}
		else if (!component)
		{
			this.grid.gameObject.AddComponent<UICenterOnChild>();
		}
		for (int i = 0; i < this.listCells.Count; i++)
		{
			if (i == 0)
			{
				string next = (this.listCells.Count <= 1) ? string.Empty : this.listCells[i + 1].Button.name;
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(this.listCells[i].Button, next, string.Empty, false, true);
			}
			else if (i == this.listCells.Count - 1)
			{
				string previous = (this.listCells.Count <= 1) ? string.Empty : this.listCells[i - 1].GetComponent<UIButton>().name;
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(this.listCells[i].Button, string.Empty, previous, false, false);
			}
			else
			{
				string name = this.listCells[i - 1].Button.name;
				string name2 = this.listCells[i + 1].Button.name;
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(this.listCells[i].Button, name2, name, false, false);
			}
		}
	}

	// Token: 0x06004E13 RID: 19987 RVA: 0x0015F530 File Offset: 0x0015D730
	private void FillSkinsScroll()
	{
		this.DestroyListCells();
		this.cellPrefab.SetActive(false);
		int dragonToUpgrade = SharedDataDragon.Instance.dragonToUpgrade;
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonToUpgrade);
		List<SkinsDragon> dragonSkinsByDragonIdInStoreAndOwned = GameData.Instance.GetDragonSkinsByDragonIdInStoreAndOwned(dragonToUpgrade);
		for (int i = 0; i < dragonSkinsByDragonIdInStoreAndOwned.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.cellPrefab);
			gameObject.SetActive(true);
			DragonBookCellController component = gameObject.GetComponent<DragonBookCellController>();
			component.name = "DragonBookCellController" + dragonSkinsByDragonIdInStoreAndOwned[i].SkinID.ToString();
			component.InitInSkinSelector(i, dragonOwnedById, dragonSkinsByDragonIdInStoreAndOwned[i].SkinID, this);
			if (dragonSkinsByDragonIdInStoreAndOwned[i].SkinID == UserState.Instance.GetCurrentSelectedSkin())
			{
				this.selectedCell = component;
			}
			this.listCells.Add(component);
		}
		this.grid.sorting = UIGrid.Sorting.None;
		this.grid.pivot = ((this.listCells.Count > 3) ? UIWidget.Pivot.Left : UIWidget.Pivot.Center);
		this.ResetScrollPosition();
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			this.AddSupportPad();
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	// Token: 0x06004E14 RID: 19988 RVA: 0x0015F690 File Offset: 0x0015D890
	private void FillBoostersScroll()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.RemoveAndClose), false);
		}
		foreach (DragonBookCellController dragonBookCellController in this.listCells)
		{
			NGUITools.Destroy(dragonBookCellController.gameObject);
		}
		this.listCells.Clear();
		this.cellPrefab.SetActive(false);
		List<ItemData> list = new List<ItemData>(GameData.Instance.GetItems());
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].ItemCategory == PowerUpCategory.PREMIUM && list[i].CanStore && (!GUIMain.Instance.LifeBoss.gameObject.activeInHierarchy || (GUIMain.Instance.LifeBoss.gameObject.activeInHierarchy && list[i].ItemType != PowerUpType.INVULNERABLE)))
			{
				GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.cellPrefab);
				gameObject.SetActive(true);
				DragonBookCellController component = gameObject.GetComponent<DragonBookCellController>();
				component.name = "DragonBookCellController" + list[i].Name;
				component.InitInGameBooster(i, list[i], this);
				this.listCells.Add(component);
			}
		}
		this.grid.sorting = UIGrid.Sorting.None;
		this.grid.pivot = ((this.listCells.Count > 3) ? UIWidget.Pivot.Left : UIWidget.Pivot.Center);
		this.ResetScrollPosition();
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	// Token: 0x06004E15 RID: 19989 RVA: 0x0015F884 File Offset: 0x0015DA84
	public void SetDragonSelected(int index)
	{
		this.selectedCell.UnselectDragon();
		this.selectedCell = this.listCells[index];
	}

	// Token: 0x06004E16 RID: 19990 RVA: 0x0015F8A4 File Offset: 0x0015DAA4
	public void Open(ZoomRotateObject zoom = null)
	{
		if (zoom != null)
		{
			this.zoomRotateObject = zoom;
			this.zoomRotateObject.LockCamera = true;
		}
		for (int i = 0; i < this.cameras.Count; i++)
		{
			this.cameras[i].SetActive(true);
		}
		if (GameController.instance == null)
		{
			UIController.Instance.LockCamera(true, false);
		}
		this.backgroundElement.SetActive(true);
		base.gameObject.SetActive(true);
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		this.bottomScroll.SetActive(true);
		this.FillScroll();
		this.scrollViewMove.Play(true);
		this._canPress = false;
		base.StartCoroutine(this.CanSelectDragon());
	}

	// Token: 0x06004E17 RID: 19991 RVA: 0x0015F970 File Offset: 0x0015DB70
	private IEnumerator CanSelectDragon()
	{
		yield return new WaitForSeconds(1f);
		this._canPress = true;
		yield break;
	}

	// Token: 0x06004E18 RID: 19992 RVA: 0x0015F98C File Offset: 0x0015DB8C
	public void OpenSkins(ZoomRotateObject zoom = null)
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.RemoveAndClose), false);
		}
		if (zoom != null)
		{
			this.zoomRotateObject = zoom;
			this.zoomRotateObject.LockCamera = true;
		}
		for (int i = 0; i < this.cameras.Count; i++)
		{
			this.cameras[i].SetActive(true);
		}
		this.backgroundElement.SetActive(true);
		base.gameObject.SetActive(true);
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		this.bottomScroll.SetActive(true);
		this.FillSkinsScroll();
		this.scrollViewMove.Play(true);
	}

	// Token: 0x06004E19 RID: 19993 RVA: 0x0015FA50 File Offset: 0x0015DC50
	public void OpenBoosters()
	{
		for (int i = 0; i < this.cameras.Count; i++)
		{
			this.cameras[i].SetActive(true);
		}
		this.backgroundElement.SetActive(true);
		base.gameObject.SetActive(true);
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		this.bottomScroll.SetActive(true);
		this.FillBoostersScroll();
		this.scrollViewMove.Play(true);
	}

	// Token: 0x06004E1A RID: 19994 RVA: 0x0015FACC File Offset: 0x0015DCCC
	public void RemoveAndClose()
	{
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			return;
		}
		this.closeCallback = null;
		this.Close();
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
	}

	// Token: 0x06004E1B RID: 19995 RVA: 0x0015FB14 File Offset: 0x0015DD14
	public void Close()
	{
		this.backgroundElement.SetActive(false);
		if (this.closeCallback != null)
		{
			this.closeCallback();
		}
		this.closeCallback = null;
		this.scrollViewMove.Play(false);
		this.scrollViewMove.SetOnFinished(new EventDelegate.Callback(this.Deactivate));
	}

	// Token: 0x06004E1C RID: 19996 RVA: 0x0015FB70 File Offset: 0x0015DD70
	private void Deactivate()
	{
		if (this.zoomRotateObject != null)
		{
			this.zoomRotateObject.LockCamera = false;
			this.zoomRotateObject = null;
		}
		for (int i = 0; i < this.cameras.Count; i++)
		{
			this.cameras[i].SetActive(false);
		}
		if (GameController.instance == null && UnityEngine.Object.FindObjectOfType<PopUpEffectPlay>() == null)
		{
			UIController.Instance.UnlockCamera(true);
		}
		base.gameObject.SetActive(false);
		this.bottomScroll.SetActive(false);
		this.scrollViewMove.RemoveOnFinished(new EventDelegate(new EventDelegate.Callback(this.Deactivate)));
		this.DestroyListCells();
		if (this.deactivateCallback != null)
		{
			this.deactivateCallback();
		}
		this.deactivateCallback = null;
	}

	// Token: 0x06004E1D RID: 19997 RVA: 0x0015FC54 File Offset: 0x0015DE54
	private void DestroyListCells()
	{
		for (int i = 0; i < this.listCells.Count; i++)
		{
			NGUITools.Destroy(this.listCells[i].gameObject);
		}
		this.listCells.Clear();
	}

	// Token: 0x06004E1E RID: 19998 RVA: 0x0015FCA0 File Offset: 0x0015DEA0
	private void ResetScrollPosition()
	{
		this.grid.Reposition();
		this.scroll.ResetPosition();
		if (this.grid.pivot == UIWidget.Pivot.Center)
		{
			Vector3 localPosition = this.scroll.transform.localPosition;
			localPosition.x = 0f;
			this.scroll.transform.localPosition = localPosition;
			Vector2 clipOffset = this.scrollPanel.clipOffset;
			clipOffset.x = 0f;
			this.scrollPanel.clipOffset = clipOffset;
		}
	}

	// Token: 0x04003D63 RID: 15715
	private const string DRAGON_BOOK_CELL_CONTROLLER_NAME_PREFIX = "DragonBookCellController";

	// Token: 0x04003D64 RID: 15716
	public TweenPosition scrollViewMove;

	// Token: 0x04003D65 RID: 15717
	public GameObject backgroundElement;

	// Token: 0x04003D66 RID: 15718
	public UIScrollView scroll;

	// Token: 0x04003D67 RID: 15719
	public UIGrid grid;

	// Token: 0x04003D68 RID: 15720
	public GameObject cellPrefab;

	// Token: 0x04003D69 RID: 15721
	public GameObject bottomScroll;

	// Token: 0x04003D6A RID: 15722
	public List<GameObject> cameras;

	// Token: 0x04003D6B RID: 15723
	public InitCommonUIElementsController icUIec;

	// Token: 0x04003D6C RID: 15724
	private bool _canPress = true;

	// Token: 0x04003D6D RID: 15725
	private List<DragonBookCellController> listCells = new List<DragonBookCellController>();

	// Token: 0x04003D6E RID: 15726
	private DragonBookCellController selectedCell;

	// Token: 0x04003D6F RID: 15727
	private UIPanel scrollPanel;

	// Token: 0x04003D70 RID: 15728
	private ZoomRotateObject zoomRotateObject;

	// Token: 0x04003D71 RID: 15729
	public Action closeCallback;

	// Token: 0x04003D72 RID: 15730
	public Action deactivateCallback;
}
