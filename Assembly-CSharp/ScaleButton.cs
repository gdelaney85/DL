using System;
using UnityEngine;

// Token: 0x02000AC7 RID: 2759
public class ScaleButton : MonoBehaviour
{
	// Token: 0x06005188 RID: 20872 RVA: 0x00177AB4 File Offset: 0x00175CB4
	private void Start()
	{
		this._scale = base.transform.localScale;
	}

	// Token: 0x06005189 RID: 20873 RVA: 0x00177AC8 File Offset: 0x00175CC8
	private void Update()
	{
		if (this.scaleAll)
		{
			base.transform.localScale += Time.deltaTime * this._scale;
			float num = base.GetComponent<UISprite>().alpha;
			num -= Time.deltaTime;
			if (base.transform.localScale.x > 2f)
			{
				base.transform.localScale = this._scale;
				num = 1f;
			}
			base.GetComponent<UISprite>().alpha = num;
		}
		if (this.scaleNextLevel)
		{
			this.scaleNextLevel = false;
			this.scaleButtonNextStep();
		}
	}

	// Token: 0x0600518A RID: 20874 RVA: 0x00177B74 File Offset: 0x00175D74
	public void scaleButtonNextStep()
	{
		GameObject gameObject = base.gameObject;
		if (this.scaleParent)
		{
			gameObject = gameObject.transform.parent.gameObject;
		}
		this._scale = gameObject.transform.localScale;
		iTween.ScaleTo(gameObject, iTween.Hash(new object[]
		{
			"scale",
			this._scale * this.Scale,
			"time",
			0.5f,
			"easetype",
			"linear",
			"loopType",
			"pingPong",
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x0600518B RID: 20875 RVA: 0x00177C30 File Offset: 0x00175E30
	public void scaleButton()
	{
		if (this.OnScale && this._canScale)
		{
			this._canScale = false;
			GameObject gameObject = base.gameObject;
			if (this.scaleParent)
			{
				gameObject = gameObject.transform.parent.gameObject;
				this._scale = gameObject.transform.localScale;
			}
			iTween.Stop(gameObject);
			iTween.ScaleTo(gameObject, iTween.Hash(new object[]
			{
				"scale",
				this._scale * this.Scale,
				"time",
				this.timeScale,
				"oncomplete",
				"onRestoreScale",
				"oncompletetarget",
				base.gameObject,
				"oncompleteparams",
				gameObject,
				"easetype",
				"linear",
				"ignoretimescale",
				true
			}));
		}
	}

	// Token: 0x0600518C RID: 20876 RVA: 0x00177D30 File Offset: 0x00175F30
	public void onRestoreScale(GameObject g)
	{
		iTween.ScaleTo(g, iTween.Hash(new object[]
		{
			"scale",
			this._scale,
			"time",
			this.timeScale,
			"oncomplete",
			"RestoreScale",
			"easetype",
			"linear",
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x0600518D RID: 20877 RVA: 0x00177DB0 File Offset: 0x00175FB0
	public void onRestoreScale()
	{
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			this._scale,
			"time",
			this.timeScale,
			"oncomplete",
			"RestoreScale",
			"easetype",
			"linear",
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x0600518E RID: 20878 RVA: 0x00177E34 File Offset: 0x00176034
	private void RestoreScale()
	{
		this._canScale = true;
	}

	// Token: 0x0400420E RID: 16910
	public bool scaleAll;

	// Token: 0x0400420F RID: 16911
	public bool scaleNextLevel;

	// Token: 0x04004210 RID: 16912
	public bool scaleParent;

	// Token: 0x04004211 RID: 16913
	public bool OnScale = true;

	// Token: 0x04004212 RID: 16914
	public float Scale = 0.8f;

	// Token: 0x04004213 RID: 16915
	private float timeScale = 0.05f;

	// Token: 0x04004214 RID: 16916
	private bool _canScale = true;

	// Token: 0x04004215 RID: 16917
	private Vector3 _scale = Vector3.zero;
}
