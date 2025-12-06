using System;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C3 RID: 1987
	[Tooltip("Restarts current level.")]
	[ActionCategory(ActionCategory.Level)]
	public class RestartLevel : FsmStateAction
	{
		// Token: 0x06003B23 RID: 15139 RVA: 0x000FD06C File Offset: 0x000FB26C
		public override void OnEnter()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
			base.Finish();
		}
	}
}
