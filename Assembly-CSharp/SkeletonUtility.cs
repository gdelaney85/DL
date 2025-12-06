using System;
using System.Collections.Generic;
using Spine;
using UnityEngine;

// Token: 0x02000422 RID: 1058
[ExecuteInEditMode]
[RequireComponent(typeof(ISkeletonAnimation))]
public class SkeletonUtility : MonoBehaviour
{
	// Token: 0x1400001E RID: 30
	// (add) Token: 0x06002349 RID: 9033 RVA: 0x000A8C24 File Offset: 0x000A6E24
	// (remove) Token: 0x0600234A RID: 9034 RVA: 0x000A8C40 File Offset: 0x000A6E40
	public event SkeletonUtility.SkeletonUtilityDelegate OnReset;

	// Token: 0x0600234B RID: 9035 RVA: 0x000A8C5C File Offset: 0x000A6E5C
	public static T GetInParent<T>(Transform origin) where T : Component
	{
		return origin.GetComponentInParent<T>();
	}

	// Token: 0x0600234C RID: 9036 RVA: 0x000A8C64 File Offset: 0x000A6E64
	public static PolygonCollider2D AddBoundingBox(Skeleton skeleton, string skinName, string slotName, string attachmentName, Transform parent, bool isTrigger = true)
	{
		if (skinName == string.Empty)
		{
			skinName = skeleton.Data.DefaultSkin.Name;
		}
		Skin skin = skeleton.Data.FindSkin(skinName);
		if (skin == null)
		{
			Debug.LogError("Skin " + skinName + " not found!");
			return null;
		}
		Attachment attachment = skin.GetAttachment(skeleton.FindSlotIndex(slotName), attachmentName);
		if (attachment is BoundingBoxAttachment)
		{
			PolygonCollider2D polygonCollider2D = new GameObject("[BoundingBox]" + attachmentName)
			{
				transform = 
				{
					parent = parent,
					localPosition = Vector3.zero,
					localRotation = Quaternion.identity,
					localScale = Vector3.one
				}
			}.AddComponent<PolygonCollider2D>();
			polygonCollider2D.isTrigger = isTrigger;
			BoundingBoxAttachment boundingBoxAttachment = (BoundingBoxAttachment)attachment;
			float[] vertices = boundingBoxAttachment.Vertices;
			int num = vertices.Length;
			int num2 = num / 2;
			Vector2[] array = new Vector2[num2];
			int num3 = 0;
			int i = 0;
			while (i < num)
			{
				array[num3].x = vertices[i];
				array[num3].y = vertices[i + 1];
				i += 2;
				num3++;
			}
			polygonCollider2D.SetPath(0, array);
			return polygonCollider2D;
		}
		return null;
	}

