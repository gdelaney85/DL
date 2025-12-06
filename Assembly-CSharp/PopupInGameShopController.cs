using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000AB9 RID: 2745
public class PopupInGameShopController : ViewController
{
	// Token: 0x06005141 RID: 20801 RVA: 0x00175DFC File Offset: 0x00173FFC
	public static PopupInGameShopController Create()
	{
		GameObject original = Resources.Load("Popups/PopupInGameShop") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupInGameShopController component = gameObject.GetComponent<PopupInGameShopController>();
		component.Init();
		return component;
	}

	// Token: 0x06005142 RID: 20802 RVA: 0x00175E30 File Offset: 0x00174030
	public override void Init()
	{
		base.Init();
		this.OfferBadge.SetActive(GameData.Instance.IsGemsIAPOfferActive());
		IEnumerable<IAPData> iapgems = GameData.Instance.GetIAPGems();
		int num = 0;
		for (int i = 0; i < iapgems.Count<IAPData>(); i++)
		{
			IAPData iapdata = iapgems.ElementAt(i);
			if (num < this.IAPCells.Length && iapdata.InGame)
			{
				this.IAPCells[num].SetIAPData(iapdata);
				num++;
			}
		}
	}

	// Token: 0x06005143 RID: 20803 RVA: 0x00175EB0 File Offset: 0x001740B0
	public void EnableButtons(bool avalue)
	{
		if (avalue)
		{
			UIController.Instance.UnLockBackButton();
		}
		else
		{
			UIController.Instance.LockBackButton();
		}
		this.LoadingObj.SetActive(!avalue);
	}

	// Token: 0x06005144 RID: 20804 RVA: 0x00175EEC File Offset: 0x001740EC
	public override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x04004195 RID: 16789
	public InGameShopCell[] IAPCells;

	// Token: 0x04004196 RID: 16790
	public GameObject LoadingObj;

	// Token: 0x04004197 RID: 16791
	public GameObject OfferBadge;
}
