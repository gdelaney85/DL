using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000699 RID: 1689
	[Tooltip("Sends Events based on the current State of an FSM.")]
	[ActionCategory(ActionCategory.Logic)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class FsmStateSwitch : FsmStateAction
	{
		// Token: 0x06003636 RID: 13878 RVA: 0x000EB3F4 File Offset: 0x000E95F4
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = null;
			this.compareTo = new FsmString[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x000EB424 File Offset: 0x000E9624
		public override void OnEnter()
		{
			this.DoFsmStateSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x000EB440 File Offset: 0x000E9640
		public override void OnUpdate()
		{
			this.DoFsmStateSwitch();
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x000EB448 File Offset: 0x000E9648
		private void DoFsmStateSwitch()
		{
			GameObject value = this.gameObject.Value;
			if (value == null)
			{
				return;
			}
			if (value != this.previousGo)
			{
				this.fsm = ActionHelpers.GetGameObjectFsm(value, this.fsmName.Value);
				this.previousGo = value;
			}
			if (this.fsm == null)
			{
				return;
			}
			string activeStateName = this.fsm.ActiveStateName;
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (activeStateName == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x04002734 RID: 10036
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmGameObject gameObject;

		// Token: 0x04002735 RID: 10037
		[Tooltip("Optional name of Fsm on GameObject. Useful if there is more than one FSM on the GameObject.")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002736 RID: 10038
		[CompoundArray("State Switches", "Compare State", "Send Event")]
		public FsmString[] compareTo;

		// Token: 0x04002737 RID: 10039
		public FsmEvent[] sendEvent;

		// Token: 0x04002738 RID: 10040
		[Tooltip("Repeat every frame. Useful if you're waiting for a particular result.")]
		public bool everyFrame;

		// Token: 0x04002739 RID: 10041
		private GameObject previousGo;

		// Token: 0x0400273A RID: 10042
		private PlayMakerFSM fsm;
	}
}
