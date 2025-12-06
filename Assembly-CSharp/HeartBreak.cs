using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BA8 RID: 2984
public class HeartBreak : MonoBehaviour
{
	// Token: 0x0600598A RID: 22922 RVA: 0x00197708 File Offset: 0x00195908
	private void Start()
	{
		this._heartPieces = new Dictionary<UITexture, Vector3>();
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("Piece") && transform.GetComponent<UITexture>())
			{
				UITexture component = transform.GetComponent<UITexture>();
				this._heartPieces[component] = transform.localPosition;
				component.alpha = 0f;
			}
		}
		this.HeartFlare.alpha = 0f;
	}

	// Token: 0x0600598B RID: 22923 RVA: 0x001977D4 File Offset: 0x001959D4
	private void Update()
	{
		if (this._fadeOutFlare < 0.2f)
		{
			this._fadeOutFlare += Time.fixedDeltaTime;
			this.HeartFlare.alpha = 1f - this._fadeOutFlare / 0.2f;
		}
	}

	// Token: 0x0600598C RID: 22924 RVA: 0x00197820 File Offset: 0x00195A20
	public IEnumerator BreakHeartIn(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		this.BreakHeart();
		yield break;
	}

	// Token: 0x0600598D RID: 22925 RVA: 0x0019784C File Offset: 0x00195A4C
	public void BreakHeart()
	{
		MasterAudio.PlaySoundAndForget("LVLHeartBreak", 1f, null, 0f, null);
		this.RestoreInitialPositions();
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("Piece") && transform.GetComponent<UITexture>())
			{
				UITexture component = transform.GetComponent<UITexture>();
				component.alpha = 1f;
				component.GetComponent<HeartBrakePiece>().Break();
			}
		}
		this.HeartFlare.alpha = 1f;
		this._fadeOutFlare = 0f;
	}

	// Token: 0x0600598E RID: 22926 RVA: 0x00197938 File Offset: 0x00195B38
	private void RestoreInitialPositions()
	{
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("Piece") && transform.GetComponent<UITexture>())
			{
				transform.localPosition = this._heartPieces[transform.GetComponent<UITexture>()];
			}
		}
	}

	// Token: 0x04004AF0 RID: 19184
	private const float kFlareFadeOutTime = 0.2f;

	// Token: 0x04004AF1 RID: 19185
	private Dictionary<UITexture, Vector3> _heartPieces;

	// Token: 0x04004AF2 RID: 19186
	public UITexture HeartFlare;

	// Token: 0x04004AF3 RID: 19187
	private float _fadeOutFlare = 5f;
}
