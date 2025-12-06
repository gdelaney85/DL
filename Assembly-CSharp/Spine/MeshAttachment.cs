using System;

namespace Spine
{
	// Token: 0x020003F0 RID: 1008
	public class MeshAttachment : Attachment
	{
		// Token: 0x0600207F RID: 8319 RVA: 0x0009A0B4 File Offset: 0x000982B4
		public MeshAttachment(string name) : base(name)
		{
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x0009A0EC File Offset: 0x000982EC
		// (set) Token: 0x06002081 RID: 8321 RVA: 0x0009A0F4 File Offset: 0x000982F4
		public int HullLength { get; set; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x0009A100 File Offset: 0x00098300
		// (set) Token: 0x06002083 RID: 8323 RVA: 0x0009A108 File Offset: 0x00098308
		public float[] Vertices
		{
			get
			{
				return this.vertices;
			}
			set
			{
				this.vertices = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x0009A114 File Offset: 0x00098314
		// (set) Token: 0x06002085 RID: 8325 RVA: 0x0009A11C File Offset: 0x0009831C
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

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06002086 RID: 8326 RVA: 0x0009A128 File Offset: 0x00098328
		// (set) Token: 0x06002087 RID: 8327 RVA: 0x0009A130 File Offset: 0x00098330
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

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x0009A13C File Offset: 0x0009833C
		// (set) Token: 0x06002089 RID: 8329 RVA: 0x0009A144 File Offset: 0x00098344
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

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x0600208A RID: 8330 RVA: 0x0009A150 File Offset: 0x00098350
		// (set) Token: 0x0600208B RID: 8331 RVA: 0x0009A158 File Offset: 0x00098358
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

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x0009A164 File Offset: 0x00098364
		// (set) Token: 0x0600208D RID: 8333 RVA: 0x0009A16C File Offset: 0x0009836C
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

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x0009A178 File Offset: 0x00098378
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x0009A180 File Offset: 0x00098380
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

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x0009A18C File Offset: 0x0009838C
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x0009A194 File Offset: 0x00098394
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

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x0009A1A0 File Offset: 0x000983A0
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x0009A1A8 File Offset: 0x000983A8
		public string Path { get; set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x0009A1B4 File Offset: 0x000983B4
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x0009A1BC File Offset: 0x000983BC
		public object RendererObject { get; set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06002096 RID: 8342 RVA: 0x0009A1C8 File Offset: 0x000983C8
		// (set) Token: 0x06002097 RID: 8343 RVA: 0x0009A1D0 File Offset: 0x000983D0
		public float RegionU { get; set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x0009A1DC File Offset: 0x000983DC
		// (set) Token: 0x06002099 RID: 8345 RVA: 0x0009A1E4 File Offset: 0x000983E4
		public float RegionV { get; set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x0009A1F0 File Offset: 0x000983F0
		// (set) Token: 0x0600209B RID: 8347 RVA: 0x0009A1F8 File Offset: 0x000983F8
		public float RegionU2 { get; set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x0009A204 File Offset: 0x00098404
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x0009A20C File Offset: 0x0009840C
		public float RegionV2 { get; set; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x0009A218 File Offset: 0x00098418
		// (set) Token: 0x0600209F RID: 8351 RVA: 0x0009A220 File Offset: 0x00098420
		public bool RegionRotate { get; set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x0009A22C File Offset: 0x0009842C
		// (set) Token: 0x060020A1 RID: 8353 RVA: 0x0009A234 File Offset: 0x00098434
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

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0009A240 File Offset: 0x00098440
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x0009A248 File Offset: 0x00098448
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

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0009A254 File Offset: 0x00098454
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x0009A25C File Offset: 0x0009845C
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

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x0009A268 File Offset: 0x00098468
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x0009A270 File Offset: 0x00098470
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

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x0009A27C File Offset: 0x0009847C
		// (set) Token: 0x060020A9 RID: 8361 RVA: 0x0009A284 File Offset: 0x00098484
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

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x0009A290 File Offset: 0x00098490
		// (set) Token: 0x060020AB RID: 8363 RVA: 0x0009A298 File Offset: 0x00098498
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

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x0009A2A4 File Offset: 0x000984A4
		// (set) Token: 0x060020AD RID: 8365 RVA: 0x0009A2AC File Offset: 0x000984AC
		public int[] Edges { get; set; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x0009A2B8 File Offset: 0x000984B8
		// (set) Token: 0x060020AF RID: 8367 RVA: 0x0009A2C0 File Offset: 0x000984C0
		public float Width { get; set; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x0009A2CC File Offset: 0x000984CC
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x0009A2D4 File Offset: 0x000984D4
		public float Height { get; set; }

		// Token: 0x060020B2 RID: 8370 RVA: 0x0009A2E0 File Offset: 0x000984E0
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

		// Token: 0x060020B3 RID: 8371 RVA: 0x0009A3E0 File Offset: 0x000985E0
		public void ComputeWorldVertices(Slot slot, float[] worldVertices)
		{
			Bone bone = slot.bone;
			float num = bone.skeleton.x + bone.worldX;
			float num2 = bone.skeleton.y + bone.worldY;
			float m = bone.m00;
			float m2 = bone.m01;
			float m3 = bone.m10;
			float m4 = bone.m11;
			float[] attachmentVertices = this.vertices;
			int num3 = attachmentVertices.Length;
			if (slot.attachmentVerticesCount == num3)
			{
				attachmentVertices = slot.AttachmentVertices;
			}
			for (int i = 0; i < num3; i += 2)
			{
				float num4 = attachmentVertices[i];
				float num5 = attachmentVertices[i + 1];
				worldVertices[i] = num4 * m + num5 * m2 + num;
				worldVertices[i + 1] = num4 * m3 + num5 * m4 + num2;
			}
		}

		// Token: 0x040018D5 RID: 6357
		internal float[] vertices;

		// Token: 0x040018D6 RID: 6358
		internal float[] uvs;

		// Token: 0x040018D7 RID: 6359
		internal float[] regionUVs;

		// Token: 0x040018D8 RID: 6360
		internal int[] triangles;

		// Token: 0x040018D9 RID: 6361
		internal float regionOffsetX;

		// Token: 0x040018DA RID: 6362
		internal float regionOffsetY;

		// Token: 0x040018DB RID: 6363
		internal float regionWidth;

		// Token: 0x040018DC RID: 6364
		internal float regionHeight;

		// Token: 0x040018DD RID: 6365
		internal float regionOriginalWidth;

		// Token: 0x040018DE RID: 6366
		internal float regionOriginalHeight;

		// Token: 0x040018DF RID: 6367
		internal float r = 1f;

		// Token: 0x040018E0 RID: 6368
		internal float g = 1f;

		// Token: 0x040018E1 RID: 6369
		internal float b = 1f;

		// Token: 0x040018E2 RID: 6370
		internal float a = 1f;
	}
}
