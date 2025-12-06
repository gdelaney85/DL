using System;
using UnityEngine;

// Token: 0x02000AAC RID: 2732
public class MiniMapScrolling : MonoBehaviour
{
	// Token: 0x060050D8 RID: 20696 RVA: 0x00173118 File Offset: 0x00171318
	private void Start()
	{
		this._player = GameObject.FindGameObjectWithTag("Player");
		this._maxPositionMap = this.maxPositionMapDefault;
		this._minPositionMap = this.minPositionMapDefault;
		this.MiniMap.transform.localScale *= 0.25f;
		this._maxPositionMap *= 0.25f;
		this._minPositionMap *= 0.25f;
		this.redPoint.transform.localScale *= 0.25f;
	}

	// Token: 0x060050D9 RID: 20697 RVA: 0x001731BC File Offset: 0x001713BC
	private void Update()
	{
		Vector3 localPosition = this.MiniMap.transform.localPosition;
		Vector3 position = this._player.transform.position;
		Vector3 eulerAngles = this._player.transform.rotation.eulerAngles;
		this.redPoint.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, -eulerAngles.y + 180f));
		localPosition.y = this._minPositionMap.y + (position.z - this._minPositionPlayer.y) * (this._maxPositionMap.y - this._minPositionMap.y) / (this._maxPositionPlayer.y - this._minPositionPlayer.y);
		localPosition.x = this._minPositionMap.x + (position.x - this._minPositionPlayer.x) * (this._maxPositionMap.x - this._minPositionMap.x) / (this._maxPositionPlayer.x - this._minPositionPlayer.x);
		float a = 5f - 5f * ((localPosition.y - this._minPositionMap.y) / (this._maxPositionMap.y - this._minPositionMap.y));
		localPosition.y += Mathf.Max(a, 0f);
		a = 10f - 10f * ((localPosition.x - this._minPositionMap.x) / (this._maxPositionMap.x - this._minPositionMap.x));
		localPosition.x -= Mathf.Max(a, 0f);
		this.MiniMap.transform.localPosition = localPosition;
		this.checkZoom();
	}

	// Token: 0x060050DA RID: 20698 RVA: 0x0017339C File Offset: 0x0017159C
	private void checkZoom()
	{
		if (Input.GetKeyDown(KeyCode.Plus))
		{
			this.MiniMap.transform.localScale *= 2f;
			this._maxPositionMap *= 2f;
			this._minPositionMap *= 2f;
			this.redPoint.transform.localScale *= 2f;
		}
		else if (Input.GetKeyDown(KeyCode.Minus))
		{
			this.MiniMap.transform.localScale /= 2f;
			this._maxPositionMap /= 2f;
			this._minPositionMap /= 2f;
			this.redPoint.transform.localScale /= 2f;
		}
		if (Input.touchCount == 2)
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			Vector2 a = touch.position - touch.deltaPosition;
			Vector2 b = touch2.position - touch2.deltaPosition;
			float magnitude = (a - b).magnitude;
			float magnitude2 = (touch.position - touch2.position).magnitude;
			float num = magnitude - magnitude2;
			if (touch.position.y / (float)Screen.height > 0.5f && touch2.position.y / (float)Screen.height > 0.5f && touch.position.x / (float)Screen.width < 0.5f && touch2.position.x / (float)Screen.width < 0.5f)
			{
				if (num > 0f && this.MiniMap.transform.localScale.x < 1.5f)
				{
					this.applyScale(num);
				}
				else if (num < 0f && this.MiniMap.transform.localScale.x > 0.5f)
				{
					this.applyScale(num);
				}
			}
		}
	}

	// Token: 0x060050DB RID: 20699 RVA: 0x00173610 File Offset: 0x00171810
	private void applyScale(float scale)
	{
		if (scale > 0f)
		{
			scale = Mathf.Min(scale, 1.25f);
		}
		else
		{
			scale = Mathf.Max(scale, -1.25f);
		}
		if (scale < 0f)
		{
			scale += 0.2f;
			scale = -1f / scale;
		}
		else
		{
			scale -= 0.2f;
		}
		this.MiniMap.transform.localScale *= scale;
		this._maxPositionMap *= scale;
		this._minPositionMap *= scale;
		this.redPoint.transform.localScale *= scale;
		if (this.MiniMap.transform.localScale.x < 0.5f)
		{
			this.MiniMap.transform.localScale = 0.5f * Vector3.one;
			this._maxPositionMap = this.maxPositionMapDefault * 0.5f;
			this._minPositionMap = this.minPositionMapDefault * 0.5f;
			this.redPoint.transform.localScale = 0.5f * Vector3.one;
		}
		else if (this.MiniMap.transform.localScale.x > 1.5f)
		{
			this.MiniMap.transform.localScale = 1.5f * Vector3.one;
			this._maxPositionMap = this.maxPositionMapDefault * 1.5f;
			this._minPositionMap = this.minPositionMapDefault * 1.5f;
			this.redPoint.transform.localScale = 1.5f * Vector3.one;
		}
	}

	// Token: 0x04004107 RID: 16647
	private const float relativeErrorX = 10f;

	// Token: 0x04004108 RID: 16648
	private const float relativeErrorY = 5f;

	// Token: 0x04004109 RID: 16649
	private const float minScaleZoom = 0.5f;

	// Token: 0x0400410A RID: 16650
	private const float maxScaleZoom = 1.5f;

	// Token: 0x0400410B RID: 16651
	public GameObject MiniMap;

	// Token: 0x0400410C RID: 16652
	public GameObject redPoint;

	// Token: 0x0400410D RID: 16653
	private Vector2 maxPositionMapDefault = new Vector2(333f, -222f);

	// Token: 0x0400410E RID: 16654
	private Vector2 minPositionMapDefault = new Vector2(-331f, 231f);

	// Token: 0x0400410F RID: 16655
	private GameObject _player;

	// Token: 0x04004110 RID: 16656
	private Vector2 _maxPositionMap;

	// Token: 0x04004111 RID: 16657
	private Vector2 _minPositionMap;

	// Token: 0x04004112 RID: 16658
	private Vector2 _maxPositionPlayer = new Vector2(8.09f, 91f);

	// Token: 0x04004113 RID: 16659
	private Vector2 _minPositionPlayer = new Vector2(80.76f, 5.8145f);
}
