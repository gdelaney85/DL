using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005FC RID: 1532
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the avatar body mass center position and rotation.Optionally accept a GameObject to get the body transform. \nThe position and rotation are local to the gameobject")]
	public class GetAnimatorRoot : FsmStateActionAnimatorBase
	{
		// Token: 0x060033A6 RID: 13222 RVA: 0x000E23E8 File Offset: 0x000E05E8
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.rootPosition = null;
			this.rootRotation = null;
			this.bodyGameObject = null;
		}

		// Token: 0x060033A7 RID: 13223 RVA: 0x000E2418 File Offset: 0x000E0618
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			this._animator = ownerDefaultTarget.GetComponent<Animator>();
			if (this._animator == null)
			{
				base.Finish();
				return;
			}
			GameObject value = this.bodyGameObject.Value;
			if (value != null)
			{
				this._transform = value.transform;
			}
			this.DoGetBodyPosition();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x000E24AC File Offset: 0x000E06AC
		public override void OnActionUpdate()
		{
			this.DoGetBodyPosition();
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x000E24B4 File Offset: 0x000E06B4
		private void DoGetBodyPosition()
		{
			if (this._animator == null)
			{
				return;
			}
			this.rootPosition.Value = this._animator.rootPosition;
			this.rootRotation.Value = this._animator.rootRotation;
			if (this._transform != null)
			{
				this._transform.position = this._animator.rootPosition;
				this._transform.rotation = this._animator.rootRotation;
			}
		}

		// Token: 0x0400249F RID: 9375
		[Tooltip("The target.")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024A0 RID: 9376
		[Tooltip("The avatar body mass center")]
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 rootPosition;

		// Token: 0x040024A1 RID: 9377
		[UIHint(UIHint.Variable)]
		[Tooltip("The avatar body mass center")]
		public FsmQuaternion rootRotation;

		// Token: 0x040024A2 RID: 9378
		[Tooltip("If set, apply the body mass center position and rotation to this gameObject")]
		public FsmGameObject bodyGameObject;

		// Token: 0x040024A3 RID: 9379
		private Animator _animator;

		// Token: 0x040024A4 RID: 9380
		private Transform _transform;
	}
}
