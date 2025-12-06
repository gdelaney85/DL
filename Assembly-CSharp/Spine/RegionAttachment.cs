using System;

namespace Spine
{
	// Token: 0x020003F1 RID: 1009
	public class RegionAttachment : Attachment
	{
		// Token: 0x060020B4 RID: 8372 RVA: 0x0009A4A8 File Offset: 0x000986A8
		public RegionAttachment(string name) : base(name)
		{
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x0009A518 File Offset: 0x00098718
		// (set) Token: 0x060020B6 RID: 8374 RVA: 0x0009A520 File Offset: 0x00098720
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

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060020B7 RID: 8375 RVA: 0x0009A52C File Offset: 0x0009872C
		// (set) Token: 0x060020B8 RID: 8376 RVA: 0x0009A534 File Offset: 0x00098734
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

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x0009A540 File Offset: 0x00098740
		// (set) Token: 0x060020BA RID: 8378 RVA: 0x0009A548 File Offset: 0x00098748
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

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060020BB RID: 8379 RVA: 0x0009A554 File Offset: 0x00098754
		// (set) Token: 0x060020BC RID: 8380 RVA: 0x0009A55C File Offset: 0x0009875C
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

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060020BD RID: 8381 RVA: 0x0009A568 File Offset: 0x00098768
		// (set) Token: 0x060020BE RID: 8382 RVA: 0x0009A570 File Offset: 0x00098770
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

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x0009A57C File Offset: 0x0009877C
		// (set) Token: 0x060020C0 RID: 8384 RVA: 0x0009A584 File Offset: 0x00098784
		public float Width
		{
			get
			{
				return this.width;
			}
			set
			{
				this.width = value;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x0009A590 File Offset: 0x00098790
		// (set) Token: 0x060020C2 RID: 8386 RVA: 0x0009A598 File Offset: 0x00098798
		public float Height
		{
			get
			{
				return this.height;
			}
			set
			{
				this.height = value;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x0009A5A4 File Offset: 0x000987A4
		// (set) Token: 0x060020C4 RID: 8388 RVA: 0x0009A5AC File Offset: 0x000987AC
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

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x0009A5B8 File Offset: 0x000987B8
		// (set) Token: 0x060020C6 RID: 8390 RVA: 0x0009A5C0 File Offset: 0x000987C0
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

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x0009A5CC File Offset: 0x000987CC
		// (set) Token: 0x060020C8 RID: 8392 RVA: 0x0009A5D4 File Offset: 0x000987D4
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

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x0009A5E0 File Offset: 0x000987E0
		// (set) Token: 0x060020CA RID: 8394 RVA: 0x0009A5E8 File Offset: 0x000987E8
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

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x060020CB RID: 8395 RVA: 0x0009A5F4 File Offset: 0x000987F4
		// (set) Token: 0x060020CC RID: 8396 RVA: 0x0009A5FC File Offset: 0x000987FC
		public string Path { get; set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x060020CD RID: 8397 RVA: 0x0009A608 File Offset: 0x00098808
		// (set) Token: 0x060020CE RID: 8398 RVA: 0x0009A610 File Offset: 0x00098810
		public object RendererObject { get; set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x0009A61C File Offset: 0x0009881C
		// (set) Token: 0x060020D0 RID: 8400 RVA: 0x0009A624 File Offset: 0x00098824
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

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x0009A630 File Offset: 0x00098830
		// (set) Token: 0x060020D2 RID: 8402 RVA: 0x0009A638 File Offset: 0x00098838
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

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x0009A644 File Offset: 0x00098844
		// (set) Token: 0x060020D4 RID: 8404 RVA: 0x0009A64C File Offset: 0x0009884C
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

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x0009A658 File Offset: 0x00098858
		// (set) Token: 0x060020D6 RID: 8406 RVA: 0x0009A660 File Offset: 0x00098860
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

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x0009A66C File Offset: 0x0009886C
		// (set) Token: 0x060020D8 RID: 8408 RVA: 0x0009A674 File Offset: 0x00098874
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

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x0009A680 File Offset: 0x00098880
		// (set) Token: 0x060020DA RID: 8410 RVA: 0x0009A688 File Offset: 0x00098888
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

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x0009A694 File Offset: 0x00098894
		public float[] Offset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x0009A69C File Offset: 0x0009889C
		public float[] UVs
		{
			get
			{
				return this.uvs;
			}
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x0009A6A4 File Offset: 0x000988A4
		public void SetUVs(float u, float v, float u2, float v2, bool rotate)
		{
			float[] array = this.uvs;
			if (rotate)
			{
				array[2] = u;
				array[3] = v2;
				array[4] = u;
				array[5] = v;
				array[6] = u2;
				array[7] = v;
				array[0] = u2;
				array[1] = v2;
			}
			else
			{
				array[0] = u;
				array[1] = v2;
				array[2] = u;
				array[3] = v;
				array[4] = u2;
				array[5] = v;
				array[6] = u2;
				array[7] = v2;
			}
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x0009A708 File Offset: 0x00098908
		public void UpdateOffset()
		{
			float num = this.width;
			float num2 = this.height;
			float num3 = this.scaleX;
			float num4 = this.scaleY;
			float num5 = num / this.regionOriginalWidth * num3;
			float num6 = num2 / this.regionOriginalHeight * num4;
			float num7 = -num / 2f * num3 + this.regionOffsetX * num5;
			float num8 = -num2 / 2f * num4 + this.regionOffsetY * num6;
			float num9 = num7 + this.regionWidth * num5;
			float num10 = num8 + this.regionHeight * num6;
			float num11 = this.rotation * 3.1415927f / 180f;
			float num12 = (float)Math.Cos((double)num11);
			float num13 = (float)Math.Sin((double)num11);
			float num14 = this.x;
			float num15 = this.y;
			float num16 = num7 * num12 + num14;
			float num17 = num7 * num13;
			float num18 = num8 * num12 + num15;
			float num19 = num8 * num13;
			float num20 = num9 * num12 + num14;
			float num21 = num9 * num13;
			float num22 = num10 * num12 + num15;
			float num23 = num10 * num13;
			float[] array = this.offset;
			array[0] = num16 - num19;
			array[1] = num18 + num17;
			array[2] = num16 - num23;
			array[3] = num22 + num17;
			array[4] = num20 - num23;
			array[5] = num22 + num21;
			array[6] = num20 - num19;
			array[7] = num18 + num21;
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x0009A860 File Offset: 0x00098A60
		public void ComputeWorldVertices(Bone bone, float[] worldVertices)
		{
			float num = bone.skeleton.x + bone.worldX;
			float num2 = bone.skeleton.y + bone.worldY;
			float m = bone.m00;
			float m2 = bone.m01;
			float m3 = bone.m10;
			float m4 = bone.m11;
			float[] array = this.offset;
			worldVertices[0] = array[0] * m + array[1] * m2 + num;
			worldVertices[1] = array[0] * m3 + array[1] * m4 + num2;
			worldVertices[2] = array[2] * m + array[3] * m2 + num;
			worldVertices[3] = array[2] * m3 + array[3] * m4 + num2;
			worldVertices[4] = array[4] * m + array[5] * m2 + num;
			worldVertices[5] = array[4] * m3 + array[5] * m4 + num2;
			worldVertices[6] = array[6] * m + array[7] * m2 + num;
			worldVertices[7] = array[6] * m3 + array[7] * m4 + num2;
		}

		// Token: 0x040018EE RID: 6382
		public const int X1 = 0;

		// Token: 0x040018EF RID: 6383
		public const int Y1 = 1;

		// Token: 0x040018F0 RID: 6384
		public const int X2 = 2;

		// Token: 0x040018F1 RID: 6385
		public const int Y2 = 3;

		// Token: 0x040018F2 RID: 6386
		public const int X3 = 4;

		// Token: 0x040018F3 RID: 6387
		public const int Y3 = 5;

		// Token: 0x040018F4 RID: 6388
		public const int X4 = 6;

		// Token: 0x040018F5 RID: 6389
		public const int Y4 = 7;

		// Token: 0x040018F6 RID: 6390
		internal float x;

		// Token: 0x040018F7 RID: 6391
		internal float y;

		// Token: 0x040018F8 RID: 6392
		internal float rotation;

		// Token: 0x040018F9 RID: 6393
		internal float scaleX = 1f;

		// Token: 0x040018FA RID: 6394
		internal float scaleY = 1f;

		// Token: 0x040018FB RID: 6395
		internal float width;

		// Token: 0x040018FC RID: 6396
		internal float height;

		// Token: 0x040018FD RID: 6397
		internal float regionOffsetX;

		// Token: 0x040018FE RID: 6398
		internal float regionOffsetY;

		// Token: 0x040018FF RID: 6399
		internal float regionWidth;

		// Token: 0x04001900 RID: 6400
		internal float regionHeight;

		// Token: 0x04001901 RID: 6401
		internal float regionOriginalWidth;

		// Token: 0x04001902 RID: 6402
		internal float regionOriginalHeight;

		// Token: 0x04001903 RID: 6403
		internal float[] offset = new float[8];

		// Token: 0x04001904 RID: 6404
		internal float[] uvs = new float[8];

		// Token: 0x04001905 RID: 6405
		internal float r = 1f;

		// Token: 0x04001906 RID: 6406
		internal float g = 1f;

		// Token: 0x04001907 RID: 6407
		internal float b = 1f;

		// Token: 0x04001908 RID: 6408
		internal float a = 1f;
	}
}
