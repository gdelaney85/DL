using System;
using Spine;

// Token: 0x0200042F RID: 1071
public class SpineAttachment : SpineAttributeBase
{
	// Token: 0x06002385 RID: 9093 RVA: 0x000AADD4 File Offset: 0x000A8FD4
	public SpineAttachment(bool currentSkinOnly = true, bool returnAttachmentPath = false, bool placeholdersOnly = false, string slotField = "", string dataField = "")
	{
		this.currentSkinOnly = currentSkinOnly;
		this.returnAttachmentPath = returnAttachmentPath;
		this.placeholdersOnly = placeholdersOnly;
		this.slotField = slotField;
		this.dataField = dataField;
	}

	// Token: 0x06002386 RID: 9094 RVA: 0x000AAE18 File Offset: 0x000A9018
	public static SpineAttachment.Hierarchy GetHierarchy(string fullPath)
	{
		return new SpineAttachment.Hierarchy(fullPath);
	}

	// Token: 0x06002387 RID: 9095 RVA: 0x000AAE20 File Offset: 0x000A9020
	public static Attachment GetAttachment(string attachmentPath, SkeletonData skeletonData)
	{
		SpineAttachment.Hierarchy hierarchy = SpineAttachment.GetHierarchy(attachmentPath);
		if (hierarchy.name == string.Empty)
		{
			return null;
		}
		return skeletonData.FindSkin(hierarchy.skin).GetAttachment(skeletonData.FindSlotIndex(hierarchy.slot), hierarchy.name);
	}

	// Token: 0x06002388 RID: 9096 RVA: 0x000AAE74 File Offset: 0x000A9074
	public static Attachment GetAttachment(string attachmentPath, SkeletonDataAsset skeletonDataAsset)
	{
		return SpineAttachment.GetAttachment(attachmentPath, skeletonDataAsset.GetSkeletonData(true));
	}

	// Token: 0x04001AB9 RID: 6841
	public bool returnAttachmentPath;

	// Token: 0x04001ABA RID: 6842
	public bool currentSkinOnly;

	// Token: 0x04001ABB RID: 6843
	public bool placeholdersOnly;

	// Token: 0x04001ABC RID: 6844
	public string slotField = string.Empty;

	// Token: 0x02000430 RID: 1072
	public struct Hierarchy
	{
		// Token: 0x06002389 RID: 9097 RVA: 0x000AAE84 File Offset: 0x000A9084
		public Hierarchy(string fullPath)
		{
			string[] array = fullPath.Split(new char[]
			{
				'/'
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				this.skin = string.Empty;
				this.slot = string.Empty;
				this.name = string.Empty;
				return;
			}
			if (array.Length < 2)
			{
				throw new Exception("Cannot generate Attachment Hierarchy from string! Not enough components! [" + fullPath + "]");
			}
			this.skin = array[0];
			this.slot = array[1];
			this.name = string.Empty;
			for (int i = 2; i < array.Length; i++)
			{
				this.name += array[i];
			}
		}

		// Token: 0x04001ABD RID: 6845
		public string skin;

		// Token: 0x04001ABE RID: 6846
		public string slot;

		// Token: 0x04001ABF RID: 6847
		public string name;
	}
}
