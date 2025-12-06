using System;

namespace Spine
{
	// Token: 0x020003F4 RID: 1012
	public class Bone
	{
		// Token: 0x06002117 RID: 8471 RVA: 0x0009AEBC File Offset: 0x000990BC
		public Bone(BoneData data, Skeleton skeleton, Bone parent)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data cannot be null.");
			}
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton cannot be null.");
			}
			this.data = data;
			this.skeleton = skeleton;
			this.parent = parent;
			this.SetToSetupPose();
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06002118 RID: 8472 RVA: 0x0009AF18 File Offset: 0x00099118
		public BoneData Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x0009AF20 File Offset: 0x00099120
		public Skeleton Skeleton
		{
			get
			{
				return this.skeleton;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x0009AF28 File Offset: 0x00099128
		public Bone Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x0009AF30 File Offset: 0x00099130
		public ExposedList<Bone> Children
		{
			get
			{
				return this.children;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600211C RID: 8476 RVA: 0x0009AF38 File Offset: 0x00099138
		// (set) Token: 0x0600211D RID: 8477 RVA: 0x0009AF40 File Offset: 0x00099140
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

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600211E RID: 8478 RVA: 0x0009AF4C File Offset: 0x0009914C
		// (set) Token: 0x0600211F RID: 8479 RVA: 0x0009AF54 File Offset: 0x00099154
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

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x0009AF60 File Offset: 0x00099160
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x0009AF68 File Offset: 0x00099168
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

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x0009AF74 File Offset: 0x00099174
		// (set) Token: 0x06002123 RID: 8483 RVA: 0x0009AF7C File Offset: 0x0009917C
		public float RotationIK
		{
			get
			{
				return this.rotationIK;
			}
			set
			{
				this.rotationIK = value;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06002124 RID: 8484 RVA: 0x0009AF88 File Offset: 0x00099188
		// (set) Token: 0x06002125 RID: 8485 RVA: 0x0009AF90 File Offset: 0x00099190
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

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x0009AF9C File Offset: 0x0009919C
		// (set) Token: 0x06002127 RID: 8487 RVA: 0x0009AFA4 File Offset: 0x000991A4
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

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x0009AFB0 File Offset: 0x000991B0
		// (set) Token: 0x06002129 RID: 8489 RVA: 0x0009AFB8 File Offset: 0x000991B8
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

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x0009AFC4 File Offset: 0x000991C4
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x0009AFCC File Offset: 0x000991CC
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

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x0009AFD8 File Offset: 0x000991D8
		public float M00
		{
			get
			{
				return this.m00;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x0009AFE0 File Offset: 0x000991E0
		public float M01
		{
			get
			{
				return this.m01;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600212E RID: 8494 RVA: 0x0009AFE8 File Offset: 0x000991E8
		public float M10
		{
			get
			{
				return this.m10;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x0009AFF0 File Offset: 0x000991F0
		public float M11
		{
			get
			{
				return this.m11;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x0009AFF8 File Offset: 0x000991F8
		public float WorldX
		{
			get
			{
				return this.worldX;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x0009B000 File Offset: 0x00099200
		public float WorldY
		{
			get
			{
				return this.worldY;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x0009B008 File Offset: 0x00099208
		public float WorldRotation
		{
			get
			{
				return this.worldRotation;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x0009B010 File Offset: 0x00099210
		public float WorldScaleX
		{
			get
			{
				return this.worldScaleX;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x0009B018 File Offset: 0x00099218
		public float WorldScaleY
		{
			get
			{
				return this.worldScaleY;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x0009B020 File Offset: 0x00099220
		// (set) Token: 0x06002136 RID: 8502 RVA: 0x0009B028 File Offset: 0x00099228
		public bool WorldFlipX
		{
			get
			{
				return this.worldFlipX;
			}
			set
			{
				this.worldFlipX = value;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06002137 RID: 8503 RVA: 0x0009B034 File Offset: 0x00099234
		// (set) Token: 0x06002138 RID: 8504 RVA: 0x0009B03C File Offset: 0x0009923C
		public bool WorldFlipY
		{
			get
			{
				return this.worldFlipY;
			}
			set
			{
				this.worldFlipY = value;
			}
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x0009B048 File Offset: 0x00099248
		public void UpdateWorldTransform()
		{
			Bone bone = this.parent;
			float num = this.x;
			float num2 = this.y;
			if (bone != null)
			{
				this.worldX = num * bone.m00 + num2 * bone.m01 + bone.worldX;
				this.worldY = num * bone.m10 + num2 * bone.m11 + bone.worldY;
				if (this.data.inheritScale)
				{
					this.worldScaleX = bone.worldScaleX * this.scaleX;
					this.worldScaleY = bone.worldScaleY * this.scaleY;
				}
				else
				{
					this.worldScaleX = this.scaleX;
					this.worldScaleY = this.scaleY;
				}
				this.worldRotation = ((!this.data.inheritRotation) ? this.rotationIK : (bone.worldRotation + this.rotationIK));
				this.worldFlipX = (bone.worldFlipX != this.flipX);
				this.worldFlipY = (bone.worldFlipY != this.flipY);
			}
			else
			{
				Skeleton skeleton = this.skeleton;
				bool flag = skeleton.flipX;
				bool flag2 = skeleton.flipY;
				this.worldX = ((!flag) ? num : (-num));
				this.worldY = ((flag2 == Bone.yDown) ? num2 : (-num2));
				this.worldScaleX = this.scaleX;
				this.worldScaleY = this.scaleY;
				this.worldRotation = this.rotationIK;
				this.worldFlipX = (flag != this.flipX);
				this.worldFlipY = (flag2 != this.flipY);
			}
			float num3 = this.worldRotation * 3.1415927f / 180f;
			float num4 = (float)Math.Cos((double)num3);
			float num5 = (float)Math.Sin((double)num3);
			if (this.worldFlipX)
			{
				this.m00 = -num4 * this.worldScaleX;
				this.m01 = num5 * this.worldScaleY;
			}
			else
			{
				this.m00 = num4 * this.worldScaleX;
				this.m01 = -num5 * this.worldScaleY;
			}
			if (this.worldFlipY != Bone.yDown)
			{
				this.m10 = -num5 * this.worldScaleX;
				this.m11 = -num4 * this.worldScaleY;
			}
			else
			{
				this.m10 = num5 * this.worldScaleX;
				this.m11 = num4 * this.worldScaleY;
			}
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x0009B2BC File Offset: 0x000994BC
		public void SetToSetupPose()
		{
			BoneData boneData = this.data;
			this.x = boneData.x;
			this.y = boneData.y;
			this.rotation = boneData.rotation;
			this.rotationIK = this.rotation;
			this.scaleX = boneData.scaleX;
			this.scaleY = boneData.scaleY;
			this.flipX = boneData.flipX;
			this.flipY = boneData.flipY;
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x0009B330 File Offset: 0x00099530
		public void worldToLocal(float worldX, float worldY, out float localX, out float localY)
		{
			float num = worldX - this.worldX;
			float num2 = worldY - this.worldY;
			float num3 = this.m00;
			float num4 = this.m10;
			float num5 = this.m01;
			float num6 = this.m11;
			if (this.worldFlipX != (this.worldFlipY != Bone.yDown))
			{
				num3 = -num3;
				num6 = -num6;
			}
			float num7 = 1f / (num3 * num6 - num5 * num4);
			localX = num * num3 * num7 - num2 * num5 * num7;
			localY = num2 * num6 * num7 - num * num4 * num7;
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x0009B3C4 File Offset: 0x000995C4
		public void localToWorld(float localX, float localY, out float worldX, out float worldY)
		{
			worldX = localX * this.m00 + localY * this.m01 + this.worldX;
			worldY = localX * this.m10 + localY * this.m11 + this.worldY;
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x0009B3FC File Offset: 0x000995FC
		public override string ToString()
		{
			return this.data.name;
		}

		// Token: 0x0400192A RID: 6442
		public static bool yDown;

		// Token: 0x0400192B RID: 6443
		internal BoneData data;

		// Token: 0x0400192C RID: 6444
		internal Skeleton skeleton;

		// Token: 0x0400192D RID: 6445
		internal Bone parent;

		// Token: 0x0400192E RID: 6446
		internal ExposedList<Bone> children = new ExposedList<Bone>();

		// Token: 0x0400192F RID: 6447
		internal float x;

		// Token: 0x04001930 RID: 6448
		internal float y;

		// Token: 0x04001931 RID: 6449
		internal float rotation;

		// Token: 0x04001932 RID: 6450
		internal float rotationIK;

		// Token: 0x04001933 RID: 6451
		internal float scaleX;

		// Token: 0x04001934 RID: 6452
		internal float scaleY;

		// Token: 0x04001935 RID: 6453
		internal bool flipX;

		// Token: 0x04001936 RID: 6454
		internal bool flipY;

		// Token: 0x04001937 RID: 6455
		internal float m00;

		// Token: 0x04001938 RID: 6456
		internal float m01;

		// Token: 0x04001939 RID: 6457
		internal float m10;

		// Token: 0x0400193A RID: 6458
		internal float m11;

		// Token: 0x0400193B RID: 6459
		internal float worldX;

		// Token: 0x0400193C RID: 6460
		internal float worldY;

		// Token: 0x0400193D RID: 6461
		internal float worldRotation;

		// Token: 0x0400193E RID: 6462
		internal float worldScaleX;

		// Token: 0x0400193F RID: 6463
		internal float worldScaleY;

		// Token: 0x04001940 RID: 6464
		internal bool worldFlipX;

		// Token: 0x04001941 RID: 6465
		internal bool worldFlipY;
	}
}
