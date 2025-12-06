using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000887 RID: 2183
	[Tooltip("iTween base action - don't use!")]
	public abstract class iTweenFsmAction : FsmStateAction
	{
		// Token: 0x06003E7C RID: 15996 RVA: 0x00108794 File Offset: 0x00106994
		public override void Reset()
		{
			this.startEvent = null;
			this.finishEvent = null;
			this.realTime = new FsmBool
			{
				Value = false
			};
			this.stopOnExit = new FsmBool
			{
				Value = true
			};
			this.loopDontFinish = new FsmBool
			{
				Value = true
			};
			this.itweenType = string.Empty;
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x001087F8 File Offset: 0x001069F8
		protected void OnEnteriTween(FsmOwnerDefault anOwner)
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(anOwner);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.itweenEvents = ownerDefaultTarget.AddComponent<iTweenFSMEvents>();
			this.itweenEvents.itweenFSMAction = this;
			iTweenFSMEvents.itweenIDCount++;
			this.itweenID = iTweenFSMEvents.itweenIDCount;
			this.itweenEvents.itweenID = iTweenFSMEvents.itweenIDCount;
			this.itweenEvents.donotfinish = (!this.loopDontFinish.IsNone && this.loopDontFinish.Value);
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x0010888C File Offset: 0x00106A8C
		protected void IsLoop(bool aValue)
		{
			if (this.itweenEvents != null)
			{
				this.itweenEvents.islooping = aValue;
			}
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x001088AC File Offset: 0x00106AAC
		protected void OnExitiTween(FsmOwnerDefault anOwner)
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(anOwner);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.itweenEvents)
			{
				UnityEngine.Object.Destroy(this.itweenEvents);
			}
			if (this.stopOnExit.IsNone)
			{
				iTween.Stop(ownerDefaultTarget, this.itweenType);
			}
			else if (this.stopOnExit.Value)
			{
				iTween.Stop(ownerDefaultTarget, this.itweenType);
			}
		}

		// Token: 0x04003039 RID: 12345
		[ActionSection("Events")]
		public FsmEvent startEvent;

		// Token: 0x0400303A RID: 12346
		public FsmEvent finishEvent;

		// Token: 0x0400303B RID: 12347
		[Tooltip("Setting this to true will allow the animation to continue independent of the current time which is helpful for animating menus after a game has been paused by setting Time.timeScale=0.")]
		public FsmBool realTime;

		// Token: 0x0400303C RID: 12348
		public FsmBool stopOnExit;

		// Token: 0x0400303D RID: 12349
		public FsmBool loopDontFinish;

		// Token: 0x0400303E RID: 12350
		internal iTweenFSMEvents itweenEvents;

		// Token: 0x0400303F RID: 12351
		protected string itweenType = string.Empty;

		// Token: 0x04003040 RID: 12352
		protected int itweenID = -1;

		// Token: 0x02000888 RID: 2184
		public enum AxisRestriction
		{
			// Token: 0x04003042 RID: 12354
			none,
			// Token: 0x04003043 RID: 12355
			x,
			// Token: 0x04003044 RID: 12356
			y,
			// Token: 0x04003045 RID: 12357
			z,
			// Token: 0x04003046 RID: 12358
			xy,
			// Token: 0x04003047 RID: 12359
			xz,
			// Token: 0x04003048 RID: 12360
			yz
		}
	}
}
