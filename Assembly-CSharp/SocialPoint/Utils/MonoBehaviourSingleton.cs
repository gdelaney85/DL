using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005A4 RID: 1444
	public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x000D7FC8 File Offset: 0x000D61C8
		// (set) Token: 0x0600318C RID: 12684 RVA: 0x000D7FD0 File Offset: 0x000D61D0
		public static bool IsAwakened { get; private set; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x0600318D RID: 12685 RVA: 0x000D7FD8 File Offset: 0x000D61D8
		// (set) Token: 0x0600318E RID: 12686 RVA: 0x000D7FE0 File Offset: 0x000D61E0
		public static bool IsStarted { get; private set; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x0600318F RID: 12687 RVA: 0x000D7FE8 File Offset: 0x000D61E8
		// (set) Token: 0x06003190 RID: 12688 RVA: 0x000D7FF0 File Offset: 0x000D61F0
		public static bool IsDestroyed { get; private set; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06003191 RID: 12689 RVA: 0x000D7FF8 File Offset: 0x000D61F8
		public static T Instance
		{
			get
			{
				if (MonoBehaviourSingleton<T>._instance == null)
				{
					if (MonoBehaviourSingleton<T>.IsDestroyed)
					{
						return (T)((object)null);
					}
					MonoBehaviourSingleton<T>._instance = (MonoBehaviourSingleton<T>.FindExistingInstance() ?? MonoBehaviourSingleton<T>.CreateNewInstance());
				}
				return MonoBehaviourSingleton<T>._instance;
			}
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x000D8048 File Offset: 0x000D6248
		private static T FindExistingInstance()
		{
			T[] array = UnityEngine.Object.FindObjectsOfType<T>();
			if (array == null || array.Length == 0)
			{
				return (T)((object)null);
			}
			return array[0];
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x000D8078 File Offset: 0x000D6278
		private static T CreateNewInstance()
		{
			GameObject gameObject = new GameObject("__" + typeof(T).Name + " (Singleton)");
			return gameObject.AddComponent<T>();
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x000D80B0 File Offset: 0x000D62B0
		protected virtual void SingletonAwakened()
		{
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x000D80B4 File Offset: 0x000D62B4
		protected virtual void SingletonStarted()
		{
		}

		// Token: 0x06003196 RID: 12694 RVA: 0x000D80B8 File Offset: 0x000D62B8
		protected virtual void SingletonDestroyed()
		{
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x000D80BC File Offset: 0x000D62BC
		protected virtual void NotifyInstanceRepeated()
		{
			UnityEngine.Object.Destroy(base.GetComponent<T>());
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x000D80D0 File Offset: 0x000D62D0
		private void Awake()
		{
			T component = base.GetComponent<T>();
			if (MonoBehaviourSingleton<T>._instance == null)
			{
				MonoBehaviourSingleton<T>._instance = component;
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<T>._instance.gameObject);
			}
			else if (component != MonoBehaviourSingleton<T>._instance)
			{
				this.PrintWarn(string.Format("Found a duplicated instance of a Singleton with type {0} in the GameObject {1} that will be ignored", base.GetType(), base.gameObject.name), new object[0]);
				this.NotifyInstanceRepeated();
				return;
			}
			if (!MonoBehaviourSingleton<T>.IsAwakened)
			{
				this.PrintLog(string.Format("Awake() Singleton with type {0} in the GameObject {1}", base.GetType(), base.gameObject.name), new object[0]);
				this.SingletonAwakened();
				MonoBehaviourSingleton<T>.IsAwakened = true;
			}
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x000D81A0 File Offset: 0x000D63A0
		private void Start()
		{
			if (MonoBehaviourSingleton<T>.IsStarted)
			{
				return;
			}
			this.PrintLog(string.Format("Start() Singleton with type {0} in the GameObject {1}", base.GetType(), base.gameObject.name), new object[0]);
			this.SingletonStarted();
			MonoBehaviourSingleton<T>.IsStarted = true;
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x000D81EC File Offset: 0x000D63EC
		private void OnDestroy()
		{
			if (this != MonoBehaviourSingleton<T>._instance)
			{
				return;
			}
			MonoBehaviourSingleton<T>.IsDestroyed = true;
			this.PrintLog(string.Format("Destroy() Singleton with type {0} in the GameObject {1}", base.GetType(), base.gameObject.name), new object[0]);
			this.SingletonDestroyed();
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x000D8244 File Offset: 0x000D6444
		protected void PrintLog(string str, params object[] args)
		{
			this.Print(new Action<string>(Debug.Log), this.PrintTrace, str, args);
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x000D8260 File Offset: 0x000D6460
		protected void PrintWarn(string str, params object[] args)
		{
			this.Print(new Action<string>(Debug.LogWarning), this.PrintTrace, str, args);
		}

		// Token: 0x0600319D RID: 12701 RVA: 0x000D827C File Offset: 0x000D647C
		protected void PrintError(string str, params object[] args)
		{
			this.Print(new Action<string>(Debug.LogError), true, str, args);
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x000D8294 File Offset: 0x000D6494
		private void Print(Action<string> call, bool doPrint, string str, params object[] args)
		{
			if (doPrint)
			{
				call(string.Format("<b>[{0}][{1}] {2} </b>", Time.frameCount, base.GetType().Name.ToUpper(), string.Format(str, args)));
			}
		}

		// Token: 0x04002283 RID: 8835
		private static T _instance;

		// Token: 0x04002284 RID: 8836
		[Header("Debug")]
		public bool PrintTrace;
	}
}
