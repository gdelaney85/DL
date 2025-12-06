using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000708 RID: 1800
	[Tooltip("Gets a Random Game Object from the scene.\nOptionally filter by Tag.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetRandomObject : FsmStateAction
	{
		// Token: 0x060037E5 RID: 14309 RVA: 0x000F1130 File Offset: 0x000EF330
		public override void Reset()
		{
			this.withTag = "Untagged";
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x000F1150 File Offset: 0x000EF350
		public override void OnEnter()
		{
			this.DoGetRandomObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x000F116C File Offset: 0x000EF36C
		public override void OnUpdate()
		{
			this.DoGetRandomObject();
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x000F1174 File Offset: 0x000EF374
		private void DoGetRandomObject()
		{
			GameObject[] array;
			if (this.withTag.Value != "Untagged")
			{
				array = GameObject.FindGameObjectsWithTag(this.withTag.Value);
			}
			else
			{
				array = (GameObject[])UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
			}
			if (array.Length > 0)
			{
				this.storeResult.Value = array[UnityEngine.Random.Range(0, array.Length)];
				return;
			}
			this.storeResult.Value = null;
		}

		// Token: 0x0400292A RID: 10538
		[UIHint(UIHint.Tag)]
		public FsmString withTag;

		// Token: 0x0400292B RID: 10539
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeResult;

		// Token: 0x0400292C RID: 10540
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
