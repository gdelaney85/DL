using System;
using System.Collections.Generic;

// Token: 0x020001F8 RID: 504
public class BundleData
{
	// Token: 0x04000963 RID: 2403
	public string name = string.Empty;

	// Token: 0x04000964 RID: 2404
	public List<string> includs = new List<string>();

	// Token: 0x04000965 RID: 2405
	public List<string> dependAssets = new List<string>();

	// Token: 0x04000966 RID: 2406
	public List<string> includeGUIDs = new List<string>();

	// Token: 0x04000967 RID: 2407
	public List<string> dependGUIDs = new List<string>();

	// Token: 0x04000968 RID: 2408
	public List<string> jsonDataAssetsGUIDS = new List<string>();

	// Token: 0x04000969 RID: 2409
	public bool sceneBundle;

	// Token: 0x0400096A RID: 2410
	public int priority;

	// Token: 0x0400096B RID: 2411
	public string parent = string.Empty;

	// Token: 0x0400096C RID: 2412
	public List<string> children = new List<string>();
}
