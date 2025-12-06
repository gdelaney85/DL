using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000744 RID: 1860
	[Tooltip("Register this server on the master server.\n\nIf the master server address information has not been changed the default Unity master server will be used.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerRegisterHost : FsmStateAction
	{
		// Token: 0x060038EA RID: 14570 RVA: 0x000F4940 File Offset: 0x000F2B40
		public override void Reset()
		{
			this.gameTypeName = null;
			this.gameName = null;
			this.comment = null;
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x000F4958 File Offset: 0x000F2B58
		public override void OnEnter()
		{
			this.DoMasterServerRegisterHost();
			base.Finish();
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000F4968 File Offset: 0x000F2B68
		private void DoMasterServerRegisterHost()
		{
			MasterServer.RegisterHost(this.gameTypeName.Value, this.gameName.Value, this.comment.Value);
		}

		// Token: 0x04002A59 RID: 10841
		[Tooltip("The unique game type name.")]
		[RequiredField]
		public FsmString gameTypeName;

		// Token: 0x04002A5A RID: 10842
		[RequiredField]
		[Tooltip("The game name.")]
		public FsmString gameName;

		// Token: 0x04002A5B RID: 10843
		[Tooltip("Optional comment")]
		public FsmString comment;
	}
}
