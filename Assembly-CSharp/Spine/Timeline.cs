using System;

namespace Spine
{
	// Token: 0x020003D4 RID: 980
	public interface Timeline
	{
		// Token: 0x06001FCE RID: 8142
		void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha);
	}
}
