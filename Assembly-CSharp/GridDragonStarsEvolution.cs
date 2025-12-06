using System;
using UnityEngine;

// Token: 0x02000A91 RID: 2705
public class GridDragonStarsEvolution : MonoBehaviour
{
	// Token: 0x06004FFA RID: 20474 RVA: 0x0016C764 File Offset: 0x0016A964
	private void Start()
	{
		if (this._dragonUser == null || this.starDragon == null || this.starDragonGrid == null)
		{
			return;
		}
		int num = Mathf.Min(this._dragonUser.CapEvolution + ((this.typeEvolution != GridDragonStarsEvolution.TypeEvolution.CURRENT) ? 1 : 0), 8);
		int capStar = num / 3;
		int num2 = num % 3;
		for (int i = 0; i <= num2; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.starDragon.gameObject);
			gameObject.SetActive(true);
			this.SwitchStar(capStar, gameObject.GetComponent<UISprite>());
			NGUITools.AddChild(this.starDragonGrid.gameObject, gameObject);
		}
		this.starDragonGrid.Reposition();
	}

	// Token: 0x06004FFB RID: 20475 RVA: 0x0016C824 File Offset: 0x0016AA24
	private void SwitchStar(int capStar, UISprite sprite)
	{
		switch (capStar)
		{
		case 0:
			sprite.spriteName = "ic-star_bronze";
			break;
		case 1:
			sprite.spriteName = "ic-star_silver";
			break;
		case 2:
			sprite.spriteName = "ic-rate";
			break;
		}
	}

	// Token: 0x06004FFC RID: 20476 RVA: 0x0016C87C File Offset: 0x0016AA7C
	public void SetDragon(DragonUserState dragon)
	{
		this._dragonUser = dragon;
	}

	// Token: 0x04003FB9 RID: 16313
	public UIGrid starDragonGrid;

	// Token: 0x04003FBA RID: 16314
	public UISprite starDragon;

	// Token: 0x04003FBB RID: 16315
	public GridDragonStarsEvolution.TypeEvolution typeEvolution;

	// Token: 0x04003FBC RID: 16316
	private DragonUserState _dragonUser;

	// Token: 0x02000A92 RID: 2706
	public enum TypeEvolution
	{
		// Token: 0x04003FBE RID: 16318
		CURRENT,
		// Token: 0x04003FBF RID: 16319
		NEXT
	}
}
