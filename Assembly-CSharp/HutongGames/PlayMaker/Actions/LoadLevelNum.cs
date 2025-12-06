using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000735 RID: 1845
	[ActionCategory(ActionCategory.Level)]
	[Tooltip("Loads a Level by Index number. Before you can load a level, you have to add it to the list of levels defined in File->Build Settings...")]
	public class LoadLevelNum : FsmStateAction
	{
		// Token: 0x060038A8 RID: 14504 RVA: 0x000F32EC File Offset: 0x000F14EC
		public override void Reset()
		{
			this.levelIndex = null;
			this.additive = false;
			this.loadedEvent = null;
			this.dontDestroyOnLoad = false;
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000F3310 File Offset: 0x000F1510
		public override void OnEnter()
		{
			if (this.dontDestroyOnLoad.Value)
			{
				Transform root = base.Owner.transform.root;
				UnityEngine.Object.DontDestroyOnLoad(root.gameObject);
			}
			if (this.additive)
			{
				SceneManager.LoadScene(this.levelIndex.Value, LoadSceneMode.Additive);
			}
			else
			{
				SceneManager.LoadScene(this.levelIndex.Value, LoadSceneMode.Single);
			}
			base.Fsm.Event(this.loadedEvent);
			base.Finish();
		}

		// Token: 0x040029E7 RID: 10727
		[Tooltip("The level index in File->Build Settings")]
		[RequiredField]
		public FsmInt levelIndex;

		// Token: 0x040029E8 RID: 10728
		[Tooltip("Load the level additively, keeping the current scene.")]
		public bool additive;

		// Token: 0x040029E9 RID: 10729
		[Tooltip("Event to send after the level is loaded.")]
		public FsmEvent loadedEvent;

		// Token: 0x040029EA RID: 10730
		[Tooltip("Keep this GameObject in the new level. NOTE: The GameObject and components is disabled then enabled on load; uncheck Reset On Disable to keep the active state.")]
		public FsmBool dontDestroyOnLoad;
	}
}
