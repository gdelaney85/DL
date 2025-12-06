using System;
using UnityEngine;

// Token: 0x02000A52 RID: 2642
public class BoosterCellController : MonoBehaviour
{
	// Token: 0x06004DD0 RID: 19920 RVA: 0x0015D684 File Offset: 0x0015B884
	private void Start()
	{
		this.goToShop = GameData.Instance.GetGlobalByKey("booster_to_shop_active", "0").AsBool;
	}

	// Token: 0x06004DD1 RID: 19921 RVA: 0x0015D6A8 File Offset: 0x0015B8A8
	public void Init(ItemData id, BoosterInventoryController bic)
	{
		this._iData = id;
		this._item = UserState.Instance.GetItemUserStateById(this._iData.Id);
		this._bic = bic;
		UIButton componentInChildren = base.GetComponentInChildren<UIButton>();
		if (componentInChildren != null)
		{
			componentInChildren.name = "Booster container button " + this._iData.Id;
		}
		this.hasItem = (this._item != null && this._item.Count > 0);
		this.noItemLabel.gameObject.SetActive(!this.hasItem);
		this.noItemSprite.gameObject.SetActive(!this.hasItem);
		this.amountLabel.gameObject.SetActive(this.hasItem);
		if (this.hasItem)
		{
			this.amountLabel.SetText(this._item.Count.ToString(), false);
		}
		this.BoosterTexture.mainTexture = (Resources.Load(this.GetIconName()) as Texture);
	}

	// Token: 0x06004DD2 RID: 19922 RVA: 0x0015D7C0 File Offset: 0x0015B9C0
	public string GetIconName()
	{
		return GameResourcesManager.GetBoosterIconResourceByType(this._iData.ItemType);
	}

	// Token: 0x06004DD3 RID: 19923 RVA: 0x0015D7D4 File Offset: 0x0015B9D4
	public void OnClick()
	{
		bool flag = GameData.Instance.GetGlobalSettingsByKeyBool("remove_boosters_bosses_levels", false) && NodeMapHelper.IsBossNode(GAMEMODE.EPISODE, UserState.Instance.CurrentLevel) && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.RECOMMENDED_LIFE);
		if (flag)
		{
			this.CreateLabel("tid_not_use_boosters_bosses");
		}
		else if (this.hasItem || TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.BOOSTER_STORAGE))
		{
			if (TutorialManager.Instance.GetTypeTutorial() != TutorialManager.Tutorials.RECOMMENDED_LIFE)
			{
				TutorialManager.Instance.CheckSkipTutorial(TutorialManager.Tutorials.BOOSTER_STORAGE);
			}
			GameController.instance.PlayerUsedItem(this._iData);
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			this.Init(this._iData, this._bic);
			if (this._bic != null)
			{
				this._bic.OnClick();
			}
		}
		else
		{
			if (!this.goToShop)
			{
				return;
			}
			this.CreateLabel("tid_boosters_go_to_shop");
		}
	}

	// Token: 0x06004DD4 RID: 19924 RVA: 0x0015D8D4 File Offset: 0x0015BAD4
	private void CreateLabel(string tidMessage)
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BOOSTER_COLLECT);
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelBooster")) as GameObject;
		gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UILabel component = gameObject.GetComponent<UILabel>();
		if (component != null)
		{
			component.SetKey(tidMessage, false, new string[]
			{
				this._iData.Name
			});
		}
	}

	// Token: 0x04003D0B RID: 15627
	private ItemData _iData;

	// Token: 0x04003D0C RID: 15628
	private ItemUserState _item;

	// Token: 0x04003D0D RID: 15629
	private BoosterInventoryController _bic;

	// Token: 0x04003D0E RID: 15630
	public UITexture BoosterTexture;

	// Token: 0x04003D0F RID: 15631
	public UILabel amountLabel;

	// Token: 0x04003D10 RID: 15632
	public UILabel noItemLabel;

	// Token: 0x04003D11 RID: 15633
	public UISprite noItemSprite;

	// Token: 0x04003D12 RID: 15634
	private bool hasItem;

	// Token: 0x04003D13 RID: 15635
	private bool goToShop;
}
