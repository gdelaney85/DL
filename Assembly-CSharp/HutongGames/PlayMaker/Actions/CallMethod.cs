using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000641 RID: 1601
	[Tooltip("Call a method in a behaviour.")]
	[ActionCategory(ActionCategory.ScriptControl)]
	public class CallMethod : FsmStateAction
	{
		// Token: 0x060034BF RID: 13503 RVA: 0x000E6348 File Offset: 0x000E4548
		public override void Reset()
		{
			this.behaviour = null;
			this.methodName = null;
			this.parameters = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x000E6370 File Offset: 0x000E4570
		public override void OnEnter()
		{
			this.parametersArray = new object[this.parameters.Length];
			this.DoMethodCall();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x000E63A8 File Offset: 0x000E45A8
		public override void OnUpdate()
		{
			this.DoMethodCall();
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x000E63B0 File Offset: 0x000E45B0
		private void DoMethodCall()
		{
			if (this.behaviour.Value == null)
			{
				base.Finish();
				return;
			}
			if (this.NeedToUpdateCache() && !this.DoCache())
			{
				Debug.LogError(this.errorString);
				base.Finish();
				return;
			}
			object value;
			if (this.cachedParameterInfo.Length == 0)
			{
				value = this.cachedMethodInfo.Invoke(this.cachedBehaviour.Value, null);
			}
			else
			{
				for (int i = 0; i < this.parameters.Length; i++)
				{
					FsmVar fsmVar = this.parameters[i];
					fsmVar.UpdateValue();
					this.parametersArray[i] = fsmVar.GetValue();
				}
				value = this.cachedMethodInfo.Invoke(this.cachedBehaviour.Value, this.parametersArray);
			}
			if (!this.storeResult.IsNone)
			{
				this.storeResult.SetValue(value);
			}
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x000E64A0 File Offset: 0x000E46A0
		private bool NeedToUpdateCache()
		{
			return this.cachedBehaviour == null || this.cachedMethodName == null || this.cachedBehaviour.Value != this.behaviour.Value || this.cachedBehaviour.Name != this.behaviour.Name || this.cachedMethodName.Value != this.methodName.Value || this.cachedMethodName.Name != this.methodName.Name;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x000E6544 File Offset: 0x000E4744
		private bool DoCache()
		{
			this.errorString = string.Empty;
			this.cachedBehaviour = new FsmObject(this.behaviour);
			this.cachedMethodName = new FsmString(this.methodName);
			if (this.cachedBehaviour.Value == null)
			{
				if (!this.behaviour.UsesVariable || Application.isPlaying)
				{
					this.errorString += "Behaviour is invalid!\n";
				}
				base.Finish();
				return false;
			}
			this.cachedType = this.behaviour.Value.GetType();
			List<Type> list = new List<Type>(this.parameters.Length);
			foreach (FsmVar fsmVar in this.parameters)
			{
				list.Add(fsmVar.RealType);
			}
			this.cachedMethodInfo = this.cachedType.GetMethod(this.methodName.Value, list.ToArray());
			if (this.cachedMethodInfo == null)
			{
				this.errorString = this.errorString + "Invalid Method Name or Parameters: " + this.methodName.Value + "\n";
				base.Finish();
				return false;
			}
			this.cachedParameterInfo = this.cachedMethodInfo.GetParameters();
			return true;
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x000E6690 File Offset: 0x000E4890
		public override string ErrorCheck()
		{
			if (Application.isPlaying)
			{
				return this.errorString;
			}
			this.errorString = string.Empty;
			if (!this.DoCache())
			{
				return this.errorString;
			}
			if (this.parameters.Length != this.cachedParameterInfo.Length)
			{
				return string.Concat(new object[]
				{
					"Parameter count does not match method.\nMethod has ",
					this.cachedParameterInfo.Length,
					" parameters.\nYou specified ",
					this.parameters.Length,
					" paramaters."
				});
			}
			for (int i = 0; i < this.parameters.Length; i++)
			{
				FsmVar fsmVar = this.parameters[i];
				Type realType = fsmVar.RealType;
				Type parameterType = this.cachedParameterInfo[i].ParameterType;
				if (!object.ReferenceEquals(realType, parameterType))
				{
					return string.Concat(new object[]
					{
						"Parameters do not match method signature.\nParameter ",
						i + 1,
						" (",
						realType,
						") should be of type: ",
						parameterType
					});
				}
			}
			if (object.ReferenceEquals(this.cachedMethodInfo.ReturnType, typeof(void)))
			{
				if (!string.IsNullOrEmpty(this.storeResult.variableName))
				{
					return "Method does not have return.\nSpecify 'none' in Store Result.";
				}
			}
			else if (!object.ReferenceEquals(this.cachedMethodInfo.ReturnType, this.storeResult.RealType))
			{
				return "Store Result is of the wrong type.\nIt should be of type: " + this.cachedMethodInfo.ReturnType;
			}
			return string.Empty;
		}

		// Token: 0x040025C3 RID: 9667
		[ObjectType(typeof(MonoBehaviour))]
		[Tooltip("Store the component in an Object variable.\nNOTE: Set theObject variable's Object Type to get a component of that type. E.g., set Object Type to UnityEngine.AudioListener to get the AudioListener component on the camera.")]
		public FsmObject behaviour;

		// Token: 0x040025C4 RID: 9668
		[Tooltip("Name of the method to call on the component")]
		public FsmString methodName;

		// Token: 0x040025C5 RID: 9669
		[Tooltip("Method paramters. NOTE: these must match the method's signature!")]
		public FsmVar[] parameters;

		// Token: 0x040025C6 RID: 9670
		[ActionSection("Store Result")]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result of the method call.")]
		public FsmVar storeResult;

		// Token: 0x040025C7 RID: 9671
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040025C8 RID: 9672
		private FsmObject cachedBehaviour;

		// Token: 0x040025C9 RID: 9673
		private FsmString cachedMethodName;

		// Token: 0x040025CA RID: 9674
		private Type cachedType;

		// Token: 0x040025CB RID: 9675
		private MethodInfo cachedMethodInfo;

		// Token: 0x040025CC RID: 9676
		private ParameterInfo[] cachedParameterInfo;

		// Token: 0x040025CD RID: 9677
		private object[] parametersArray;

		// Token: 0x040025CE RID: 9678
		private string errorString;
	}
}
