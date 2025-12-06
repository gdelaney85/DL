using System;
using UnityEngine;

// Token: 0x02000A81 RID: 2689
public class GUIMainRewardRoom : MonoBehaviour
{
	// Token: 0x06004F4E RID: 20302 RVA: 0x00168354 File Offset: 0x00166554
	private void Start()
	{
		GameRoomRewardController.instance.GUIMain = this;
		this.Reset();
		this.UpdateNumReward();
	}

	// Token: 0x06004F4F RID: 20303 RVA: 0x00168370 File Offset: 0x00166570
	public void Reset()
	{
		this.wellDoneWidget.gameObject.SetActive(false);
		this.labelGiftToOpen.gameObject.SetActive(true);
		this.backgroundTitle.gameObject.SetActive(true);
	}

	// Token: 0x06004F50 RID: 20304 RVA: 0x001683B0 File Offset: 0x001665B0
	public void UpdateNumReward()
	{
		this.labelGiftToOpen.SetKey("tid_reward_room_gift", false, new string[]
		{
			(GameRoomRewardController.instance.RewardToOpen - GameRoomRewardController.instance.RewardOpened).ToString()
		});
	}

	// Token: 0x06004F51 RID: 20305 RVA: 0x001683F4 File Offset: 0x001665F4
	public void InstantiateParticleReward(ResourceData data)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelFeedReward")) as GameObject;
		gameObject.transform.SetParent(this.containerReward.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.GetComponentInChildren<UILabel>().SetText("x" + PrototypeHelper.FormatValueWithPoints(data.Value), false);
		gameObject.transform.GetComponentInChildren<UISprite>().spriteName = GameResourcesManager.GetIconResource(data);
	}

	// Token: 0x06004F52 RID: 20306 RVA: 0x00168488 File Offset: 0x00166688
	public void HideTitle()
	{
		this.labelGiftToOpen.gameObject.SetActive(false);
		this.backgroundTitle.gameObject.SetActive(false);
	}

	// Token: 0x06004F53 RID: 20307 RVA: 0x001684B8 File Offset: 0x001666B8
	public void AppearRewards()
	{
		this.wellDoneWidget.gameObject.SetActive(true);
	}

	// Token: 0x04003EFB RID: 16123
	public UIWidget containerReward;

	// Token: 0x04003EFC RID: 16124
	public UIWidget wellDoneWidget;

	// Token: 0x04003EFD RID: 16125
	public UILabel labelGiftToOpen;

	// Token: 0x04003EFE RID: 16126
	public UIWidget backgroundTitle;
}
