using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D5 RID: 2005
	[Tooltip("Sends a Message to a Game Object. See Unity docs for SendMessage.")]
	[ActionCategory(ActionCategory.ScriptControl)]
	public class SendMessage : FsmStateAction
	{
		// Token: 0x06003B7F RID: 15231 RVA: 0x000FE578 File Offset: 0x000FC778
		public override void Reset()
		{
			this.gameObject = null;
			this.delivery = SendMessage.MessageType.SendMessage;
			this.options = SendMessageOptions.DontRequireReceiver;
			this.functionCall = null;
		}

		// Token: 0x06003B80 RID: 15232 RVA: 0x000FE598 File Offset: 0x000FC798
		public override void OnEnter()
		{
			this.DoSendMessage();
			base.Finish();
		}

		// Token: 0x06003B81 RID: 15233 RVA: 0x000FE5A8 File Offset: 0x000FC7A8
		private void DoSendMessage()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			object obj = null;
			string parameterType = this.functionCall.ParameterType;
			switch (parameterType)
			{
			case "bool":
				obj = this.functionCall.BoolParameter.Value;
				break;
			case "int":
				obj = this.functionCall.IntParameter.Value;
				break;
			case "float":
				obj = this.functionCall.FloatParameter.Value;
				break;
			case "string":
				obj = this.functionCall.StringParameter.Value;
				break;
			case "Vector2":
				obj = this.functionCall.Vector2Parameter.Value;
				break;
			case "Vector3":
				obj = this.functionCall.Vector3Parameter.Value;
				break;
			case "Rect":
				obj = this.functionCall.RectParamater.Value;
				break;
			case "GameObject":
				obj = this.functionCall.GameObjectParameter.Value;
				break;
			case "Material":
				obj = this.functionCall.MaterialParameter.Value;
				break;
			case "Texture":
				obj = this.functionCall.TextureParameter.Value;
				break;
			case "Color":
				obj = this.functionCall.ColorParameter.Value;
				break;
			case "Quaternion":
				obj = this.functionCall.QuaternionParameter.Value;
				break;
			case "Object":
				obj = this.functionCall.ObjectParameter.Value;
				break;
			case "Enum":
				obj = this.functionCall.EnumParameter.Value;
				break;
			case "Array":
				obj = this.functionCall.ArrayParameter.Values;
				break;
			}
			switch (this.delivery)
			{
			case SendMessage.MessageType.SendMessage:
				ownerDefaultTarget.SendMessage(this.functionCall.FunctionName, obj, this.options);
				return;
			case SendMessage.MessageType.SendMessageUpwards:
				ownerDefaultTarget.SendMessageUpwards(this.functionCall.FunctionName, obj, this.options);
				return;
			case SendMessage.MessageType.BroadcastMessage:
				ownerDefaultTarget.BroadcastMessage(this.functionCall.FunctionName, obj, this.options);
				return;
			default:
				return;
			}
		}

		// Token: 0x04002D25 RID: 11557
		[RequiredField]
		[Tooltip("GameObject that sends the message.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D26 RID: 11558
		[Tooltip("Where to send the message.\nSee Unity docs.")]
		public SendMessage.MessageType delivery;

		// Token: 0x04002D27 RID: 11559
		[Tooltip("Send options.\nSee Unity docs.")]
		public SendMessageOptions options;

		// Token: 0x04002D28 RID: 11560
		[RequiredField]
		public FunctionCall functionCall;

		// Token: 0x020007D6 RID: 2006
		public enum MessageType
		{
			// Token: 0x04002D2B RID: 11563
			SendMessage,
			// Token: 0x04002D2C RID: 11564
			SendMessageUpwards,
			// Token: 0x04002D2D RID: 11565
			BroadcastMessage
		}
	}
}
