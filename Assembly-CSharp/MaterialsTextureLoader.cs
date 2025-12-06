using System;
using System.IO;
using Spine;
using UnityEngine;

// Token: 0x0200040C RID: 1036
public class MaterialsTextureLoader : TextureLoader
{
	// Token: 0x060022A6 RID: 8870 RVA: 0x000A2F24 File Offset: 0x000A1124
	public MaterialsTextureLoader(AtlasAsset atlasAsset)
	{
		this.atlasAsset = atlasAsset;
	}

	// Token: 0x060022A7 RID: 8871 RVA: 0x000A2F34 File Offset: 0x000A1134
	public void Load(AtlasPage page, string path)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		Material material = null;
		foreach (Material material2 in this.atlasAsset.materials)
		{
			if (material2.mainTexture == null)
			{
				Debug.LogError("Material is missing texture: " + material2.name, material2);
				return;
			}
			if (material2.mainTexture.name == fileNameWithoutExtension)
			{
				material = material2;
				break;
			}
		}
		if (material == null)
		{
			Debug.LogError("Material with texture name \"" + fileNameWithoutExtension + "\" not found for atlas asset: " + this.atlasAsset.name, this.atlasAsset);
			return;
		}
		page.rendererObject = material;
		if (page.width == 0 || page.height == 0)
		{
			page.width = material.mainTexture.width;
			page.height = material.mainTexture.height;
		}
	}

	// Token: 0x060022A8 RID: 8872 RVA: 0x000A302C File Offset: 0x000A122C
	public void Unload(object texture)
	{
	}

	// Token: 0x040019CD RID: 6605
	private AtlasAsset atlasAsset;
}
