using System;
using UnityEngine;

// Token: 0x02000D2C RID: 3372
public class PopupGoBuyDragon : ViewController
{
	// Token: 0x06006402 RID: 25602 RVA: 0x001D55A0 File Offset: 0x001D37A0
	public static PopupGoBuyDragon Create()
	{
		GameObject original = Resources.Load("Popups/PopupBuyDragon") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupGoBuyDragon component = gameObject.GetComponent<PopupGoBuyDragon>();
		component.Init();
		return component;
	}

	// Token: 0x06006403 RID: 25603 RVA: 0x001D55D4 File Offset: 0x001D37D4
	public void SetDragon(int dragonId)
	{
		this._idDragonToBuy = dragonId;
		this.dragonContainer.ReloadDragon(this._idDragonToBuy, 0, "GUILevel5", 110f, 147f, false);
	}

	// Token: 0x06006404 RID: 25604 RVA: 0x001D5600 File Offset: 0x001D3800
	public void ClickButtonPlay()
	{
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		SharedDataDragon.Instance.OpenPopupPlayOnBack = true;
		SharedDataDragon.Instance.ShouldCenterDragon = true;
		SharedDataDragon.Instance.CenterDragonId = this._idDragonToBuy;
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGONS;
		NodemapScenesController.Instance.OpenShop();
		EventTrackerHelper.PopupAction("go_buy_dragon");
	}

	// Token: 0x06006405 RID: 25605 RVA: 0x001D5660 File Offset: 0x001D3860
	public override void OnClose()
	{
		EventTrackerHelper.PopupAction("close");
		base.OnClose();
	}

	// Token: 0x040055A4 RID: 21924
	public UI3DDragonLoader dragonContainer;

	// Token: 0x040055A5 RID: 21925
	private int _idDragonToBuy;
}
