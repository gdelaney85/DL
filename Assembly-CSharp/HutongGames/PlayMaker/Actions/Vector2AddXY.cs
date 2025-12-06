using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000865 RID: 2149
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Adds a XY values to Vector2 Variable.")]
	public class Vector2AddXY : FsmStateAction
	{
		// Token: 0x06003DF2 RID: 15858 RVA: 0x001068B8 File Offset: 0x00104AB8
		public override void Reset()
		{
			this.vector2Variable = null;
			this.addX = 0f;
			this.addY = 0f;
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x06003DF3 RID: 15859 RVA: 0x001068F0 File Offset: 0x00104AF0
		public override void OnEnter()
		{
			this.DoVector2AddXYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DF4 RID: 15860 RVA: 0x0010690C File Offset: 0x00104B0C
		public override void OnUpdate()
		{
			this.DoVector2AddXYZ();
		}

		// Token: 0x06003DF5 RID: 15861 RVA: 0x00106914 File Offset: 0x00104B14
		private void DoVector2AddXYZ()
		{
			Vector2 vector = new Vector2(this.addX.Value, this.addY.Value);
			if (this.perSecond)
			{
				this.vector2Variable.Value += vector * Time.deltaTime;
			}
			else
			{
				this.vector2Variable.Value += vector;
			}
		}

		// Token: 0x04002FA2 RID: 12194
		[RequiredField]
		[Tooltip("The vector2 target")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Variable;

		// Token: 0x04002FA3 RID: 12195
		[Tooltip("The x component to add")]
		public FsmFloat addX;

		// Token: 0x04002FA4 RID: 12196
		[Tooltip("The y component to add")]
		public FsmFloat addY;

		// Token: 0x04002FA5 RID: 12197
		[Tooltip("Repeat every frame")]
		public bool everyFrame;

		// Token: 0x04002FA6 RID: 12198
		[Tooltip("Add the value on a per second bases.")]
		public bool perSecond;
	}
}
