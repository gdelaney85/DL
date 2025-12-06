using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083A RID: 2106
	[Tooltip("Start a Coroutine in a Behaviour on a Game Object. See Unity StartCoroutine docs.")]
	[ActionCategory(ActionCategory.ScriptControl)]
	public class StartCoroutine : FsmStateAction
	{
		// Token: 0x06003D3D RID: 15677 RVA: 0x001040C4 File Offset: 0x001022C4
		public override void Reset()
		{
			this.gameObject = null;
			this.behaviour = null;
			this.functionCall = null;
			this.stopOnExit = false;
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x001040E4 File Offset: 0x001022E4
		public override void OnEnter()
		{
			this.DoStartCoroutine();
			base.Finish();
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x001040F4 File Offset: 0x001022F4
		private void DoStartCoroutine()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.component = (ownerDefaultTarget.GetComponent(ReflectionUtils.GetGlobalType(this.behaviour.Value)) as MonoBehaviour);
			if (this.component == null)
			{
				this.LogWarning("StartCoroutine: " + ownerDefaultTarget.name + " missing behaviour: " + this.behaviour.Value);
				return;
			}
			string parameterType = this.functionCall.ParameterType;
			switch (parameterType)
			{
			case "None":
				this.component.StartCoroutine(this.functionCall.FunctionName);
				return;
			case "int":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.IntParameter.Value);
				return;
			case "float":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.FloatParameter.Value);
				return;
			case "string":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.StringParameter.Value);
				return;
			case "bool":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.BoolParameter.Value);
				return;
			case "Vector2":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.Vector2Parameter.Value);
				return;
			case "Vector3":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.Vector3Parameter.Value);
				return;
			case "Rect":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.RectParamater.Value);
				return;
			case "GameObject":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.GameObjectParameter.Value);
				return;
			case "Material":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.MaterialParameter.Value);
				break;
			case "Texture":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.TextureParameter.Value);
				break;
			case "Quaternion":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.QuaternionParameter.Value);
				break;
			case "Object":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.ObjectParameter.Value);
				return;
			}
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x001044BC File Offset: 0x001026BC
		public override void OnExit()
		{
			if (this.component == null)
			{
				return;
			}
			if (this.stopOnExit)
			{
				this.component.StopCoroutine(this.functionCall.FunctionName);
			}
		}

		// Token: 0x04002EDD RID: 11997
		[Tooltip("The game object that owns the Behaviour.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002EDE RID: 11998
		[RequiredField]
		[Tooltip("The Behaviour that contains the method to start as a coroutine.")]
		[UIHint(UIHint.Behaviour)]
		public FsmString behaviour;

		// Token: 0x04002EDF RID: 11999
		[Tooltip("The name of the coroutine method.")]
		[UIHint(UIHint.Coroutine)]
		[RequiredField]
		public FunctionCall functionCall;

		// Token: 0x04002EE0 RID: 12000
		[Tooltip("Stop the coroutine when the state is exited.")]
		public bool stopOnExit;

		// Token: 0x04002EE1 RID: 12001
		private MonoBehaviour component;
	}
}
