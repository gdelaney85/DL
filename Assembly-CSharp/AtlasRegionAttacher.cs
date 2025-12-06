using System;
using Spine;
using UnityEngine;

// Token: 0x0200040D RID: 1037
public class AtlasRegionAttacher : MonoBehaviour
{
	// Token: 0x060022AA RID: 8874 RVA: 0x000A3038 File Offset: 0x000A1238
	private void Awake()
	{
		SkeletonRenderer component = base.GetComponent<SkeletonRenderer>();
		component.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Combine(component.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.Apply));
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x000A3064 File Offset: 0x000A1264
	private void Apply(SkeletonRenderer skeletonRenderer)
	{
		this.atlas = this.atlasAsset.GetAtlas();
		AtlasAttachmentLoader atlasAttachmentLoader = new AtlasAttachmentLoader(new Atlas[]
		{
			this.atlas
		});
		float scale = skeletonRenderer.skeletonDataAsset.scale;
		foreach (object obj in this.attachments)
		{
			AtlasRegionAttacher.SlotRegionPair slotRegionPair = (AtlasRegionAttacher.SlotRegionPair)obj;
			RegionAttachment regionAttachment = atlasAttachmentLoader.NewRegionAttachment(null, slotRegionPair.region, slotRegionPair.region);
			regionAttachment.Width = regionAttachment.RegionOriginalWidth * scale;
			regionAttachment.Height = regionAttachment.RegionOriginalHeight * scale;
			regionAttachment.SetColor(new Color(1f, 1f, 1f, 1f));
			regionAttachment.UpdateOffset();
			Slot slot = skeletonRenderer.skeleton.FindSlot(slotRegionPair.slot);
			slot.Attachment = regionAttachment;
		}
	}

	// Token: 0x040019CE RID: 6606
	public AtlasAsset atlasAsset;

	// Token: 0x040019CF RID: 6607
	public AtlasRegionAttacher.SlotRegionPair[] attachments;

	// Token: 0x040019D0 RID: 6608
	private Atlas atlas;

	// Token: 0x0200040E RID: 1038
	[Serializable]
	public class SlotRegionPair
	{
		// Token: 0x040019D1 RID: 6609
		[SpineSlot("", "", false)]
		public string slot;

		// Token: 0x040019D2 RID: 6610
		[SpineAtlasRegion]
		public string region;
	}
}
