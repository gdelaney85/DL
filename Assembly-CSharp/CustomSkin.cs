using System;
using Spine;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000411 RID: 1041
public class CustomSkin : MonoBehaviour
{
	// Token: 0x060022C3 RID: 8899 RVA: 0x000A39D4 File Offset: 0x000A1BD4
	private void Start()
	{
		this.skeletonRenderer = base.GetComponent<SkeletonRenderer>();
		Skeleton skeleton = this.skeletonRenderer.skeleton;
		this.customSkin = new Skin("CustomSkin");
		foreach (CustomSkin.SkinPair skinPair in this.skinItems)
		{
			Attachment attachment = SpineAttachment.GetAttachment(skinPair.sourceAttachmentPath, this.skinSource);
			this.customSkin.AddAttachment(skeleton.FindSlotIndex(skinPair.targetSlot), skinPair.targetAttachment, attachment);
		}
		skeleton.SetSkin(this.customSkin);
	}

	// Token: 0x040019E7 RID: 6631
	public SkeletonDataAsset skinSource;

	// Token: 0x040019E8 RID: 6632
	[FormerlySerializedAs("skinning")]
	public CustomSkin.SkinPair[] skinItems;

	// Token: 0x040019E9 RID: 6633
	public Skin customSkin;

	// Token: 0x040019EA RID: 6634
	private SkeletonRenderer skeletonRenderer;

	// Token: 0x02000412 RID: 1042
	[Serializable]
	public class SkinPair
	{
		// Token: 0x040019EB RID: 6635
		[SpineAttachment(false, true, false, "", "skinSource")]
		[FormerlySerializedAs("sourceAttachment")]
		public string sourceAttachmentPath;

		// Token: 0x040019EC RID: 6636
		[SpineSlot("", "", false)]
		public string targetSlot;

		// Token: 0x040019ED RID: 6637
		[SpineAttachment(true, false, true, "", "")]
		public string targetAttachment;
	}
}
