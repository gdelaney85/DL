using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000414 RID: 1044
public class SkeletonGhostRenderer : MonoBehaviour
{
	// Token: 0x060022CD RID: 8909 RVA: 0x000A3FA8 File Offset: 0x000A21A8
	private void Awake()
	{
		this.meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		this.meshFilter = base.gameObject.AddComponent<MeshFilter>();
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x000A3FD8 File Offset: 0x000A21D8
	public void Initialize(Mesh mesh, Material[] materials, Color32 color, bool additive, float speed, int sortingLayerID, int sortingOrder)
	{
		base.StopAllCoroutines();
		base.gameObject.SetActive(true);
		this.meshRenderer.sharedMaterials = materials;
		this.meshRenderer.sortingLayerID = sortingLayerID;
		this.meshRenderer.sortingOrder = sortingOrder;
		this.meshFilter.sharedMesh = UnityEngine.Object.Instantiate<Mesh>(mesh);
		this.colors = this.meshFilter.sharedMesh.colors32;
		if (color.a + color.r + color.g + color.b > 0)
		{
			for (int i = 0; i < this.colors.Length; i++)
			{
				this.colors[i] = color;
			}
		}
		this.fadeSpeed = speed;
		if (additive)
		{
			base.StartCoroutine(this.FadeAdditive());
		}
		else
		{
			base.StartCoroutine(this.Fade());
		}
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x000A40C4 File Offset: 0x000A22C4
	private IEnumerator Fade()
	{
		for (int t = 0; t < 500; t++)
		{
			bool breakout = true;
			for (int i = 0; i < this.colors.Length; i++)
			{
				Color32 c = this.colors[i];
				if (c.a > 0)
				{
					breakout = false;
				}
				this.colors[i] = Color32.Lerp(c, this.black, Time.deltaTime * this.fadeSpeed);
			}
			this.meshFilter.sharedMesh.colors32 = this.colors;
			if (breakout)
			{
				break;
			}
			yield return null;
		}
		UnityEngine.Object.Destroy(this.meshFilter.sharedMesh);
		base.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x000A40E0 File Offset: 0x000A22E0
	private IEnumerator FadeAdditive()
	{
		Color32 black = this.black;
		for (int t = 0; t < 500; t++)
		{
			bool breakout = true;
			for (int i = 0; i < this.colors.Length; i++)
			{
				Color32 c = this.colors[i];
				black.a = c.a;
				if (c.r > 0 || c.g > 0 || c.b > 0)
				{
					breakout = false;
				}
				this.colors[i] = Color32.Lerp(c, black, Time.deltaTime * this.fadeSpeed);
			}
			this.meshFilter.sharedMesh.colors32 = this.colors;
			if (breakout)
			{
				break;
			}
			yield return null;
		}
		UnityEngine.Object.Destroy(this.meshFilter.sharedMesh);
		base.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x000A40FC File Offset: 0x000A22FC
	public void Cleanup()
	{
		if (this.meshFilter != null && this.meshFilter.sharedMesh != null)
		{
			UnityEngine.Object.Destroy(this.meshFilter.sharedMesh);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040019FF RID: 6655
	public float fadeSpeed = 10f;

	// Token: 0x04001A00 RID: 6656
	private Color32[] colors;

	// Token: 0x04001A01 RID: 6657
	private Color32 black = new Color32(0, 0, 0, 0);

	// Token: 0x04001A02 RID: 6658
	private MeshFilter meshFilter;

	// Token: 0x04001A03 RID: 6659
	private MeshRenderer meshRenderer;
}
