using System;

// Token: 0x020001F9 RID: 505
public class BundleBuildState
{
	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06001061 RID: 4193 RVA: 0x00032554 File Offset: 0x00030754
	public bool PackageContainsLocalFile
	{
		get
		{
			return this.version.Equals(-1);
		}
	}

	// Token: 0x0400096D RID: 2413
	public string bundleName = string.Empty;

	// Token: 0x0400096E RID: 2414
	public int version = -1;

	// Token: 0x0400096F RID: 2415
	public uint crc;

	// Token: 0x04000970 RID: 2416
	public long size = -1L;

	// Token: 0x04000971 RID: 2417
	public long changeTime = -1L;

	// Token: 0x04000972 RID: 2418
	public string[] lastBuildDependencies;

	// Token: 0x04000973 RID: 2419
	public int platform = -1;

	// Token: 0x04000974 RID: 2420
	public int androidSubTarget = -1;
}
