using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082A RID: 2090
	[Tooltip("Sets the Scale of a Game Object. To leave any axis unchanged, set variable to 'None'.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SetScale : FsmStateAction
	{
		// Token: 0x06003CF0 RID: 15600 RVA: 0x00102CB0 File Offset: 0x00100EB0
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.z = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
			this.lateUpdate = false;
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x00102D18 File Offset: 0x00100F18
		public override void OnEnter()
		{
			this.DoSetScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x00102D34 File Offset: 0x00100F34
		public override void OnUpdate()
		{
			if (!this.lateUpdate)
			{
				this.DoSetScale();
			}
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x00102D48 File Offset: 0x00100F48
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoSetScale();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x00102D78 File Offset: 0x00100F78
		private void DoSetScale()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 localScale = (!this.vector.IsNone) ? this.vector.Value : ownerDefaultTarget.transform.localScale;
			if (!this.x.IsNone)
			{
				localScale.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				localScale.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				localScale.z = this.z.Value;
			}
			ownerDefaultTarget.transform.localScale = localScale;
		}

		// Token: 0x04002E84 RID: 11908
		[RequiredField]
		[Tooltip("The GameObject to scale.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E85 RID: 11909
		[UIHint(UIHint.Variable)]
		[Tooltip("Use stored Vector3 value, and/or set each axis below.")]
		public FsmVector3 vector;

		// Token: 0x04002E86 RID: 11910
		public FsmFloat x;

		// Token: 0x04002E87 RID: 11911
		public FsmFloat y;

		// Token: 0x04002E88 RID: 11912
		public FsmFloat z;

		// Token: 0x04002E89 RID: 11913
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002E8A RID: 11914
		[Tooltip("Perform in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
		public bool lateUpdate;
	}
}
