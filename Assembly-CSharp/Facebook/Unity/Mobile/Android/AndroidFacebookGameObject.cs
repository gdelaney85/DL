using System;
using UnityEngine;

namespace Facebook.Unity.Mobile.Android
{
	// Token: 0x0200008D RID: 141
	internal class AndroidFacebookGameObject : MobileFacebookGameObject
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x0001E974 File Offset: 0x0001CB74
		protected override void OnAwake()
		{
			AndroidJNIHelper.debug = Debug.isDebugBuild;
		}
	}
}
