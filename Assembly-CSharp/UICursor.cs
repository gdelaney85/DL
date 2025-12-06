using System;
using UnityEngine;

// Token: 0x02000282 RID: 642
[RequireComponent(typeof(UISprite))]
[AddComponentMenu("NGUI/Examples/UI Cursor")]
public class UICursor : MonoBehaviour
{
	// Token: 0x060014E8 RID: 5352 RVA: 0x0004C0C0 File Offset: 0x0004A2C0
	private void Awake()
	{
		UICursor.instance = this;
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x0004C0C8 File Offset: 0x0004A2C8
	private void OnDestroy()
	{
		UICursor.instance = null;
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x0004C0D0 File Offset: 0x0004A2D0
	private void Start()
	{
		this.mTrans = base.transform;
		this.mSprite = base.GetComponentInChildren<UISprite>();
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		if (this.mSprite != null)
		{
			this.mAtlas = this.mSprite.atlas;
			this.mSpriteName = this.mSprite.spriteName;
			if (this.mSprite.depth < 100)
			{
				this.mSprite.depth = 100;
			}
		}
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x0004C170 File Offset: 0x0004A370
	private void Update()
	{
		Vector3 mousePosition = Input.mousePosition;
		if (this.uiCamera != null)
		{
			mousePosition.x = Mathf.Clamp01(mousePosition.x / (float)Screen.width);
			mousePosition.y = Mathf.Clamp01(mousePosition.y / (float)Screen.height);
			this.mTrans.position = this.uiCamera.ViewportToWorldPoint(mousePosition);
			if (this.uiCamera.orthographic)
			{
				Vector3 localPosition = this.mTrans.localPosition;
				localPosition.x = Mathf.Round(localPosition.x);
				localPosition.y = Mathf.Round(localPosition.y);
				this.mTrans.localPosition = localPosition;
			}
		}
		else
		{
			mousePosition.x -= (float)Screen.width * 0.5f;
			mousePosition.y -= (float)Screen.height * 0.5f;
			mousePosition.x = Mathf.Round(mousePosition.x);
			mousePosition.y = Mathf.Round(mousePosition.y);
			this.mTrans.localPosition = mousePosition;
		}
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x0004C298 File Offset: 0x0004A498
	public static void Clear()
	{
		if (UICursor.instance != null && UICursor.instance.mSprite != null)
		{
			UICursor.Set(UICursor.instance.mAtlas, UICursor.instance.mSpriteName);
		}
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x0004C2E4 File Offset: 0x0004A4E4
	public static void Set(UIAtlas atlas, string sprite)
	{
		if (UICursor.instance != null && UICursor.instance.mSprite)
		{
			UICursor.instance.mSprite.atlas = atlas;
			UICursor.instance.mSprite.spriteName = sprite;
			UICursor.instance.mSprite.MakePixelPerfect();
			UICursor.instance.Update();
		}
	}

	// Token: 0x04000E93 RID: 3731
	public static UICursor instance;

	// Token: 0x04000E94 RID: 3732
	public Camera uiCamera;

	// Token: 0x04000E95 RID: 3733
	private Transform mTrans;

	// Token: 0x04000E96 RID: 3734
	private UISprite mSprite;

	// Token: 0x04000E97 RID: 3735
	private UIAtlas mAtlas;

	// Token: 0x04000E98 RID: 3736
	private string mSpriteName;
}
