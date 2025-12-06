using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073D RID: 1853
	[Tooltip("Move a GameObject to another GameObject. Works like iTween Move To, but with better performance.")]
	[ActionCategory(ActionCategory.Transform)]
	[HelpUrl("http://hutonggames.com/playmakerforum/index.php?topic=4758.0")]
	public class MoveObject : EaseFsmAction
	{
		// Token: 0x060038CF RID: 14543 RVA: 0x000F3F40 File Offset: 0x000F2140
		public override void Reset()
		{
			this.fromValue = null;
			this.toVector = null;
			this.finishInNextStep = false;
			this.fromVector = null;
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x000F3F60 File Offset: 0x000F2160
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.objectToMove);
			this.fromVector = ownerDefaultTarget.transform.position;
			this.toVector = this.destination.Value.transform.position;
			this.fromFloats = new float[3];
			this.fromFloats[0] = this.fromVector.Value.x;
			this.fromFloats[1] = this.fromVector.Value.y;
			this.fromFloats[2] = this.fromVector.Value.z;
			this.toFloats = new float[3];
			this.toFloats[0] = this.toVector.Value.x;
			this.toFloats[1] = this.toVector.Value.y;
			this.toFloats[2] = this.toVector.Value.z;
			this.resultFloats = new float[3];
			this.resultFloats[0] = this.fromVector.Value.x;
			this.resultFloats[1] = this.fromVector.Value.y;
			this.resultFloats[2] = this.fromVector.Value.z;
			this.finishInNextStep = false;
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x000F40DC File Offset: 0x000F22DC
		public override void OnUpdate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.objectToMove);
			ownerDefaultTarget.transform.position = new Vector3(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2]);
			if (this.finishInNextStep)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
			if (this.finishAction && !this.finishInNextStep)
			{
				ownerDefaultTarget.transform.position = new Vector3((!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toVector.Value.x : this.fromValue.Value.x) : this.toVector.Value.x, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toVector.Value.y : this.fromValue.Value.y) : this.toVector.Value.y, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toVector.Value.z : this.fromValue.Value.z) : this.toVector.Value.z);
				this.finishInNextStep = true;
			}
		}

		// Token: 0x04002A27 RID: 10791
		[RequiredField]
		public FsmOwnerDefault objectToMove;

		// Token: 0x04002A28 RID: 10792
		[RequiredField]
		public FsmGameObject destination;

		// Token: 0x04002A29 RID: 10793
		private FsmVector3 fromValue;

		// Token: 0x04002A2A RID: 10794
		private FsmVector3 toVector;

		// Token: 0x04002A2B RID: 10795
		private FsmVector3 fromVector;

		// Token: 0x04002A2C RID: 10796
		private bool finishInNextStep;
	}
}
