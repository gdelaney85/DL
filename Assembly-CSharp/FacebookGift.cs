using System;
using System.Text;

// Token: 0x02000B1C RID: 2844
public class FacebookGift
{
	// Token: 0x06005431 RID: 21553 RVA: 0x001811CC File Offset: 0x0017F3CC
	public FacebookGift()
	{
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("facebook_gift_dragon_id", "0");
		GlobalData globalByKey2 = GameData.Instance.GetGlobalByKey("facebook_gift_dragon_skin", "0");
		GlobalData globalByKey3 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_type_1", string.Empty);
		GlobalData globalByKey4 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_amount_1", string.Empty);
		GlobalData globalByKey5 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_type_2", string.Empty);
		GlobalData globalByKey6 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_amount_2", string.Empty);
		if (globalByKey == null || globalByKey2 == null)
		{
			return;
		}
		this.skinId = globalByKey2.AsInt;
		this.dragonId = globalByKey.AsInt;
		if (!string.IsNullOrEmpty(globalByKey3.Value) && !string.IsNullOrEmpty(globalByKey4.Value))
		{
			this.r1 = new ResourceData(globalByKey3.AsString, globalByKey4.AsInt, 0, 0);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.r1.Value);
			stringBuilder.Append(" ");
			stringBuilder.Append(GameResourcesManager.GetResourceLocalized(this.r1));
			this.r1Name = stringBuilder.ToString();
		}
		if (!string.IsNullOrEmpty(globalByKey5.Value) && !string.IsNullOrEmpty(globalByKey6.Value))
		{
			this.r2 = new ResourceData(globalByKey5.AsString, globalByKey6.AsInt, 0, 0);
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(this.r2.Value);
			stringBuilder2.Append(" ");
			stringBuilder2.Append(GameResourcesManager.GetResourceLocalized(this.r2));
			this.r2Name = stringBuilder2.ToString();
		}
		if (this.r1 == null && this.r2 != null)
		{
			this.r1 = this.r2;
			this.r2 = null;
			this.r1Name = this.r2Name;
			this.r2Name = null;
		}
		this.skinName = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(this.dragonId, this.skinId).Name;
	}

	// Token: 0x06005432 RID: 21554 RVA: 0x001813F4 File Offset: 0x0017F5F4
	public bool isValid()
	{
		return this.dragonId >= -1 && this.skinId >= -1;
	}

	// Token: 0x06005433 RID: 21555 RVA: 0x00181414 File Offset: 0x0017F614
	public int gemsAmount()
	{
		if (this.r1 != null && this.r1.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			return this.r1.Value;
		}
		if (this.r2 != null && this.r2.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			return this.r2.Value;
		}
		return 0;
	}

	// Token: 0x04004495 RID: 17557
	public int dragonId = -1;

	// Token: 0x04004496 RID: 17558
	public int skinId = -1;

	// Token: 0x04004497 RID: 17559
	public ResourceData r1;

	// Token: 0x04004498 RID: 17560
	public ResourceData r2;

	// Token: 0x04004499 RID: 17561
	public string skinName;

	// Token: 0x0400449A RID: 17562
	public string r1Name;

	// Token: 0x0400449B RID: 17563
	public string r2Name;
}
