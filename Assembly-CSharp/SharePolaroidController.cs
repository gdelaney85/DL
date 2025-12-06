using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000ACA RID: 2762
public class SharePolaroidController : MonoBehaviour
{
	// Token: 0x0600519C RID: 20892 RVA: 0x001780E0 File Offset: 0x001762E0
	public void Init(Texture imgTexture, Action afterShareAction, Action afterFailShareAction)
	{
		this.PolaroidTexture.mainTexture = imgTexture;
		this._afterShareAction = afterShareAction;
		this._afterFailShareAction = afterFailShareAction;
		this.ScalerWidget.transform.localScale = new Vector3(5f, 5f, 1f);
	}

	// Token: 0x0600519D RID: 20893 RVA: 0x0017812C File Offset: 0x0017632C
	private void Start()
	{
		TweenScale.Begin(this.ScalerWidget.gameObject, 0.2f, Vector3.one);
		base.StartCoroutine(this.WaitAndShowShare());
	}

	// Token: 0x0600519E RID: 20894 RVA: 0x00178164 File Offset: 0x00176364
	private IEnumerator WaitAndShowShare()
	{
		yield return new WaitForSeconds(0.3f);
		ScreenShotController.Instance.GeneralShare(this.PolaroidTexture.mainTexture as Texture2D);
		yield break;
	}

	// Token: 0x0600519F RID: 20895 RVA: 0x00178180 File Offset: 0x00176380
	private void OnWillGoForeGround()
	{
		TweenPosition tweenPosition = TweenPosition.Begin(this.ScalerWidget.gameObject, 0.3f, this.ScalerWidget.gameObject.transform.localPosition + new Vector3(0f, -1000f, 0f));
		EventDelegate del = new EventDelegate(delegate()
		{
			UnityEngine.Object.Destroy(this.PolaroidTexture.mainTexture);
			this.PolaroidTexture.mainTexture = null;
			UnityEngine.Object.Destroy(base.gameObject);
		});
		tweenPosition.AddOnFinished(del);
		tweenPosition.delay = 0.4f;
	}

	// Token: 0x060051A0 RID: 20896 RVA: 0x001781F8 File Offset: 0x001763F8
	public void ShareCompleted(string aux)
	{
		if (this._afterShareAction != null)
		{
			this._afterShareAction();
		}
	}

	// Token: 0x060051A1 RID: 20897 RVA: 0x00178210 File Offset: 0x00176410
	public void ShareFailed(string aux)
	{
		if (this._afterFailShareAction != null)
		{
			this._afterFailShareAction();
		}
	}

	// Token: 0x060051A2 RID: 20898 RVA: 0x00178228 File Offset: 0x00176428
	public void RemovePolaroid(string aux)
	{
		this.OnWillGoForeGround();
	}

	// Token: 0x04004221 RID: 16929
	public UIWidget ScalerWidget;

	// Token: 0x04004222 RID: 16930
	public UITexture PolaroidTexture;

	// Token: 0x04004223 RID: 16931
	private Action _afterShareAction;

	// Token: 0x04004224 RID: 16932
	private Action _afterFailShareAction;
}
