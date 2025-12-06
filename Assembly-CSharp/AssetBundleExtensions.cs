using System;
using UnityEngine;

// Token: 0x020001F6 RID: 502
public static class AssetBundleExtensions
{
	// Token: 0x06001058 RID: 4184 RVA: 0x000321A8 File Offset: 0x000303A8
	public static SPAssetBundleRequest LoadAsyncAndLinkBehaviours(this AssetBundle bundle, string name, Type type)
	{
		return new SPAssetBundleRequest
		{
			bundle = bundle,
			name = name,
			type = type
		};
	}
}
