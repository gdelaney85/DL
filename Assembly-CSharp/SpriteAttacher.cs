using System;
using Spine;
using UnityEngine;

// Token: 0x02000433 RID: 1075
public class SpriteAttacher : MonoBehaviour
{
	// Token: 0x0600238F RID: 9103 RVA: 0x000AAFA8 File Offset: 0x000A91A8
	private void Start()
	{
		if (this.attachOnStart)
		{
			this.Attach();
		}
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x000AAFBC File Offset: 0x000A91BC
	public void Attach()
	{
		SkeletonRenderer component = base.GetComponent<SkeletonRenderer>();
		if (this.loader == null)
		{
			this.loader = new SpriteAttachmentLoader(this.sprite, Shader.Find("Spine/Skeleton"));
		}
		if (this.attachment == null)
		{
			this.attachment = this.loader.NewRegionAttachment(null, this.sprite.name, string.Empty);
		}
		component.skeleton.FindSlot(this.slot).Attachment = this.attachment;
		if (!this.keepLoaderInMemory)
		{
			this.loader = null;
		}
	}

	// Token: 0x04001AC0 RID: 6848
	public bool attachOnStart = true;

	// Token: 0x04001AC1 RID: 6849
	public bool keepLoaderInMemory = true;

	// Token: 0x04001AC2 RID: 6850
	public Sprite sprite;

	// Token: 0x04001AC3 RID: 6851
	[SpineSlot("", "", false)]
	public string slot;

	// Token: 0x04001AC4 RID: 6852
	private SpriteAttachmentLoader loader;

	// Token: 0x04001AC5 RID: 6853
	private RegionAttachment attachment;
}
