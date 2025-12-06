using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200067C RID: 1660
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Enables/Disables an FSM component on a GameObject.")]
	public class EnableFSM : FsmStateAction
	{
		// Token: 0x060035B8 RID: 13752 RVA: 0x000E9D04 File Offset: 0x000E7F04
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.enable = true;
			this.resetOnExit = true;
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x000E9D38 File Offset: 0x000E7F38
		public override void OnEnter()
		{
			this.DoEnableFSM();
			base.Finish();
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x000E9D48 File Offset: 0x000E7F48
		private void DoEnableFSM()
		{
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.fsmName.Value))
			{
				PlayMakerFSM[] components = gameObject.GetComponents<PlayMakerFSM>();
				foreach (PlayMakerFSM playMakerFSM in components)
				{
					if (playMakerFSM.FsmName == this.fsmName.Value)
					{
						this.fsmComponent = playMakerFSM;
						break;
					}
				}
			}
			else
			{
				this.fsmComponent = gameObject.GetComponent<PlayMakerFSM>();
			}
			if (this.fsmComponent == null)
			{
				this.LogError("Missing FsmComponent!");
				return;
			}
			this.fsmComponent.enabled = this.enable.Value;
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x000E9E34 File Offset: 0x000E8034
		public override void OnExit()
		{
			if (this.fsmComponent == null)
			{
				return;
			}
			if (this.resetOnExit.Value)
			{
				this.fsmComponent.enabled = !this.enable.Value;
			}
		}

		// Token: 0x040026B6 RID: 9910
		[Tooltip("The GameObject that owns the FSM component.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026B7 RID: 9911
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on GameObject. Useful if you have more than one FSM on a GameObject.")]
		public FsmString fsmName;

		// Token: 0x040026B8 RID: 9912
		[Tooltip("Set to True to enable, False to disable.")]
		public FsmBool enable;

		// Token: 0x040026B9 RID: 9913
		[Tooltip("Reset the initial enabled state when exiting the state.")]
		public FsmBool resetOnExit;

		// Token: 0x040026BA RID: 9914
		private PlayMakerFSM fsmComponent;
	}
}
