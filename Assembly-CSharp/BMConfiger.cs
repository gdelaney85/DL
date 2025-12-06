using System;

// Token: 0x020001FA RID: 506
public class BMConfiger
{
	// Token: 0x04000975 RID: 2421
	public bool compress = true;

	// Token: 0x04000976 RID: 2422
	public bool deterministicBundle;

	// Token: 0x04000977 RID: 2423
	public string bundleSuffix = "assetBundle";

	// Token: 0x04000978 RID: 2424
	public string buildOutputPath = string.Empty;

	// Token: 0x04000979 RID: 2425
	public bool useCache = true;

	// Token: 0x0400097A RID: 2426
	public bool useCRC;

	// Token: 0x0400097B RID: 2427
	public int downloadThreadsCount = 1;

	// Token: 0x0400097C RID: 2428
	public int downloadRetryTime = 2;

	// Token: 0x0400097D RID: 2429
	public int bmVersion;

	// Token: 0x0400097E RID: 2430
	public bool useCustomBuildBundleProcedures;

	// Token: 0x0400097F RID: 2431
	public string[] buildBundleClasses = new string[0];
}
