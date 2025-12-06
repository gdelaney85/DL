using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006DE RID: 1758
	[Tooltip("Gets info on the last event that caused a state change. See also Set Event Data action.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetEventInfo : FsmStateAction
	{
		// Token: 0x0600372B RID: 14123 RVA: 0x000EEEC4 File Offset: 0x000ED0C4
		public override void Reset()
		{
			this.sentByGameObject = null;
			this.fsmName = null;
			this.getBoolData = null;
			this.getIntData = null;
			this.getFloatData = null;
			this.getVector2Data = null;
			this.getVector3Data = null;
			this.getStringData = null;
			this.getGameObjectData = null;
			this.getRectData = null;
			this.getQuaternionData = null;
			this.getMaterialData = null;
			this.getTextureData = null;
			this.getColorData = null;
			this.getObjectData = null;
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x000EEF3C File Offset: 0x000ED13C
		public override void OnEnter()
		{
			if (Fsm.EventData.SentByFsm != null)
			{
				this.sentByGameObject.Value = Fsm.EventData.SentByFsm.GameObject;
				this.fsmName.Value = Fsm.EventData.SentByFsm.Name;
			}
			else
			{
				this.sentByGameObject.Value = null;
				this.fsmName.Value = string.Empty;
			}
			this.getBoolData.Value = Fsm.EventData.BoolData;
			this.getIntData.Value = Fsm.EventData.IntData;
			this.getFloatData.Value = Fsm.EventData.FloatData;
			this.getVector2Data.Value = Fsm.EventData.Vector2Data;
			this.getVector3Data.Value = Fsm.EventData.Vector3Data;
			this.getStringData.Value = Fsm.EventData.StringData;
			this.getGameObjectData.Value = Fsm.EventData.GameObjectData;
			this.getRectData.Value = Fsm.EventData.RectData;
			this.getQuaternionData.Value = Fsm.EventData.QuaternionData;
			this.getMaterialData.Value = Fsm.EventData.MaterialData;
			this.getTextureData.Value = Fsm.EventData.TextureData;
			this.getColorData.Value = Fsm.EventData.ColorData;
			this.getObjectData.Value = Fsm.EventData.ObjectData;
			base.Finish();
		}

		// Token: 0x04002857 RID: 10327
		[UIHint(UIHint.Variable)]
		public FsmGameObject sentByGameObject;

		// Token: 0x04002858 RID: 10328
		[UIHint(UIHint.Variable)]
		public FsmString fsmName;

		// Token: 0x04002859 RID: 10329
		[UIHint(UIHint.Variable)]
		public FsmBool getBoolData;

		// Token: 0x0400285A RID: 10330
		[UIHint(UIHint.Variable)]
		public FsmInt getIntData;

		// Token: 0x0400285B RID: 10331
		[UIHint(UIHint.Variable)]
		public FsmFloat getFloatData;

		// Token: 0x0400285C RID: 10332
		[UIHint(UIHint.Variable)]
		public FsmVector2 getVector2Data;

		// Token: 0x0400285D RID: 10333
		[UIHint(UIHint.Variable)]
		public FsmVector3 getVector3Data;

		// Token: 0x0400285E RID: 10334
		[UIHint(UIHint.Variable)]
		public FsmString getStringData;

		// Token: 0x0400285F RID: 10335
		[UIHint(UIHint.Variable)]
		public FsmGameObject getGameObjectData;

		// Token: 0x04002860 RID: 10336
		[UIHint(UIHint.Variable)]
		public FsmRect getRectData;

		// Token: 0x04002861 RID: 10337
		[UIHint(UIHint.Variable)]
		public FsmQuaternion getQuaternionData;

		// Token: 0x04002862 RID: 10338
		[UIHint(UIHint.Variable)]
		public FsmMaterial getMaterialData;

		// Token: 0x04002863 RID: 10339
		[UIHint(UIHint.Variable)]
		public FsmTexture getTextureData;

		// Token: 0x04002864 RID: 10340
		[UIHint(UIHint.Variable)]
		public FsmColor getColorData;

		// Token: 0x04002865 RID: 10341
		[UIHint(UIHint.Variable)]
		public FsmObject getObjectData;
	}
}
