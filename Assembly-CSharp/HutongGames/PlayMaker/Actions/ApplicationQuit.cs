using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000612 RID: 1554
	[Tooltip("Quits the player application.")]
	[ActionCategory(ActionCategory.Application)]
	public class ApplicationQuit : FsmStateAction
	{
		// Token: 0x0600340D RID: 13325 RVA: 0x000E3BD4 File Offset: 0x000E1DD4
		public override void Reset()
		{
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x000E3BD8 File Offset: 0x000E1DD8
		public override void OnEnter()
		{
			Application.Quit();
			base.Finish();
		}
	}
}
