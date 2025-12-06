using System;
using UnityEngine;

// Token: 0x02000D0A RID: 3338
public class PopUpEffectCustomerSupport : ViewController
{
	// Token: 0x060062B4 RID: 25268 RVA: 0x001CD4EC File Offset: 0x001CB6EC
	public static PopUpEffectCustomerSupport Create()
	{
		GameObject original = Resources.Load("Popups/PopUpContactCustomer") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectCustomerSupport component = gameObject.GetComponent<PopUpEffectCustomerSupport>();
		component.Init();
		return component;
	}

	// Token: 0x060062B5 RID: 25269 RVA: 0x001CD520 File Offset: 0x001CB720
	public override bool CanBeClosed()
	{
		return this._closePopup;
	}

	// Token: 0x060062B6 RID: 25270 RVA: 0x001CD528 File Offset: 0x001CB728
	public void SetInfo(string userId, bool closePopup)
	{
		this._closePopup = closePopup;
		this.UserId.SetKey("tid_app_user_id", false, new string[]
		{
			userId
		});
		this.HeaderCloseSprite.gameObject.SetActive(closePopup);
		this.HeaderNoCloseSprite.gameObject.SetActive(!closePopup);
	}

	// Token: 0x060062B7 RID: 25271 RVA: 0x001CD57C File Offset: 0x001CB77C
	public void OpenCustomerSupportLink()
	{
	}

	// Token: 0x0400543D RID: 21565
	public UILabel UserId;

	// Token: 0x0400543E RID: 21566
	public UISprite HeaderCloseSprite;

	// Token: 0x0400543F RID: 21567
	public UISprite HeaderNoCloseSprite;

	// Token: 0x04005440 RID: 21568
	private bool _closePopup;
}
