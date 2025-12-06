using System;

namespace Spine
{
	// Token: 0x020003F5 RID: 1013
	public class BoneData
	{
		// Token: 0x0600213E RID: 8510 RVA: 0x0009B40C File Offset: 0x0009960C
		public BoneData(string name, BoneData parent)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name cannot be null.");
			}
			this.name = name;
			this.parent = parent;
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x0009B464 File Offset: 0x00099664
		public BoneData Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x0009B46C File Offset: 0x0009966C
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x0009B474 File Offset: 0x00099674
		// (set) Token: 0x06002142 RID: 8514 RVA: 0x0009B47C File Offset: 0x0009967C
		public float Length
		{
			get
			{
				return this.length;
			}
			set
			{
				this.length = value;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x0009B488 File Offset: 0x00099688
		// (set) Token: 0x06002144 RID: 8516 RVA: 0x0009B490 File Offset: 0x00099690
		public float X
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x0009B49C File Offset: 0x0009969C
		// (set) Token: 0x06002146 RID: 8518 RVA: 0x0009B4A4 File Offset: 0x000996A4
		public float Y
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x0009B4B0 File Offset: 0x000996B0
		// (set) Token: 0x06002148 RID: 8520 RVA: 0x0009B4B8 File Offset: 0x000996B8
		public float Rotation
		{
			get
			{
				return this.rotation;
			}
			set
			{
				this.rotation = value;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x0009B4C4 File Offset: 0x000996C4
		// (set) Token: 0x0600214A RID: 8522 RVA: 0x0009B4CC File Offset: 0x000996CC
		public float ScaleX
		{
			get
			{
				return this.scaleX;
			}
			set
			{
				this.scaleX = value;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x0009B4D8 File Offset: 0x000996D8
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x0009B4E0 File Offset: 0x000996E0
		public float ScaleY
		{
			get
			{
				return this.scaleY;
			}
			set
			{
				this.scaleY = value;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x0009B4EC File Offset: 0x000996EC
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x0009B4F4 File Offset: 0x000996F4
		public bool FlipX
		{
			get
			{
				return this.flipX;
			}
			set
			{
				this.flipX = value;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x0009B500 File Offset: 0x00099700
		// (set) Token: 0x06002150 RID: 8528 RVA: 0x0009B508 File Offset: 0x00099708
		public bool FlipY
		{
			get
			{
				return this.flipY;
			}
			set
			{
				this.flipY = value;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x0009B514 File Offset: 0x00099714
		// (set) Token: 0x06002152 RID: 8530 RVA: 0x0009B51C File Offset: 0x0009971C
		public bool InheritScale
		{
			get
			{
				return this.inheritScale;
			}
			set
			{
				this.inheritScale = value;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x0009B528 File Offset: 0x00099728
		// (set) Token: 0x06002154 RID: 8532 RVA: 0x0009B530 File Offset: 0x00099730
		public bool InheritRotation
		{
			get
			{
				return this.inheritRotation;
			}
			set
			{
				this.inheritRotation = value;
			}
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x0009B53C File Offset: 0x0009973C
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x04001942 RID: 6466
		internal BoneData parent;

		// Token: 0x04001943 RID: 6467
		internal string name;

		// Token: 0x04001944 RID: 6468
		internal float length;

		// Token: 0x04001945 RID: 6469
		internal float x;

		// Token: 0x04001946 RID: 6470
		internal float y;

		// Token: 0x04001947 RID: 6471
		internal float rotation;

		// Token: 0x04001948 RID: 6472
		internal float scaleX = 1f;

		// Token: 0x04001949 RID: 6473
		internal float scaleY = 1f;

		// Token: 0x0400194A RID: 6474
		internal bool flipX;

		// Token: 0x0400194B RID: 6475
		internal bool flipY;

		// Token: 0x0400194C RID: 6476
		internal bool inheritScale = true;

		// Token: 0x0400194D RID: 6477
		internal bool inheritRotation = true;
	}
}
