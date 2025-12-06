using System;
using UnityEngine;

// Token: 0x02000AB4 RID: 2740
public class PopupCoppaController : ViewController
{
	// Token: 0x0600511B RID: 20763 RVA: 0x001751F0 File Offset: 0x001733F0
	public static PopupCoppaController Create()
	{
		GameObject original = Resources.Load("Popups/PopupCoppa") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupCoppaController component = gameObject.GetComponent<PopupCoppaController>();
		component.Init();
		return component;
	}

	// Token: 0x0600511C RID: 20764 RVA: 0x00175224 File Offset: 0x00173424
	private void Awake()
	{
		EventDelegate.Add(this.slider.onChange, new EventDelegate.Callback(this.OnSliderValueChanged));
	}

	// Token: 0x0600511D RID: 20765 RVA: 0x00175244 File Offset: 0x00173444
	public void setSkippable(bool isPopupSkippable)
	{
		this.closeButton.SetState((!isPopupSkippable) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal, true);
		this.closeButton.GetComponent<Collider>().enabled = isPopupSkippable;
		UIController.Instance.LockBackButton();
	}

	// Token: 0x0600511E RID: 20766 RVA: 0x00175288 File Offset: 0x00173488
	public void OnSliderValueChanged()
	{
		this._age = (int)(this.slider.value * 100f);
		this.yearsOldLabel.SetKey("tid_coppa_age_popup_age", false, new string[]
		{
			(this._age != 100) ? this._age.ToString() : "100+"
		});
		this.acceptButton.SetState((this._age != 0) ? UIButtonColor.State.Normal : UIButtonColor.State.Disabled, true);
		this.acceptButton.GetComponent<Collider>().enabled = (this._age != 0);
	}

	// Token: 0x0600511F RID: 20767 RVA: 0x00175324 File Offset: 0x00173524
	public void OnPrivacyPolicy()
	{
		string asString = GameData.Instance.GetGlobalByKey("privacy_policy_url", "https://www.take2games.com/privacy/").AsString;
		Application.OpenURL(asString);
	}

	// Token: 0x06005120 RID: 20768 RVA: 0x00175354 File Offset: 0x00173554
	public void OnTermsOfService()
	{
		string asString = GameData.Instance.GetGlobalByKey("terms_of_service_url", "https://www.take2games.com/legal/").AsString;
		Application.OpenURL(asString);
	}

	// Token: 0x06005121 RID: 20769 RVA: 0x00175384 File Offset: 0x00173584
	public void OnUserAgreement()
	{
		string asString = GameData.Instance.GetGlobalByKey("user_agreement_url", "https://www.take2games.com/eula/").AsString;
		Application.OpenURL(asString);
	}

	// Token: 0x06005122 RID: 20770 RVA: 0x001753B4 File Offset: 0x001735B4
	public void OnAccept()
	{
		ServiceLocator.Instance.UserAgreementService.AcceptUserAgreement(this._age, delegate(bool success)
		{
			this.OnClose();
			UIController.Instance.UnLockBackButton();
			ServiceLocator.Instance.RestartApp();
		});
	}

	// Token: 0x04004168 RID: 16744
	private const string kCoppaAgeText = "tid_coppa_age_popup_age";

	// Token: 0x04004169 RID: 16745
	[SerializeField]
	private UILabel yearsOldLabel;

	// Token: 0x0400416A RID: 16746
	[SerializeField]
	private UIButton closeButton;

	// Token: 0x0400416B RID: 16747
	[SerializeField]
	private UIButton acceptButton;

	// Token: 0x0400416C RID: 16748
	[SerializeField]
	private UISlider slider;

	// Token: 0x0400416D RID: 16749
	private int _age;
}
