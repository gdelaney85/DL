using System;

namespace Spine
{
	// Token: 0x02000409 RID: 1033
	public class Slot
	{
		// Token: 0x0600227A RID: 8826 RVA: 0x000A27EC File Offset: 0x000A09EC
		public Slot(SlotData data, Bone bone)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data cannot be null.");
			}
			if (bone == null)
			{
				throw new ArgumentNullException("bone cannot be null.");
			}
			this.data = data;
			this.bone = bone;
			this.SetToSetupPose();
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x0600227B RID: 8827 RVA: 0x000A2844 File Offset: 0x000A0A44
		public SlotData Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600227C RID: 8828 RVA: 0x000A284C File Offset: 0x000A0A4C
		public Bone Bone
		{
			get
			{
				return this.bone;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x000A2854 File Offset: 0x000A0A54
		public Skeleton Skeleton
		{
			get
			{
				return this.bone.skeleton;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x000A2864 File Offset: 0x000A0A64
		// (set) Token: 0x0600227F RID: 8831 RVA: 0x000A286C File Offset: 0x000A0A6C
		public float R
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x000A2878 File Offset: 0x000A0A78
		// (set) Token: 0x06002281 RID: 8833 RVA: 0x000A2880 File Offset: 0x000A0A80
		public float G
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x000A288C File Offset: 0x000A0A8C
		// (set) Token: 0x06002283 RID: 8835 RVA: 0x000A2894 File Offset: 0x000A0A94
		public float B
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06002284 RID: 8836 RVA: 0x000A28A0 File Offset: 0x000A0AA0
		// (set) Token: 0x06002285 RID: 8837 RVA: 0x000A28A8 File Offset: 0x000A0AA8
		public float A
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06002286 RID: 8838 RVA: 0x000A28B4 File Offset: 0x000A0AB4
		// (set) Token: 0x06002287 RID: 8839 RVA: 0x000A28BC File Offset: 0x000A0ABC
		public Attachment Attachment
		{
			get
			{
				return this.attachment;
			}
			set
			{
				if (this.attachment == value)
				{
					return;
				}
				this.attachment = value;
				this.attachmentTime = this.bone.skeleton.time;
				this.attachmentVerticesCount = 0;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x000A28F0 File Offset: 0x000A0AF0
		// (set) Token: 0x06002289 RID: 8841 RVA: 0x000A290C File Offset: 0x000A0B0C
		public float AttachmentTime
		{
			get
			{
				return this.bone.skeleton.time - this.attachmentTime;
			}
			set
			{
				this.attachmentTime = this.bone.skeleton.time - value;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x0600228A RID: 8842 RVA: 0x000A2928 File Offset: 0x000A0B28
		// (set) Token: 0x0600228B RID: 8843 RVA: 0x000A2930 File Offset: 0x000A0B30
		public float[] AttachmentVertices
		{
			get
			{
				return this.attachmentVertices;
			}
			set
			{
				this.attachmentVertices = value;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x000A293C File Offset: 0x000A0B3C
		// (set) Token: 0x0600228D RID: 8845 RVA: 0x000A2944 File Offset: 0x000A0B44
		public int AttachmentVerticesCount
		{
			get
			{
				return this.attachmentVerticesCount;
			}
			set
			{
				this.attachmentVerticesCount = value;
			}
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x000A2950 File Offset: 0x000A0B50
		internal void SetToSetupPose(int slotIndex)
		{
			this.r = this.data.r;
			this.g = this.data.g;
			this.b = this.data.b;
			this.a = this.data.a;
			if (this.data.attachmentName == null)
			{
				this.Attachment = null;
			}
			else
			{
				this.attachment = null;
				this.Attachment = this.bone.skeleton.GetAttachment(slotIndex, this.data.attachmentName);
			}
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x000A29E8 File Offset: 0x000A0BE8
		public void SetToSetupPose()
		{
			this.SetToSetupPose(this.bone.skeleton.data.slots.IndexOf(this.data));
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x000A2A1C File Offset: 0x000A0C1C
		public override string ToString()
		{
			return this.data.name;
		}

		// Token: 0x040019B8 RID: 6584
		internal SlotData data;

		// Token: 0x040019B9 RID: 6585
		internal Bone bone;

		// Token: 0x040019BA RID: 6586
		internal float r;

		// Token: 0x040019BB RID: 6587
		internal float g;

		// Token: 0x040019BC RID: 6588
		internal float b;

		// Token: 0x040019BD RID: 6589
		internal float a;

		// Token: 0x040019BE RID: 6590
		internal Attachment attachment;

		// Token: 0x040019BF RID: 6591
		internal float attachmentTime;

		// Token: 0x040019C0 RID: 6592
		internal float[] attachmentVertices = new float[0];

		// Token: 0x040019C1 RID: 6593
		internal int attachmentVerticesCount;
	}
}
