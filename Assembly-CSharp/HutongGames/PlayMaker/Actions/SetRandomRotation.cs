using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000826 RID: 2086
	[Tooltip("Sets Random Rotation for a Game Object. Uncheck an axis to keep its current value.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SetRandomRotation : FsmStateAction
	{
		// Token: 0x06003CDD RID: 15581 RVA: 0x001027CC File Offset: 0x001009CC
		public override void Reset()
		{
			this.gameObject = null;
			this.x = true;
			this.y = true;
			this.z = true;
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x001027FC File Offset: 0x001009FC
		public override void OnEnter()
		{
			this.DoRandomRotation();
			base.Finish();
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x0010280C File Offset: 0x00100A0C
		private void DoRandomRotation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 localEulerAngles = ownerDefaultTarget.transform.localEulerAngles;
			float num = localEulerAngles.x;
			float num2 = localEulerAngles.y;
			float num3 = localEulerAngles.z;
			if (this.x.Value)
			{
				num = (float)UnityEngine.Random.Range(0, 360);
			}
			if (this.y.Value)
			{
				num2 = (float)UnityEngine.Random.Range(0, 360);
			}
			if (this.z.Value)
			{
				num3 = (float)UnityEngine.Random.Range(0, 360);
			}
			ownerDefaultTarget.transform.localEulerAngles = new Vector3(num, num2, num3);
		}

		// Token: 0x04002E6E RID: 11886
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E6F RID: 11887
		[RequiredField]
		public FsmBool x;

		// Token: 0x04002E70 RID: 11888
		[RequiredField]
		public FsmBool y;

		// Token: 0x04002E71 RID: 11889
		[RequiredField]
		public FsmBool z;
	}
}
