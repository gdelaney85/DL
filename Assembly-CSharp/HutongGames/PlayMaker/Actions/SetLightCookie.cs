using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000813 RID: 2067
	[Tooltip("Sets the Texture projected by a Light.")]
	[ActionCategory(ActionCategory.Lights)]
	public class SetLightCookie : ComponentAction<Light>
	{
		// Token: 0x06003C8D RID: 15501 RVA: 0x001018AC File Offset: 0x000FFAAC
		public override void Reset()
		{
			this.gameObject = null;
			this.lightCookie = null;
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x001018BC File Offset: 0x000FFABC
		public override void OnEnter()
		{
			this.DoSetLightCookie();
			base.Finish();
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x001018CC File Offset: 0x000FFACC
		private void DoSetLightCookie()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.light.cookie = this.lightCookie.Value;
			}
		}

		// Token: 0x04002E2F RID: 11823
		[RequiredField]
		[CheckForComponent(typeof(Light))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E30 RID: 11824
		public FsmTexture lightCookie;
	}
}
