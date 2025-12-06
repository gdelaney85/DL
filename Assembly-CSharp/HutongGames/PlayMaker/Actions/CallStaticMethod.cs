using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000642 RID: 1602
	[Tooltip("Call a static method in a class.")]
	[ActionCategory(ActionCategory.ScriptControl)]
	public class CallStaticMethod : FsmStateAction
	{
		// Token: 0x060034C7 RID: 13511 RVA: 0x000E6820 File Offset: 0x000E4A20
		public override void OnEnter()
		{
			this.parametersArray = new object[this.parameters.Length];
			this.DoMethodCall();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x000E6858 File Offset: 0x000E4A58
		public override void OnUpdate()
		{
			this.DoMethodCall();
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000E6860 File Offset: 0x000E4A60
		private void DoMethodCall()
		{
			if (this.className == null || string.IsNullOrEmpty(this.className.Value))
			{
				base.Finish();
				return;
			}
			if (this.cachedClassName != this.className.Value || this.cachedMethodName != this.methodName.Value)
			{
				this.errorString = string.Empty;
				if (!this.DoCache())
				{
					Debug.LogError(this.errorString);
					base.Finish();
					return;
				}
			}
			object value;
			if (this.cachedParameterInfo.Length == 0)
			{
				value = this.cachedMethodInfo.Invoke(null, null);
			}
			else
			{
				for (int i = 0; i < this.parameters.Length; i++)
				{
					FsmVar fsmVar = this.parameters[i];
					fsmVar.UpdateValue();
					this.parametersArray[i] = fsmVar.GetValue();
				}
				value = this.cachedMethodInfo.Invoke(null, this.parametersArray);
			}
			this.storeResult.SetValue(value);
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000E696C File Offset: 0x000E4B6C
		private bool DoCache()
		{
			this.cachedType = ReflectionUtils.GetGlobalType(this.className.Value);
			if (this.cachedType == null)
			{
				this.errorString = this.errorString + "Class is invalid: " + this.className.Value + "\n";
				base.Finish();
				return false;
			}
			this.cachedClassName = this.className.Value;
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
			this.cachedMethodName = this.methodName.Value;
			this.cachedParameterInfo = this.cachedMethodInfo.GetParameters();
			return true;
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000E6A90 File Offset: 0x000E4C90
		public override string ErrorCheck()
		{
			this.errorString = string.Empty;
			this.DoCache();
			if (!string.IsNullOrEmpty(this.errorString))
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

		// Token: 0x040025CF RID: 9679
		[Tooltip("Full path to the class that contains the static method.")]
		public FsmString className;

		// Token: 0x040025D0 RID: 9680
		[Tooltip("The static method to call.")]
		public FsmString methodName;

		// Token: 0x040025D1 RID: 9681
		[Tooltip("Method paramters. NOTE: these must match the method's signature!")]
		public FsmVar[] parameters;

		// Token: 0x040025D2 RID: 9682
		[UIHint(UIHint.Variable)]
		[ActionSection("Store Result")]
		[Tooltip("Store the result of the method call.")]
		public FsmVar storeResult;

		// Token: 0x040025D3 RID: 9683
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040025D4 RID: 9684
		private Type cachedType;

		// Token: 0x040025D5 RID: 9685
		private string cachedClassName;

		// Token: 0x040025D6 RID: 9686
		private string cachedMethodName;

		// Token: 0x040025D7 RID: 9687
		private MethodInfo cachedMethodInfo;

		// Token: 0x040025D8 RID: 9688
		private ParameterInfo[] cachedParameterInfo;

		// Token: 0x040025D9 RID: 9689
		private object[] parametersArray;

		// Token: 0x040025DA RID: 9690
		private string errorString;
	}
}
