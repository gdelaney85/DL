using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000823 RID: 2083
	[Tooltip("Sets the Position of a Game Object. To leave any axis unchanged, set variable to 'None'.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SetPosition : FsmStateAction
	{
		// Token: 0x06003CCF RID: 15567 RVA: 0x00102444 File Offset: 0x00100644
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
			this.space = Space.Self;
			this.everyFrame = false;
			this.lateUpdate = false;
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x001024B0 File Offset: 0x001006B0
		public override void OnEnter()
		{
			if (!this.everyFrame && !this.lateUpdate)
			{
				this.DoSetPosition();
				base.Finish();
			}
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x001024E0 File Offset: 0x001006E0
		public override void OnUpdate()
		{
			if (!this.lateUpdate)
			{
				this.DoSetPosition();
			}
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x001024F4 File Offset: 0x001006F4
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoSetPosition();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x00102524 File Offset: 0x00100724
		private void DoSetPosition()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector;
			if (this.vector.IsNone)
			{
				vector = ((this.space != Space.World) ? ownerDefaultTarget.transform.localPosition : ownerDefaultTarget.transform.position);
			}
			else
			{
				vector = this.vector.Value;
			}
			if (!this.x.IsNone)
			{
				vector.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				vector.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				vector.z = this.z.Value;
			}
			if (this.space == Space.World)
			{
				ownerDefaultTarget.transform.position = vector;
			}
			else
			{
				ownerDefaultTarget.transform.localPosition = vector;
			}
		}

		// Token: 0x04002E61 RID: 11873
		[Tooltip("The GameObject to position.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E62 RID: 11874
		[UIHint(UIHint.Variable)]
		[Tooltip("Use a stored Vector3 position, and/or set individual axis below.")]
		public FsmVector3 vector;

		// Token: 0x04002E63 RID: 11875
		public FsmFloat x;

		// Token: 0x04002E64 RID: 11876
		public FsmFloat y;

		// Token: 0x04002E65 RID: 11877
		public FsmFloat z;

		// Token: 0x04002E66 RID: 11878
		[Tooltip("Use local or world space.")]
		public Space space;

		// Token: 0x04002E67 RID: 11879
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002E68 RID: 11880
		[Tooltip("Perform in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
		public bool lateUpdate;
	}
}
