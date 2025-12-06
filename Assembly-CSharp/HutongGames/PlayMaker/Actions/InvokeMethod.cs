using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000730 RID: 1840
	[ActionCategory(ActionCategory.ScriptControl)]
	[Tooltip("Invokes a Method in a Behaviour attached to a Game Object. See Unity InvokeMethod docs.")]
	public class InvokeMethod : FsmStateAction
	{
		// Token: 0x06003893 RID: 14483 RVA: 0x000F2E10 File Offset: 0x000F1010
		public override void Reset()
		{
			this.gameObject = null;
			this.behaviour = null;
			this.methodName = string.Empty;
			this.delay = null;
			this.repeating = false;
			this.repeatDelay = 1f;
			this.cancelOnExit = false;
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x000F2E6C File Offset: 0x000F106C
		public override void OnEnter()
		{
			this.DoInvokeMethod(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x000F2E8C File Offset: 0x000F108C
		private void DoInvokeMethod(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			this.component = (go.GetComponent(ReflectionUtils.GetGlobalType(this.behaviour.Value)) as MonoBehaviour);
			if (this.component == null)
			{
				this.LogWarning("InvokeMethod: " + go.name + " missing behaviour: " + this.behaviour.Value);
				return;
			}
			if (this.repeating.Value)
			{
				this.component.InvokeRepeating(this.methodName.Value, this.delay.Value, this.repeatDelay.Value);
			}
			else
			{
				this.component.Invoke(this.methodName.Value, this.delay.Value);
			}
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x000F2F64 File Offset: 0x000F1164
		public override void OnExit()
		{
			if (this.component == null)
			{
				return;
			}
			if (this.cancelOnExit.Value)
			{
				this.component.CancelInvoke(this.methodName.Value);
			}
		}

		// Token: 0x040029CF RID: 10703
		[Tooltip("The game object that owns the behaviour.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029D0 RID: 10704
		[RequiredField]
		[UIHint(UIHint.Script)]
		[Tooltip("The behaviour that contains the method.")]
		public FsmString behaviour;

		// Token: 0x040029D1 RID: 10705
		[Tooltip("The name of the method to invoke.")]
		[RequiredField]
		[UIHint(UIHint.Method)]
		public FsmString methodName;

		// Token: 0x040029D2 RID: 10706
		[HasFloatSlider(0f, 10f)]
		[Tooltip("Optional time delay in seconds.")]
		public FsmFloat delay;

		// Token: 0x040029D3 RID: 10707
		[Tooltip("Call the method repeatedly.")]
		public FsmBool repeating;

		// Token: 0x040029D4 RID: 10708
		[Tooltip("Delay between repeated calls in seconds.")]
		[HasFloatSlider(0f, 10f)]
		public FsmFloat repeatDelay;

		// Token: 0x040029D5 RID: 10709
		[Tooltip("Stop calling the method when the state is exited.")]
		public FsmBool cancelOnExit;

		// Token: 0x040029D6 RID: 10710
		private MonoBehaviour component;
	}
}