	// Token: 0x0600234D RID: 9037 RVA: 0x000A8DB0 File Offset: 0x000A6FB0
	public static PolygonCollider2D AddBoundingBoxAsComponent(BoundingBoxAttachment boundingBox, GameObject gameObject, bool isTrigger = true)
	{
		if (boundingBox == null)
		{
			return null;
		}
		PolygonCollider2D polygonCollider2D = gameObject.AddComponent<PolygonCollider2D>();
		polygonCollider2D.isTrigger = isTrigger;
		float[] vertices = boundingBox.Vertices;
		int num = vertices.Length;
		int num2 = num / 2;
		Vector2[] array = new Vector2[num2];
		int num3 = 0;
		int i = 0;
		while (i < num)
		{
			array[num3].x = vertices[i];
			array[num3].y = vertices[i + 1];
			i += 2;
			num3++;
		}
		polygonCollider2D.SetPath(0, array);
		return polygonCollider2D;
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x000A8E3C File Offset: 0x000A703C
	public static Bounds GetBoundingBoxBounds(BoundingBoxAttachment boundingBox, float depth = 0f)
	{
		float[] vertices = boundingBox.Vertices;
		int num = vertices.Length;
		Bounds result = default(Bounds);
		result.center = new Vector3(vertices[0], vertices[1], 0f);
		for (int i = 2; i < num; i += 2)
		{
			result.Encapsulate(new Vector3(vertices[i], vertices[i + 1], 0f));
		}
		Vector3 size = result.size;
		size.z = depth;
		result.size = size;
		return result;
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x000A8EBC File Offset: 0x000A70BC
	private void Update()
	{
		if (this.boneRoot != null && this.skeletonRenderer.skeleton != null)
		{
			Vector3 one = Vector3.one;
			if (this.skeletonRenderer.skeleton.FlipX)
			{
				one.x = -1f;
			}
			if (this.skeletonRenderer.skeleton.FlipY)
			{
				one.y = -1f;
			}
			this.boneRoot.localScale = one;
		}
	}

	// Token: 0x06002350 RID: 9040 RVA: 0x000A8F40 File Offset: 0x000A7140
	private void OnEnable()
	{
		if (this.skeletonRenderer == null)
		{
			this.skeletonRenderer = base.GetComponent<SkeletonRenderer>();
		}
		if (this.skeletonAnimation == null)
		{
			this.skeletonAnimation = base.GetComponent<SkeletonAnimation>();
			if (this.skeletonAnimation == null)
			{
				this.skeletonAnimation = base.GetComponent<SkeletonAnimator>();
			}
		}
		SkeletonRenderer skeletonRenderer = this.skeletonRenderer;
		skeletonRenderer.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Remove(skeletonRenderer.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRendererReset));
		SkeletonRenderer skeletonRenderer2 = this.skeletonRenderer;
		skeletonRenderer2.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Combine(skeletonRenderer2.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRendererReset));
		if (this.skeletonAnimation != null)
		{
			this.skeletonAnimation.UpdateLocal -= this.UpdateLocal;
			this.skeletonAnimation.UpdateLocal += this.UpdateLocal;
		}
		this.CollectBones();
	}

	// Token: 0x06002351 RID: 9041 RVA: 0x000A9028 File Offset: 0x000A7228
	private void Start()
	{
	}

