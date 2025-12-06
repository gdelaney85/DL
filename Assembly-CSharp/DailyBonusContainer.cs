using System;
using UnityEngine;

// Token: 0x02000CE7 RID: 3303
public class DailyBonusContainer : MonoBehaviour
{
	// Token: 0x06006183 RID: 24963 RVA: 0x001C5860 File Offset: 0x001C3A60
	public void Init(DailybonusData dailyBonusData)
	{
		bool flag = dailyBonusData.Reward.TypeResource == GameResourcesManager.ResourceType.GEMS;
		this.LabelDay.SetKey("tid_dailybonus_day_format2", true, new string[]
		{
			dailyBonusData.Day.ToString()
		});
		this.LabelDay.color = ((!dailyBonusData.Processed && !dailyBonusData.IsCurrent) ? ColorHelper.kDLColorGrey : ColorHelper.kDLColorDarkGrey);
		if (flag)
		{
			this.LabelResourceGem.SetText("x" + PrototypeHelper.FormatValueWithPoints(dailyBonusData.Reward.Value), false);
		}
		this.LabelResourceGem.gameObject.SetActive(flag);
		this.SpriteResourceGem.gameObject.SetActive(flag);
		this.SpriteResource.gameObject.SetActive(!flag);
		this.SpriteTick.gameObject.SetActive(dailyBonusData.IsCurrent);
		this.SpriteResource.spriteName = GameResourcesManager.GetIconResource(dailyBonusData.Reward);
		this.LabelNext.gameObject.SetActive(dailyBonusData.IsNext);
	}

	// Token: 0x0400533D RID: 21309
	public UILabel LabelDay;

	// Token: 0x0400533E RID: 21310
	public UILabel LabelResourceGem;

	// Token: 0x0400533F RID: 21311
	public UISprite SpriteResourceGem;

	// Token: 0x04005340 RID: 21312
	public UISprite SpriteTick;

	// Token: 0x04005341 RID: 21313
	public UISprite SpriteResource;

	// Token: 0x04005342 RID: 21314
	public UILabel LabelNext;
}
