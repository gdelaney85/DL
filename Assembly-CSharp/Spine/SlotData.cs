using System;

namespace Spine
{
	// Token: 0x0200040A RID: 1034
	public class SlotData
	{
		// Token: 0x06002291 RID: 8849 RVA: 0x000A2A2C File Offset: 0x000A0C2C
		public SlotData(string name, BoneData boneData)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name cannot be null.");
			}
			if (boneData == null)
			{
				throw new ArgumentNullException("boneData cannot be null.");
			}
			this.name = name;
			this.boneData = boneData;
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06002292 RID: 8850 RVA: 0x000A2A9C File Offset: 0x000A0C9C
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x000A2AA4 File Offset: 0x000A0CA4
		public BoneData BoneData
		{
			get
			{
				return this.boneData;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x000A2AAC File Offset: 0x000A0CAC
		// (set) Token: 0x06002295 RID: 8853 RVA: 0x000A2AB4 File Offset: 0x000A0CB4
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

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06002296 RID: 8854 RVA: 0x000A2AC0 File Offset: 0x000A0CC0
		// (set) Token: 0x06002297 RID: 8855 RVA: 0x000A2AC8 File Offset: 0x000A0CC8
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

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06002298 RID: 8856 RVA: 0x000A2AD4 File Offset: 0x000A0CD4
		// (set) Token: 0x06002299 RID: 8857 RVA: 0x000A2ADC File Offset: 0x000A0CDC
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

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x000A2AE8 File Offset: 0x000A0CE8
		// (set) Token: 0x0600229B RID: 8859 RVA: 0x000A2AF0 File Offset: 0x000A0CF0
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

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x000A2AFC File Offset: 0x000A0CFC
		// (set) Token: 0x0600229D RID: 8861 RVA: 0x000A2B04 File Offset: 0x000A0D04
		public string AttachmentName
		{
			get
			{
				return this.attachmentName;
			}
			set
			{
				this.attachmentName = value;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x000A2B10 File Offset: 0x000A0D10
		// (set) Token: 0x0600229F RID: 8863 RVA: 0x000A2B18 File Offset: 0x000A0D18
		public BlendMode BlendMode
		{
			get
			{
				return this.blendMode;
			}
			set
			{
				this.blendMode = value;
			}
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x000A2B24 File Offset: 0x000A0D24
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x040019C2 RID: 6594
		internal string name;

		// Token: 0x040019C3 RID: 6595
		internal BoneData boneData;

		// Token: 0x040019C4 RID: 6596
		internal float r = 1f;

		// Token: 0x040019C5 RID: 6597
		internal float g = 1f;

		// Token: 0x040019C6 RID: 6598
		internal float b = 1f;

		// Token: 0x040019C7 RID: 6599
		internal float a = 1f;

		// Token: 0x040019C8 RID: 6600
		internal string attachmentName;

		// Token: 0x040019C9 RID: 6601
		internal BlendMode blendMode;
	}
}
