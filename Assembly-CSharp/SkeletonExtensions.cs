using System;
using Spine;
using UnityEngine;

// Token: 0x0200041C RID: 1052
public static class SkeletonExtensions
{
	// Token: 0x06002329 RID: 9001 RVA: 0x000A6D4C File Offset: 0x000A4F4C
	public static void SetColor(this Skeleton skeleton, Color color)
	{
		skeleton.A = color.a;
		skeleton.R = color.r;
		skeleton.G = color.g;
		skeleton.B = color.b;
	}

	// Token: 0x0600232A RID: 9002 RVA: 0x000A6D90 File Offset: 0x000A4F90
	public static void SetColor(this Skeleton skeleton, Color32 color)
	{
		skeleton.A = (float)color.a / 255f;
		skeleton.R = (float)color.r / 255f;
		skeleton.G = (float)color.g / 255f;
		skeleton.B = (float)color.b / 255f;
	}

	// Token: 0x0600232B RID: 9003 RVA: 0x000A6DF0 File Offset: 0x000A4FF0
	public static void SetColor(this Slot slot, Color color)
	{
		slot.A = color.a;
		slot.R = color.r;
		slot.G = color.g;
		slot.B = color.b;
	}

	// Token: 0x0600232C RID: 9004 RVA: 0x000A6E34 File Offset: 0x000A5034
	public static void SetColor(this Slot slot, Color32 color)
	{
		slot.A = (float)color.a / 255f;
		slot.R = (float)color.r / 255f;
		slot.G = (float)color.g / 255f;
		slot.B = (float)color.b / 255f;
	}

	// Token: 0x0600232D RID: 9005 RVA: 0x000A6E94 File Offset: 0x000A5094
	public static void SetColor(this RegionAttachment attachment, Color color)
	{
		attachment.A = color.a;
		attachment.R = color.r;
		attachment.G = color.g;
		attachment.B = color.b;
	}

	// Token: 0x0600232E RID: 9006 RVA: 0x000A6ED8 File Offset: 0x000A50D8
	public static void SetColor(this RegionAttachment attachment, Color32 color)
	{
		attachment.A = (float)color.a / 255f;
		attachment.R = (float)color.r / 255f;
		attachment.G = (float)color.g / 255f;
		attachment.B = (float)color.b / 255f;
	}

	// Token: 0x0600232F RID: 9007 RVA: 0x000A6F38 File Offset: 0x000A5138
	public static void SetColor(this MeshAttachment attachment, Color color)
	{
		attachment.A = color.a;
		attachment.R = color.r;
		attachment.G = color.g;
		attachment.B = color.b;
	}

	// Token: 0x06002330 RID: 9008 RVA: 0x000A6F7C File Offset: 0x000A517C
	public static void SetColor(this MeshAttachment attachment, Color32 color)
	{
		attachment.A = (float)color.a / 255f;
		attachment.R = (float)color.r / 255f;
		attachment.G = (float)color.g / 255f;
		attachment.B = (float)color.b / 255f;
	}

	// Token: 0x06002331 RID: 9009 RVA: 0x000A6FDC File Offset: 0x000A51DC
	public static void SetColor(this SkinnedMeshAttachment attachment, Color color)
	{
		attachment.A = color.a;
		attachment.R = color.r;
		attachment.G = color.g;
		attachment.B = color.b;
	}

	// Token: 0x06002332 RID: 9010 RVA: 0x000A7020 File Offset: 0x000A5220
	public static void SetColor(this SkinnedMeshAttachment attachment, Color32 color)
	{
		attachment.A = (float)color.a / 255f;
		attachment.R = (float)color.r / 255f;
		attachment.G = (float)color.g / 255f;
		attachment.B = (float)color.b / 255f;
	}

	// Token: 0x06002333 RID: 9011 RVA: 0x000A7080 File Offset: 0x000A5280
	public static void SetPosition(this Bone bone, Vector2 position)
	{
		bone.X = position.x;
		bone.Y = position.y;
	}

	// Token: 0x06002334 RID: 9012 RVA: 0x000A709C File Offset: 0x000A529C
	public static void SetPosition(this Bone bone, Vector3 position)
	{
		bone.X = position.x;
		bone.Y = position.y;
	}

	// Token: 0x06002335 RID: 9013 RVA: 0x000A70B8 File Offset: 0x000A52B8
	public static Attachment AttachUnitySprite(this Skeleton skeleton, string slotName, Sprite sprite, string shaderName = "Spine/Skeleton")
	{
		RegionAttachment regionAttachment = sprite.ToRegionAttachment(shaderName);
		skeleton.FindSlot(slotName).Attachment = regionAttachment;
		return regionAttachment;
	}

	// Token: 0x06002336 RID: 9014 RVA: 0x000A70DC File Offset: 0x000A52DC
	public static Attachment AddUnitySprite(this SkeletonData skeletonData, string slotName, Sprite sprite, string skinName = "", string shaderName = "Spine/Skeleton")
	{
		RegionAttachment regionAttachment = sprite.ToRegionAttachment(shaderName);
		int slotIndex = skeletonData.FindSlotIndex(slotName);
		Skin skin = skeletonData.defaultSkin;
		if (skinName != string.Empty)
		{
			skin = skeletonData.FindSkin(skinName);
		}
		skin.AddAttachment(slotIndex, regionAttachment.Name, regionAttachment);
		return regionAttachment;
	}

	// Token: 0x06002337 RID: 9015 RVA: 0x000A7128 File Offset: 0x000A5328
	public static RegionAttachment ToRegionAttachment(this Sprite sprite, string shaderName = "Spine/Skeleton")
	{
		SpriteAttachmentLoader spriteAttachmentLoader = new SpriteAttachmentLoader(sprite, Shader.Find(shaderName));
		return spriteAttachmentLoader.NewRegionAttachment(null, sprite.name, string.Empty);
	}
}
