using System;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000AB8 RID: 2744
public class PopupForceUpgrade : ViewController
{
	// Token: 0x06005139 RID: 20793 RVA: 0x00175B40 File Offset: 0x00173D40
	public static PopupForceUpgrade Create()
	{
		GameObject original = Resources.Load("Popups/PopupForceUpgrade") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupForceUpgrade component = gameObject.GetComponent<PopupForceUpgrade>();
		component.Init();
		return component;
	}

	// Token: 0x0600513A RID: 20794 RVA: 0x00175B74 File Offset: 0x00173D74
	public override bool CanBeClosed()
	{
		return this.closeButton.activeSelf;
	}

	// Token: 0x0600513B RID: 20795 RVA: 0x00175B84 File Offset: 0x00173D84
	public override void Init()
	{
		base.Init();
		EventTrackerHelper.UpdateApp("PopupOpen", HttpConnectionManager.Instance.ForceUpgradeNeeded);
	}

	// Token: 0x0600513C RID: 20796 RVA: 0x00175BA0 File Offset: 0x00173DA0
	public void SetUpgrade(bool force, string userId, Attr data = null)
	{
		PayMethod payMethod = PayMethod.NONE;
		int value = 0;
		Texture mainTexture = null;
		if (data != null)
		{
			int num = data.AsDic.Get("user_data").AsDic.Get("reward").AsDic.Get("g").AsValue.ToInt();
			int num2 = data.AsDic.Get("user_data").AsDic.Get("reward").AsDic.Get("c").AsValue.ToInt();
			if (num2 > 0)
			{
				payMethod = PayMethod.GEMS;
				value = num2;
				mainTexture = (Texture)Resources.Load("ic_gem3d");
			}
			else if (num > 0)
			{
				payMethod = PayMethod.COINS;
				value = num;
				mainTexture = (Resources.Load("ic-coins-daily") as Texture2D);
			}
		}
		this.title.SetKey("tid_force_upgrade_title", false);
		this.label.SetKey("tid_force_upgrade_desc", false);
		this.userIdLabel.SetKey("tid_app_user_id", false, new string[]
		{
			userId
		});
		this.closeButton.SetActive(!force);
		if (force && payMethod != PayMethod.NONE)
		{
			this.getReward.SetActive(true);
			this.gemsSprite.mainTexture = mainTexture;
			this.labelGetReward.SetKey("tid_force_upgrade_getFree", false);
			this.gemsLabel.SetText("x" + PrototypeHelper.FormatValueWithPoints(value), false);
		}
	}

	// Token: 0x0600513D RID: 20797 RVA: 0x00175D10 File Offset: 0x00173F10
	public void SetUpgradeLevel()
	{
		this.dragonLeft.SetActive(false);
		this.dragonRigth.SetActive(false);
		this.getReward.SetActive(true);
	}

	// Token: 0x0600513E RID: 20798 RVA: 0x00175D44 File Offset: 0x00173F44
	public void RateNow()
	{
		this._upgrade = true;
		EventTrackerHelper.UpdateApp("OpenPlatformStore", HttpConnectionManager.Instance.ForceUpgradeNeeded);
		if (HttpConnectionManager.Instance.ForceUpgradeNeeded)
		{
			DLUtils.LaunchAppStore(GlobalAppData.VersionURL);
		}
		else
		{
			DLUtils.LaunchAppStore(GlobalAppData.VersionURL);
			this.OnClose();
		}
	}

	// Token: 0x0600513F RID: 20799 RVA: 0x00175D9C File Offset: 0x00173F9C
	public override void OnClose()
	{
		if (!this._upgrade)
		{
			EventTrackerHelper.UpdateApp("PopupClose", HttpConnectionManager.Instance.ForceUpgradeNeeded);
		}
		UserState.Instance.UpgradeAppTime();
		SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		ServiceLocator.Instance.HttpManager.RecommendUpgradeNeeded = false;
		base.OnClose();
	}

	// Token: 0x04004188 RID: 16776
	public GameObject closeButton;

	// Token: 0x04004189 RID: 16777
	public UILabel title;

	// Token: 0x0400418A RID: 16778
	public UILabel label;

	// Token: 0x0400418B RID: 16779
	public UILabel labelGetReward;

	// Token: 0x0400418C RID: 16780
	public GameObject dragonLeft;

	// Token: 0x0400418D RID: 16781
	public GameObject dragonRigth;

	// Token: 0x0400418E RID: 16782
	public GameObject getReward;

	// Token: 0x0400418F RID: 16783
	public UILabel gemsLabel;

	// Token: 0x04004190 RID: 16784
	public UITexture gemsSprite;

	// Token: 0x04004191 RID: 16785
	public UILabel userIdLabel;

	// Token: 0x04004192 RID: 16786
	private string _iosInferior;

	// Token: 0x04004193 RID: 16787
	private string _iosSuperior;

	// Token: 0x04004194 RID: 16788
	private bool _upgrade;
}
