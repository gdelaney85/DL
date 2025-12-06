using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000932 RID: 2354
public class AdminPanel : MonoBehaviour
{
	// Token: 0x0600438D RID: 17293 RVA: 0x00127B88 File Offset: 0x00125D88
	private void Start()
	{
		this._consoleSize = new Vector2(640f, 640f * ((float)Screen.height / (float)Screen.width));
		this._consoleRect = new Rect(0f, 0f, 300f, 300f);
		this._mainPanel = new DebugMainPanel(this, null);
		this._mainPanel.Start();
		this.SetCurrentPanel(this._mainPanel);
	}

	// Token: 0x0600438E RID: 17294 RVA: 0x00127BFC File Offset: 0x00125DFC
	public void CleanCache()
	{
		if (!Caching.CleanCache())
		{
			Debug.Log("Clean failed");
		}
		else
		{
			Debug.Log("Clean success");
		}
	}

	// Token: 0x0600438F RID: 17295 RVA: 0x00127C24 File Offset: 0x00125E24
	public void SetCurrentPanel(IDebugPanel panel)
	{
		if (this._currentPanel != null)
		{
			this._currentPanel.OnDisable();
		}
		panel.OnEnable();
		this._currentPanel = panel;
		this.ResetScroll();
	}

	// Token: 0x06004390 RID: 17296 RVA: 0x00127C50 File Offset: 0x00125E50
	private void ResetScroll()
	{
		this._adminPanelScroll = Vector2.zero;
	}

	// Token: 0x06004391 RID: 17297 RVA: 0x00127C60 File Offset: 0x00125E60
	private void OnLevelWasLoaded(int level)
	{
		this._active = false;
		if (this.buttonCleanCache != null && this.buttonCleanCache.activeSelf && UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex > 1)
		{
			this.buttonCleanCache.SetActive(false);
		}
		if (this._mainPanel != null)
		{
			this._mainPanel.OnLevelWasLoaded();
		}
		this.SetBackgroundActive();
	}

	// Token: 0x06004392 RID: 17298 RVA: 0x00127CD0 File Offset: 0x00125ED0
	private void OnDestroy()
	{
		if (this._mainPanel != null)
		{
			this._mainPanel.OnDestroy();
		}
	}

	// Token: 0x06004393 RID: 17299 RVA: 0x00127CE8 File Offset: 0x00125EE8
	public void AdminButtonPressed()
	{
		this._active = !this._active;
		this.SetBackgroundActive();
	}

	// Token: 0x06004394 RID: 17300 RVA: 0x00127D00 File Offset: 0x00125F00
	public void CloseAdminPanel()
	{
		this._active = false;
		this.SetBackgroundActive();
	}

	// Token: 0x06004395 RID: 17301 RVA: 0x00127D10 File Offset: 0x00125F10
	private void SetBackgroundActive()
	{
		if (this.background != null)
		{
			this.background.SetActive(this._active);
		}
	}

	// Token: 0x06004396 RID: 17302 RVA: 0x00127D40 File Offset: 0x00125F40
	private void Back()
	{
		if (this._currentPanel != null)
		{
			this._currentPanel.Back();
		}
	}

	// Token: 0x06004397 RID: 17303 RVA: 0x00127D58 File Offset: 0x00125F58
	private void OnDisable()
	{
		if (this._mainPanel != null)
		{
			this._mainPanel.OnDisable();
		}
	}

	// Token: 0x06004398 RID: 17304 RVA: 0x00127D70 File Offset: 0x00125F70
	private void Update()
	{
		if (this._currentPanel != null)
		{
			this._currentPanel.Update();
		}
		this.Scroll();
	}

	// Token: 0x06004399 RID: 17305 RVA: 0x00127D90 File Offset: 0x00125F90
	private void Scroll()
	{
		if (!this._active)
		{
			return;
		}
		this.ScrollMobile();
	}

