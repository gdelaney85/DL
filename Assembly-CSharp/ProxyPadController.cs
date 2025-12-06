using System;
using UnityEngine;

// Token: 0x020004C3 RID: 1219
public class ProxyPadController : MonoBehaviour
{
	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x060027E5 RID: 10213 RVA: 0x000BC5BC File Offset: 0x000BA7BC
	public IPadControlInputManager PadControlManager
	{
		get
		{
			return this._ipCI;
		}
	}

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x060027E6 RID: 10214 RVA: 0x000BC5C4 File Offset: 0x000BA7C4
	public IPadNavigationUI PadNavigation
	{
		get
		{
			return this._ipUI;
		}
	}

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x060027E7 RID: 10215 RVA: 0x000BC5CC File Offset: 0x000BA7CC
	public static ProxyPadController Instance
	{
		get
		{
			return ProxyPadController._instance;
		}
	}

	// Token: 0x060027E8 RID: 10216 RVA: 0x000BC5D4 File Offset: 0x000BA7D4
	private void Awake()
	{
		ProxyPadController._instance = this;
		this._ipCI = base.gameObject.AddComponent<AndroidPadInputController>();
		this._ipUI = base.gameObject.AddComponent<MockPadNavigationUI>();
		this._ipUI.cursor = this.cursor;
		this._ipUI.highlightController = this.highlightController;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x04001CA5 RID: 7333
	public CursorUI cursor;

	// Token: 0x04001CA6 RID: 7334
	public HighlightButtonController highlightController;

	// Token: 0x04001CA7 RID: 7335
	private IPadControlInputManager _ipCI;

	// Token: 0x04001CA8 RID: 7336
	private IPadNavigationUI _ipUI;

	// Token: 0x04001CA9 RID: 7337
	private static ProxyPadController _instance;
}
