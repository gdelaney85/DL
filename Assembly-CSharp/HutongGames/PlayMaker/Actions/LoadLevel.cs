using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000734 RID: 1844
	[Tooltip("Loads a Level by Name. NOTE: Before you can load a level, you have to add it to the list of levels defined in File->Build Settings...")]
	[ActionCategory(ActionCategory.Level)]
	public class LoadLevel : FsmStateAction
	{
		// Token: 0x060038A4 RID: 14500 RVA: 0x000F3148 File Offset: 0x000F1348
		public override void Reset()
		{
			this.levelName = string.Empty;
			this.additive = false;
			this.async = false;
			this.loadedEvent = null;
			this.dontDestroyOnLoad = false;
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x000F317C File Offset: 0x000F137C
		public override void OnEnter()
		{
			if (this.dontDestroyOnLoad.Value)
			{
				Transform root = base.Owner.transform.root;
				UnityEngine.Object.DontDestroyOnLoad(root.gameObject);
			}
			if (this.additive)
			{
				if (this.async)
				{
					this.asyncOperation = SceneManager.LoadSceneAsync(this.levelName.Value, LoadSceneMode.Additive);
					Debug.Log("LoadLevelAdditiveAsyc: " + this.levelName.Value);
					return;
				}
				SceneManager.LoadScene(this.levelName.Value, LoadSceneMode.Additive);
				Debug.Log("LoadLevelAdditive: " + this.levelName.Value);
			}
			else
			{
				if (this.async)
				{
					this.asyncOperation = SceneManager.LoadSceneAsync(this.levelName.Value, LoadSceneMode.Single);
					Debug.Log("LoadLevelAsync: " + this.levelName.Value);
					return;
				}
				SceneManager.LoadScene(this.levelName.Value, LoadSceneMode.Single);
				Debug.Log("LoadLevel: " + this.levelName.Value);
			}
			this.Log("LOAD COMPLETE");
			base.Fsm.Event(this.loadedEvent);
			base.Finish();
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x000F32B8 File Offset: 0x000F14B8
		public override void OnUpdate()
		{
			if (this.asyncOperation.isDone)
			{
				base.Fsm.Event(this.loadedEvent);
				base.Finish();
			}
		}

		// Token: 0x040029E1 RID: 10721
		[Tooltip("The name of the level to load. NOTE: Must be in the list of levels defined in File->Build Settings... ")]
		[RequiredField]
		public FsmString levelName;

		// Token: 0x040029E2 RID: 10722
		[Tooltip("Load the level additively, keeping the current scene.")]
		public bool additive;

		// Token: 0x040029E3 RID: 10723
		[Tooltip("Load the level asynchronously in the background.")]
		public bool async;

		// Token: 0x040029E4 RID: 10724
		[Tooltip("Event to send when the level has loaded. NOTE: This only makes sense if the FSM is still in the scene!")]
		public FsmEvent loadedEvent;

		// Token: 0x040029E5 RID: 10725
		[Tooltip("Keep this GameObject in the new level. NOTE: The GameObject and components is disabled then enabled on load; uncheck Reset On Disable to keep the active state.")]
		public FsmBool dontDestroyOnLoad;

		// Token: 0x040029E6 RID: 10726
		private AsyncOperation asyncOperation;
	}
}
