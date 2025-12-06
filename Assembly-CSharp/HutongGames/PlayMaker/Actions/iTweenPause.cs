using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000891 RID: 2193
	[Tooltip("Pause an iTween action.")]
	[ActionCategory("iTween")]
	public class iTweenPause : FsmStateAction
	{
		// Token: 0x06003EAC RID: 16044 RVA: 0x0010B088 File Offset: 0x00109288
		public override void Reset()
		{
			this.iTweenType = iTweenFSMType.all;
			this.includeChildren = false;
			this.inScene = false;
		}

		// Token: 0x06003EAD RID: 16045 RVA: 0x0010B0A0 File Offset: 0x001092A0
		public override void OnEnter()
		{
			base.OnEnter();
			this.DoiTween();
			base.Finish();
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x0010B0B4 File Offset: 0x001092B4
		private void DoiTween()
		{
			if (this.iTweenType == iTweenFSMType.all)
			{
				iTween.Pause();
			}
			else if (this.inScene)
			{
				iTween.Pause(Enum.GetName(typeof(iTweenFSMType), this.iTweenType));
			}
			else
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				iTween.Pause(ownerDefaultTarget, Enum.GetName(typeof(iTweenFSMType), this.iTweenType), this.includeChildren);
			}
		}

		// Token: 0x040030B0 RID: 12464
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040030B1 RID: 12465
		public iTweenFSMType iTweenType;

		// Token: 0x040030B2 RID: 12466
		public bool includeChildren;

		// Token: 0x040030B3 RID: 12467
		public bool inScene;
	}
}
