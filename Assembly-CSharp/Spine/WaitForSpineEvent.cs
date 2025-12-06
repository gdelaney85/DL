using System;
using System.Collections;

namespace Spine
{
	// Token: 0x02000436 RID: 1078
	public class WaitForSpineEvent : IEnumerator
	{
		// Token: 0x0600239E RID: 9118 RVA: 0x000AB4F4 File Offset: 0x000A96F4
		public WaitForSpineEvent(AnimationState state, EventData eventDataReference, bool unsubscribeAfterFiring = true)
		{
			this.Subscribe(state, eventDataReference, unsubscribeAfterFiring);
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x000AB508 File Offset: 0x000A9708
		public WaitForSpineEvent(SkeletonAnimation skeletonAnimation, EventData eventDataReference, bool unsubscribeAfterFiring = true)
		{
			this.Subscribe(skeletonAnimation.state, eventDataReference, unsubscribeAfterFiring);
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x000AB520 File Offset: 0x000A9720
		public WaitForSpineEvent(AnimationState state, string eventName, bool unsubscribeAfterFiring = true)
		{
			this.SubscribeByName(state, eventName, unsubscribeAfterFiring);
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x000AB534 File Offset: 0x000A9734
		public WaitForSpineEvent(SkeletonAnimation skeletonAnimation, string eventName, bool unsubscribeAfterFiring = true)
		{
			this.SubscribeByName(skeletonAnimation.state, eventName, unsubscribeAfterFiring);
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x000AB54C File Offset: 0x000A974C
		bool IEnumerator.MoveNext()
		{
			if (this.m_WasFired)
			{
				((IEnumerator)this).Reset();
				return false;
			}
			return true;
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x000AB564 File Offset: 0x000A9764
		void IEnumerator.Reset()
		{
			this.m_WasFired = false;
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x000AB570 File Offset: 0x000A9770
		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x000AB574 File Offset: 0x000A9774
		private void Subscribe(AnimationState state, EventData eventDataReference, bool unsubscribe)
		{
			if (state == null || eventDataReference == null)
			{
				this.m_WasFired = true;
			}
			else
			{
				this.m_AnimationState = state;
				this.m_TargetEvent = eventDataReference;
				state.Event += this.HandleAnimationStateEvent;
				this.m_unsubscribeAfterFiring = unsubscribe;
			}
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x000AB5C0 File Offset: 0x000A97C0
		private void SubscribeByName(AnimationState state, string eventName, bool unsubscribe)
		{
			if (state == null || string.IsNullOrEmpty(eventName))
			{
				this.m_WasFired = true;
			}
			else
			{
				this.m_AnimationState = state;
				this.m_EventName = eventName;
				state.Event += this.HandleAnimationStateEventByName;
				this.m_unsubscribeAfterFiring = unsubscribe;
			}
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x000AB614 File Offset: 0x000A9814
		private void HandleAnimationStateEventByName(AnimationState state, int trackIndex, Event e)
		{
			if (state != this.m_AnimationState)
			{
				return;
			}
			this.m_WasFired |= (e.Data.Name == this.m_EventName);
			if (this.m_WasFired && this.m_unsubscribeAfterFiring)
			{
				state.Event -= this.HandleAnimationStateEventByName;
			}
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x000AB67C File Offset: 0x000A987C
		private void HandleAnimationStateEvent(AnimationState state, int trackIndex, Event e)
		{
			if (state != this.m_AnimationState)
			{
				return;
			}
			this.m_WasFired |= (e.Data == this.m_TargetEvent);
			if (this.m_WasFired && this.m_unsubscribeAfterFiring)
			{
				state.Event -= this.HandleAnimationStateEvent;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x000AB6DC File Offset: 0x000A98DC
		// (set) Token: 0x060023AA RID: 9130 RVA: 0x000AB6E4 File Offset: 0x000A98E4
		public bool WillUnsubscribeAfterFiring
		{
			get
			{
				return this.m_unsubscribeAfterFiring;
			}
			set
			{
				this.m_unsubscribeAfterFiring = value;
			}
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000AB6F0 File Offset: 0x000A98F0
		public WaitForSpineEvent NowWaitFor(AnimationState state, EventData eventDataReference, bool unsubscribeAfterFiring = true)
		{
			((IEnumerator)this).Reset();
			this.Clear(state);
			this.Subscribe(state, eventDataReference, unsubscribeAfterFiring);
			return this;
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000AB714 File Offset: 0x000A9914
		public WaitForSpineEvent NowWaitFor(AnimationState state, string eventName, bool unsubscribeAfterFiring = true)
		{
			((IEnumerator)this).Reset();
			this.Clear(state);
			this.SubscribeByName(state, eventName, unsubscribeAfterFiring);
			return this;
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000AB738 File Offset: 0x000A9938
		private void Clear(AnimationState state)
		{
			state.Event -= this.HandleAnimationStateEvent;
			state.Event -= this.HandleAnimationStateEventByName;
		}

		// Token: 0x04001ACB RID: 6859
		private EventData m_TargetEvent;

		// Token: 0x04001ACC RID: 6860
		private string m_EventName;

		// Token: 0x04001ACD RID: 6861
		private AnimationState m_AnimationState;

		// Token: 0x04001ACE RID: 6862
		private bool m_WasFired;

		// Token: 0x04001ACF RID: 6863
		private bool m_unsubscribeAfterFiring;
	}
}
