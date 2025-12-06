using System;
using SocialPoint.CrossPromotion;
using UnityEngine;

// Token: 0x02000A60 RID: 2656
public class DLPopupCrossPromoController : ViewController
{
	// Token: 0x06004E0B RID: 19979 RVA: 0x0015F01C File Offset: 0x0015D21C
	public static DLPopupCrossPromoController Create()
	{
		GameObject original = Resources.Load("PopupCrossPromo") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		DLPopupCrossPromoController dlpopupCrossPromoController = gameObject.AddComponent<DLPopupCrossPromoController>();
		dlpopupCrossPromoController.Init();
		return dlpopupCrossPromoController;
	}

	// Token: 0x06004E0C RID: 19980 RVA: 0x0015F050 File Offset: 0x0015D250
	public override void Init()
	{
		base.Init();
		this._pcpc = base.gameObject.GetComponent<IPopupCrossPromoController>();
		this._pcpc.Init(ServiceLocator.Instance.CrossPromotion, delegate
		{
			this.OnClose();
		});
	}

	// Token: 0x04003D62 RID: 15714
	private IPopupCrossPromoController _pcpc;
}
