using System;

namespace Spine
{
	// Token: 0x020003EF RID: 1007
	public class BoundingBoxAttachment : Attachment
	{
		// Token: 0x0600207B RID: 8315 RVA: 0x00099FEC File Offset: 0x000981EC
		public BoundingBoxAttachment(string name) : base(name)
		{
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x00099FF8 File Offset: 0x000981F8
		// (set) Token: 0x0600207D RID: 8317 RVA: 0x0009A000 File Offset: 0x00098200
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

		// Token: 0x0600207E RID: 8318 RVA: 0x0009A00C File Offset: 0x0009820C
		public void ComputeWorldVertices(Bone bone, float[] worldVertices)
		{
			float num = bone.skeleton.x + bone.worldX;
			float num2 = bone.skeleton.y + bone.worldY;
			float m = bone.m00;
			float m2 = bone.m01;
			float m3 = bone.m10;
			float m4 = bone.m11;
			float[] array = this.vertices;
			int i = 0;
			int num3 = array.Length;
			while (i < num3)
			{
				float num4 = array[i];
				float num5 = array[i + 1];
				worldVertices[i] = num4 * m + num5 * m2 + num;
				worldVertices[i + 1] = num4 * m3 + num5 * m4 + num2;
				i += 2;
			}
		}

		// Token: 0x040018D4 RID: 6356
		internal float[] vertices;
	}
}
