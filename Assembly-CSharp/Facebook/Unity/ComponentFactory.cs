using System;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x02000078 RID: 120
	internal class ComponentFactory
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0001D160 File Offset: 0x0001B360
		private static GameObject FacebookGameObject
		{
			get
			{
				if (ComponentFactory.facebookGameObject == null)
				{
					ComponentFactory.facebookGameObject = new GameObject("UnityFacebookSDKPlugin");
				}
				return ComponentFactory.facebookGameObject;
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001D194 File Offset: 0x0001B394
		public static T GetComponent<T>(ComponentFactory.IfNotExist ifNotExist = ComponentFactory.IfNotExist.AddNew) where T : MonoBehaviour
		{
			GameObject gameObject = ComponentFactory.FacebookGameObject;
			T t = gameObject.GetComponent<T>();
			if (t == null && ifNotExist == ComponentFactory.IfNotExist.AddNew)
			{
				t = gameObject.AddComponent<T>();
			}
			return t;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001D1D0 File Offset: 0x0001B3D0
		public static T AddComponent<T>() where T : MonoBehaviour
		{
			return ComponentFactory.FacebookGameObject.AddComponent<T>();
		}

		// Token: 0x040005A5 RID: 1445
		public const string GameObjectName = "UnityFacebookSDKPlugin";

		// Token: 0x040005A6 RID: 1446
		private static GameObject facebookGameObject;

		// Token: 0x02000079 RID: 121
		internal enum IfNotExist
		{
			// Token: 0x040005A8 RID: 1448
			AddNew,
			// Token: 0x040005A9 RID: 1449
			ReturnNull
		}
	}
}
