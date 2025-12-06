using System;

namespace Spine
{
	// Token: 0x020003ED RID: 1005
	public interface AttachmentLoader
	{
		// Token: 0x06002077 RID: 8311
		RegionAttachment NewRegionAttachment(Skin skin, string name, string path);

		// Token: 0x06002078 RID: 8312
		MeshAttachment NewMeshAttachment(Skin skin, string name, string path);

		// Token: 0x06002079 RID: 8313
		SkinnedMeshAttachment NewSkinnedMeshAttachment(Skin skin, string name, string path);

		// Token: 0x0600207A RID: 8314
		BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name);
	}
}