	// Token: 0x0600439A RID: 17306 RVA: 0x00127DA4 File Offset: 0x00125FA4
	private void ScrollMobile()
	{
		if (Input.touchCount == 1)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase != TouchPhase.Moved)
			{
				this._lastPosition = touch.position;
			}
			else if (touch.phase == TouchPhase.Moved)
			{
				Vector3 vector = new Vector3(touch.position.x, touch.position.y, 0f);
				Vector3 vector2 = vector - this._lastPosition;
				this._adminPanelScroll -= new Vector2(vector2.x, vector2.y);
				this._lastPosition = vector;
			}
		}
	}

	// Token: 0x0600439B RID: 17307 RVA: 0x00127E58 File Offset: 0x00126058
	private void ScrollEditor()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this._lastPosition = Input.mousePosition;
		}
		if (Input.GetMouseButton(0))
		{
			Vector3 vector = Input.mousePosition - this._lastPosition;
			this._lastPosition = Input.mousePosition;
			this._adminPanelScroll -= new Vector2(vector.x, vector.y);
		}
	}

	// Token: 0x0600439C RID: 17308 RVA: 0x00127EC8 File Offset: 0x001260C8
	private void OnGUI()
	{
		Vector3 s = new Vector3((float)Screen.width / 640f, (float)Screen.width / 640f, 1f);
		GUI.matrix = Matrix4x4.TRS(new Vector3(s.x, s.y, 0f), Quaternion.identity, s);
		if (this._active)
		{
			this._consoleRect = GUILayout.Window(50, this._consoleRect, new GUI.WindowFunction(this.RenderWindow), "Admin Panel", new GUILayoutOption[]
			{
				GUILayout.Width(0f),
				GUILayout.Height(0f)
			});
		}
	}

	// Token: 0x0600439D RID: 17309 RVA: 0x00127F70 File Offset: 0x00126170
	private void RenderWindow(int id)
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		if (GUILayout.Button("Back", new GUILayoutOption[0]))
		{
			this.Back();
		}
		GUILayout.EndHorizontal();
		if (this._currentPanel != null && this._currentPanel.RequiresScrollView())
		{
			this._adminPanelScroll = GUILayout.BeginScrollView(this._adminPanelScroll, new GUILayoutOption[]
			{
				GUILayout.Width(this._consoleSize.x - 24f),
				GUILayout.Height(this._consoleSize.y - 64f)
			});
			this._currentPanel.OnGUI();
			GUILayout.EndScrollView();
		}
		else
		{
			this._currentPanel.OnGUI();
		}
	}

	// Token: 0x0600439E RID: 17310 RVA: 0x0012802C File Offset: 0x0012622C
	public void RestartApp(float timeOffset)
	{
		base.StartCoroutine(this.RestartAppAfterTimeOffset(timeOffset));
	}

	// Token: 0x0600439F RID: 17311 RVA: 0x0012803C File Offset: 0x0012623C
	private IEnumerator RestartAppAfterTimeOffset(float timeOffset)
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(timeOffset));
		ServiceLocator.Instance.RestartApp();
		yield break;
	}

	// Token: 0x04003554 RID: 13652
	public GeneralSharing generalSharing;

	// Token: 0x04003555 RID: 13653
	public GameObject background;

	// Token: 0x04003556 RID: 13654
	public GameObject buttonCleanCache;

	// Token: 0x04003557 RID: 13655
	private bool _active;

	// Token: 0x04003558 RID: 13656
	private Vector2 _consoleSize;

	// Token: 0x04003559 RID: 13657
	private Vector2 _adminPanelScroll = Vector2.zero;

	// Token: 0x0400355A RID: 13658
	private Vector3 _lastPosition = Vector3.zero;

	// Token: 0x0400355B RID: 13659
	private Rect _consoleRect;

	// Token: 0x0400355C RID: 13660
	private IDebugPanel _currentPanel;

	// Token: 0x0400355D RID: 13661
	private DebugMainPanel _mainPanel;
}
