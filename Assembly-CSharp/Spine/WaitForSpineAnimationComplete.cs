using System;
using System.Collections;

namespace Spine
{
	// Token: 0x02000435 RID: 1077
	public class WaitForSpineAnimationComplete : IEnumerator
	{
		// Token: 0x06002397 RID: 9111 RVA: 0x000AB470 File Offset: 0x000A9670
		public WaitForSpineAnimationComplete(TrackEntry trackEntry)
		{
			this.SafeSubscribe(trackEntry);
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x000AB480 File Offset: 0x000A9680
		bool IEnumerator.MoveNext()
		{
			if (this.m_WasFired)
			{
				((IEnumerator)this).Reset();
				return false;
			}
			return true;
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x000AB498 File Offset: 0x000A9698
		void IEnumerator.Reset()
		{
			this.m_WasFired = false;
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x000AB4A4 File Offset: 0x000A96A4
		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x000AB4A8 File Offset: 0x000A96A8
		private void HandleComplete(AnimationState state, int trackIndex, int loopCount)
		{
			this.m_WasFired = true;
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x000AB4B4 File Offset: 0x000A96B4
		private void SafeSubscribe(TrackEntry trackEntry)
		{
			if (trackEntry == null)
			{
				this.m_WasFired = true;
			}
			else
			{
				trackEntry.Complete += this.HandleComplete;
			}
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x000AB4E8 File Offset: 0x000A96E8
		public WaitForSpineAnimationComplete NowWaitFor(TrackEntry trackEntry)
		{
			this.SafeSubscribe(trackEntry);
			return this;
		}

		// Token: 0x04001ACA RID: 6858
		private bool m_WasFired;
	}
}
