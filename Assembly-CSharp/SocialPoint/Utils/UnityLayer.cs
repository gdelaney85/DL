using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005B5 RID: 1461
	[Serializable]
	public class UnityLayer
	{
		// Token: 0x06003248 RID: 12872 RVA: 0x000D9F68 File Offset: 0x000D8168
		public void Set(int layerIndex)
		{
			if (layerIndex > 0 && layerIndex < 32)
			{
				this.LayerIndex = layerIndex;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06003249 RID: 12873 RVA: 0x000D9F80 File Offset: 0x000D8180
		public int Mask
		{
			get
			{
				return 1 << this.LayerIndex;
			}
		}

		// Token: 0x040022B5 RID: 8885
		[SerializeField]
		public int LayerIndex;
	}
}
