using System;

namespace Spine
{
	// Token: 0x02000402 RID: 1026
	public class SkeletonBounds
	{
		// Token: 0x06002220 RID: 8736 RVA: 0x0009F6F4 File Offset: 0x0009D8F4
		public SkeletonBounds()
		{
			this.BoundingBoxes = new ExposedList<BoundingBoxAttachment>();
			this.Polygons = new ExposedList<Polygon>();
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x0009F720 File Offset: 0x0009D920
		// (set) Token: 0x06002222 RID: 8738 RVA: 0x0009F728 File Offset: 0x0009D928
		public ExposedList<BoundingBoxAttachment> BoundingBoxes { get; private set; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x0009F734 File Offset: 0x0009D934
		// (set) Token: 0x06002224 RID: 8740 RVA: 0x0009F73C File Offset: 0x0009D93C
		public ExposedList<Polygon> Polygons { get; private set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x0009F748 File Offset: 0x0009D948
		// (set) Token: 0x06002226 RID: 8742 RVA: 0x0009F750 File Offset: 0x0009D950
		public float MinX
		{
			get
			{
				return this.minX;
			}
			set
			{
				this.minX = value;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x0009F75C File Offset: 0x0009D95C
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x0009F764 File Offset: 0x0009D964
		public float MinY
		{
			get
			{
				return this.minY;
			}
			set
			{
				this.minY = value;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x0009F770 File Offset: 0x0009D970
		// (set) Token: 0x0600222A RID: 8746 RVA: 0x0009F778 File Offset: 0x0009D978
		public float MaxX
		{
			get
			{
				return this.maxX;
			}
			set
			{
				this.maxX = value;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x0009F784 File Offset: 0x0009D984
		// (set) Token: 0x0600222C RID: 8748 RVA: 0x0009F78C File Offset: 0x0009D98C
		public float MaxY
		{
			get
			{
				return this.maxY;
			}
			set
			{
				this.maxY = value;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x0009F798 File Offset: 0x0009D998
		public float Width
		{
			get
			{
				return this.maxX - this.minX;
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x0009F7A8 File Offset: 0x0009D9A8
		public float Height
		{
			get
			{
				return this.maxY - this.minY;
			}
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x0009F7B8 File Offset: 0x0009D9B8
		public void Update(Skeleton skeleton, bool updateAabb)
		{
			ExposedList<BoundingBoxAttachment> boundingBoxes = this.BoundingBoxes;
			ExposedList<Polygon> polygons = this.Polygons;
			ExposedList<Slot> slots = skeleton.slots;
			int count = slots.Count;
			boundingBoxes.Clear(true);
			int i = 0;
			int count2 = polygons.Count;
			while (i < count2)
			{
				this.polygonPool.Add(polygons.Items[i]);
				i++;
			}
			polygons.Clear(true);
			for (int j = 0; j < count; j++)
			{
				Slot slot = slots.Items[j];
				BoundingBoxAttachment boundingBoxAttachment = slot.attachment as BoundingBoxAttachment;
				if (boundingBoxAttachment != null)
				{
					boundingBoxes.Add(boundingBoxAttachment);
					int count3 = this.polygonPool.Count;
					Polygon polygon;
					if (count3 > 0)
					{
						polygon = this.polygonPool.Items[count3 - 1];
						this.polygonPool.RemoveAt(count3 - 1);
					}
					else
					{
						polygon = new Polygon();
					}
					polygons.Add(polygon);
					int num = boundingBoxAttachment.Vertices.Length;
					polygon.Count = num;
					if (polygon.Vertices.Length < num)
					{
						polygon.Vertices = new float[num];
					}
					boundingBoxAttachment.ComputeWorldVertices(slot.bone, polygon.Vertices);
				}
			}
			if (updateAabb)
			{
				this.aabbCompute();
			}
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x0009F908 File Offset: 0x0009DB08
		private void aabbCompute()
		{
			float val = 2.1474836E+09f;
			float val2 = 2.1474836E+09f;
			float val3 = -2.1474836E+09f;
			float val4 = -2.1474836E+09f;
			ExposedList<Polygon> polygons = this.Polygons;
			int i = 0;
			int count = polygons.Count;
			while (i < count)
			{
				Polygon polygon = polygons.Items[i];
				float[] vertices = polygon.Vertices;
				int j = 0;
				int count2 = polygon.Count;
				while (j < count2)
				{
					float val5 = vertices[j];
					float val6 = vertices[j + 1];
					val = Math.Min(val, val5);
					val2 = Math.Min(val2, val6);
					val3 = Math.Max(val3, val5);
					val4 = Math.Max(val4, val6);
					j += 2;
				}
				i++;
			}
			this.minX = val;
			this.minY = val2;
			this.maxX = val3;
			this.maxY = val4;
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x0009F9DC File Offset: 0x0009DBDC
		public bool AabbContainsPoint(float x, float y)
		{
			return x >= this.minX && x <= this.maxX && y >= this.minY && y <= this.maxY;
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x0009FA14 File Offset: 0x0009DC14
		public bool AabbIntersectsSegment(float x1, float y1, float x2, float y2)
		{
			float num = this.minX;
			float num2 = this.minY;
			float num3 = this.maxX;
			float num4 = this.maxY;
			if ((x1 <= num && x2 <= num) || (y1 <= num2 && y2 <= num2) || (x1 >= num3 && x2 >= num3) || (y1 >= num4 && y2 >= num4))
			{
				return false;
			}
			float num5 = (y2 - y1) / (x2 - x1);
			float num6 = num5 * (num - x1) + y1;
			if (num6 > num2 && num6 < num4)
			{
				return true;
			}
			num6 = num5 * (num3 - x1) + y1;
			if (num6 > num2 && num6 < num4)
			{
				return true;
			}
			float num7 = (num2 - y1) / num5 + x1;
			if (num7 > num && num7 < num3)
			{
				return true;
			}
			num7 = (num4 - y1) / num5 + x1;
			return num7 > num && num7 < num3;
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x0009FAF4 File Offset: 0x0009DCF4
		public bool AabbIntersectsSkeleton(SkeletonBounds bounds)
		{
			return this.minX < bounds.maxX && this.maxX > bounds.minX && this.minY < bounds.maxY && this.maxY > bounds.minY;
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x0009FB48 File Offset: 0x0009DD48
		public bool ContainsPoint(Polygon polygon, float x, float y)
		{
			float[] vertices = polygon.Vertices;
			int count = polygon.Count;
			int num = count - 2;
			bool flag = false;
			for (int i = 0; i < count; i += 2)
			{
				float num2 = vertices[i + 1];
				float num3 = vertices[num + 1];
				if ((num2 < y && num3 >= y) || (num3 < y && num2 >= y))
				{
					float num4 = vertices[i];
					if (num4 + (y - num2) / (num3 - num2) * (vertices[num] - num4) < x)
					{
						flag = !flag;
					}
				}
				num = i;
			}
			return flag;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x0009FBD8 File Offset: 0x0009DDD8
		public BoundingBoxAttachment ContainsPoint(float x, float y)
		{
			ExposedList<Polygon> polygons = this.Polygons;
			int i = 0;
			int count = polygons.Count;
			while (i < count)
			{
				if (this.ContainsPoint(polygons.Items[i], x, y))
				{
					return this.BoundingBoxes.Items[i];
				}
				i++;
			}
			return null;
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x0009FC2C File Offset: 0x0009DE2C
		public BoundingBoxAttachment IntersectsSegment(float x1, float y1, float x2, float y2)
		{
			ExposedList<Polygon> polygons = this.Polygons;
			int i = 0;
			int count = polygons.Count;
			while (i < count)
			{
				if (this.IntersectsSegment(polygons.Items[i], x1, y1, x2, y2))
				{
					return this.BoundingBoxes.Items[i];
				}
				i++;
			}
			return null;
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x0009FC80 File Offset: 0x0009DE80
		public bool IntersectsSegment(Polygon polygon, float x1, float y1, float x2, float y2)
		{
			float[] vertices = polygon.Vertices;
			int count = polygon.Count;
			float num = x1 - x2;
			float num2 = y1 - y2;
			float num3 = x1 * y2 - y1 * x2;
			float num4 = vertices[count - 2];
			float num5 = vertices[count - 1];
			for (int i = 0; i < count; i += 2)
			{
				float num6 = vertices[i];
				float num7 = vertices[i + 1];
				float num8 = num4 * num7 - num5 * num6;
				float num9 = num4 - num6;
				float num10 = num5 - num7;
				float num11 = num * num10 - num2 * num9;
				float num12 = (num3 * num9 - num * num8) / num11;
				if (((num12 >= num4 && num12 <= num6) || (num12 >= num6 && num12 <= num4)) && ((num12 >= x1 && num12 <= x2) || (num12 >= x2 && num12 <= x1)))
				{
					float num13 = (num3 * num10 - num2 * num8) / num11;
					if (((num13 >= num5 && num13 <= num7) || (num13 >= num7 && num13 <= num5)) && ((num13 >= y1 && num13 <= y2) || (num13 >= y2 && num13 <= y1)))
					{
						return true;
					}
				}
				num4 = num6;
				num5 = num7;
			}
			return false;
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0009FDC0 File Offset: 0x0009DFC0
		public Polygon getPolygon(BoundingBoxAttachment attachment)
		{
			int num = this.BoundingBoxes.IndexOf(attachment);
			return (num != -1) ? this.Polygons.Items[num] : null;
		}

		// Token: 0x0400199A RID: 6554
		private ExposedList<Polygon> polygonPool = new ExposedList<Polygon>();

		// Token: 0x0400199B RID: 6555
		private float minX;

		// Token: 0x0400199C RID: 6556
		private float minY;

		// Token: 0x0400199D RID: 6557
		private float maxX;

		// Token: 0x0400199E RID: 6558
		private float maxY;
	}
}
