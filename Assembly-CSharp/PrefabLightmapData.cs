using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008A7 RID: 2215
public class PrefabLightmapData : MonoBehaviour
{
	// Token: 0x06003F11 RID: 16145 RVA: 0x0010E254 File Offset: 0x0010C454
	private void Awake()
	{
		PrefabLightmapData.ApplyLightmaps(this.m_RendererInfo, this.m_Lightmaps, this.m_Lightmaps2);
	}

	// Token: 0x06003F12 RID: 16146 RVA: 0x0010E270 File Offset: 0x0010C470
	private void Start()
	{
		StaticBatchingUtility.Combine(base.gameObject);
	}

	// Token: 0x06003F13 RID: 16147 RVA: 0x0010E280 File Offset: 0x0010C480
	private static void ApplyLightmaps(List<PrefabLightmapData.RendererInfo> rendererInfo, Texture2D[] lightmaps, Texture2D[] lightmaps2)
	{
		int num = 0;
		if (rendererInfo == null || rendererInfo.Count == 0)
		{
			return;
		}
		LightmapData[] lightmaps3 = LightmapSettings.lightmaps;
		List<LightmapData> list = new List<LightmapData>();
		int[] array = new int[lightmaps.Length];
		for (int i = 0; i < lightmaps.Length; i++)
		{
			bool flag = false;
			for (int j = 0; j < lightmaps3.Length; j++)
			{
				if (lightmaps[i] == lightmaps3[j].lightmapFar)
				{
					array[i] = j;
					flag = true;
				}
			}
			if (!flag)
			{
				array[i] = num + lightmaps3.Length;
				list.Add(new LightmapData
				{
					lightmapFar = lightmaps[i],
					lightmapNear = lightmaps2[i]
				});
				num++;
			}
		}
		LightmapData[] array2 = new LightmapData[lightmaps3.Length + list.Count];
		lightmaps3.CopyTo(array2, 0);
		if (num > 0)
		{
			for (int k = 0; k < list.Count; k++)
			{
				array2[k + lightmaps3.Length] = new LightmapData();
				array2[k + lightmaps3.Length].lightmapFar = list[k].lightmapFar;
				array2[k + lightmaps3.Length].lightmapNear = list[k].lightmapNear;
			}
		}
		PrefabLightmapData.ApplyRendererInfo(rendererInfo, array);
		LightmapSettings.lightmaps = array2;
	}

	// Token: 0x06003F14 RID: 16148 RVA: 0x0010E3D8 File Offset: 0x0010C5D8
	private static void ApplyRendererInfo(List<PrefabLightmapData.RendererInfo> infos, int[] arrayOffsetIndex)
	{
		for (int i = 0; i < infos.Count; i++)
		{
			PrefabLightmapData.RendererInfo rendererInfo = infos[i];
			foreach (Renderer renderer in rendererInfo.renderer)
			{
				renderer.lightmapIndex = arrayOffsetIndex[rendererInfo.lightmapIndex];
				renderer.lightmapScaleOffset = rendererInfo.lightmapOffsetScale;
			}
		}
	}

	// Token: 0x0400314A RID: 12618
	[SerializeField]
	private List<PrefabLightmapData.RendererInfo> m_RendererInfo;

	// Token: 0x0400314B RID: 12619
	[SerializeField]
	private Texture2D[] m_Lightmaps;

	// Token: 0x0400314C RID: 12620
	[SerializeField]
	private Texture2D[] m_Lightmaps2;

	// Token: 0x0400314D RID: 12621
	[SerializeField]
	public static string LIGHTMAP_RESOURCE_PATH = "Assets/Resources/Lightmaps/";

	// Token: 0x020008A8 RID: 2216
	[Serializable]
	private struct RendererInfo
	{
		// Token: 0x0400314E RID: 12622
		public List<Renderer> renderer;

		// Token: 0x0400314F RID: 12623
		public int lightmapIndex;

		// Token: 0x04003150 RID: 12624
		public Vector4 lightmapOffsetScale;
	}

	// Token: 0x020008A9 RID: 2217
	[Serializable]
	private struct Texture2D_Remap
	{
		// Token: 0x04003151 RID: 12625
		public int originalLightmapIndex;

		// Token: 0x04003152 RID: 12626
		public Texture2D originalLightmap;

		// Token: 0x04003153 RID: 12627
		public Texture2D lightmap;

		// Token: 0x04003154 RID: 12628
		public Texture2D lightmap2;
	}
}
