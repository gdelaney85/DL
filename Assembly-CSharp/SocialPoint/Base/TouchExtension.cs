using System;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004AA RID: 1194
	public static class TouchExtension
	{
		// Token: 0x06002713 RID: 10003 RVA: 0x000B9958 File Offset: 0x000B7B58
		public static Vector2 NormalizedDeltaPosition(this Touch touch)
		{
			Vector2 vector = touch.deltaPosition;
			if (touch.deltaTime > 0f)
			{
				vector *= Time.deltaTime / touch.deltaTime;
			}
			return vector;
		}
	}
}
