using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x0200027D RID: 637
public class MeshBatcher : MonoBehaviour
{
	// Token: 0x14000006 RID: 6
	// (add) Token: 0x060014CB RID: 5323 RVA: 0x0004B1A4 File Offset: 0x000493A4
	// (remove) Token: 0x060014CC RID: 5324 RVA: 0x0004B1C0 File Offset: 0x000493C0
	public event MeshBatcher.BatchStatusChangedDelegate BatchStatusChangedEvent;

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x060014CD RID: 5325 RVA: 0x0004B1DC File Offset: 0x000493DC
	// (set) Token: 0x060014CE RID: 5326 RVA: 0x0004B1E4 File Offset: 0x000493E4
	public MeshBatcher.Status BatchStatus
	{
		get
		{
			return this._status;
		}
		set
		{
			if (value != this._status)
			{
				this._status = value;
				this.OnBatchStatusChanged(value);
			}
		}
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x0004B200 File Offset: 0x00049400
	private void LogWarning(object message, UnityEngine.Object context = null)
	{
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x0004B204 File Offset: 0x00049404
	private void OnBatchStatusChanged(MeshBatcher.Status status)
	{
		if (status != MeshBatcher.Status.Running)
		{
			GC.Collect();
		}
		if (this.BatchStatusChangedEvent != null)
		{
			this.BatchStatusChangedEvent(status);
		}
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x0004B22C File Offset: 0x0004942C
	private IEnumerator BatchCoroutine()
	{
		for (int i = 0; i < this.skippedFramesBeforeBatching; i++)
		{
			yield return null;
		}
		int[] lightmapIndices = this.GetLightmapIndices();
		foreach (int lightmapIndex in lightmapIndices)
		{
			if (lightmapIndex >= -1 && lightmapIndex <= 255)
			{
				MeshFilter[] meshFilters = base.GetComponentsInChildren<MeshFilter>();
				meshFilters = this.RemoveDisabledRenderersAndNoneLightmap(meshFilters, lightmapIndex);
				if (meshFilters.Length != 0)
				{
					List<MeshFilter> meshFiltersList = new List<MeshFilter>();
					meshFiltersList.AddRange(meshFilters);
					List<List<MeshFilter>> meshFiltersListRanges = new List<List<MeshFilter>>();
					int accumVerts = 0;
					int totalAccumVerts = 0;
					int lastIdx = 0;
					for (int j = 0; j < meshFilters.Length; j++)
					{
						bool lastMeshFilter = j + 1 == meshFilters.Length;
						MeshFilter mf = meshFilters[j];
						accumVerts += mf.sharedMesh.vertexCount;
						totalAccumVerts += mf.sharedMesh.vertexCount;
						if (accumVerts > this.maxVertexsPerCombinedMesh || lastMeshFilter)
						{
							int count = (!lastMeshFilter) ? (j - lastIdx) : (j + 1 - lastIdx);
							List<MeshFilter> mfl = meshFiltersList.GetRange(lastIdx, count);
							meshFiltersListRanges.Add(mfl);
							lastIdx = j;
							accumVerts = 0;
						}
					}
					foreach (List<MeshFilter> mfl2 in meshFiltersListRanges)
					{
						List<MeshRenderer> meshRenderersList = new List<MeshRenderer>();
						foreach (MeshFilter mf2 in mfl2)
						{
							MeshRenderer mr = mf2.GetComponent<MeshRenderer>();
							meshRenderersList.Add(mr);
						}
						MeshRenderer[] meshRenderers = meshRenderersList.ToArray();
						List<Material> materials = this.UniqueMaterialsForRenderers(meshRenderers);
						List<MeshBatcher.MeshStrip> strips = new List<MeshBatcher.MeshStrip>();
						for (int k = 0; k < materials.Count; k++)
						{
							strips.Add(new MeshBatcher.MeshStrip());
						}
						this.BatchLightmapIndexRange(lightmapIndex, mfl2.ToArray(), materials, strips);
						yield return null;
					}
					foreach (List<MeshFilter> mfl3 in meshFiltersListRanges)
					{
						mfl3.Clear();
					}
					meshFiltersListRanges.Clear();
				}
			}
		}
		if (this.batchedReferences.Count > 0)
		{
			this.BatchStatus = MeshBatcher.Status.Batched;
		}
		else
		{
			this.BatchStatus = MeshBatcher.Status.None;
		}
		yield return null;
		yield break;
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x0004B248 File Offset: 0x00049448
	private void BatchLightmapIndexRange(int lightmapIndex, MeshFilter[] meshFilters, List<Material> materials, List<MeshBatcher.MeshStrip> strips)
	{
		if (meshFilters.Length == 0)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector2> list3 = new List<Vector2>();
		List<Vector2> list4 = new List<Vector2>();
		List<Color> list5 = new List<Color>();
		List<GameObject> list6 = new List<GameObject>();
		foreach (MeshBatcher.MeshStrip meshStrip in strips)
		{
			meshStrip.strip.Clear();
		}
		foreach (MeshFilter meshFilter in meshFilters)
		{
			int count = list.Count;
			Vector3[] vertices = meshFilter.sharedMesh.vertices;
			Vector3[] array = new Vector3[vertices.Length];
			for (int j = 0; j < vertices.Length; j++)
			{
				array[j] = base.transform.InverseTransformPoint(meshFilter.transform.TransformPoint(vertices[j]));
			}
			list.AddRange(array);
			list2.AddRange(meshFilter.sharedMesh.normals);
			list3.AddRange(meshFilter.sharedMesh.uv);
			if (lightmapIndex >= 0 && lightmapIndex < 255)
			{
				Vector2[] uv = meshFilter.sharedMesh.uv2;
				Vector4 lightmapScaleOffset = meshFilter.GetComponent<Renderer>().lightmapScaleOffset;
				Vector2 vector = new Vector2(lightmapScaleOffset.x, lightmapScaleOffset.y);
				Vector2 a = new Vector2(lightmapScaleOffset.z, lightmapScaleOffset.w);
				for (int k = 0; k < uv.Length; k++)
				{
					uv[k] = a + new Vector2(vector.x * uv[k].x, vector.y * uv[k].y);
				}
				list4.AddRange(uv);
			}
			if (meshFilter.sharedMesh.colors.Length == 0)
			{
				Color[] array2 = new Color[meshFilter.sharedMesh.vertexCount];
				for (int l = 0; l < meshFilter.sharedMesh.vertexCount; l++)
				{
					array2[l] = Color.white;
				}
				list5.AddRange(array2);
			}
			else
			{
				list5.AddRange(meshFilter.sharedMesh.colors);
			}
			list6.Add(meshFilter.gameObject);
			int num = 0;
			while (num < meshFilter.sharedMesh.subMeshCount && num < meshFilter.GetComponent<Renderer>().sharedMaterials.Length)
			{
				int[] array3 = meshFilter.sharedMesh.GetTriangles(num);
				if (this.MeshIsFlipped(meshFilter))
				{
					array3 = this.ReverseTriangleWinding(array3);
				}
				for (int m = 0; m < array3.Length; m++)
				{
					array3[m] += count;
				}
				int index = materials.IndexOf(meshFilter.GetComponent<Renderer>().sharedMaterials[num]);
				strips[index].strip.AddRange(array3);
				num++;
			}
		}
		this.MakeMeshChild(string.Concat(new object[]
		{
			"MeshLightmapIndex_",
			lightmapIndex,
			"_",
			list.Count
		}), list.ToArray(), list2.ToArray(), list3.ToArray(), list4.ToArray(), list5.ToArray(), list6, strips.ToArray(), materials.ToArray(), lightmapIndex);
		foreach (MeshFilter meshFilter2 in meshFilters)
		{
			if (this.DestroyOriginalMesh)
			{
				UnityEngine.Object.DestroyImmediate(meshFilter2.GetComponent<Renderer>());
				UnityEngine.Object.DestroyImmediate(meshFilter2);
			}
			else
			{
				meshFilter2.GetComponent<Renderer>().enabled = false;
			}
		}
		list.Clear();
		list2.Clear();
		list3.Clear();
		list4.Clear();
		list5.Clear();
		foreach (MeshBatcher.MeshStrip meshStrip2 in strips)
		{
			meshStrip2.strip.Clear();
		}
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x0004B6C8 File Offset: 0x000498C8
	private void MakeMeshChild(string name, Vector3[] verts, Vector3[] norms, Vector2[] uv0s, Vector2[] uv1s, Color[] cols, IList<GameObject> gos, MeshBatcher.MeshStrip[] subMeshes, Material[] materials, int lightmapIndex)
	{
		Mesh mesh = new Mesh();
		mesh.name = name;
		if (norms.Length < verts.Length && ServiceLocator.IsValid && ServiceLocator.Instance.Breadcrumbs != null)
		{
			ServiceLocator.Instance.Breadcrumbs.Log(string.Format("Number of Normals smaller then the number of Vertices : {0} - {1}", norms.Length, verts.Length));
		}
		mesh.vertices = verts;
		mesh.normals = norms;
		mesh.uv = uv0s;
		if (uv1s.Length == verts.Length)
		{
			mesh.uv2 = uv1s;
		}
		mesh.colors = cols;
		mesh.subMeshCount = materials.Length;
		for (int i = 0; i < subMeshes.Length; i++)
		{
			mesh.SetTriangles(subMeshes[i].strip.ToArray(), i);
		}
		GameObject gameObject = new GameObject(name);
		Transform transform = gameObject.transform;
		transform.parent = base.transform;
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		transform.localRotation = Quaternion.identity;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		meshFilter.sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterials = materials;
		meshRenderer.lightmapIndex = lightmapIndex;
		if (this.DebugColors)
		{
			meshRenderer.material.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
		}
		gameObject.layer = this.Layer.LayerIndex;
		this.batchedReferences.Add(gameObject, gos);
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x0004B844 File Offset: 0x00049A44
	private int[] ReverseTriangleWinding(int[] triangleStrip)
	{
		int[] array = new int[triangleStrip.Length];
		for (int i = 0; i < triangleStrip.Length; i += 3)
		{
			array[i] = triangleStrip[i];
			array[i + 1] = triangleStrip[i + 2];
			array[i + 2] = triangleStrip[i + 1];
		}
		return array;
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x0004B88C File Offset: 0x00049A8C
	private bool MeshIsFlipped(MeshFilter m)
	{
		Vector3 lossyScale = m.transform.lossyScale;
		return lossyScale.x * lossyScale.y * lossyScale.z < 0f;
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x0004B8C4 File Offset: 0x00049AC4
	private MeshFilter[] RemoveDisabledRenderersAndNoneLightmap(MeshFilter[] mfs, int removeMeshesWithLightmapIndexesThatDontMatchThisValue)
	{
		List<MeshFilter> list = new List<MeshFilter>();
		list.AddRange(mfs);
		List<MeshFilter> list2 = new List<MeshFilter>();
		list2.AddRange(mfs);
		for (int i = 0; i < mfs.Length; i++)
		{
			MeshFilter meshFilter = list2[i];
			if (!this.isMeshBatchReady(meshFilter) || !meshFilter.GetComponent<Renderer>().enabled || meshFilter.GetComponent<Renderer>().lightmapIndex != removeMeshesWithLightmapIndexesThatDontMatchThisValue || meshFilter.sharedMesh.vertexCount > this.maxVertexsPerCombinedMesh || this.isAlreadyBatched(meshFilter.gameObject))
			{
				list.Remove(list2[i]);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x0004B970 File Offset: 0x00049B70
	private List<Material> UniqueMaterialsForRenderers(MeshRenderer[] meshRenderers)
	{
		HashSet<Material> hashSet = new HashSet<Material>();
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			foreach (Material material in meshRenderer.sharedMaterials)
			{
				if (material && !hashSet.Contains(material))
				{
					hashSet.Add(material);
				}
			}
		}
		return new List<Material>(hashSet);
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x0004B9F4 File Offset: 0x00049BF4
	private int[] GetLightmapIndices()
	{
		MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (!hashSet.Contains(meshRenderer.lightmapIndex))
			{
				hashSet.Add(meshRenderer.lightmapIndex);
			}
		}
		int[] array2 = new int[hashSet.Count];
		hashSet.CopyTo(array2);
		return array2;
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x0004BA68 File Offset: 0x00049C68
	private void Start()
	{
		this.OnBatchStatusChanged(MeshBatcher.Status.None);
		if (this.BatchOnStart)
		{
			this.Batch();
		}
		base.StartCoroutine(this.LaunchBatch());
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x0004BA9C File Offset: 0x00049C9C
	private IEnumerator LaunchBatch()
	{
		for (;;)
		{
			if (this.BatchAutoUpdate)
			{
				this.Batch();
				yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x0004BAB8 File Offset: 0x00049CB8
	public void Batch()
	{
		if (this._status == MeshBatcher.Status.Running)
		{
			return;
		}
		this.BatchStatus = MeshBatcher.Status.Running;
		this._coroutine = this.BatchCoroutine();
		base.StartCoroutine(this._coroutine);
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x0004BAE8 File Offset: 0x00049CE8
	public void Unbatch()
	{
		if (this._status == MeshBatcher.Status.Running || this.DestroyOriginalMesh)
		{
			return;
		}
		if (this._coroutine != null)
		{
			base.StopCoroutine(this._coroutine);
			this._coroutine = null;
		}
		foreach (KeyValuePair<GameObject, IList<GameObject>> keyValuePair in this.batchedReferences)
		{
			this.UnbatchByKey(keyValuePair.Key);
		}
		this.batchedReferences.Clear();
		this.BatchStatus = MeshBatcher.Status.None;
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x0004BB9C File Offset: 0x00049D9C
	private void UnbatchByKey(GameObject batchedObject)
	{
		IList<GameObject> list;
		if (!this.batchedReferences.TryGetValue(batchedObject, out list))
		{
			return;
		}
		foreach (GameObject gameObject in list)
		{
			MeshFilter component = gameObject.GetComponent<MeshFilter>();
			component.GetComponent<Renderer>().enabled = true;
		}
		list.Clear();
		MeshFilter component2 = batchedObject.GetComponent<MeshFilter>();
		UnityEngine.Object.DestroyImmediate(component2.sharedMesh);
		UnityEngine.Object.DestroyImmediate(component2.GetComponent<Renderer>().material);
		UnityEngine.Object.DestroyImmediate(batchedObject);
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x0004BC4C File Offset: 0x00049E4C
	private GameObject GetBatchedObject(GameObject originalObject)
	{
		foreach (KeyValuePair<GameObject, IList<GameObject>> keyValuePair in this.batchedReferences)
		{
			IList<GameObject> value = keyValuePair.Value;
			foreach (GameObject y in value)
			{
				if (originalObject == y)
				{
					return keyValuePair.Key;
				}
			}
		}
		return null;
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x0004BD1C File Offset: 0x00049F1C
	public void UnbatchObject(GameObject originalObject)
	{
		if (this._status == MeshBatcher.Status.Running || this.DestroyOriginalMesh)
		{
			return;
		}
		GameObject batchedObject = this.GetBatchedObject(originalObject);
		if (batchedObject == null)
		{
			return;
		}
		this.UnbatchByKey(batchedObject);
		this.batchedReferences.Remove(batchedObject);
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x0004BD6C File Offset: 0x00049F6C
	private bool isMeshBatchReady(MeshFilter mf)
	{
		if (!mf)
		{
			this.LogWarning("Doesn't exist meshFilter", null);
			return false;
		}
		if (!mf.sharedMesh)
		{
			this.LogWarning("Doesn't exist SharedMesh in gameObject with name " + mf.gameObject.name, mf.gameObject);
			return false;
		}
		if (!mf.GetComponent<Renderer>())
		{
			this.LogWarning("Doesn't exist Renderer component in gameObject with name " + mf.gameObject.name, mf.gameObject);
			return false;
		}
		if (mf.GetComponent<Renderer>().isPartOfStaticBatch)
		{
			this.LogWarning("Disable Static Batching for object: " + mf.gameObject.name, mf.gameObject);
			return false;
		}
		if (mf.sharedMesh.uv2.Length == 0 && mf.GetComponent<Renderer>().lightmapIndex >= 0 && mf.GetComponent<Renderer>().lightmapIndex < 255)
		{
			this.LogWarning(string.Concat(new object[]
			{
				"Mesh '",
				mf.name,
				"' - uv1 size: ",
				mf.sharedMesh.uv2.Length,
				" needs LightMap UV to be generated."
			}), mf.gameObject);
			return false;
		}
		if (mf.gameObject.layer > 0)
		{
			this.LogWarning(string.Concat(new object[]
			{
				"Can not batch object with non default layer. Object: '",
				mf.gameObject.name,
				"' - Layer: ",
				mf.gameObject.layer,
				"."
			}), mf.gameObject);
			return false;
		}
		return true;
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x0004BF18 File Offset: 0x0004A118
	private bool isAlreadyBatched(GameObject go)
	{
		return this.batchedReferences.ContainsKey(go);
	}

	// Token: 0x04000E80 RID: 3712
	public bool BatchOnStart = true;

	// Token: 0x04000E81 RID: 3713
	public bool DebugColors;

	// Token: 0x04000E82 RID: 3714
	public bool DebugLogWarnings = true;

	// Token: 0x04000E83 RID: 3715
	public bool BatchAutoUpdate;

	// Token: 0x04000E84 RID: 3716
	public bool DestroyOriginalMesh = true;

	// Token: 0x04000E85 RID: 3717
	public UnityLayer Layer;

	// Token: 0x04000E86 RID: 3718
	private MeshBatcher.Status _status;

	// Token: 0x04000E87 RID: 3719
	[Range(0f, 65000f)]
	public int maxVertexsPerCombinedMesh = 65000;

	// Token: 0x04000E88 RID: 3720
	private IEnumerator _coroutine;

	// Token: 0x04000E89 RID: 3721
	private Dictionary<GameObject, IList<GameObject>> batchedReferences = new Dictionary<GameObject, IList<GameObject>>();

	// Token: 0x04000E8A RID: 3722
	private int skippedFramesBeforeBatching = 5;

	// Token: 0x0200027E RID: 638
	private class MeshStrip
	{
		// Token: 0x04000E8C RID: 3724
		public List<int> strip = new List<int>();
	}

	// Token: 0x0200027F RID: 639
	public enum Status
	{
		// Token: 0x04000E8E RID: 3726
		None,
		// Token: 0x04000E8F RID: 3727
		Running,
		// Token: 0x04000E90 RID: 3728
		Batched
	}

	// Token: 0x02000E25 RID: 3621
	// (Invoke) Token: 0x06006E52 RID: 28242
	public delegate void BatchStatusChangedDelegate(MeshBatcher.Status status);
}
