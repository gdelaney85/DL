using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000725 RID: 1829
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Decrease life")]
	public class HitEnemy : FsmStateAction
	{
		// Token: 0x06003866 RID: 14438 RVA: 0x000F274C File Offset: 0x000F094C
		public override void Reset()
		{
			this.objectValue = null;
			this.DamageValue = null;
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x000F275C File Offset: 0x000F095C
		public override void OnEnter()
		{
			GameObject gameObject = this.objectValue.Value as GameObject;
			if (this.objectValue != null && gameObject != null)
			{
				IEnemy component = gameObject.GetComponent<IEnemy>();
				if (component != null && this.DamageValue != null && component.Tier == IEnemy.EnemyTier.TBOSS)
				{
					component.TakesDamagePlayMaker(this.DamageValue.Value);
				}
			}
			base.Finish();
		}

		// Token: 0x040029A4 RID: 10660
		[RequiredField]
		public FsmObject objectValue;

		// Token: 0x040029A5 RID: 10661
		[RequiredField]
		public FsmInt DamageValue;
	}
}
