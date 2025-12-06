using System;
using System.Collections.Generic;
using System.Globalization;
using Spine;
using UnityEngine;

// Token: 0x02000413 RID: 1043
[RequireComponent(typeof(SkeletonRenderer))]
public class SkeletonGhost : MonoBehaviour
{
	// Token: 0x060022C6 RID: 8902 RVA: 0x000A3AE0 File Offset: 0x000A1CE0
	private void Start()
	{
		if (this.ghostShader == null)
		{
			this.ghostShader = Shader.Find("Spine/SkeletonGhost");
		}
		this.skeletonRenderer = base.GetComponent<SkeletonRenderer>();
		this.meshFilter = base.GetComponent<MeshFilter>();
		this.meshRenderer = base.GetComponent<MeshRenderer>();
		this.nextSpawnTime = Time.time + this.spawnRate;
		this.pool = new SkeletonGhostRenderer[this.maximumGhosts];
		for (int i = 0; i < this.maximumGhosts; i++)
		{
			GameObject gameObject = new GameObject(base.gameObject.name + " Ghost", new Type[]
			{
				typeof(SkeletonGhostRenderer)
			});
			this.pool[i] = gameObject.GetComponent<SkeletonGhostRenderer>();
			gameObject.SetActive(false);
			gameObject.hideFlags = HideFlags.HideInHierarchy;
		}
		if (this.skeletonRenderer is SkeletonAnimation)
		{
			((SkeletonAnimation)this.skeletonRenderer).state.Event += this.OnEvent;
		}
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x000A3BE8 File Offset: 0x000A1DE8
	private void OnEvent(Spine.AnimationState state, int trackIndex, Spine.Event e)
	{
		if (e.Data.Name == "Ghosting")
		{
			this.ghostingEnabled = (e.Int > 0);
			if (e.Float > 0f)
			{
				this.spawnRate = e.Float;
			}
			if (e.String != null)
			{
				this.color = SkeletonGhost.HexToColor(e.String);
			}
		}
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x000A3C58 File Offset: 0x000A1E58
	private void Ghosting(float val)
	{
		this.ghostingEnabled = (val > 0f);
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x000A3C68 File Offset: 0x000A1E68
	private void Update()
	{
		if (!this.ghostingEnabled)
		{
			return;
		}
		if (Time.time >= this.nextSpawnTime)
		{
			GameObject gameObject = this.pool[this.poolIndex].gameObject;
			Material[] sharedMaterials = this.meshRenderer.sharedMaterials;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				Material material = sharedMaterials[i];
				Material material2;
				if (!this.materialTable.ContainsKey(material))
				{
					material2 = new Material(material);
					material2.shader = this.ghostShader;
					material2.color = Color.white;
					if (material2.HasProperty("_TextureFade"))
					{
						material2.SetFloat("_TextureFade", this.textureFade);
					}
					this.materialTable.Add(material, material2);
				}
				else
				{
					material2 = this.materialTable[material];
				}
				sharedMaterials[i] = material2;
			}
			Transform transform = gameObject.transform;
			transform.parent = base.transform;
			this.pool[this.poolIndex].Initialize(this.meshFilter.sharedMesh, sharedMaterials, this.color, this.additive, this.fadeSpeed, this.meshRenderer.sortingLayerID, (!this.sortWithDistanceOnly) ? (this.meshRenderer.sortingOrder - 1) : this.meshRenderer.sortingOrder);
			transform.localPosition = new Vector3(0f, 0f, this.zOffset);
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			transform.parent = null;
			this.poolIndex++;
			if (this.poolIndex == this.pool.Length)
			{
				this.poolIndex = 0;
			}
			this.nextSpawnTime = Time.time + this.spawnRate;
		}
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x000A3E34 File Offset: 0x000A2034
	private void OnDestroy()
	{
		for (int i = 0; i < this.maximumGhosts; i++)
		{
			if (this.pool[i] != null)
			{
				this.pool[i].Cleanup();
			}
		}
		foreach (Material obj in this.materialTable.Values)
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x000A3ED8 File Offset: 0x000A20D8
	private static Color32 HexToColor(string hex)
	{
		if (hex.Length < 6)
		{
			return Color.magenta;
		}
		hex = hex.Replace("#", string.Empty);
		byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
		byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
		byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
		byte a = byte.MaxValue;
		if (hex.Length == 8)
		{
			a = byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);
		}
		return new Color32(r, g, b, a);
	}

	// Token: 0x040019EE RID: 6638
	public bool ghostingEnabled = true;

	// Token: 0x040019EF RID: 6639
	public float spawnRate = 0.05f;

	// Token: 0x040019F0 RID: 6640
	public Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);

	// Token: 0x040019F1 RID: 6641
	[Tooltip("Remember to set color alpha to 0 if Additive is true")]
	public bool additive = true;

	// Token: 0x040019F2 RID: 6642
	public int maximumGhosts = 10;

	// Token: 0x040019F3 RID: 6643
	public float fadeSpeed = 10f;

	// Token: 0x040019F4 RID: 6644
	public Shader ghostShader;

	// Token: 0x040019F5 RID: 6645
	[Range(0f, 1f)]
	[Tooltip("0 is Color and Alpha, 1 is Alpha only.")]
	public float textureFade = 1f;

	// Token: 0x040019F6 RID: 6646
	[Header("Sorting")]
	public bool sortWithDistanceOnly;

	// Token: 0x040019F7 RID: 6647
	public float zOffset;

	// Token: 0x040019F8 RID: 6648
	private float nextSpawnTime;

	// Token: 0x040019F9 RID: 6649
	private SkeletonGhostRenderer[] pool;

	// Token: 0x040019FA RID: 6650
	private int poolIndex;

	// Token: 0x040019FB RID: 6651
	private SkeletonRenderer skeletonRenderer;

	// Token: 0x040019FC RID: 6652
	private MeshRenderer meshRenderer;

	// Token: 0x040019FD RID: 6653
	private MeshFilter meshFilter;

	// Token: 0x040019FE RID: 6654
	private Dictionary<Material, Material> materialTable = new Dictionary<Material, Material>();
}
