using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000ABE RID: 2750
public class ProgressiveInviteCardItemController : MonoBehaviour
{
	// Token: 0x06005159 RID: 20825 RVA: 0x0017655C File Offset: 0x0017475C
	public void Init(ProgressiveInviteManager.Node node, ProgressiveInviteCardItemController previous, ProgressiveInviteCardItemController.BlueBackgroundConfig blueStyle = null)
	{
		this._previous = previous;
		this._node = node;
		UISprite x = (!this.isClaimed) ? null : this.getPathSprite();
		this.resourceSprite.gameObject.SetActive(!this.isClaimed && (!this.isDragon && !this.isSkin));
		this.amountContainer.gameObject.SetActive(!this.isClaimed && !this.isSingleReward);
		this.skinMask.gameObject.SetActive(this.isSkin);
		this.dragonSkinController.gameObject.SetActive(!this.isClaimed && (this.isDragon || this.isSkin));
		this.skinMask.gameObject.SetActive(!this.isClaimed && this.isSkin);
		this.claimedNodeBg.gameObject.SetActive(this.isClaimed);
		this.claimedNodePathRigth.gameObject.SetActive(this.isClaimed && x == this.claimedNodePathRigth);
		this.claimedNodePathLeft.gameObject.SetActive(this.isClaimed && x == this.claimedNodePathLeft);
		this.claimedNodePathDown.gameObject.SetActive(this.isClaimed && x == this.claimedNodePathDown);
		this.claimedTick.gameObject.SetActive(this.isClaimed);
		this.blueNodeBg.gameObject.SetActive(blueStyle != null);
		this.blueNodePathRight.gameObject.SetActive(blueStyle != null && blueStyle.right == ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Solid);
		this.blueNodePathLeft.gameObject.SetActive(blueStyle != null && blueStyle.left == ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Solid);
		this.blueNodePathRighGradient.gameObject.SetActive(blueStyle != null && blueStyle.right == ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Faded);
		this.blueNodePathLeftGradient.gameObject.SetActive(blueStyle != null && blueStyle.left == ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Faded);
		this.UpdateReward();
		bool flag = !this.isClaimed && (this._previous == null || this._previous.isClaimed);
		if (flag)
		{
			this.EnableScaleRewardAnimation();
		}
	}

	// Token: 0x0600515A RID: 20826 RVA: 0x001767E0 File Offset: 0x001749E0
	private void UpdateReward()
	{
		if (this.isDragon || this.isSkin)
		{
			SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(this._node.reward.Type);
			this.dragonSkinController.SetSkinDragon(dragonSkinsByUniqueSkinId);
		}
		else
		{
			this.resourceSprite.spriteName = GameResourcesManager.GetIconResource(this._node.reward);
			this.amountContainer.GetComponentInChildren<UILabel>().SetText(this._node.reward.Value.ToString(), false);
		}
	}

	// Token: 0x0600515B RID: 20827 RVA: 0x00176874 File Offset: 0x00174A74
	private UISprite getPathSprite()
	{
		if (this._previous == null)
		{
			return null;
		}
		Vector3 vector = this._previous.transform.position - base.transform.position;
		if (Mathf.Abs(vector.x) <= Mathf.Abs(vector.y))
		{
			return this.claimedNodePathDown;
		}
		if (vector.x > 0f)
		{
			return this.claimedNodePathRigth;
		}
		return this.claimedNodePathLeft;
	}

	// Token: 0x170008F9 RID: 2297
	// (get) Token: 0x0600515C RID: 20828 RVA: 0x001768F8 File Offset: 0x00174AF8
	private bool isDragon
	{
		get
		{
			return this._node.isDragon;
		}
	}

	// Token: 0x170008FA RID: 2298
	// (get) Token: 0x0600515D RID: 20829 RVA: 0x00176908 File Offset: 0x00174B08
	private bool isSkin
	{
		get
		{
			return this._node.isSkin;
		}
	}

	// Token: 0x170008FB RID: 2299
	// (get) Token: 0x0600515E RID: 20830 RVA: 0x00176918 File Offset: 0x00174B18
	private bool isSingleReward
	{
		get
		{
			return this._node.isSingleReward;
		}
	}

	// Token: 0x170008FC RID: 2300
	// (get) Token: 0x0600515F RID: 20831 RVA: 0x00176928 File Offset: 0x00174B28
	public bool isClaimed
	{
		get
		{
			return this._node.claimed;
		}
	}

