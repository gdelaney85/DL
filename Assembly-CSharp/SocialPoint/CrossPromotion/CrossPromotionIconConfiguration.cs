using System;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004D7 RID: 1239
	public class CrossPromotionIconConfiguration : MonoBehaviour
	{
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060028D4 RID: 10452 RVA: 0x000BFAA0 File Offset: 0x000BDCA0
		public Texture[] Textures
		{
			get
			{
				return this._textures;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060028D5 RID: 10453 RVA: 0x000BFAA8 File Offset: 0x000BDCA8
		public float FrameDelay
		{
			get
			{
				return this._frameDelay;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x000BFAB0 File Offset: 0x000BDCB0
		public float StartDelay
		{
			get
			{
				return this._startDelay;
			}
		}

		// Token: 0x04001D3D RID: 7485
		[SerializeField]
		private Texture[] _textures;

		// Token: 0x04001D3E RID: 7486
		[SerializeField]
		private float _frameDelay = 0.0333f;

		// Token: 0x04001D3F RID: 7487
		[SerializeField]
		private float _startDelay;
	}
}
