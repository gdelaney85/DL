using System;

namespace Spine
{
	// Token: 0x020003FA RID: 1018
	public class IkConstraint
	{
		// Token: 0x060021B3 RID: 8627 RVA: 0x0009C4A0 File Offset: 0x0009A6A0
		public IkConstraint(IkConstraintData data, Skeleton skeleton)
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
			this.mix = data.mix;
			this.bendDirection = data.bendDirection;
			this.bones = new ExposedList<Bone>(data.bones.Count);
			foreach (BoneData boneData in data.bones)
			{
				this.bones.Add(skeleton.FindBone(boneData.name));
			}
			this.target = skeleton.FindBone(data.target.name);
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060021B4 RID: 8628 RVA: 0x0009C598 File Offset: 0x0009A798
		public IkConstraintData Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x0009C5A0 File Offset: 0x0009A7A0
		public ExposedList<Bone> Bones
		{
			get
			{
				return this.bones;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x0009C5A8 File Offset: 0x0009A7A8
		// (set) Token: 0x060021B7 RID: 8631 RVA: 0x0009C5B0 File Offset: 0x0009A7B0
		public Bone Target
		{
			get
			{
				return this.target;
			}
			set
			{
				this.target = value;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060021B8 RID: 8632 RVA: 0x0009C5BC File Offset: 0x0009A7BC
		// (set) Token: 0x060021B9 RID: 8633 RVA: 0x0009C5C4 File Offset: 0x0009A7C4
		public int BendDirection
		{
			get
			{
				return this.bendDirection;
			}
			set
			{
				this.bendDirection = value;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x0009C5D0 File Offset: 0x0009A7D0
		// (set) Token: 0x060021BB RID: 8635 RVA: 0x0009C5D8 File Offset: 0x0009A7D8
		public float Mix
		{
			get
			{
				return this.mix;
			}
			set
			{
				this.mix = value;
			}
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x0009C5E4 File Offset: 0x0009A7E4
		public void apply()
		{
			Bone bone = this.target;
			ExposedList<Bone> exposedList = this.bones;
			int count = exposedList.Count;
			if (count != 1)
			{
				if (count == 2)
				{
					IkConstraint.apply(exposedList.Items[0], exposedList.Items[1], bone.worldX, bone.worldY, this.bendDirection, this.mix);
				}
			}
			else
			{
				IkConstraint.apply(exposedList.Items[0], bone.worldX, bone.worldY, this.mix);
			}
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x0009C670 File Offset: 0x0009A870
		public override string ToString()
		{
			return this.data.name;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x0009C680 File Offset: 0x0009A880
		public static void apply(Bone bone, float targetX, float targetY, float alpha)
		{
			float num = (bone.data.inheritRotation && bone.parent != null) ? bone.parent.worldRotation : 0f;
			float rotation = bone.rotation;
			float num2 = (float)Math.Atan2((double)(targetY - bone.worldY), (double)(targetX - bone.worldX)) * 57.295776f;
			if (bone.worldFlipX != (bone.worldFlipY != Bone.yDown))
			{
				num2 = -num2;
			}
			num2 -= num;
			bone.rotationIK = rotation + (num2 - rotation) * alpha;
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x0009C714 File Offset: 0x0009A914
		public static void apply(Bone parent, Bone child, float targetX, float targetY, int bendDirection, float alpha)
		{
			float rotation = child.rotation;
			float rotation2 = parent.rotation;
			if (alpha == 0f)
			{
				child.rotationIK = rotation;
				parent.rotationIK = rotation2;
				return;
			}
			Bone parent2 = parent.parent;
			float x;
			float y;
			if (parent2 != null)
			{
				parent2.worldToLocal(targetX, targetY, out x, out y);
				targetX = (x - parent.x) * parent2.worldScaleX;
				targetY = (y - parent.y) * parent2.worldScaleY;
			}
			else
			{
				targetX -= parent.x;
				targetY -= parent.y;
			}
			if (child.parent == parent)
			{
				x = child.x;
				y = child.y;
			}
			else
			{
				child.parent.localToWorld(child.x, child.y, out x, out y);
				parent.worldToLocal(x, y, out x, out y);
			}
			float num = x * parent.worldScaleX;
			float num2 = y * parent.worldScaleY;
			float num3 = (float)Math.Atan2((double)num2, (double)num);
			float num4 = (float)Math.Sqrt((double)(num * num + num2 * num2));
			float num5 = child.data.length * child.worldScaleX;
			float num6 = 2f * num4 * num5;
			if (num6 < 0.0001f)
			{
				child.rotationIK = rotation + ((float)Math.Atan2((double)targetY, (double)targetX) * 57.295776f - rotation2 - rotation) * alpha;
				return;
			}
			float num7 = (targetX * targetX + targetY * targetY - num4 * num4 - num5 * num5) / num6;
			if (num7 < -1f)
			{
				num7 = -1f;
			}
			else if (num7 > 1f)
			{
				num7 = 1f;
			}
			float num8 = (float)Math.Acos((double)num7) * (float)bendDirection;
			float num9 = num4 + num5 * num7;
			float num10 = num5 * (float)Math.Sin((double)num8);
			float num11 = (float)Math.Atan2((double)(targetY * num9 - targetX * num10), (double)(targetX * num9 + targetY * num10));
			float num12 = (num11 - num3) * 57.295776f - rotation2;
			if (num12 > 180f)
			{
				num12 -= 360f;
			}
			else if (num12 < -180f)
			{
				num12 += 360f;
			}
			parent.rotationIK = rotation2 + num12 * alpha;
			num12 = (num8 + num3) * 57.295776f - rotation;
			if (num12 > 180f)
			{
				num12 -= 360f;
			}
			else if (num12 < -180f)
			{
				num12 += 360f;
			}
			child.rotationIK = rotation + (num12 + parent.worldRotation - child.parent.worldRotation) * alpha;
		}

		// Token: 0x0400195F RID: 6495
		private const float radDeg = 57.295776f;

		// Token: 0x04001960 RID: 6496
		internal IkConstraintData data;

		// Token: 0x04001961 RID: 6497
		internal ExposedList<Bone> bones = new ExposedList<Bone>();

		// Token: 0x04001962 RID: 6498
		internal Bone target;

		// Token: 0x04001963 RID: 6499
		internal int bendDirection;

		// Token: 0x04001964 RID: 6500
		internal float mix;
	}
}
