using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000ABA RID: 2746
public class PopupProgressiveInviteController : ViewController
{
	// Token: 0x06005146 RID: 20806 RVA: 0x00175EFC File Offset: 0x001740FC
	public static PopupProgressiveInviteController Create()
	{
		GameObject original = Resources.Load("Popups/PopupProgressiveInvite") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupProgressiveInviteController component = gameObject.GetComponent<PopupProgressiveInviteController>();
		component.Init();
		return component;
	}

	// Token: 0x06005147 RID: 20807 RVA: 0x00175F30 File Offset: 0x00174130
	public override void Init()
	{
		base.Init();
		GameData instance = GameData.Instance;
		ProgressiveInviteManager progressiveInviteManager = instance.ProgressiveInviteManager;
		int num = this.rewardPlaceholders.Length;
		int num2 = Mathf.Clamp(progressiveInviteManager.ClaimedFriends - 2, 0, progressiveInviteManager.Nodes.Count - num);
		int num3 = num2 + num - 1;
		ProgressiveInviteCardItemController previous = null;
		this.progressiveInviteItemControllers = new List<ProgressiveInviteCardItemController>();
		int i = num2;
		int num4 = 0;
		while (i <= num3)
		{
			GameObject gameObject = NGUITools.AddChild(this.ProgressiveInviteContainer, this.ProgressiveInviteItemPrefab);
			gameObject.transform.localPosition = this.rewardPlaceholders[num4].localPosition;
			ProgressiveInviteCardItemController component = gameObject.GetComponent<ProgressiveInviteCardItemController>();
			this.progressiveInviteItemControllers.Add(component);
			ProgressiveInviteCardItemController.BlueBackgroundConfig blueBackgroundConfig = new ProgressiveInviteCardItemController.BlueBackgroundConfig();
			blueBackgroundConfig.left = ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Solid;
			blueBackgroundConfig.right = ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.None;
			if (i == num2)
			{
				blueBackgroundConfig.left = ((i != 0) ? ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Faded : ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.None);
			}
			else if (i == num3)
			{
				blueBackgroundConfig.right = ((i != progressiveInviteManager.Nodes.Count - 1) ? ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Faded : ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.None);
			}
			component.Init(progressiveInviteManager.Nodes[i], previous, blueBackgroundConfig);
			previous = component;
			gameObject.transform.localScale *= 1.5f;
			num4++;
			i++;
		}
		int friendRequiredLevelToClaim = instance.ProgressiveInviteManager.FriendRequiredLevelToClaim;
		if (friendRequiredLevelToClaim > 0)
		{
			LevelData levelById = instance.LevelsEpisodes.GetLevelById(friendRequiredLevelToClaim);
			this.requirementLevel.GetComponentInChildren<UILabel>().SetKey("tid_invite_popup_facebook_level_requirement", false, new string[]
			{
				levelById.lvlworld.ToString(),
				levelById.NodeId.ToString()
			});
		}
		else
		{
			this.requirementFacebook.transform.position = (this.requirementFacebook.transform.position + this.requirementLevel.transform.position) * 0.5f;
			this.requirementLevel.SetRecursiveActive(false);
		}
	}

	// Token: 0x06005148 RID: 20808 RVA: 0x00176140 File Offset: 0x00174340
	public override void OnClose()
	{
		SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		base.OnClose();
	}

	// Token: 0x06005149 RID: 20809 RVA: 0x00176154 File Offset: 0x00174354
	public void OnInvite()
	{
		if (ServiceLocator.Instance.HttpManager.FacebookIsConnected())
		{
			this.DoInvite();
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.settings.connectToFacebook(new Action(this.DoInvite));
		}
	}

	// Token: 0x0600514A RID: 20810 RVA: 0x001761A0 File Offset: 0x001743A0
	public void DoInvite()
	{
		FacebookInviteHelper.Instance.Invite("ProgressiveInvite", new FacebookInviteHelper.ResultDelegate(this.OnInviteResult), base.transform.position);
	}

	// Token: 0x0600514B RID: 20811 RVA: 0x001761D4 File Offset: 0x001743D4
	private void OnInviteResult(bool success, int amount)
	{
		if (success)
		{
			this.OnClose();
		}
	}

	// Token: 0x04004198 RID: 16792
	private const string TidInvitePopupFacebookLevelRequirement = "tid_invite_popup_facebook_level_requirement";

	// Token: 0x04004199 RID: 16793
	public UITexture happyDragonBodyUITexture;

	// Token: 0x0400419A RID: 16794
	public UITexture happyDragonLeftHandUITexture;

	// Token: 0x0400419B RID: 16795
	public UITexture happyDragonRightHandUITexture;

	// Token: 0x0400419C RID: 16796
	public Transform[] rewardPlaceholders;

	// Token: 0x0400419D RID: 16797
	public GameObject ProgressiveInviteContainer;

	// Token: 0x0400419E RID: 16798
	public GameObject ProgressiveInviteItemPrefab;

	// Token: 0x0400419F RID: 16799
	private List<ProgressiveInviteCardItemController> progressiveInviteItemControllers;

	// Token: 0x040041A0 RID: 16800
	public GameObject requirementFacebook;

	// Token: 0x040041A1 RID: 16801
	public GameObject requirementLevel;
}
