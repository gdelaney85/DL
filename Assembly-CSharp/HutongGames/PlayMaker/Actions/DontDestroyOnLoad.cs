using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000674 RID: 1652
	[Tooltip("Makes the Game Object not be destroyed automatically when loading a new scene.")]
	[ActionCategory(ActionCategory.Level)]
	public class DontDestroyOnLoad : FsmStateAction
	{
		// Token: 0x0600359B RID: 13723 RVA: 0x000E95B4 File Offset: 0x000E77B4
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x000E95C0 File Offset: 0x000E77C0
		public override void OnEnter()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.Owner.transform.root.gameObject);
			base.Finish();
		}

		// Token: 0x04002694 RID: 9876
		[Tooltip("GameObject to mark as DontDestroyOnLoad.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;
	}
}
