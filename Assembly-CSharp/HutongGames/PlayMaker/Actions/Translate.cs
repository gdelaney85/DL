using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000850 RID: 2128
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Translates a Game Object. Use a Vector3 variable and/or XYZ components. To leave any axis unchanged, set variable to 'None'.")]
	public class Translate : FsmStateAction
	{
		// Token: 0x06003D8F RID: 15759 RVA: 0x00105908 File Offset: 0x00103B08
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
			this.perSecond = true;
			this.everyFrame = true;
			this.lateUpdate = false;
			this.fixedUpdate = false;
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x00105984 File Offset: 0x00103B84
		public override void OnPreprocess()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x00105994 File Offset: 0x00103B94
		public override void OnEnter()
		{
			if (!this.everyFrame && !this.lateUpdate && !this.fixedUpdate)
			{
				this.DoTranslate();
				base.Finish();
			}
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x001059C4 File Offset: 0x00103BC4
		public override void OnUpdate()
		{
			if (!this.lateUpdate && !this.fixedUpdate)
			{
				this.DoTranslate();
			}
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x001059E4 File Offset: 0x00103BE4
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoTranslate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D94 RID: 15764 RVA: 0x00105A14 File Offset: 0x00103C14
		public override void OnFixedUpdate()
		{
			if (this.fixedUpdate)
			{
				this.DoTranslate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D95 RID: 15765 RVA: 0x00105A44 File Offset: 0x00103C44
		private void DoTranslate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector = (!this.vector.IsNone) ? this.vector.Value : new Vector3(this.x.Value, this.y.Value, this.z.Value);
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
			if (!this.perSecond)
			{
				ownerDefaultTarget.transform.Translate(vector, this.space);
			}
			else
			{
				ownerDefaultTarget.transform.Translate(vector * Time.deltaTime, this.space);
			}
		}

		// Token: 0x04002F4E RID: 12110
		[Tooltip("The game object to translate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002F4F RID: 12111
		[UIHint(UIHint.Variable)]
		[Tooltip("A translation vector. NOTE: You can override individual axis below.")]
		public FsmVector3 vector;

		// Token: 0x04002F50 RID: 12112
		[Tooltip("Translation along x axis.")]
		public FsmFloat x;

		// Token: 0x04002F51 RID: 12113
		[Tooltip("Translation along y axis.")]
		public FsmFloat y;

		// Token: 0x04002F52 RID: 12114
		[Tooltip("Translation along z axis.")]
		public FsmFloat z;

		// Token: 0x04002F53 RID: 12115
		[Tooltip("Translate in local or world space.")]
		public Space space;

		// Token: 0x04002F54 RID: 12116
		[Tooltip("Translate over one second")]
		public bool perSecond;

		// Token: 0x04002F55 RID: 12117
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002F56 RID: 12118
		[Tooltip("Perform the translate in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
		public bool lateUpdate;

		// Token: 0x04002F57 RID: 12119
		[Tooltip("Perform the translate in FixedUpdate. This is useful when working with rigid bodies and physics.")]
		public bool fixedUpdate;
	}
}
