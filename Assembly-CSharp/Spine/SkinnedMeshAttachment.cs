using System;

namespace Spine
{
	// Token: 0x020003F2 RID: 1010
	public class SkinnedMeshAttachment : Attachment
	{
		// Token: 0x060020E0 RID: 8416 RVA: 0x0009A954 File Offset: 0x00098B54
		public SkinnedMeshAttachment(string name) : base(name)
		{
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x0009A98C File Offset: 0x00098B8C
		// (set) Token: 0x060020E2 RID: 8418 RVA: 0x0009A994 File Offset: 0x00098B94
		public int HullLength { get; set; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060020E3 RID: 8419 RVA: 0x0009A9A0 File Offset: 0x00098BA0
		// (set) Token: 0x060020E4 RID: 8420 RVA: 0x0009A9A8 File Offset: 0x00098BA8
		public int[] Bones
		{
			get
			{
				return this.bones;
			}
			set
			{
				this.bones = value;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x0009A9B4 File Offset: 0x00098BB4
		// (set) Token: 0x060020E6 RID: 8422 RVA: 0x0009A9BC File Offset: 0x00098BBC
		public float[] Weights
		{
			get
			{
				return this.weights;
			}
			set
			{
				this.weights = value;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x0009A9C8 File Offset: 0x00098BC8
		// (set) Token: 0x060020E8 RID: 8424 RVA: 0x0009A9D0 File Offset: 0x00098BD0
		public float[] RegionUVs
		{
			get
			{
				return this.regionUVs;
			}
			set
			{
				this.regionUVs = value;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x0009A9DC File Offset: 0x00098BDC
		// (set) Token: 0x060020EA RID: 8426 RVA: 0x0009A9E4 File Offset: 0x00098BE4
		public float[] UVs
		{
			get
			{
				return this.uvs;
			}
			set
			{
				this.uvs = value;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x0009A9F0 File Offset: 0x00098BF0
		// (set) Token: 0x060020EC RID: 8428 RVA: 0x0009A9F8 File Offset: 0x00098BF8
		public int[] Triangles
		{
			get
			{
				return this.triangles;
			}
			set
			{
				this.triangles = value;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x060020ED RID: 8429 RVA: 0x0009AA04 File Offset: 0x00098C04
		// (set) Token: 0x060020EE RID: 8430 RVA: 0x0009AA0C File Offset: 0x00098C0C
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

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x060020EF RID: 8431 RVA: 0x0009AA18 File Offset: 0x00098C18
		// (set) Token: 0x060020F0 RID: 8432 RVA: 0x0009AA20 File Offset: 0x00098C20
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

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x060020F1 RID: 8433 RVA: 0x0009AA2C File Offset: 0x00098C2C
		// (set) Token: 0x060020F2 RID: 8434 RVA: 0x0009AA34 File Offset: 0x00098C34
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

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x0009AA40 File Offset: 0x00098C40
		// (set) Token: 0x060020F4 RID: 8436 RVA: 0x0009AA48 File Offset: 0x00098C48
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

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060020F5 RID: 8437 RVA: 0x0009AA54 File Offset: 0x00098C54
		// (set) Token: 0x060020F6 RID: 8438 RVA: 0x0009AA5C File Offset: 0x00098C5C
		public string Path { get; set; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x0009AA68 File Offset: 0x00098C68
		// (set) Token: 0x060020F8 RID: 8440 RVA: 0x0009AA70 File Offset: 0x00098C70
		public object RendererObject { get; set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x0009AA7C File Offset: 0x00098C7C
		// (set) Token: 0x060020FA RID: 8442 RVA: 0x0009AA84 File Offset: 0x00098C84
		public float RegionU { get; set; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060020FB RID: 8443 RVA: 0x0009AA90 File Offset: 0x00098C90
		// (set) Token: 0x060020FC RID: 8444 RVA: 0x0009AA98 File Offset: 0x00098C98
		public float RegionV { get; set; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060020FD RID: 8445 RVA: 0x0009AAA4 File Offset: 0x00098CA4
		// (set) Token: 0x060020FE RID: 8446 RVA: 0x0009AAAC File Offset: 0x00098CAC
		public float RegionU2 { get; set; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060020FF RID: 8447 RVA: 0x0009AAB8 File Offset: 0x00098CB8
		// (set) Token: 0x06002100 RID: 8448 RVA: 0x0009AAC0 File Offset: 0x00098CC0
		public float RegionV2 { get; set; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06002101 RID: 8449 RVA: 0x0009AACC File Offset: 0x00098CCC
		// (set) Token: 0x06002102 RID: 8450 RVA: 0x0009AAD4 File Offset: 0x00098CD4
		public bool RegionRotate { get; set; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x0009AAE0 File Offset: 0x00098CE0
		// (set) Token: 0x06002104 RID: 8452 RVA: 0x0009AAE8 File Offset: 0x00098CE8
		public float RegionOffsetX
		{
			get
			{
				return this.regionOffsetX;
			}
			set
			{
				this.regionOffsetX = value;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x0009AAF4 File Offset: 0x00098CF4
		// (set) Token: 0x06002106 RID: 8454 RVA: 0x0009AAFC File Offset: 0x00098CFC
		public float RegionOffsetY
		{
			get
			{
				return this.regionOffsetY;
			}
			set
			{
				this.regionOffsetY = value;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06002107 RID: 8455 RVA: 0x0009AB08 File Offset: 0x00098D08
		// (set) Token: 0x06002108 RID: 8456 RVA: 0x0009AB10 File Offset: 0x00098D10
		public float RegionWidth
		{
			get
			{
				return this.regionWidth;
			}
			set
			{
				this.regionWidth = value;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x0009AB1C File Offset: 0x00098D1C
		// (set) Token: 0x0600210A RID: 8458 RVA: 0x0009AB24 File Offset: 0x00098D24
		public float RegionHeight
		{
			get
			{
				return this.regionHeight;
			}
			set
			{
				this.regionHeight = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x0009AB30 File Offset: 0x00098D30
		// (set) Token: 0x0600210C RID: 8460 RVA: 0x0009AB38 File Offset: 0x00098D38
		public float RegionOriginalWidth
		{
			get
			{
				return this.regionOriginalWidth;
			}
			set
			{
				this.regionOriginalWidth = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x0009AB44 File Offset: 0x00098D44
		// (set) Token: 0x0600210E RID: 8462 RVA: 0x0009AB4C File Offset: 0x00098D4C
		public float RegionOriginalHeight
		{
			get
			{
				return this.regionOriginalHeight;
			}
			set
			{
				this.regionOriginalHeight = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600210F RID: 8463 RVA: 0x0009AB58 File Offset: 0x00098D58
		// (set) Token: 0x06002110 RID: 8464 RVA: 0x0009AB60 File Offset: 0x00098D60
		public int[] Edges { get; set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x0009AB6C File Offset: 0x00098D6C
		// (set) Token: 0x06002112 RID: 8466 RVA: 0x0009AB74 File Offset: 0x00098D74
		public float Width { get; set; }

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x0009AB80 File Offset: 0x00098D80
		// (set) Token: 0x06002114 RID: 8468 RVA: 0x0009AB88 File Offset: 0x00098D88
		public float Height { get; set; }

		// Token: 0x06002115 RID: 8469 RVA: 0x0009AB94 File Offset: 0x00098D94
		public void UpdateUVs()
		{
			float regionU = this.RegionU;
			float regionV = this.RegionV;
			float num = this.RegionU2 - this.RegionU;
			float num2 = this.RegionV2 - this.RegionV;
			float[] array = this.regionUVs;
			if (this.uvs == null || this.uvs.Length != array.Length)
			{
				this.uvs = new float[array.Length];
			}
			float[] array2 = this.uvs;
			if (this.RegionRotate)
			{
				int i = 0;
				int num3 = array2.Length;
				while (i < num3)
				{
					array2[i] = regionU + array[i + 1] * num;
					array2[i + 1] = regionV + num2 - array[i] * num2;
					i += 2;
				}
			}
			else
			{
				int j = 0;
				int num4 = array2.Length;
				while (j < num4)
				{
					array2[j] = regionU + array[j] * num;
					array2[j + 1] = regionV + array[j + 1] * num2;
					j += 2;
				}
			}
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x0009AC94 File Offset: 0x00098E94
		public void ComputeWorldVertices(Slot slot, float[] worldVertices)
		{
			Skeleton skeleton = slot.bone.skeleton;
			ExposedList<Bone> exposedList = skeleton.bones;
			float x = skeleton.x;
			float y = skeleton.y;
			float[] array = this.weights;
			int[] array2 = this.bones;
			if (slot.attachmentVerticesCount == 0)
			{
				int num = 0;
				int i = 0;
				int num2 = 0;
				int num3 = array2.Length;
				while (i < num3)
				{
					float num4 = 0f;
					float num5 = 0f;
					int num6 = array2[i++] + i;
					while (i < num6)
					{
						Bone bone = exposedList.Items[array2[i]];
						float num7 = array[num2];
						float num8 = array[num2 + 1];
						float num9 = array[num2 + 2];
						num4 += (num7 * bone.m00 + num8 * bone.m01 + bone.worldX) * num9;
						num5 += (num7 * bone.m10 + num8 * bone.m11 + bone.worldY) * num9;
						i++;
						num2 += 3;
					}
					worldVertices[num] = num4 + x;
					worldVertices[num + 1] = num5 + y;
					num += 2;
				}
			}
			else
			{
				float[] attachmentVertices = slot.AttachmentVertices;
				int num10 = 0;
				int j = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = array2.Length;
				while (j < num13)
				{
					float num14 = 0f;
					float num15 = 0f;
					int num16 = array2[j++] + j;
					while (j < num16)
					{
						Bone bone2 = exposedList.Items[array2[j]];
						float num17 = array[num11] + attachmentVertices[num12];
						float num18 = array[num11 + 1] + attachmentVertices[num12 + 1];
						float num19 = array[num11 + 2];
						num14 += (num17 * bone2.m00 + num18 * bone2.m01 + bone2.worldX) * num19;
						num15 += (num17 * bone2.m10 + num18 * bone2.m11 + bone2.worldY) * num19;
						j++;
						num11 += 3;
						num12 += 2;
					}
					worldVertices[num10] = num14 + x;
					worldVertices[num10 + 1] = num15 + y;
					num10 += 2;
				}
			}
		}

		// Token: 0x0400190B RID: 6411
		internal int[] bones;

		// Token: 0x0400190C RID: 6412
		internal float[] weights;

		// Token: 0x0400190D RID: 6413
		internal float[] uvs;

		// Token: 0x0400190E RID: 6414
		internal float[] regionUVs;

		// Token: 0x0400190F RID: 6415
		internal int[] triangles;

		// Token: 0x04001910 RID: 6416
		internal float regionOffsetX;

		// Token: 0x04001911 RID: 6417
		internal float regionOffsetY;

		// Token: 0x04001912 RID: 6418
		internal float regionWidth;

		// Token: 0x04001913 RID: 6419
		internal float regionHeight;

		// Token: 0x04001914 RID: 6420
		internal float regionOriginalWidth;

		// Token: 0x04001915 RID: 6421
		internal float regionOriginalHeight;

		// Token: 0x04001916 RID: 6422
		internal float r = 1f;

		// Token: 0x04001917 RID: 6423
		internal float g = 1f;

		// Token: 0x04001918 RID: 6424
		internal float b = 1f;

		// Token: 0x04001919 RID: 6425
		internal float a = 1f;
	}
}
