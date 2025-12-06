using System;
using Spine;

// Token: 0x02000418 RID: 1048
public interface ISkeletonAnimation
{
	// Token: 0x14000015 RID: 21
	// (add) Token: 0x0600230A RID: 8970
	// (remove) Token: 0x0600230B RID: 8971
	event UpdateBonesDelegate UpdateLocal;

	// Token: 0x14000016 RID: 22
	// (add) Token: 0x0600230C RID: 8972
	// (remove) Token: 0x0600230D RID: 8973
	event UpdateBonesDelegate UpdateWorld;

	// Token: 0x14000017 RID: 23
	// (add) Token: 0x0600230E RID: 8974
	// (remove) Token: 0x0600230F RID: 8975
	event UpdateBonesDelegate UpdateComplete;

	// Token: 0x06002310 RID: 8976
	void LateUpdate();

	// Token: 0x17000588 RID: 1416
	// (get) Token: 0x06002311 RID: 8977
	Skeleton Skeleton { get; }
}
