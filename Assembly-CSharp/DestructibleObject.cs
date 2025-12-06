using System;
using UnityEngine;

// Token: 0x02000C63 RID: 3171
public class DestructibleObject : MonoBehaviour
{
	// Token: 0x06005ED8 RID: 24280 RVA: 0x001B4AB0 File Offset: 0x001B2CB0
	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.L))
		{
			this.Explode();
		}
		if (this.destroyed)
		{
			this.lifetime -= Time.deltaTime;
			if (this.lifetime <= 0f)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else if (this.lifetime <= this.fadeTime)
			{
				for (int i = 0; i < this.pieces.Length; i++)
				{
					Color color = this.pieces[i].GetComponent<Renderer>().material.color;
					color.a = 1f - (this.fadeTime - this.lifetime) / this.fadeTime;
					this.pieces[i].GetComponent<Renderer>().material.color = color;
				}
			}
		}
	}

	// Token: 0x06005ED9 RID: 24281 RVA: 0x001B4B88 File Offset: 0x001B2D88
	public virtual void Explode()
	{
		if (this.destroyed)
		{
			return;
		}
		this.destroyed = true;
		this.lifetime = this.lifespan + this.fadeTime;
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			MonoBehaviour.print("Name");
		}
		MeshFilter meshFilter = base.GetComponentInChildren(typeof(MeshFilter)) as MeshFilter;
		Mesh mesh = meshFilter.mesh;
		this.pieces = new GameObject[mesh.triangles.Length / 3];
		Vector3 localScale = base.transform.localScale;
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		for (int i = 0; i < mesh.triangles.Length; i += 3)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.shrapnelPrefab);
			Mesh mesh2 = (gameObject.GetComponent(typeof(MeshFilter)) as MeshFilter).mesh;
			mesh2.vertices = new Vector3[]
			{
				mesh.vertices[mesh.triangles[i]],
				mesh.vertices[mesh.triangles[i + 1]],
				mesh.vertices[mesh.triangles[i + 2]],
				mesh.vertices[mesh.triangles[i]] - mesh.normals[mesh.triangles[i]] * 0.15f,
				mesh.vertices[mesh.triangles[i + 1]] - mesh.normals[mesh.triangles[i + 1]] * 0.15f,
				mesh.vertices[mesh.triangles[i + 2]] - mesh.normals[mesh.triangles[i + 2]] * 0.15f
			};
			mesh2.uv = new Vector2[]
			{
				mesh.uv[mesh.triangles[i]],
				mesh.uv[mesh.triangles[i + 1]],
				mesh.uv[mesh.triangles[i + 2]],
				mesh.uv[mesh.triangles[i]],
				mesh.uv[mesh.triangles[i + 1]],
				mesh.uv[mesh.triangles[i + 2]]
			};
			mesh2.triangles = new int[]
			{
				0,
				2,
				3,
				2,
				5,
				3,
				0,
				3,
				1,
				1,
				3,
				4,
				1,
				4,
				2,
				2,
				4,
				5,
				2,
				0,
				1,
				5,
				4,
				3
			};
			mesh2.RecalculateNormals();
			(gameObject.GetComponent<Collider>() as MeshCollider).sharedMesh = mesh2;
			gameObject.transform.parent = meshFilter.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			this.pieces[i / 3] = gameObject;
		}
		mesh.triangles = new int[0];
		mesh.vertices = new Vector3[0];
		mesh.uv = new Vector2[0];
		mesh.normals = new Vector3[0];
		base.transform.localScale = localScale;
		UnityEngine.Object.Destroy(base.GetComponent<Collider>());
	}

	// Token: 0x06005EDA RID: 24282 RVA: 0x001B4FE8 File Offset: 0x001B31E8
	public GameObject[] GetPieces()
	{
		return this.pieces;
	}

	// Token: 0x04004F8B RID: 20363
	public GameObject shrapnelPrefab;

	// Token: 0x04004F8C RID: 20364
	public float lifespan = 10f;

	// Token: 0x04004F8D RID: 20365
	public float fadeTime = 0.5f;

	// Token: 0x04004F8E RID: 20366
	protected bool destroyed;

	// Token: 0x04004F8F RID: 20367
	protected float lifetime;

	// Token: 0x04004F90 RID: 20368
	protected GameObject[] pieces;
}
