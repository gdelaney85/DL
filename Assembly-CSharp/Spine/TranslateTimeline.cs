using System;

namespace Spine
{
	// Token: 0x020003D7 RID: 983
	public class TranslateTimeline : CurveTimeline
	{
		// Token: 0x06001FDE RID: 8158 RVA: 0x00097CA4 File Offset: 0x00095EA4
		public TranslateTimeline(int frameCount) : base(frameCount)
		{
			this.frames = new float[frameCount * 3];
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x00097CBC File Offset: 0x00095EBC
		// (set) Token: 0x06001FE0 RID: 8160 RVA: 0x00097CC4 File Offset: 0x00095EC4
		public int BoneIndex
		{
			get
			{
				return this.boneIndex;
			}
			set
			{
				this.boneIndex = value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x00097CD0 File Offset: 0x00095ED0
		// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x00097CD8 File Offset: 0x00095ED8
		public float[] Frames
		{
			get
			{
				return this.frames;
			}
			set
			{
				this.frames = value;
			}
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x00097CE4 File Offset: 0x00095EE4
		public void SetFrame(int frameIndex, float time, float x, float y)
		{
			frameIndex *= 3;
			this.frames[frameIndex] = time;
			this.frames[frameIndex + 1] = x;
			this.frames[frameIndex + 2] = y;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x00097D0C File Offset: 0x00095F0C
		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			float[] array = this.frames;
			if (time < array[0])
			{
				return;
			}
			Bone bone = skeleton.bones.Items[this.boneIndex];
			if (time >= array[array.Length - 3])
			{
				bone.x += (bone.data.x + array[array.Length - 2] - bone.x) * alpha;
				bone.y += (bone.data.y + array[array.Length - 1] - bone.y) * alpha;
				return;
			}
			int num = Animation.binarySearch(array, time, 3);
			float num2 = array[num - 2];
			float num3 = array[num - 1];
			float num4 = array[num];
			float num5 = 1f - (time - num4) / (array[num + -3] - num4);
			num5 = base.GetCurvePercent(num / 3 - 1, (num5 >= 0f) ? ((num5 <= 1f) ? num5 : 1f) : 0f);
			bone.x += (bone.data.x + num2 + (array[num + 1] - num2) * num5 - bone.x) * alpha;
			bone.y += (bone.data.y + num3 + (array[num + 2] - num3) * num5 - bone.y) * alpha;
		}

		// Token: 0x04001861 RID: 6241
		protected const int PREV_FRAME_TIME = -3;

		// Token: 0x04001862 RID: 6242
		protected const int FRAME_X = 1;

		// Token: 0x04001863 RID: 6243
		protected const int FRAME_Y = 2;

		// Token: 0x04001864 RID: 6244
		internal int boneIndex;

		// Token: 0x04001865 RID: 6245
		internal float[] frames;
	}
}
