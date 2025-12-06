using System;
using SocialPoint.AssetSerializer.Helpers;
using UnityEngine;

// Token: 0x02000200 RID: 512
public class JSONSceneContainer : MonoBehaviour
{
	// Token: 0x060010A9 RID: 4265 RVA: 0x00034428 File Offset: 0x00032628
	private void Awake()
	{
		BuildUnityObjectAnnotatorSingleton.ReadMapperFromSceneContainer(this.serializedAssets, this.serializedAssetIDs);
		ComponentHelper.DeserializeScene(this);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040009AE RID: 2478
	public TextAsset serializationJSONData;

	// Token: 0x040009AF RID: 2479
	public GameObject[] rootGameObjects;

	// Token: 0x040009B0 RID: 2480
	public int[] rootGameObjectIDs;

	// Token: 0x040009B1 RID: 2481
	public UnityEngine.Object[] serializedAssets;

	// Token: 0x040009B2 RID: 2482
	public int[] serializedAssetIDs;
}
