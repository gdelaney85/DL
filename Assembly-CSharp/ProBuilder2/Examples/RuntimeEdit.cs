using System;
using ProBuilder2.Common;
using UnityEngine;

namespace ProBuilder2.Examples
{
	// Token: 0x020003C5 RID: 965
	public class RuntimeEdit : MonoBehaviour
	{
		// Token: 0x06001F82 RID: 8066 RVA: 0x000960AC File Offset: 0x000942AC
		private void Awake()
		{
			this.SpawnCube();
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000960B4 File Offset: 0x000942B4
		private void OnGUI()
		{
			if (GUI.Button(new Rect(5f, (float)(Screen.height - 25), 80f, 20f), "Reset"))
			{
				this.currentSelection.Destroy();
				UnityEngine.Object.Destroy(this.preview.gameObject);
				this.SpawnCube();
			}
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x00096110 File Offset: 0x00094310
		private void SpawnCube()
		{
			pb_Object pb_Object = pb_ShapeGenerator.CubeGenerator(Vector3.one);
			pb_Object.gameObject.AddComponent<MeshCollider>().convex = false;
			this.currentSelection = new RuntimeEdit.pb_Selection(pb_Object, null);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x00096148 File Offset: 0x00094348
		public void LateUpdate()
		{
			if (!this.currentSelection.HasObject())
			{
				return;
			}
			if (Input.GetMouseButtonDown(1) || (Input.GetMouseButtonDown(0) && Input.GetKey(KeyCode.LeftAlt)))
			{
				this.mousePosition_initial = Input.mousePosition;
				this.dragging = true;
			}
			if (this.dragging)
			{
				Vector2 vector = this.mousePosition_initial - Input.mousePosition;
				Vector3 axis = new Vector3(vector.y, vector.x, 0f);
				this.currentSelection.pb.gameObject.transform.RotateAround(Vector3.zero, axis, this.rotateSpeed * Time.deltaTime);
				if (this.currentSelection.IsValid())
				{
					this.RefreshSelectedFacePreview();
				}
			}
			if (Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(0))
			{
				this.dragging = false;
			}
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00096244 File Offset: 0x00094444
		public void Update()
		{
			if (Input.GetMouseButtonUp(0) && !Input.GetKey(KeyCode.LeftAlt) && this.FaceCheck(Input.mousePosition) && this.currentSelection.IsValid())
			{
				if (!this.currentSelection.Equals(this.previousSelection))
				{
					this.previousSelection = new RuntimeEdit.pb_Selection(this.currentSelection.pb, this.currentSelection.face);
					this.RefreshSelectedFacePreview();
					return;
				}
				Vector3 vector = pb_Math.Normal(this.currentSelection.pb.vertices.ValuesWithIndices(this.currentSelection.face.distinctIndices));
				if (Input.GetKey(KeyCode.LeftShift))
				{
					this.currentSelection.pb.TranslateVertices(this.currentSelection.face.distinctIndices, vector.normalized * -0.5f);
				}
				else
				{
					this.currentSelection.pb.TranslateVertices(this.currentSelection.face.distinctIndices, vector.normalized * 0.5f);
				}
				this.currentSelection.pb.Refresh();
				this.RefreshSelectedFacePreview();
			}
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x00096380 File Offset: 0x00094580
		public bool FaceCheck(Vector3 pos)
		{
			Ray ray = Camera.main.ScreenPointToRay(pos);
			RaycastHit raycastHit;
			if (!Physics.Raycast(ray.origin, ray.direction, out raycastHit))
			{
				return false;
			}
			pb_Object component = raycastHit.transform.gameObject.GetComponent<pb_Object>();
			if (component == null)
			{
				return false;
			}
			Mesh msh = component.msh;
			int[] tri = new int[]
			{
				msh.triangles[raycastHit.triangleIndex * 3],
				msh.triangles[raycastHit.triangleIndex * 3 + 1],
				msh.triangles[raycastHit.triangleIndex * 3 + 2]
			};
			this.currentSelection.pb = component;
			return component.FaceWithTriangle(tri, out this.currentSelection.face);
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x00096440 File Offset: 0x00094640
		private void RefreshSelectedFacePreview()
		{
			pb_Face pb_Face = new pb_Face(this.currentSelection.face);
			pb_Face.ShiftIndicesToZero();
			Vector3[] array = this.currentSelection.pb.VerticesInWorldSpace(this.currentSelection.face.distinctIndices);
			Vector3 vector = pb_Math.Normal(array);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] += vector.normalized * 0.01f;
			}
			if (this.preview)
			{
				UnityEngine.Object.Destroy(this.preview.gameObject);
			}
			this.preview = pb_Object.CreateInstanceWithVerticesFaces(array, new pb_Face[]
			{
				pb_Face
			});
			this.preview.SetFaceMaterial(this.preview.faces, this.previewMaterial);
			this.preview.ToMesh();
			this.preview.Refresh();
		}

		// Token: 0x0400181B RID: 6171
		private RuntimeEdit.pb_Selection currentSelection;

		// Token: 0x0400181C RID: 6172
		private RuntimeEdit.pb_Selection previousSelection;

		// Token: 0x0400181D RID: 6173
		private pb_Object preview;

		// Token: 0x0400181E RID: 6174
		public Material previewMaterial;

		// Token: 0x0400181F RID: 6175
		private Vector2 mousePosition_initial = Vector2.zero;

		// Token: 0x04001820 RID: 6176
		private bool dragging;

		// Token: 0x04001821 RID: 6177
		public float rotateSpeed = 100f;

		// Token: 0x020003C6 RID: 966
		private class pb_Selection
		{
			// Token: 0x06001F89 RID: 8073 RVA: 0x00096530 File Offset: 0x00094730
			public pb_Selection(pb_Object _pb, pb_Face _face)
			{
				this.pb = _pb;
				this.face = _face;
			}

			// Token: 0x06001F8A RID: 8074 RVA: 0x00096548 File Offset: 0x00094748
			public bool HasObject()
			{
				return this.pb != null;
			}

			// Token: 0x06001F8B RID: 8075 RVA: 0x00096558 File Offset: 0x00094758
			public bool IsValid()
			{
				return this.pb != null && this.face != null;
			}

			// Token: 0x06001F8C RID: 8076 RVA: 0x00096588 File Offset: 0x00094788
			public bool Equals(RuntimeEdit.pb_Selection sel)
			{
				return sel != null && sel.IsValid() && this.pb == sel.pb && this.face == sel.face;
			}

			// Token: 0x06001F8D RID: 8077 RVA: 0x000965D0 File Offset: 0x000947D0
			public void Destroy()
			{
				if (this.pb != null)
				{
					UnityEngine.Object.Destroy(this.pb.gameObject);
				}
			}

			// Token: 0x06001F8E RID: 8078 RVA: 0x000965F4 File Offset: 0x000947F4
			public override string ToString()
			{
				return ("pb_Object: " + this.pb != null) ? (this.pb.name + "\npb_Face: " + ((this.face != null) ? this.face.ToString() : "Null")) : "Null";
			}

			// Token: 0x04001822 RID: 6178
			public pb_Object pb;

			// Token: 0x04001823 RID: 6179
			public pb_Face face;
		}
	}
}
