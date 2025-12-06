using System;

// Token: 0x02000AF8 RID: 2808
public class CinematicScenesData
{
	// Token: 0x06005336 RID: 21302 RVA: 0x0017EC64 File Offset: 0x0017CE64
	public CinematicScenesData(int idCinematic, int idLevel, string episodeId, string sceneName)
	{
		this.IdCinematic = idCinematic;
		this.IdLevel = idLevel;
		this.EpisodeId = episodeId;
		this.SceneName = sceneName;
	}

	// Token: 0x17000947 RID: 2375
	// (get) Token: 0x06005338 RID: 21304 RVA: 0x0017ECA0 File Offset: 0x0017CEA0
	// (set) Token: 0x06005337 RID: 21303 RVA: 0x0017EC94 File Offset: 0x0017CE94
	public int IdCinematic { get; private set; }

	// Token: 0x17000948 RID: 2376
	// (get) Token: 0x0600533A RID: 21306 RVA: 0x0017ECB4 File Offset: 0x0017CEB4
	// (set) Token: 0x06005339 RID: 21305 RVA: 0x0017ECA8 File Offset: 0x0017CEA8
	public int IdLevel { get; private set; }

	// Token: 0x17000949 RID: 2377
	// (get) Token: 0x0600533C RID: 21308 RVA: 0x0017ECC8 File Offset: 0x0017CEC8
	// (set) Token: 0x0600533B RID: 21307 RVA: 0x0017ECBC File Offset: 0x0017CEBC
	public string EpisodeId { get; private set; }

	// Token: 0x1700094A RID: 2378
	// (get) Token: 0x0600533E RID: 21310 RVA: 0x0017ECDC File Offset: 0x0017CEDC
	// (set) Token: 0x0600533D RID: 21309 RVA: 0x0017ECD0 File Offset: 0x0017CED0
	public string SceneName { get; private set; }
}
