using System;

// Token: 0x02000B53 RID: 2899
public class OverrideDragonsLevelsData
{
	// Token: 0x06005747 RID: 22343 RVA: 0x00189990 File Offset: 0x00187B90
	public OverrideDragonsLevelsData(int levelId, int dragonIdOverride)
	{
		this.LevelId = levelId;
		this.DragonIdOverride = dragonIdOverride;
	}

	// Token: 0x17000A9F RID: 2719
	// (get) Token: 0x06005749 RID: 22345 RVA: 0x001899B4 File Offset: 0x00187BB4
	// (set) Token: 0x06005748 RID: 22344 RVA: 0x001899A8 File Offset: 0x00187BA8
	public int LevelId { get; private set; }

	// Token: 0x17000AA0 RID: 2720
	// (get) Token: 0x0600574B RID: 22347 RVA: 0x001899C8 File Offset: 0x00187BC8
	// (set) Token: 0x0600574A RID: 22346 RVA: 0x001899BC File Offset: 0x00187BBC
	public int DragonIdOverride { get; private set; }
}
