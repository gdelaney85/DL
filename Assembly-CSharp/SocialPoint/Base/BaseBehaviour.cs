using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004A3 RID: 1187
	public class BaseBehaviour : MonoBehaviour
	{
		// Token: 0x060026D9 RID: 9945 RVA: 0x000B8F3C File Offset: 0x000B713C
		public I GetInterfaceComponent<I>() where I : class
		{
			return base.gameObject.GetInterfaceComponent<I>();
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x000B8F4C File Offset: 0x000B714C
		public List<I> GetInterfaceComponentsInChildren<I>() where I : class
		{
			return base.gameObject.GetInterfaceComponentsInChildren<I>();
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x000B8F5C File Offset: 0x000B715C
		public List<I> FindObjectsOfInterface<I>() where I : class
		{
			return GameObjectExtension.FindObjectsOfInterface<I>();
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x000B8F64 File Offset: 0x000B7164
		public T GetSafeComponent<T>() where T : MonoBehaviour
		{
			return base.gameObject.GetSafeComponent<T>();
		}
	}
}
