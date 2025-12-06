using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C5 RID: 1989
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Rotates a Game Object around each Axis. Use a Vector3 Variable and/or XYZ components. To leave any axis unchanged, set variable to 'None'.")]
	public class Rotate : FsmStateAction
	{
		// Token: 0x06003B29 RID: 15145 RVA: 0x000FD11C File Offset: 0x000FB31C
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.xAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.yAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.zAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.space = Space.Self;
			this.perSecond = false;
			this.everyFrame = true;
			this.lateUpdate = false;
			this.fixedUpdate = false;
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x000FD198 File Offset: 0x000FB398
		public override void OnPreprocess()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003B2B RID: 15147 RVA: 0x000FD1A8 File Offset: 0x000FB3A8
		public override void OnEnter()
		{
			if (!this.everyFrame && !this.lateUpdate && !this.fixedUpdate)
			{
				this.DoRotate();
				base.Finish();
			}
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x000FD1D8 File Offset: 0x000FB3D8
		public override void OnUpdate()
		{
			if (!this.lateUpdate && !this.fixedUpdate)
			{
				this.DoRotate();
			}
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x000FD1F8 File Offset: 0x000FB3F8
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoRotate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x000FD228 File Offset: 0x000FB428
		public override void OnFixedUpdate()
		{
			if (this.fixedUpdate)
			{
				this.DoRotate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x000FD258 File Offset: 0x000FB458
		private void DoRotate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector = (!this.vector.IsNone) ? this.vector.Value : new Vector3(this.xAngle.Value, this.yAngle.Value, this.zAngle.Value);
			if (!this.xAngle.IsNone)
			{
				vector.x = this.xAngle.Value;
			}
			if (!this.yAngle.IsNone)
			{
				vector.y = this.yAngle.Value;
			}
			if (!this.zAngle.IsNone)
			{
				vector.z = this.zAngle.Value;
			}
			if (!this.perSecond)
			{
				ownerDefaultTarget.transform.Rotate(vector, this.space);
			}
			else
			{
				ownerDefaultTarget.transform.Rotate(vector * Time.deltaTime, this.space);
			}
		}

		// Token: 0x04002CCF RID: 11471
		[RequiredField]
		[Tooltip("The game object to rotate.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002CD0 RID: 11472
		[UIHint(UIHint.Variable)]
		[Tooltip("A rotation vector. NOTE: You can override individual axis below.")]
		public FsmVector3 vector;

		// Token: 0x04002CD1 RID: 11473
		[Tooltip("Rotation around x axis.")]
		public FsmFloat xAngle;

		// Token: 0x04002CD2 RID: 11474
		[Tooltip("Rotation around y axis.")]
		public FsmFloat yAngle;

		// Token: 0x04002CD3 RID: 11475
		[Tooltip("Rotation around z axis.")]
		public FsmFloat zAngle;

		// Token: 0x04002CD4 RID: 11476
		[Tooltip("Rotate in local or world space.")]
		public Space space;

		// Token: 0x04002CD5 RID: 11477
		[Tooltip("Rotate over one second")]
		public bool perSecond;

		// Token: 0x04002CD6 RID: 11478
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002CD7 RID: 11479
		[Tooltip("Perform the rotation in LateUpdate. This is useful if you want to override the rotation of objects that are animated or otherwise rotated in Update.")]
		public bool lateUpdate;

		// Token: 0x04002CD8 RID: 11480
		[Tooltip("Perform the rotation in FixedUpdate. This is useful when working with rigid bodies and physics.")]
		public bool fixedUpdate;
	}
}
