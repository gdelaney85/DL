using System;
using UnityEngine;

// Token: 0x02000BB2 RID: 2994
public class LazyComponent<T> where T : Component
{
	// Token: 0x17000AE7 RID: 2791
	// (get) Token: 0x060059DB RID: 23003 RVA: 0x00198F14 File Offset: 0x00197114
	public T Value
	{
		get
		{
			if (this._cache == null)
			{
				this._cache = this.CreateInstance();
			}
			return this._cache;
		}
	}

	// Token: 0x060059DC RID: 23004 RVA: 0x00198F4C File Offset: 0x0019714C
	protected virtual T CreateInstance()
	{
		return UnityEngine.Object.FindObjectOfType<T>();
	}

	// Token: 0x04004B0D RID: 19213
	private T _cache;
}
