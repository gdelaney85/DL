using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000779 RID: 1913
	[Tooltip("Gets info on the last Trigger 2d event and store in variables.  See Unity and PlayMaker docs on Unity 2D physics.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class GetTrigger2dInfo : FsmStateAction
	{
		// Token: 0x060039C2 RID: 14786 RVA: 0x000F7D04 File Offset: 0x000F5F04
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.shapeCount = null;
			this.physics2dMaterialName = null;
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x000F7D1C File Offset: 0x000F5F1C
		private void StoreTriggerInfo()
		{
			if (base.Fsm.TriggerCollider2D == null)
			{
				return;
			}
			this.gameObjectHit.Value = base.Fsm.TriggerCollider2D.gameObject;
			this.shapeCount.Value = base.Fsm.TriggerCollider2D.shapeCount;
			this.physics2dMaterialName.Value = ((!(base.Fsm.TriggerCollider2D.sharedMaterial != null)) ? string.Empty : base.Fsm.TriggerCollider2D.sharedMaterial.name);
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x000F7DBC File Offset: 0x000F5FBC
		public override void OnEnter()
		{
			this.StoreTriggerInfo();
			base.Finish();
		}

		// Token: 0x04002B59 RID: 11097
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the GameObject hit.")]
		public FsmGameObject gameObjectHit;

		// Token: 0x04002B5A RID: 11098
		[UIHint(UIHint.Variable)]
		[Tooltip("The number of separate shaped regions in the collider.")]
		public FsmInt shapeCount;

		// Token: 0x04002B5B RID: 11099
		[UIHint(UIHint.Variable)]
		[Tooltip("Useful for triggering different effects. Audio, particles...")]
		public FsmString physics2dMaterialName;
	}
}
