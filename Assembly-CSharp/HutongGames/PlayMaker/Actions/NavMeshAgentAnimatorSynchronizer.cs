using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005FF RID: 1535
	[Tooltip("Synchronize a NavMesh Agent velocity and rotation with the animator process.")]
	[ActionCategory(ActionCategory.Animator)]
	public class NavMeshAgentAnimatorSynchronizer : FsmStateAction
	{
		// Token: 0x060033B5 RID: 13237 RVA: 0x000E2768 File Offset: 0x000E0968
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x000E2774 File Offset: 0x000E0974
		public override void OnPreprocess()
		{
			base.Fsm.HandleAnimatorMove = true;
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x000E2784 File Offset: 0x000E0984
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			this._agent = ownerDefaultTarget.GetComponent<NavMeshAgent>();
			this._animator = ownerDefaultTarget.GetComponent<Animator>();
			if (this._animator == null)
			{
				base.Finish();
				return;
			}
			this._trans = ownerDefaultTarget.transform;
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x000E27F4 File Offset: 0x000E09F4
		public override void DoAnimatorMove()
		{
			this._agent.velocity = this._animator.deltaPosition / Time.deltaTime;
			this._trans.rotation = this._animator.rootRotation;
		}

		// Token: 0x040024AE RID: 9390
		[RequiredField]
		[CheckForComponent(typeof(NavMeshAgent))]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Agent target. An Animator component and a NavMeshAgent component are required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024AF RID: 9391
		private Animator _animator;

		// Token: 0x040024B0 RID: 9392
		private NavMeshAgent _agent;

		// Token: 0x040024B1 RID: 9393
		private Transform _trans;
	}
}
