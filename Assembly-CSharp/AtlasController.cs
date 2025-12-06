using System;
using UnityEngine;

// Token: 0x02000D5A RID: 3418
public class AtlasController : MonoBehaviour
{
	// Token: 0x17000B6B RID: 2923
	// (get) Token: 0x0600656D RID: 25965 RVA: 0x001DC03C File Offset: 0x001DA23C
	public static AtlasController Instance
	{
		get
		{
			if (AtlasController._instance == null)
			{
				AtlasController._instance = UnityEngine.Object.FindObjectOfType<AtlasController>();
			}
			return AtlasController._instance;
		}
	}

	// Token: 0x0600656E RID: 25966 RVA: 0x001DC060 File Offset: 0x001DA260
	public void ChangeAtlasIfNeeded(UISprite sprite)
	{
		this.SetIfNeed(sprite, this.hdMapAtlas, "MapAtlas", "AndroidHDAtlas/MapAtlasHD");
	}

	// Token: 0x0600656F RID: 25967 RVA: 0x001DC07C File Offset: 0x001DA27C
	private void SetIfNeed(UISprite sprite, UIAtlas atlas, string nameAtlas, string pathAtlasHD)
	{
		if (this.first && GameData.IsValid)
		{
			this.first = false;
			this.needAtlasHD = (Application.platform.Equals(RuntimePlatform.Android) && RenderData.IsUltraTablet);
		}
		if (!GameData.IsValid || (GameData.IsValid && !this.needAtlasHD) || (sprite.atlas != null && sprite.atlas.name != nameAtlas))
		{
			return;
		}
		if (!atlas)
		{
			atlas = (Resources.Load(pathAtlasHD) as GameObject).GetComponent<UIAtlas>();
		}
		sprite.atlas = atlas;
	}

	// Token: 0x040056EF RID: 22255
	private const string mapAtlas = "MapAtlas";

	// Token: 0x040056F0 RID: 22256
	private const string mapAtlasHDPath = "AndroidHDAtlas/MapAtlasHD";

	// Token: 0x040056F1 RID: 22257
	private static AtlasController _instance;

	// Token: 0x040056F2 RID: 22258
	private UIAtlas hdMapAtlas;

	// Token: 0x040056F3 RID: 22259
	public bool needAtlasHD;

	// Token: 0x040056F4 RID: 22260
	private bool first = true;
}