	// Token: 0x06005160 RID: 20832 RVA: 0x00176938 File Offset: 0x00174B38
	public IEnumerator PlayClaimAnimation(EventDelegate.Callback callback)
	{
		if (this._claimAnimationObjects == null)
		{
			this._claimAnimationObjects = new ProgressiveInviteCardItemController.ClaimAnimationObjects();
		}
		if (this.isDragon || this.isSkin)
		{
			this._claimAnimationObjects.toHide.Add(this.dragonSkinController.gameObject);
			if (this.isSkin)
			{
				this._claimAnimationObjects.toHide.Add(this.skinMask.gameObject);
			}
		}
		else
		{
			this._claimAnimationObjects.toHide.Add(this.resourceSprite.gameObject);
			this._claimAnimationObjects.toHide.Add(this.amountContainer);
		}
		this._claimAnimationObjects.toShow.Add(this.claimedNodeBg.gameObject);
		UISprite pathSprite = this.getPathSprite();
		if (pathSprite)
		{
			this._claimAnimationObjects.toShow.Add(pathSprite.gameObject);
		}
		this._claimAnimationObjects.toShow.Add(this.claimedTick.gameObject);
		for (int i = 0; i < this._claimAnimationObjects.toShow.Count; i++)
		{
			this._claimAnimationObjects.toShow[i].SetActive(true);
			TweenAlpha tween = TweenAlpha.Begin(this._claimAnimationObjects.toShow[i], 0.5f, 1f);
			tween.from = 0f;
		}
		for (int j = 0; j < this._claimAnimationObjects.toHide.Count; j++)
		{
			TweenAlpha tween2 = TweenAlpha.Begin(this._claimAnimationObjects.toHide[j], 0.25f, 0f);
			tween2.from = 1f;
		}
		TweenScale tween3 = TweenScale.Begin(this.claimedTick.gameObject, 0.5f, this.claimedTick.transform.localScale);
		tween3.method = UITweener.Method.EaseIn;
		tween3.from = this.claimedTick.transform.localScale * 1.3f;
		yield return new WaitForSeconds(0.5f);
		MasterAudio.PlaySoundAndForget("UIUnlockBoss", 1f, null, 0f, null);
		DLPrefabHelper.InstantiatePanelFeedRewardExtended(base.gameObject, this._node.reward, 0f);
		if (callback != null)
		{
			callback();
		}
		this._claimAnimationObjects.Clear();
		yield break;
	}

	// Token: 0x06005161 RID: 20833 RVA: 0x00176964 File Offset: 0x00174B64
	public void EnableScaleRewardAnimation()
	{
		this.rewardTweenScale.enabled = true;
	}

	// Token: 0x040041B9 RID: 16825
	public UISprite resourceSprite;

	// Token: 0x040041BA RID: 16826
	public GameObject amountContainer;

	// Token: 0x040041BB RID: 16827
	public ContainerDragonBookSkin dragonSkinController;

	// Token: 0x040041BC RID: 16828
	public UISprite skinMask;

	// Token: 0x040041BD RID: 16829
	public UISprite claimedNodeBg;

	// Token: 0x040041BE RID: 16830
	public UISprite claimedNodePathRigth;

	// Token: 0x040041BF RID: 16831
	public UISprite claimedNodePathLeft;

	// Token: 0x040041C0 RID: 16832
	public UISprite claimedNodePathDown;

	// Token: 0x040041C1 RID: 16833
	public UISprite claimedTick;

	// Token: 0x040041C2 RID: 16834
	public UISprite blueNodePathRight;

	// Token: 0x040041C3 RID: 16835
	public UISprite blueNodePathRighGradient;

	// Token: 0x040041C4 RID: 16836
	public UISprite blueNodePathLeft;

	// Token: 0x040041C5 RID: 16837
	public UISprite blueNodePathLeftGradient;

	// Token: 0x040041C6 RID: 16838
	public UISprite blueNodeBg;

	// Token: 0x040041C7 RID: 16839
	public TweenScale rewardTweenScale;

	// Token: 0x040041C8 RID: 16840
	private ProgressiveInviteManager.Node _node;

	// Token: 0x040041C9 RID: 16841
	private ProgressiveInviteCardItemController _previous;

	// Token: 0x040041CA RID: 16842
	private ProgressiveInviteCardItemController.ClaimAnimationObjects _claimAnimationObjects;

	// Token: 0x02000ABF RID: 2751
	public class BlueBackgroundConfig
	{
		// Token: 0x040041CB RID: 16843
		public ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle left;

		// Token: 0x040041CC RID: 16844
		public ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle right;

		// Token: 0x02000AC0 RID: 2752
		public enum PathStyle
		{
			// Token: 0x040041CE RID: 16846
			None,
			// Token: 0x040041CF RID: 16847
			Solid,
			// Token: 0x040041D0 RID: 16848
			Faded
		}
	}

	// Token: 0x02000AC1 RID: 2753
	private class ClaimAnimationObjects
	{
		// Token: 0x06005163 RID: 20835 RVA: 0x0017697C File Offset: 0x00174B7C
		public ClaimAnimationObjects()
		{
			this.toShow = new List<GameObject>();
			this.toHide = new List<GameObject>();
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x0017699C File Offset: 0x00174B9C
		public void Clear()
		{
			this.toShow.Clear();
			this.toHide.Clear();
		}

		// Token: 0x040041D1 RID: 16849
		public List<GameObject> toShow;

		// Token: 0x040041D2 RID: 16850
		public List<GameObject> toHide;
	}
}
