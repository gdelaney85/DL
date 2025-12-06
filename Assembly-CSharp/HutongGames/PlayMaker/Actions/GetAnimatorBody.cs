using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005DD RID: 1501
	[Tooltip("Gets the avatar body mass center position and rotation. Optionally accept a GameObject to get the body transform. \nThe position and rotation are local to the gameobject")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorBody : FsmStateAction
	{
		// Token: 0x06003314 RID: 13076 RVA: 0x000E0148 File Offset: 0x000DE348
		public override void Reset()
		{
			this.gameObject = null;
			this.bodyPosition = null;
			this.bodyRotation = null;
			this.bodyGameObject = null;
			this.everyFrame = false;
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x000E0170 File Offset: 0x000DE370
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

		// Token: 0x06003316 RID: 13078 RVA: 0x000E0204 File Offset: 0x000DE404
		public override void DoAnimatorMove()
		{
			this.DoGetBodyPosition();
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x000E020C File Offset: 0x000DE40C
		private void DoGetBodyPosition()
		{
			if (this._animator == null)
			{
				return;
			}
			this.bodyPosition.Value = this._animator.bodyPosition;
			this.bodyRotation.Value = this._animator.bodyRotation;
			if (this._transform != null)
			{
				this._transform.position = this._animator.bodyPosition;
				this._transform.rotation = this._animator.bodyRotation;
			}
		}

		// Token: 0x040023F1 RID: 9201
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component and a PlayMakerAnimatorProxy component are required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023F2 RID: 9202
		[Tooltip("Repeat every frame. Useful when changing over time.")]
		public bool everyFrame;

		// Token: 0x040023F3 RID: 9203
		[ActionSection("Results")]
		[Tooltip("The avatar body mass center")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 bodyPosition;

		// Token: 0x040023F4 RID: 9204
		[UIHint(UIHint.Variable)]
		[Tooltip("The avatar body mass center")]
		public FsmQuaternion bodyRotation;

		// Token: 0x040023F5 RID: 9205
		[Tooltip("If set, apply the body mass center position and rotation to this gameObject")]
		public FsmGameObject bodyGameObject;

		// Token: 0x040023F6 RID: 9206
		private Animator _animator;

		// Token: 0x040023F7 RID: 9207
		private Transform _transform;
	}
}
