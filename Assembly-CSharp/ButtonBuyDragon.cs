using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000CD5 RID: 3285
public class ButtonBuyDragon : MonoBehaviour
{
	// Token: 0x060060ED RID: 24813 RVA: 0x001C2548 File Offset: 0x001C0748
	private void Start()
	{
		this._costD = GameData.Instance.GetDragonById(this.IdDragon).Cost;
		if (this._costD.CostType == CostDragon.UseToBuy.COINS)
		{
			this.CheckPrize(this._costD);
		}
		else
		{
			this.CheckPrize(this._costD);
		}
	}

	// Token: 0x060060EE RID: 24814 RVA: 0x001C25A0 File Offset: 0x001C07A0
	private void CheckPrize(CostDragon costD)
	{
		this.PrizeLabel.SetText(costD.Quantity + string.Empty, false);
		if (costD.CostType == CostDragon.UseToBuy.GEMS)
		{
			this.CoinSprite.spriteName = "gem";
		}
	}

	// Token: 0x060060EF RID: 24815 RVA: 0x001C25EC File Offset: 0x001C07EC
	public void Buy()
	{
		if (this._costD.CostType != CostDragon.UseToBuy.COINS || UserState.Instance.Coins >= this._costD.Quantity)
		{
			if (this._costD.CostType != CostDragon.UseToBuy.GEMS || UserState.Instance.Gems >= this._costD.Quantity)
			{
				BoxCollider component = base.gameObject.GetComponent<BoxCollider>();
				if (component != null)
				{
					component.enabled = false;
				}
				bool flag = UserState.Instance.BuyDragon(this.IdDragon);
				SharedDataDragon.Instance.nodeMapController.CheckUnlockedDragon();
				if (flag)
				{
					base.StartCoroutine(this.buyButtonEffect());
				}
			}
		}
	}

	// Token: 0x060060F0 RID: 24816 RVA: 0x001C26AC File Offset: 0x001C08AC
	private IEnumerator buyButtonEffect()
	{
		yield return new WaitForSeconds(0.2f);
		this.CDB.ReloadButton();
		yield break;
	}

	// Token: 0x04005289 RID: 21129
	public UIButton button;

	// Token: 0x0400528A RID: 21130
	public UISprite CoinSprite;

	// Token: 0x0400528B RID: 21131
	public UILabel PrizeLabel;

	// Token: 0x0400528C RID: 21132
	[HideInInspector]
	public int IdDragon;

	// Token: 0x0400528D RID: 21133
	[HideInInspector]
	public ContainerDragonBook CDB;

	// Token: 0x0400528E RID: 21134
	private CostDragon _costD;
}
