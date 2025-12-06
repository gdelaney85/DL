using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000A53 RID: 2643
public class BoosterInventoryController : MonoBehaviour
{
	// Token: 0x06004DD6 RID: 19926 RVA: 0x0015D994 File Offset: 0x0015BB94
	public void Reset()
	{
		this.recommActive = GameData.Instance.GetGlobalByKey("booster_suggestion_active", "0").AsBool;
		this.ForceClosed();
		this.BoosterObj.transform.localScale = new Vector3(0f, 0f, 1f);
		this.recommendedItemData = null;
	}

	// Token: 0x06004DD7 RID: 19927 RVA: 0x0015D9F4 File Offset: 0x0015BBF4
	public void HideRecommendedBooster(ItemData id)
	{
		if (this.recommendedItemData != null && this.recommendedItemData.Id == id.Id)
		{
			TweenScale tweenScale = TweenScale.Begin(this.BoosterObj, this.timeToOpen, new Vector3(0f, 0f, 1f));
			tweenScale.from = Vector3.one;
			this.recommendedItemData = null;
		}
	}

	// Token: 0x06004DD8 RID: 19928 RVA: 0x0015DA5C File Offset: 0x0015BC5C
	public void SetRecommendedBooster(ItemData id)
	{
		if (!this.recommActive)
		{
			return;
		}
		if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.RECOMMENDED_LIFE, null);
		}
		ItemUserState itemUserStateById = UserState.Instance.GetItemUserStateById(id.Id);
		if (itemUserStateById != null && itemUserStateById.Count > 0)
		{
			if (this.BoosterObj.transform.localScale.x != 0f && this.recommendedItemData != null && this.recommendedItemData.Id != id.Id)
			{
				TweenScale tweenScale = TweenScale.Begin(this.BoosterObj, this.timeToOpen, new Vector3(0f, 0f, 1f));
				tweenScale.from = Vector3.one;
				this.recommendedItemData = id;
				tweenScale.SetOnFinished(new EventDelegate.Callback(this.OnFinishScaleDown));
			}
			else if (this.BoosterObj.transform.localScale.x == 0f)
			{
				this.recommendedItemData = id;
				this.OnFinishScaleDown();
			}
		}
		else
		{
			this.HideRecommendedBooster(id);
		}
	}

	// Token: 0x06004DD9 RID: 19929 RVA: 0x0015DB84 File Offset: 0x0015BD84
	private void ReloadBoosters()
	{
		List<ItemData> list = new List<ItemData>(GameData.Instance.GetItems());
		list = (from x in list
		orderby x.Order
		select x).ToList<ItemData>();
		List<Transform> childList = this.BoosterGrid.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			childList[i].parent = null;
			UnityEngine.Object.Destroy(childList[i].gameObject);
		}
		for (int j = 0; j < list.Count; j++)
		{
			ItemUserState itemUserStateById = UserState.Instance.GetItemUserStateById(list[j].Id);
			if (list[j].ShowOnStorage || (itemUserStateById != null && itemUserStateById.Count > 0 && list[j].ItemCategory == PowerUpCategory.PREMIUM))
			{
				GameObject gameObject = NGUITools.AddChild(this.BoosterGrid.gameObject, this.BoosterObj);
				gameObject.transform.localScale = Vector3.one;
				gameObject.name = "Booster " + list[j].Id;
				GameObject anchor = null;
				gameObject.GetComponent<BoosterCellController>().Init(list[j], this);
				gameObject.GetComponent<UIWidget>().SetAnchor(anchor);
				gameObject.GetComponent<UIWidget>().UpdateAnchors();
				gameObject.GetComponentInChildren<UIButton>().gameObject.SetActive(true);
				this.BoosterGrid.Reposition();
			}
			this.BoosterGrid.Reposition();
		}
		this.AddSupportPad();
	}

	// Token: 0x06004DDA RID: 19930 RVA: 0x0015DD1C File Offset: 0x0015BF1C
	private void AddSupportPad()
	{
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			int childCount = this.BoosterGrid.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = this.BoosterGrid.transform.GetChild(i);
				if (i == 0)
				{
					UIButton componentInChildren = child.transform.GetComponentInChildren<UIButton>();
					string next = (childCount <= 1) ? string.Empty : this.BoosterGrid.transform.GetChild(i + 1).gameObject.GetComponentInChildren<UIButton>().name;
					ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(componentInChildren, next, string.Empty, false, true);
				}
				else if (i == childCount - 1)
				{
					UIButton componentInChildren2 = child.transform.GetComponentInChildren<UIButton>();
					string previous = (childCount <= 1) ? string.Empty : this.BoosterGrid.transform.GetChild(i - 1).gameObject.GetComponentInChildren<UIButton>().name;
					ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(componentInChildren2, string.Empty, previous, false, false);
				}
				else
				{
					UIButton componentInChildren3 = child.transform.GetComponentInChildren<UIButton>();
					string name = this.BoosterGrid.transform.GetChild(i - 1).gameObject.GetComponentInChildren<UIButton>().name;
					string name2 = this.BoosterGrid.transform.GetChild(i + 1).gameObject.GetComponentInChildren<UIButton>().name;
					ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(componentInChildren3, name2, name, false, false);
				}
			}
		}
	}

	// Token: 0x06004DDB RID: 19931 RVA: 0x0015DEB0 File Offset: 0x0015C0B0
	private void OnFinishScaleDown()
	{
		this.BoosterObj.GetComponent<BoosterCellController>().Init(this.recommendedItemData, null);
		TweenScale.Begin(this.BoosterObj, this.timeToOpen, Vector3.one).from = new Vector3(0f, 0f, 1f);
	}

	// Token: 0x06004DDC RID: 19932 RVA: 0x0015DF04 File Offset: 0x0015C104
	public void ForceClosed()
	{
		this.Inventory.transform.localScale = new Vector3(0f, 0f, 1f);
		this.Arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
		this.open = false;
	}

	// Token: 0x06004DDD RID: 19933 RVA: 0x0015DF60 File Offset: 0x0015C160
	private void Open()
	{
		this.ReloadBoosters();
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		TweenScale.Begin(this.Inventory, this.timeToOpen, Vector3.one).from = new Vector3(0f, 0f, 1f);
		this.Arrow.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
	}

	// Token: 0x06004DDE RID: 19934 RVA: 0x0015DFD4 File Offset: 0x0015C1D4
	private void Close()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		TweenScale.Begin(this.Inventory, this.timeToOpen, new Vector3(0f, 0f, 1f)).from = Vector3.one;
		this.Arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
	}

	// Token: 0x06004DDF RID: 19935 RVA: 0x0015E040 File Offset: 0x0015C240
	public void OnClick()
	{
		if (!this.open)
		{
			if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, new Action(GUIMain.Instance.PressMenu));
				ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, new Action(this.OnClick));
			}
			this.Open();
		}
		else
		{
			if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
				ProxyPadController.Instance.PadNavigation.DisableFocus();
				ProxyPadController.Instance.PadNavigation.LooseFocus();
				ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, new Action(this.OnClick));
				ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, null);
			}
			this.Close();
		}
		this.open = !this.open;
	}

	// Token: 0x06004DE0 RID: 19936 RVA: 0x0015E15C File Offset: 0x0015C35C
	private void OnDestroy()
	{
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, new Action(this.OnClick));
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, null);
	}

	// Token: 0x04003D14 RID: 15636
	public UISprite Arrow;

	// Token: 0x04003D15 RID: 15637
	public GameObject Inventory;

	// Token: 0x04003D16 RID: 15638
	private bool open;

	// Token: 0x04003D17 RID: 15639
	public UIGrid BoosterGrid;

	// Token: 0x04003D18 RID: 15640
	public GameObject BoosterObj;

	// Token: 0x04003D19 RID: 15641
	private bool recommActive;

	// Token: 0x04003D1A RID: 15642
	private ItemData recommendedItemData;

	// Token: 0x04003D1B RID: 15643
	private float timeToOpen = 0.1f;
}
