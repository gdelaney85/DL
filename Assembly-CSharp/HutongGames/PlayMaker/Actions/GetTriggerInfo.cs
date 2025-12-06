using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071D RID: 1821
	[Tooltip("Gets info on the last Trigger event and store in variables.")]
	[ActionCategory(ActionCategory.Physics)]
	public class GetTriggerInfo : FsmStateAction
	{
		// Token: 0x06003841 RID: 14401 RVA: 0x000F2100 File Offset: 0x000F0300
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.physicsMaterialName = null;
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x000F2110 File Offset: 0x000F0310
		private void StoreTriggerInfo()
		{
			if (base.Fsm.TriggerCollider == null)
			{
				return;
			}
			this.gameObjectHit.Value = base.Fsm.TriggerCollider.gameObject;
			this.physicsMaterialName.Value = base.Fsm.TriggerCollider.material.name;
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x000F2170 File Offset: 0x000F0370
		public override void OnEnter()
		{
			this.StoreTriggerInfo();
			base.Finish();
		}

		// Token: 0x04002984 RID: 10628
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObjectHit;

		// Token: 0x04002985 RID: 10629
		[UIHint(UIHint.Variable)]
		[Tooltip("Useful for triggering different effects. Audio, particles...")]
		public FsmString physicsMaterialName;
	}
}
