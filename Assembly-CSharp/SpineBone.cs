using System;
using Spine;

// Token: 0x02000431 RID: 1073
public class SpineBone : SpineAttributeBase
{
	// Token: 0x0600238A RID: 9098 RVA: 0x000AAF34 File Offset: 0x000A9134
	public SpineBone(string startsWith = "", string dataField = "")
	{
		this.startsWith = startsWith;
		this.dataField = dataField;
	}

	// Token: 0x0600238B RID: 9099 RVA: 0x000AAF4C File Offset: 0x000A914C
	public static Bone GetBone(string boneName, SkeletonRenderer renderer)
	{
		return (renderer.skeleton != null) ? renderer.skeleton.FindBone(boneName) : null;
	}

	// Token: 0x0600238C RID: 9100 RVA: 0x000AAF6C File Offset: 0x000A916C
	public static BoneData GetBoneData(string boneName, SkeletonDataAsset skeletonDataAsset)
	{
		SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(true);
		return skeletonData.FindBone(boneName);
	}
}
