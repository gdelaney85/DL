using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C8 RID: 1992
	[Tooltip("Base class for actions that want to run a sub FSM.")]
	public abstract class RunFSMAction : FsmStateAction
	{
		// Token: 0x06003B3A RID: 15162 RVA: 0x000FD59C File Offset: 0x000FB79C
		public override void Reset()
		{
			this.runFsm = null;
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x000FD5A8 File Offset: 0x000FB7A8
		public override bool Event(FsmEvent fsmEvent)
		{
			if (this.runFsm != null && (fsmEvent.IsGlobal || fsmEvent.IsSystemEvent))
			{
				this.runFsm.Event(fsmEvent);
			}
			return false;
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x000FD5E4 File Offset: 0x000FB7E4
		public override void OnEnter()
		{
			if (this.runFsm == null)
			{
				base.Finish();
				return;
			}
			this.runFsm.OnEnable();
			if (!this.runFsm.Started)
			{
				this.runFsm.Start();
			}
			this.CheckIfFinished();
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x000FD630 File Offset: 0x000FB830
		public override void OnUpdate()
		{
			if (this.runFsm != null)
			{
				this.runFsm.Update();
				this.CheckIfFinished();
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x000FD65C File Offset: 0x000FB85C
		public override void OnFixedUpdate()
		{
			if (this.runFsm != null)
			{
				this.runFsm.FixedUpdate();
				this.CheckIfFinished();
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x06003B3F RID: 15167 RVA: 0x000FD688 File Offset: 0x000FB888
		public override void OnLateUpdate()
		{
			if (this.runFsm != null)
			{
				this.runFsm.LateUpdate();
				this.CheckIfFinished();
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x06003B40 RID: 15168 RVA: 0x000FD6B4 File Offset: 0x000FB8B4
		public override void DoTriggerEnter(Collider other)
		{
			if (this.runFsm.HandleTriggerEnter)
			{
				this.runFsm.OnTriggerEnter(other);
			}
		}

		// Token: 0x06003B41 RID: 15169 RVA: 0x000FD6D4 File Offset: 0x000FB8D4
		public override void DoTriggerStay(Collider other)
		{
			if (this.runFsm.HandleTriggerStay)
			{
				this.runFsm.OnTriggerStay(other);
			}
		}

		// Token: 0x06003B42 RID: 15170 RVA: 0x000FD6F4 File Offset: 0x000FB8F4
		public override void DoTriggerExit(Collider other)
		{
			if (this.runFsm.HandleTriggerExit)
			{
				this.runFsm.OnTriggerExit(other);
			}
		}

		// Token: 0x06003B43 RID: 15171 RVA: 0x000FD714 File Offset: 0x000FB914
		public override void DoCollisionEnter(Collision collisionInfo)
		{
			if (this.runFsm.HandleCollisionEnter)
			{
				this.runFsm.OnCollisionEnter(collisionInfo);
			}
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x000FD734 File Offset: 0x000FB934
		public override void DoCollisionStay(Collision collisionInfo)
		{
			if (this.runFsm.HandleCollisionStay)
			{
				this.runFsm.OnCollisionStay(collisionInfo);
			}
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x000FD754 File Offset: 0x000FB954
		public override void DoCollisionExit(Collision collisionInfo)
		{
			if (this.runFsm.HandleCollisionExit)
			{
				this.runFsm.OnCollisionExit(collisionInfo);
			}
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x000FD774 File Offset: 0x000FB974
		public override void DoControllerColliderHit(ControllerColliderHit collisionInfo)
		{
			this.runFsm.OnControllerColliderHit(collisionInfo);
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x000FD784 File Offset: 0x000FB984
		public override void OnGUI()
		{
			if (this.runFsm != null && this.runFsm.HandleOnGUI)
			{
				this.runFsm.OnGUI();
			}
		}

		// Token: 0x06003B48 RID: 15176 RVA: 0x000FD7B8 File Offset: 0x000FB9B8
		public override void OnExit()
		{
			if (this.runFsm != null)
			{
				this.runFsm.Stop();
			}
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x000FD7D0 File Offset: 0x000FB9D0
		protected virtual void CheckIfFinished()
		{
			if (this.runFsm == null || this.runFsm.Finished)
			{
				base.Finish();
			}
		}

		// Token: 0x04002CE2 RID: 11490
		protected Fsm runFsm;
	}
}
