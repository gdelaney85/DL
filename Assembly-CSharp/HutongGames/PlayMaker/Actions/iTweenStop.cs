using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A3 RID: 2211
	[Tooltip("Stop an iTween action.")]
	[ActionCategory("iTween")]
	public class iTweenStop : FsmStateAction
	{
		// Token: 0x06003F06 RID: 16134 RVA: 0x0010E074 File Offset: 0x0010C274
		public override void Reset()
		{
			this.id = new FsmString
			{
				UseVariable = true
			};
			this.iTweenType = iTweenFSMType.all;
			this.includeChildren = false;
			this.inScene = false;
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x0010E0AC File Offset: 0x0010C2AC
		public override void OnEnter()
		{
			base.OnEnter();
			this.DoiTween();
			base.Finish();
		}

		// Token: 0x06003F08 RID: 16136 RVA: 0x0010E0C0 File Offset: 0x0010C2C0
		private void DoiTween()
		{
			if (this.id.IsNone)
			{
				if (this.iTweenType == iTweenFSMType.all)
				{
					iTween.Stop();
				}
				else if (this.inScene)
				{
					iTween.Stop(Enum.GetName(typeof(iTweenFSMType), this.iTweenType));
				}
				else
				{
					GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
					if (ownerDefaultTarget == null)
					{
						return;
					}
					iTween.Stop(ownerDefaultTarget, Enum.GetName(typeof(iTweenFSMType), this.iTweenType), this.includeChildren);
				}
			}
			else
			{
				iTween.StopByName(this.id.Value);
			}
		}

		// Token: 0x04003137 RID: 12599
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04003138 RID: 12600
		public FsmString id;

		// Token: 0x04003139 RID: 12601
		public iTweenFSMType iTweenType;

		// Token: 0x0400313A RID: 12602
		public bool includeChildren;

		// Token: 0x0400313B RID: 12603
		public bool inScene;
	}
}
