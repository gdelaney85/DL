using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EA RID: 2026
	[Tooltip("Sets Event Data before sending an event. Get the Event Data, along with sender information, using Get Event Info action.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetEventData : FsmStateAction
	{
		// Token: 0x06003BDA RID: 15322 RVA: 0x000FF620 File Offset: 0x000FD820
		public override void Reset()
		{
			this.setGameObjectData = new FsmGameObject
			{
				UseVariable = true
			};
			this.setIntData = new FsmInt
			{
				UseVariable = true
			};
			this.setFloatData = new FsmFloat
			{
				UseVariable = true
			};
			this.setStringData = new FsmString
			{
				UseVariable = true
			};
			this.setBoolData = new FsmBool
			{
				UseVariable = true
			};
			this.setVector2Data = new FsmVector2
			{
				UseVariable = true
			};
			this.setVector3Data = new FsmVector3
			{
				UseVariable = true
			};
			this.setRectData = new FsmRect
			{
				UseVariable = true
			};
			this.setQuaternionData = new FsmQuaternion
			{
				UseVariable = true
			};
			this.setColorData = new FsmColor
			{
				UseVariable = true
			};
			this.setMaterialData = new FsmMaterial
			{
				UseVariable = true
			};
			this.setTextureData = new FsmTexture
			{
				UseVariable = true
			};
			this.setObjectData = new FsmObject
			{
				UseVariable = true
			};
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x000FF74C File Offset: 0x000FD94C
		public override void OnEnter()
		{
			Fsm.EventData.BoolData = this.setBoolData.Value;
			Fsm.EventData.IntData = this.setIntData.Value;
			Fsm.EventData.FloatData = this.setFloatData.Value;
			Fsm.EventData.Vector2Data = this.setVector2Data.Value;
			Fsm.EventData.Vector3Data = this.setVector3Data.Value;
			Fsm.EventData.StringData = this.setStringData.Value;
			Fsm.EventData.GameObjectData = this.setGameObjectData.Value;
			Fsm.EventData.RectData = this.setRectData.Value;
			Fsm.EventData.QuaternionData = this.setQuaternionData.Value;
			Fsm.EventData.ColorData = this.setColorData.Value;
			Fsm.EventData.MaterialData = this.setMaterialData.Value;
			Fsm.EventData.TextureData = this.setTextureData.Value;
			Fsm.EventData.ObjectData = this.setObjectData.Value;
			base.Finish();
		}

		// Token: 0x04002D6C RID: 11628
		public FsmGameObject setGameObjectData;

		// Token: 0x04002D6D RID: 11629
		public FsmInt setIntData;

		// Token: 0x04002D6E RID: 11630
		public FsmFloat setFloatData;

		// Token: 0x04002D6F RID: 11631
		public FsmString setStringData;

		// Token: 0x04002D70 RID: 11632
		public FsmBool setBoolData;

		// Token: 0x04002D71 RID: 11633
		public FsmVector2 setVector2Data;

		// Token: 0x04002D72 RID: 11634
		public FsmVector3 setVector3Data;

		// Token: 0x04002D73 RID: 11635
		public FsmRect setRectData;

		// Token: 0x04002D74 RID: 11636
		public FsmQuaternion setQuaternionData;

		// Token: 0x04002D75 RID: 11637
		public FsmColor setColorData;

		// Token: 0x04002D76 RID: 11638
		public FsmMaterial setMaterialData;

		// Token: 0x04002D77 RID: 11639
		public FsmTexture setTextureData;

		// Token: 0x04002D78 RID: 11640
		public FsmObject setObjectData;
	}
}
