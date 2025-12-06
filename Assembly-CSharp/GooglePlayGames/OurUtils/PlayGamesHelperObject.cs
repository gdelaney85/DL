using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x02000117 RID: 279
	public class PlayGamesHelperObject : MonoBehaviour
	{
		// Token: 0x06000990 RID: 2448 RVA: 0x00024EA0 File Offset: 0x000230A0
		public static void CreateObject()
		{
			if (PlayGamesHelperObject.instance != null)
			{
				return;
			}
			if (Application.isPlaying)
			{
				GameObject gameObject = new GameObject("PlayGames_QueueRunner");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				PlayGamesHelperObject.instance = gameObject.AddComponent<PlayGamesHelperObject>();
			}
			else
			{
				PlayGamesHelperObject.instance = new PlayGamesHelperObject();
				PlayGamesHelperObject.sIsDummy = true;
			}
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00024EFC File Offset: 0x000230FC
		public void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00024F0C File Offset: 0x0002310C
		public void OnDisable()
		{
			if (PlayGamesHelperObject.instance == this)
			{
				PlayGamesHelperObject.instance = null;
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00024F24 File Offset: 0x00023124
		public static void RunCoroutine(IEnumerator action)
		{
			if (PlayGamesHelperObject.instance != null)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					PlayGamesHelperObject.instance.StartCoroutine(action);
				});
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00024F60 File Offset: 0x00023160
		public static void RunOnGameThread(Action action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			if (PlayGamesHelperObject.sIsDummy)
			{
				return;
			}
			List<Action> obj = PlayGamesHelperObject.sQueue;
			lock (obj)
			{
				PlayGamesHelperObject.sQueue.Add(action);
				PlayGamesHelperObject.sQueueEmpty = false;
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00024FD0 File Offset: 0x000231D0
		public void Update()
		{
			if (PlayGamesHelperObject.sIsDummy || PlayGamesHelperObject.sQueueEmpty)
			{
				return;
			}
			List<Action> list = new List<Action>();
			List<Action> obj = PlayGamesHelperObject.sQueue;
			lock (obj)
			{
				list.AddRange(PlayGamesHelperObject.sQueue);
				PlayGamesHelperObject.sQueue.Clear();
				PlayGamesHelperObject.sQueueEmpty = true;
			}
			list.ForEach(delegate(Action a)
			{
				a();
			});
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00025070 File Offset: 0x00023270
		public void OnApplicationFocus(bool focused)
		{
			foreach (Action<bool> action in PlayGamesHelperObject.sFocusCallbackList)
			{
				try
				{
					action(focused);
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnApplicationFocus:" + ex.Message + "\n" + ex.StackTrace);
				}
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00025118 File Offset: 0x00023318
		public void OnApplicationPause(bool paused)
		{
			foreach (Action<bool> action in PlayGamesHelperObject.sPauseCallbackList)
			{
				try
				{
					action(paused);
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnApplicationPause:" + ex.Message + "\n" + ex.StackTrace);
				}
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000251C0 File Offset: 0x000233C0
		public static void AddFocusCallback(Action<bool> callback)
		{
			if (!PlayGamesHelperObject.sFocusCallbackList.Contains(callback))
			{
				PlayGamesHelperObject.sFocusCallbackList.Add(callback);
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x000251E0 File Offset: 0x000233E0
		public static bool RemoveFocusCallback(Action<bool> callback)
		{
			return PlayGamesHelperObject.sFocusCallbackList.Remove(callback);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000251F0 File Offset: 0x000233F0
		public static void AddPauseCallback(Action<bool> callback)
		{
			if (!PlayGamesHelperObject.sPauseCallbackList.Contains(callback))
			{
				PlayGamesHelperObject.sPauseCallbackList.Add(callback);
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00025210 File Offset: 0x00023410
		public static bool RemovePauseCallback(Action<bool> callback)
		{
			return PlayGamesHelperObject.sPauseCallbackList.Remove(callback);
		}

		// Token: 0x040007C8 RID: 1992
		private static PlayGamesHelperObject instance = null;

		// Token: 0x040007C9 RID: 1993
		private static bool sIsDummy = false;

		// Token: 0x040007CA RID: 1994
		private static List<Action> sQueue = new List<Action>();

		// Token: 0x040007CB RID: 1995
		private static volatile bool sQueueEmpty = true;

		// Token: 0x040007CC RID: 1996
		private static List<Action<bool>> sPauseCallbackList = new List<Action<bool>>();

		// Token: 0x040007CD RID: 1997
		private static List<Action<bool>> sFocusCallbackList = new List<Action<bool>>();
	}
}
