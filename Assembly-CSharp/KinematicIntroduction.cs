using System;
using UnityEngine;

// Token: 0x02000BC8 RID: 3016
public class KinematicIntroduction : MonoBehaviour
{
	// Token: 0x06005A8F RID: 23183 RVA: 0x0019C5A0 File Offset: 0x0019A7A0
	private void Awake()
	{
		if (this.StartBackground)
		{
			this.background.alpha = 1f;
		}
		this.skipLabel.alpha = 0f;
	}

	// Token: 0x06005A90 RID: 23184 RVA: 0x0019C5D0 File Offset: 0x0019A7D0
	public void EnableKinematic(bool changeParent = false)
	{
		Vector3 vector = Vector3.up * (float)this.topKinematic.height;
		iTween.MoveTo(this.topKinematic.gameObject, iTween.Hash(new object[]
		{
			"position",
			-vector,
			"islocal",
			true,
			"time",
			0.5f
		}));
		iTween.MoveTo(this.bottomKinematic.gameObject, iTween.Hash(new object[]
		{
			"position",
			vector,
			"islocal",
			true,
			"time",
			0.5f
		}));
		this.backgroundDialog.alpha = 0.5f;
		if (changeParent)
		{
			GameObject gameObject = new GameObject("DialogPanel");
			gameObject.AddComponent<UIPanel>();
			gameObject.transform.SetParent(this.topKinematic.transform.parent.parent);
			this.topKinematic.transform.parent.SetParent(gameObject.transform);
			this.bottomKinematic.transform.parent.SetParent(gameObject.transform);
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel9"));
		}
	}

	// Token: 0x06005A91 RID: 23185 RVA: 0x0019C730 File Offset: 0x0019A930
	public void DisableKinematic(bool changeParent = false)
	{
		this.backgroundDialog.alpha = 0f;
		iTween.MoveTo(this.topKinematic.gameObject, iTween.Hash(new object[]
		{
			"position",
			Vector3.zero,
			"islocal",
			true,
			"time",
			0.5f
		}));
		iTween.MoveTo(this.bottomKinematic.gameObject, iTween.Hash(new object[]
		{
			"position",
			Vector3.zero,
			"islocal",
			true,
			"time",
			0.5f
		}));
		if (changeParent)
		{
			Transform parent = this.topKinematic.transform.parent.parent;
			if (parent.name.Contains("Dialog"))
			{
				this.topKinematic.transform.parent.SetParent(parent.transform.parent);
				this.bottomKinematic.transform.parent.SetParent(parent.transform.parent);
				UnityEngine.Object.Destroy(parent.gameObject);
			}
		}
	}

	// Token: 0x06005A92 RID: 23186 RVA: 0x0019C878 File Offset: 0x0019AA78
	public void Fade(bool fade)
	{
		this.background.spriteName = "backgroundText";
		this._fadeIn = fade;
		this._delta = 0f;
		this._isFading = true;
	}

	// Token: 0x06005A93 RID: 23187 RVA: 0x0019C8A4 File Offset: 0x0019AAA4
	public void Flash()
	{
		this.background.spriteName = "backgroundWhite";
		this._delta = 0f;
		this._isFlash = true;
	}

	// Token: 0x06005A94 RID: 23188 RVA: 0x0019C8D4 File Offset: 0x0019AAD4
	private void CheckTouchSkip()
	{
		if (Input.GetMouseButtonUp(0))
		{
			this.Skip();
		}
	}

	// Token: 0x06005A95 RID: 23189 RVA: 0x0019C8E8 File Offset: 0x0019AAE8
	private void CheckTouchMobile()
	{
		if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			this.Skip();
		}
	}

	// Token: 0x06005A96 RID: 23190 RVA: 0x0019C91C File Offset: 0x0019AB1C
	public void Skip()
	{
		if (!this.CanSkip)
		{
			return;
		}
		this._numTaps++;
		if (this._numTaps >= 2)
		{
			ServiceLocator.Instance.LoadInitScreen(false);
			this.CanSkip = false;
		}
	}

	// Token: 0x06005A97 RID: 23191 RVA: 0x0019C964 File Offset: 0x0019AB64
	private void UpdateFade()
	{
		this._delta += Time.deltaTime;
		if (this._delta > 0.6f)
		{
			this._isFading = false;
			if (this._fadeIn)
			{
				this.background.alpha = 0f;
			}
			else
			{
				this.background.alpha = 1f;
			}
			if (this._callbackFade != null)
			{
				this._callbackFade();
				this._callbackFade = null;
			}
		}
		else
		{
			this.background.alpha = Mathf.Lerp(0f, 1f, (!this._fadeIn) ? (this._delta / 0.6f) : (1f - this._delta / 0.6f));
		}
	}

	// Token: 0x06005A98 RID: 23192 RVA: 0x0019CA34 File Offset: 0x0019AC34
	private void UpdateFlash()
	{
		this._delta += Time.deltaTime;
		if (this._delta > 0.5f)
		{
			this._currentFlashes++;
			if (this._currentFlashes < this._numFlashes)
			{
				this.background.alpha = 1f;
				this._delta = 0f;
			}
			else
			{
				this._isFlash = false;
			}
		}
		else
		{
			this.background.alpha = Mathf.Lerp(1f, 0f, this._delta / 0.5f);
		}
	}

	// Token: 0x06005A99 RID: 23193 RVA: 0x0019CAD4 File Offset: 0x0019ACD4
	private void Update()
	{
		this.CheckTouchMobile();
		if (!this._isFading && !this._isFlash)
		{
			return;
		}
		if (this._isFading)
		{
			this.UpdateFade();
		}
		else if (this._isFlash)
		{
			this.UpdateFlash();
		}
	}

	// Token: 0x04004B5A RID: 19290
	private const int kMaxTaps = 2;

	// Token: 0x04004B5B RID: 19291
	private const float kTimeFade = 0.6f;

	// Token: 0x04004B5C RID: 19292
	private const float kTimeFlash = 0.5f;

	// Token: 0x04004B5D RID: 19293
	public UIWidget topKinematic;

	// Token: 0x04004B5E RID: 19294
	public UIWidget bottomKinematic;

	// Token: 0x04004B5F RID: 19295
	public UISprite background;

	// Token: 0x04004B60 RID: 19296
	public UISprite backgroundDialog;

	// Token: 0x04004B61 RID: 19297
	public Camera FirstCamera;

	// Token: 0x04004B62 RID: 19298
	public Camera SecondCamera;

	// Token: 0x04004B63 RID: 19299
	public bool StartBackground = true;

	// Token: 0x04004B64 RID: 19300
	public Action _callbackFade;

	// Token: 0x04004B65 RID: 19301
	public UILabel skipLabel;

	// Token: 0x04004B66 RID: 19302
	[HideInInspector]
	public bool CanSkip;

	// Token: 0x04004B67 RID: 19303
	private float _delta;

	// Token: 0x04004B68 RID: 19304
	private bool _isFading;

	// Token: 0x04004B69 RID: 19305
	private bool _fadeIn = true;

	// Token: 0x04004B6A RID: 19306
	private bool _isFlash;

	// Token: 0x04004B6B RID: 19307
	private int _numFlashes = 2;

	// Token: 0x04004B6C RID: 19308
	private int _currentFlashes;

	// Token: 0x04004B6D RID: 19309
	private int _numTaps;
}
