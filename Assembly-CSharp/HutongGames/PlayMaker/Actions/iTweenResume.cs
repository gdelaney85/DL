using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000895 RID: 2197
	[ActionCategory("iTween")]
	[Tooltip("Resume an iTween action.")]
	public class iTweenResume : FsmStateAction
	{
		// Token: 0x06003EBF RID: 16063 RVA: 0x0010B918 File Offset: 0x00109B18
		public override void Reset()
		{
			this.iTweenType = iTweenFSMType.all;
			this.includeChildren = false;
			this.inScene = false;
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x0010B930 File Offset: 0x00109B30
		public override void OnEnter()
		{
			base.OnEnter();
			this.DoiTween();
			base.Finish();
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x0010B944 File Offset: 0x00109B44
		private void DoiTween()
		{
			if (this.iTweenType == iTweenFSMType.all)
			{
				iTween.Resume();
			}
			else if (this.inScene)
			{
				iTween.Resume(Enum.GetName(typeof(iTweenFSMType), this.iTweenType));
			}
			else
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				iTween.Resume(ownerDefaultTarget, Enum.GetName(typeof(iTweenFSMType), this.iTweenType), this.includeChildren);
			}
		}

		// Token: 0x040030C9 RID: 12489
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040030CA RID: 12490
		public iTweenFSMType iTweenType;

		// Token: 0x040030CB RID: 12491
		public bool includeChildren;

		// Token: 0x040030CC RID: 12492
		public bool inScene;
	}
}
