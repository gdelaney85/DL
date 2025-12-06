using System;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004DC RID: 1244
	public class NGUICrossPromoButtonController : ICrossPromoButtonController
	{
		// Token: 0x06002927 RID: 10535 RVA: 0x000C0F4C File Offset: 0x000BF14C
		public override void Init(CrossPromotionManager crossManager, bool rescale)
		{
			base.Init(crossManager, rescale);
			rescale = (rescale && base.transform.parent != null);
			if (rescale)
			{
				UIWidget component = base.transform.parent.GetComponent<UIWidget>();
				if (component != null)
				{
					UIWidget component2 = base.GetComponent<UIWidget>();
					component2.height = component.height;
				}
				else
				{
					Debug.LogError("Parent " + base.transform.parent.name + " must have a component UIWidget to rescale");
				}
			}
			this.ButtonTexture.mainTexture = this._cpm.GetIconImage();
		}

		// Token: 0x04001D73 RID: 7539
		public UITexture ButtonTexture;
	}
}
