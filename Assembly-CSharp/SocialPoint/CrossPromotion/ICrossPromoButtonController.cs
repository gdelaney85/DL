using System;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004D9 RID: 1241
	public class ICrossPromoButtonController : MonoBehaviour
	{
		// Token: 0x06002908 RID: 10504 RVA: 0x000C0AF4 File Offset: 0x000BECF4
		public static ICrossPromoButtonController Create(CrossPromotionManager crossManager, Transform parent, bool rescale = false)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("CrossPromoButton") as GameObject);
			gameObject.transform.parent = parent;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<ICrossPromoButtonController>().Init(crossManager, rescale);
			return gameObject.GetComponent<ICrossPromoButtonController>();
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x000C0B58 File Offset: 0x000BED58
		public virtual void Init(CrossPromotionManager crossManager, bool rescale)
		{
			this._cpm = crossManager;
			this._cpm.SendIconImpressedEvent();
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x000C0B6C File Offset: 0x000BED6C
		public void OnPressButton()
		{
			this._cpm.SendIconClickedEvent();
			this._cpm.TryOpenPopup();
		}

		// Token: 0x04001D5C RID: 7516
		protected CrossPromotionManager _cpm;
	}
}
