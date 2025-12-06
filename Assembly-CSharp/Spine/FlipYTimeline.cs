using System;

namespace Spine
{
	// Token: 0x020003E0 RID: 992
	public class FlipYTimeline : FlipXTimeline
	{
		// Token: 0x06002023 RID: 8227 RVA: 0x00098AA0 File Offset: 0x00096CA0
		public FlipYTimeline(int frameCount) : base(frameCount)
		{
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x00098AAC File Offset: 0x00096CAC
		protected override void SetFlip(Bone bone, bool flip)
		{
			bone.flipY = flip;
		}
	}
}
