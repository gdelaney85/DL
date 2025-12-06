using System;
using UnityEngine;

// Token: 0x02000AEF RID: 2799
public class VideoAdsGiftItemController : MonoBehaviour
{
	// Token: 0x060052D0 RID: 21200 RVA: 0x0017E1F0 File Offset: 0x0017C3F0
	public void Init(ResourceData rd, bool given, bool nextUnlock)
	{
		if (this._twa != null)
		{
			UnityEngine.Object.DestroyImmediate(this._twa);
		}
		this.Tick.SetActive(given);
		this.Gold.SetActive(rd.TypeResource == GameResourcesManager.ResourceType.GOLD);
		this.Gem.SetActive(rd.TypeResource == GameResourcesManager.ResourceType.GEMS);
		this.Gold.GetComponent<UISprite>().alpha = ((!given) ? 0.7f : 1f);
		this.Gem.GetComponent<UISprite>().alpha = 1f;
		if (nextUnlock && rd.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			this._twa = TweenAlpha.Begin(this.Gold, 1f, 1f);
			this._twa.from = 0.7f;
			this._twa.style = UITweener.Style.PingPong;
		}
		else if (nextUnlock && rd.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			this._twa = TweenAlpha.Begin(this.Gem, 0.5f, 1f);
			this._twa.from = 0.7f;
			this._twa.style = UITweener.Style.PingPong;
		}
	}

	// Token: 0x0400437A RID: 17274
	public GameObject Gold;

	// Token: 0x0400437B RID: 17275
	public GameObject Gem;

	// Token: 0x0400437C RID: 17276
	public GameObject Tick;

	// Token: 0x0400437D RID: 17277
	private TweenAlpha _twa;
}
