using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D0D RID: 3341
public class PopUpEffectDragonsBook : ViewController
{
	// Token: 0x060062CE RID: 25294 RVA: 0x001CDE20 File Offset: 0x001CC020
	public static PopUpEffectDragonsBook Create()
	{
		GameObject original = Resources.Load("Popups/PopupDragonBook") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectDragonsBook component = gameObject.GetComponent<PopUpEffectDragonsBook>();
		component.Init();
		return component;
	}

	// Token: 0x060062CF RID: 25295 RVA: 0x001CDE54 File Offset: 0x001CC054
	public void CreateContainer(int i, int element)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load("ContainerChangeDragon")) as GameObject;
		gameObject.name = "ContainerChangeDragon" + i.ToString();
		DragonData dragonById = GameData.Instance.GetDragonById(i);
		bool isUsed = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(i));
		ContainerDragonBook component = gameObject.GetComponent<ContainerDragonBook>();
		if (component != null)
		{
			component.EventChangeDragon += this.HandleEventChangeDragon;
			component.EventTooltip += this.HandleEventTooltip;
			component.CanChangeDragon = true;
			component.IsInShop = false;
			component.IsInSkinsShop = false;
			component.IsDragonsBook = true;
			component.reloadParams(isUsed, dragonById, i);
		}
		gameObject.transform.parent = this.ScrollViewContainer.transform;
		gameObject.transform.localPosition = Vector3.right * 250f * (float)element + Vector3.forward * 10f;
		gameObject.transform.localScale = Vector3.one;
		this.ScrollViewContainer.SetActive(true);
	}

	// Token: 0x060062D0 RID: 25296 RVA: 0x001CDF78 File Offset: 0x001CC178
	public override void Init()
	{
		base.Init();
		this.InitViewPort();
		this.ReloadDragons();
	}

	// Token: 0x060062D1 RID: 25297 RVA: 0x001CDF8C File Offset: 0x001CC18C
	private void InitViewPort()
	{
		if (!ScreenResolution.Instance.IsAspectRatioBaseMobile)
		{
			base.SetViewPortRect(new Rect(0.095f, 0f, 0.81f, 1f), DLUIController.GUILayer5);
		}
		else if (ScreenResolution.Instance.IsAspectRatioPanoramic)
		{
			base.SetViewPortRect(new Rect(0.072f, 0f, 0.855f, 1f), DLUIController.GUILayer5);
		}
		else
		{
			base.SetViewPortRect(new Rect(0.085f, 0f, 0.83f, 1f), DLUIController.GUILayer5);
		}
	}

	// Token: 0x060062D2 RID: 25298 RVA: 0x001CE030 File Offset: 0x001CC230
	private void ReloadDragons()
	{
		this.InitViewPort();
		this.ReloadAllDragons();
		this.ScrollView.ResetPosition();
		this.ScrollView.GetComponent<UIPanel>().Refresh();
		if (this._currentDragon > 2)
		{
			this.ScrollViewContainer.transform.localPosition -= Vector3.right * 400f * (float)(this._currentDragon - 2);
		}
	}

	// Token: 0x060062D3 RID: 25299 RVA: 0x001CE0A8 File Offset: 0x001CC2A8
	private void ReloadYourDragons()
	{
		int num = 0;
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in UserState.Instance.GetDragonsOwned)
		{
			this.CreateContainer(keyValuePair.Key, num);
			num++;
		}
	}

	// Token: 0x060062D4 RID: 25300 RVA: 0x001CE120 File Offset: 0x001CC320
	private void ReloadAllDragons()
	{
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			if (i == UserState.Instance.CurrentDragonID)
			{
				this._currentDragon = i;
			}
			this.CreateContainer(i, i);
		}
	}

	// Token: 0x060062D5 RID: 25301 RVA: 0x001CE168 File Offset: 0x001CC368
	private void HandleEventTooltip(object sender, OnTooltip e)
	{
	}

	// Token: 0x060062D6 RID: 25302 RVA: 0x001CE16C File Offset: 0x001CC36C
	private void HandleEventChangeDragon(object sender, OnChangeDragon e)
	{
		if (!IGameController.IGCInstance)
		{
			if (e._container.isDragonOwned())
			{
				this._dragonIdToSave = e._container._idDragon;
				this._saveDragon = true;
				UserState.Instance.ChangeDragon(this._dragonIdToSave, false);
				if (SharedDataDragon.Instance.nodeMapController != null)
				{
					SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
				}
				e._container.PlayDragonAnimation();
			}
		}
		else
		{
			if (e._container.isDragonOwned())
			{
				this._dragonIdToSave = e._container._idDragon;
				this._saveDragon = true;
				ChangeDragonEffect changeDragonEffect = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
				changeDragonEffect.IdNewDragon = this._dragonIdToSave;
			}
			this.OnClose();
		}
	}

	// Token: 0x060062D7 RID: 25303 RVA: 0x001CE240 File Offset: 0x001CC440
	public void onclickPlay()
	{
	}

	// Token: 0x060062D8 RID: 25304 RVA: 0x001CE244 File Offset: 0x001CC444
	public void ClosePopup()
	{
		this.OnClose();
		base.SetViewPortRect(new Rect(0f, 0f, 1f, 1f), DLUIController.GUILayer5);
		if (this._saveDragon)
		{
			UserState.Instance.ChangeDragon(this._dragonIdToSave, true);
		}
	}

	// Token: 0x0400545F RID: 21599
	public UIScrollView ScrollView;

	// Token: 0x04005460 RID: 21600
	public GameObject ScrollViewContainer;

	// Token: 0x04005461 RID: 21601
	public UILabel ScreenTitle;

	// Token: 0x04005462 RID: 21602
	private int _currentDragon;

	// Token: 0x04005463 RID: 21603
	private int _dragonIdToSave;

	// Token: 0x04005464 RID: 21604
	private bool _saveDragon;
}