	// Token: 0x06002352 RID: 9042 RVA: 0x000A902C File Offset: 0x000A722C
	private void OnDisable()
	{
		SkeletonRenderer skeletonRenderer = this.skeletonRenderer;
		skeletonRenderer.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Remove(skeletonRenderer.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRendererReset));
		if (this.skeletonAnimation != null)
		{
			this.skeletonAnimation.UpdateLocal -= this.UpdateLocal;
			this.skeletonAnimation.UpdateWorld -= this.UpdateWorld;
			this.skeletonAnimation.UpdateComplete -= this.UpdateComplete;
		}
	}

	// Token: 0x06002353 RID: 9043 RVA: 0x000A90B0 File Offset: 0x000A72B0
	private void HandleRendererReset(SkeletonRenderer r)
	{
		if (this.OnReset != null)
		{
			this.OnReset();
		}
		this.CollectBones();
	}

	// Token: 0x06002354 RID: 9044 RVA: 0x000A90D0 File Offset: 0x000A72D0
	public void RegisterBone(SkeletonUtilityBone bone)
	{
		if (this.utilityBones.Contains(bone))
		{
			return;
		}
		this.utilityBones.Add(bone);
		this.needToReprocessBones = true;
	}

	// Token: 0x06002355 RID: 9045 RVA: 0x000A90F8 File Offset: 0x000A72F8
	public void UnregisterBone(SkeletonUtilityBone bone)
	{
		this.utilityBones.Remove(bone);
	}

	// Token: 0x06002356 RID: 9046 RVA: 0x000A9108 File Offset: 0x000A7308
	public void RegisterConstraint(SkeletonUtilityConstraint constraint)
	{
		if (this.utilityConstraints.Contains(constraint))
		{
			return;
		}
		this.utilityConstraints.Add(constraint);
		this.needToReprocessBones = true;
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x000A9130 File Offset: 0x000A7330
	public void UnregisterConstraint(SkeletonUtilityConstraint constraint)
	{
		this.utilityConstraints.Remove(constraint);
	}

	// Token: 0x06002358 RID: 9048 RVA: 0x000A9140 File Offset: 0x000A7340
	public void CollectBones()
	{
		if (this.skeletonRenderer.skeleton == null)
		{
			return;
		}
		if (this.boneRoot != null)
		{
			List<string> list = new List<string>();
			ExposedList<IkConstraint> ikConstraints = this.skeletonRenderer.skeleton.IkConstraints;
			int i = 0;
			int count = ikConstraints.Count;
			while (i < count)
			{
				list.Add(ikConstraints.Items[i].Target.Data.Name);
				i++;
			}
			foreach (SkeletonUtilityBone skeletonUtilityBone in this.utilityBones)
			{
				if (skeletonUtilityBone.bone == null)
				{
					return;
				}
				if (skeletonUtilityBone.mode == SkeletonUtilityBone.Mode.Override)
				{
					this.hasTransformBones = true;
				}
				if (list.Contains(skeletonUtilityBone.bone.Data.Name))
				{
					this.hasUtilityConstraints = true;
				}
			}
			if (this.utilityConstraints.Count > 0)
			{
				this.hasUtilityConstraints = true;
			}
			if (this.skeletonAnimation != null)
			{
				this.skeletonAnimation.UpdateWorld -= this.UpdateWorld;
				this.skeletonAnimation.UpdateComplete -= this.UpdateComplete;
				if (this.hasTransformBones || this.hasUtilityConstraints)
				{
					this.skeletonAnimation.UpdateWorld += this.UpdateWorld;
				}
				if (this.hasUtilityConstraints)
				{
					this.skeletonAnimation.UpdateComplete += this.UpdateComplete;
				}
			}
			this.needToReprocessBones = false;
		}
		else
		{
			this.utilityBones.Clear();
			this.utilityConstraints.Clear();
		}
	}

	// Token: 0x06002359 RID: 9049 RVA: 0x000A931C File Offset: 0x000A751C
	private void UpdateLocal(SkeletonRenderer anim)
	{
		if (this.needToReprocessBones)
		{
			this.CollectBones();
		}
		if (this.utilityBones == null)
		{
			return;
		}
		foreach (SkeletonUtilityBone skeletonUtilityBone in this.utilityBones)
		{
			skeletonUtilityBone.transformLerpComplete = false;
		}
		this.UpdateAllBones();
	}

	// Token: 0x0600235A RID: 9050 RVA: 0x000A93A8 File Offset: 0x000A75A8
	private void UpdateWorld(SkeletonRenderer anim)
	{
		this.UpdateAllBones();
		foreach (SkeletonUtilityConstraint skeletonUtilityConstraint in this.utilityConstraints)
		{
			skeletonUtilityConstraint.DoUpdate();
		}
	}

	// Token: 0x0600235B RID: 9051 RVA: 0x000A9414 File Offset: 0x000A7614
	private void UpdateComplete(SkeletonRenderer anim)
	{
		this.UpdateAllBones();
	}

	// Token: 0x0600235C RID: 9052 RVA: 0x000A941C File Offset: 0x000A761C
	private void UpdateAllBones()
	{
		if (this.boneRoot == null)
		{
			this.CollectBones();
		}
		if (this.utilityBones == null)
		{
			return;
		}
		foreach (SkeletonUtilityBone skeletonUtilityBone in this.utilityBones)
		{
			skeletonUtilityBone.DoUpdate();
		}
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x000A94A4 File Offset: 0x000A76A4
	public Transform GetBoneRoot()
	{
		if (this.boneRoot != null)
		{
			return this.boneRoot;
		}
		this.boneRoot = new GameObject("SkeletonUtility-Root").transform;
		this.boneRoot.parent = base.transform;
		this.boneRoot.localPosition = Vector3.zero;
		this.boneRoot.localRotation = Quaternion.identity;
		this.boneRoot.localScale = Vector3.one;
		return this.boneRoot;
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x000A9528 File Offset: 0x000A7728
	public GameObject SpawnRoot(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		this.GetBoneRoot();
		Skeleton skeleton = this.skeletonRenderer.skeleton;
		GameObject result = this.SpawnBone(skeleton.RootBone, this.boneRoot, mode, pos, rot, sca);
		this.CollectBones();
		return result;
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x000A9568 File Offset: 0x000A7768
	public GameObject SpawnHierarchy(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		this.GetBoneRoot();
		Skeleton skeleton = this.skeletonRenderer.skeleton;
		GameObject result = this.SpawnBoneRecursively(skeleton.RootBone, this.boneRoot, mode, pos, rot, sca);
		this.CollectBones();
		return result;
	}

	// Token: 0x06002360 RID: 9056 RVA: 0x000A95A8 File Offset: 0x000A77A8
	public GameObject SpawnBoneRecursively(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		GameObject gameObject = this.SpawnBone(bone, parent, mode, pos, rot, sca);
		ExposedList<Bone> children = bone.Children;
		int i = 0;
		int count = children.Count;
		while (i < count)
		{
			Bone bone2 = children.Items[i];
			this.SpawnBoneRecursively(bone2, gameObject.transform, mode, pos, rot, sca);
			i++;
		}
		return gameObject;
	}

	// Token: 0x06002361 RID: 9057 RVA: 0x000A9608 File Offset: 0x000A7808
	public GameObject SpawnBone(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
	{
		GameObject gameObject = new GameObject(bone.Data.Name);
		gameObject.transform.parent = parent;
		SkeletonUtilityBone skeletonUtilityBone = gameObject.AddComponent<SkeletonUtilityBone>();
		skeletonUtilityBone.skeletonUtility = this;
		skeletonUtilityBone.position = pos;
		skeletonUtilityBone.rotation = rot;
		skeletonUtilityBone.scale = sca;
		skeletonUtilityBone.mode = mode;
		skeletonUtilityBone.zPosition = true;
		skeletonUtilityBone.Reset();
		skeletonUtilityBone.bone = bone;
		skeletonUtilityBone.boneName = bone.Data.Name;
		skeletonUtilityBone.valid = true;
		if (mode == SkeletonUtilityBone.Mode.Override)
		{
			if (rot)
			{
				gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, skeletonUtilityBone.bone.RotationIK);
			}
			if (pos)
			{
				gameObject.transform.localPosition = new Vector3(skeletonUtilityBone.bone.X, skeletonUtilityBone.bone.Y, 0f);
			}
			gameObject.transform.localScale = new Vector3(skeletonUtilityBone.bone.scaleX, skeletonUtilityBone.bone.scaleY, 0f);
		}
		return gameObject;
	}

	// Token: 0x06002362 RID: 9058 RVA: 0x000A971C File Offset: 0x000A791C
	public void SpawnSubRenderers(bool disablePrimaryRenderer)
	{
		int subMeshCount = base.GetComponent<MeshFilter>().sharedMesh.subMeshCount;
		for (int i = 0; i < subMeshCount; i++)
		{
			SkeletonUtilitySubmeshRenderer skeletonUtilitySubmeshRenderer = new GameObject("Submesh " + i, new Type[]
			{
				typeof(MeshFilter),
				typeof(MeshRenderer)
			})
			{
				transform = 
				{
					parent = base.transform,
					localPosition = Vector3.zero,
					localRotation = Quaternion.identity,
					localScale = Vector3.one
				}
			}.AddComponent<SkeletonUtilitySubmeshRenderer>();
			skeletonUtilitySubmeshRenderer.GetComponent<Renderer>().sortingOrder = i * 10;
			skeletonUtilitySubmeshRenderer.submeshIndex = i;
		}
		this.skeletonRenderer.CollectSubmeshRenderers();
		if (disablePrimaryRenderer)
		{
			base.GetComponent<Renderer>().enabled = false;
		}
	}

	// Token: 0x04001A7A RID: 6778
	public Transform boneRoot;

	// Token: 0x04001A7B RID: 6779
	[HideInInspector]
	public SkeletonRenderer skeletonRenderer;

	// Token: 0x04001A7C RID: 6780
	[HideInInspector]
	public ISkeletonAnimation skeletonAnimation;

	// Token: 0x04001A7D RID: 6781
	[NonSerialized]
	public List<SkeletonUtilityBone> utilityBones = new List<SkeletonUtilityBone>();

	// Token: 0x04001A7E RID: 6782
	[NonSerialized]
	public List<SkeletonUtilityConstraint> utilityConstraints = new List<SkeletonUtilityConstraint>();

	// Token: 0x04001A7F RID: 6783
	protected bool hasTransformBones;

	// Token: 0x04001A80 RID: 6784
	protected bool hasUtilityConstraints;

	// Token: 0x04001A81 RID: 6785
	protected bool needToReprocessBones;

	// Token: 0x02000E55 RID: 3669
	// (Invoke) Token: 0x06006F12 RID: 28434
	public delegate void SkeletonUtilityDelegate();
}
