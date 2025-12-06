using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000601 RID: 1537
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Sets the position and rotation of the body. A GameObject can be set to control the position and rotation, or it can be manually expressed.")]
	public class SetAnimatorBody : FsmStateAction
	{
		// Token: 0x060033BE RID: 13246 RVA: 0x000E28F4 File Offset: 0x000E0AF4
		public override void Reset()
		{
			this.gameObject = null;
			this.target = null;
			this.position = new FsmVector3
			{
				UseVariable = true
			};
			this.rotation = new FsmQuaternion
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x000E2940 File Offset: 0x000E0B40
		public override void OnPreprocess()
		{
			base.Fsm.HandleAnimatorIK = true;
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x000E2950 File Offset: 0x000E0B50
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
			GameObject value = this.target.Value;
			if (value != null)
			{
				this._transform = value.transform;
			}
			this.DoSetBody();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033C1 RID: 13249 RVA: 0x000E29E4 File Offset: 0x000E0BE4
		public override void DoAnimatorIK(int layerIndex)
		{
			this.DoSetBody();
		}

		// Token: 0x060033C2 RID: 13250 RVA: 0x000E29EC File Offset: 0x000E0BEC
		private void DoSetBody()
		{
			if (this._animator == null)
			{
				return;
			}
			if (this._transform != null)
			{
				if (this.position.IsNone)
				{
					this._animator.bodyPosition = this._transform.position;
				}
				else
				{
					this._animator.bodyPosition = this._transform.position + this.position.Value;
				}
				if (this.rotation.IsNone)
				{
					this._animator.bodyRotation = this._transform.rotation;
				}
				else
				{
					this._animator.bodyRotation = this._transform.rotation * this.rotation.Value;
				}
			}
			else
			{
				if (!this.position.IsNone)
				{
					this._animator.bodyPosition = this.position.Value;
				}
				if (!this.rotation.IsNone)
				{
					this._animator.bodyRotation = this.rotation.Value;
				}
			}
		}

		// Token: 0x040024B5 RID: 9397
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024B6 RID: 9398
		[Tooltip("The gameObject target of the ik goal")]
		public FsmGameObject target;

		// Token: 0x040024B7 RID: 9399
		[Tooltip("The position of the ik goal. If Goal GameObject set, position is used as an offset from Goal")]
		public FsmVector3 position;

		// Token: 0x040024B8 RID: 9400
		[Tooltip("The rotation of the ik goal.If Goal GameObject set, rotation is used as an offset from Goal")]
		public FsmQuaternion rotation;

		// Token: 0x040024B9 RID: 9401
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040024BA RID: 9402
		private Animator _animator;

		// Token: 0x040024BB RID: 9403
		private Transform _transform;
	}
}
