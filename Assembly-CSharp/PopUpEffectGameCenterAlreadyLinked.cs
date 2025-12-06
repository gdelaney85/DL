using System;
using SocialPoint.Login;
using UnityEngine;

// Token: 0x02000D11 RID: 3345
public class PopUpEffectGameCenterAlreadyLinked : ViewController
{
	// Token: 0x06006304 RID: 25348 RVA: 0x001CEE3C File Offset: 0x001CD03C
	public static PopUpEffectGameCenterAlreadyLinked Create()
	{
		GameObject original = Resources.Load("Popups/PopupGameCenterAccountAlreadyLinked") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectGameCenterAlreadyLinked component = gameObject.GetComponent<PopUpEffectGameCenterAlreadyLinked>();
		component.Init();
		return component;
	}

	// Token: 0x06006305 RID: 25349 RVA: 0x001CEE70 File Offset: 0x001CD070
	public override void Init()
	{
		base.Init();
		if (this.AndroidContainer != null)
		{
			this.AndroidContainer.SetActive(true);
		}
		if (this.GooglePlayLabel != null)
		{
			this.GooglePlayLabel.SetKey("tid_google_play_popup_account_already_linked", false, new string[]
			{
				PlayerPrefs.GetString(GooglePlayLink.LinkName)
			});
		}
	}

	// Token: 0x04005492 RID: 21650
	public UILabel GameCenterLabel;

	// Token: 0x04005493 RID: 21651
	public UILabel GooglePlayLabel;

	// Token: 0x04005494 RID: 21652
	public GameObject IOSContainer;

	// Token: 0x04005495 RID: 21653
	public GameObject AndroidContainer;
}
