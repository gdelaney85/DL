using System;
using UnityEngine;

// Token: 0x02000AB5 RID: 2741
public class PopupFacebookGiftController : ViewController
{
	// Token: 0x06005125 RID: 20773 RVA: 0x0017542C File Offset: 0x0017362C
	public static PopupFacebookGiftController Create()
	{
		GameObject original = Resources.Load("Popups/PopupFacebookGift") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupFacebookGiftController component = gameObject.GetComponent<PopupFacebookGiftController>();
		component.Init();
		return component;
	}

	// Token: 0x06005126 RID: 20774 RVA: 0x00175460 File Offset: 0x00173660
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06005127 RID: 20775 RVA: 0x00175468 File Offset: 0x00173668
	public void SetRewards(FacebookGift gift)
	{
		if ((gift.r1 == null && gift.r2 != null) || (gift.r2 == null && gift.r1 != null))
		{
			this.fgc1.transform.localPosition = new Vector3(this.posFor2.x, 0f, 0f);
			this.Dragon3D.transform.parent.localPosition = new Vector3(this.posFor2.y, 0f, 0f);
		}
		else
		{
			this.fgc1.transform.localPosition = new Vector3(this.posFor3.x, 0f, 0f);
			this.Dragon3D.transform.parent.localPosition = new Vector3(this.posFor3.y, 0f, 0f);
			this.fgc2.transform.localPosition = new Vector3(this.posFor3.z, 0f, 0f);
		}
		this.Dragon3D.ReloadDragon(gift.dragonId, gift.skinId, "GUILevel5", 90f, 134f, false);
		this.fgc1.Init(gift.r1);
		this.fgc2.Init(gift.r2);
		this._gift = gift;
	}

	// Token: 0x06005128 RID: 20776 RVA: 0x001755D4 File Offset: 0x001737D4
	public void SetMode(PopupFacebookGiftController.Mode mode)
	{
		if (this._gift == null || !this._gift.isValid())
		{
			return;
		}
		if (!ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled)
		{
			this.OnClose();
		}
		this.facebookButton.SetRecursiveActive(mode == PopupFacebookGiftController.Mode.Recommendation);
		this.claimButton.SetRecursiveActive(mode == PopupFacebookGiftController.Mode.Thanks);
		if (mode != PopupFacebookGiftController.Mode.Recommendation)
		{
			if (mode == PopupFacebookGiftController.Mode.Thanks)
			{
				this.titleLabel.SetKey("tid_fb_login_reward", false);
				this.topDecriptionLabel.SetKey("tid_fb_login_thanks", false);
				this.rewardLabel.SetKey("tid_fb_login_this_is", false);
			}
		}
		else
		{
			this.titleLabel.SetKey("tid_facebook_connect_popup_title", false);
			this.topDecriptionLabel.SetKey("tid_facebook_login_and_get", false);
			if (this._gift.r1Name != null && this._gift.r2Name != null)
			{
				this.rewardLabel.SetKey("tid_facebook_card_bottom_2", false, new string[]
				{
					this._gift.skinName,
					this._gift.r1Name,
					this._gift.r2Name
				});
			}
			else
			{
				this.rewardLabel.SetKey("tid_facebook_card_bottom", false, new string[]
				{
					this._gift.skinName,
					this._gift.r1Name
				});
			}
		}
	}

	// Token: 0x06005129 RID: 20777 RVA: 0x0017574C File Offset: 0x0017394C
	public void OnConnect()
	{
		int asInt = GameData.Instance.GetGlobalByKey("facebook_block_timeout", "5").AsInt;
		if (UIController.Instance.ShowSpin("tid_fb_facebook_login", asInt, delegate
		{
			UIController.Instance.HideSpin();
		}))
		{
			EventTrackerHelper.LinkExternalPlatform("fb_connect_popup", "facebook");
			HttpConnectionManager.Instance.FacebookLogin(null, true, new Action(this.OnFacebookLoginResponse_Ok), new Action(this.OnFacebookLoginResponse_Fail));
		}
	}

	// Token: 0x0600512A RID: 20778 RVA: 0x001757D8 File Offset: 0x001739D8
	private void OnFacebookLoginResponse_Fail()
	{
		UIController.Instance.HideSpin();
		if (this == null)
		{
			return;
		}
		this.CreateParticleInfo("tid_login_fb_canceled");
	}

	// Token: 0x0600512B RID: 20779 RVA: 0x00175808 File Offset: 0x00173A08
	private void OnFacebookLoginResponse_Ok()
	{
		UIController.Instance.HideSpin();
		if (this == null)
		{
			return;
		}
		this.CreateParticleInfo("tid_login_fb_success");
		this.OnClose();
	}

	// Token: 0x0600512C RID: 20780 RVA: 0x00175840 File Offset: 0x00173A40
	private void CreateParticleInfo(string text)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelParticleText"), base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text, false);
	}

	// Token: 0x0600512D RID: 20781 RVA: 0x0017588C File Offset: 0x00173A8C
	public override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x0400416E RID: 16750
	public UI3DDragonLoader Dragon3D;

	// Token: 0x0400416F RID: 16751
	public FacebookGiftController fgc1;

	// Token: 0x04004170 RID: 16752
	public FacebookGiftController fgc2;

	// Token: 0x04004171 RID: 16753
	public UILabel titleLabel;

	// Token: 0x04004172 RID: 16754
	public UILabel topDecriptionLabel;

	// Token: 0x04004173 RID: 16755
	public UILabel rewardLabel;

	// Token: 0x04004174 RID: 16756
	public GameObject facebookButton;

	// Token: 0x04004175 RID: 16757
	public GameObject claimButton;

	// Token: 0x04004176 RID: 16758
	private Vector2 posFor2 = new Vector2(81.7f, -81.7f);

	// Token: 0x04004177 RID: 16759
	private Vector3 posFor3 = new Vector3(124f, 0f, -124f);

	// Token: 0x04004178 RID: 16760
	private FacebookGift _gift;

	// Token: 0x02000AB6 RID: 2742
	public enum Mode
	{
		// Token: 0x0400417B RID: 16763
		Recommendation,
		// Token: 0x0400417C RID: 16764
		Thanks
	}
}
