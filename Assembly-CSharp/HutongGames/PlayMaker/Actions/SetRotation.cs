using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000829 RID: 2089
	[Tooltip("Sets the Rotation of a Game Object. To leave any axis unchanged, set variable to 'None'.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SetRotation : FsmStateAction
	{
		// Token: 0x06003CEA RID: 15594 RVA: 0x00102A90 File Offset: 0x00100C90
		public override void Reset()
		{
			this.gameObject = null;
			this.quaternion = null;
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
			this.space = Space.World;
			this.everyFrame = false;
			this.lateUpdate = false;
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x00102B04 File Offset: 0x00100D04
		public override void OnEnter()
		{
			if (!this.everyFrame && !this.lateUpdate)
			{
				this.DoSetRotation();
				base.Finish();
			}
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x00102B34 File Offset: 0x00100D34
		public override void OnUpdate()
		{
			if (!this.lateUpdate)
			{
				this.DoSetRotation();
			}
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x00102B48 File Offset: 0x00100D48
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoSetRotation();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x00102B78 File Offset: 0x00100D78
		private void DoSetRotation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector;
			if (!this.quaternion.IsNone)
			{
				vector = this.quaternion.Value.eulerAngles;
			}
			else if (!this.vector.IsNone)
			{
				vector = this.vector.Value;
			}
			else
			{
				vector = ((this.space != Space.Self) ? ownerDefaultTarget.transform.eulerAngles : ownerDefaultTarget.transform.localEulerAngles);
			}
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
			if (this.space == Space.Self)
			{
				ownerDefaultTarget.transform.localEulerAngles = vector;
			}
			else
			{
				ownerDefaultTarget.transform.eulerAngles = vector;
			}
		}

		// Token: 0x04002E7B RID: 11899
		[Tooltip("The GameObject to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E7C RID: 11900
		[UIHint(UIHint.Variable)]
		[Tooltip("Use a stored quaternion, or vector angles below.")]
		public FsmQuaternion quaternion;

		// Token: 0x04002E7D RID: 11901
		[UIHint(UIHint.Variable)]
		[Tooltip("Use euler angles stored in a Vector3 variable, and/or set each axis below.")]
		[Title("Euler Angles")]
		public FsmVector3 vector;

		// Token: 0x04002E7E RID: 11902
		public FsmFloat xAngle;

		// Token: 0x04002E7F RID: 11903
		public FsmFloat yAngle;

		// Token: 0x04002E80 RID: 11904
		public FsmFloat zAngle;

		// Token: 0x04002E81 RID: 11905
		[Tooltip("Use local or world space.")]
		public Space space;

		// Token: 0x04002E82 RID: 11906
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002E83 RID: 11907
		[Tooltip("Perform in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
		public bool lateUpdate;
	}
}
