using System;
using Spine;
using UnityEngine;

// Token: 0x0200040F RID: 1039
[ExecuteInEditMode]
[AddComponentMenu("Spine/BoneFollower")]
public class BoneFollower : MonoBehaviour
{
	// Token: 0x17000579 RID: 1401
	// (get) Token: 0x060022AE RID: 8878 RVA: 0x000A316C File Offset: 0x000A136C
	// (set) Token: 0x060022AF RID: 8879 RVA: 0x000A3174 File Offset: 0x000A1374
	public SkeletonRenderer SkeletonRenderer
	{
		get
		{
			return this.skeletonRenderer;
		}
		set
		{
			this.skeletonRenderer = value;
			this.Reset();
		}
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x000A3184 File Offset: 0x000A1384
	public void HandleResetRenderer(SkeletonRenderer skeletonRenderer)
	{
		this.Reset();
	}

	// Token: 0x060022B1 RID: 8881 RVA: 0x000A318C File Offset: 0x000A138C
	public void Reset()
	{
		this.bone = null;
		this.cachedTransform = base.transform;
		this.valid = (this.skeletonRenderer != null && this.skeletonRenderer.valid);
		if (!this.valid)
		{
			return;
		}
		this.skeletonTransform = this.skeletonRenderer.transform;
		SkeletonRenderer skeletonRenderer = this.skeletonRenderer;
		skeletonRenderer.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Remove(skeletonRenderer.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleResetRenderer));
		SkeletonRenderer skeletonRenderer2 = this.skeletonRenderer;
		skeletonRenderer2.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Combine(skeletonRenderer2.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleResetRenderer));
		if (Application.isEditor)
		{
			this.DoUpdate();
		}
	}

	// Token: 0x060022B2 RID: 8882 RVA: 0x000A324C File Offset: 0x000A144C
	private void OnDestroy()
	{
		if (this.skeletonRenderer != null)
		{
			SkeletonRenderer skeletonRenderer = this.skeletonRenderer;
			skeletonRenderer.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Remove(skeletonRenderer.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleResetRenderer));
		}
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x000A3294 File Offset: 0x000A1494
	public void Awake()
	{
		if (this.resetOnAwake)
		{
			this.Reset();
		}
	}

	// Token: 0x060022B4 RID: 8884 RVA: 0x000A32A8 File Offset: 0x000A14A8
	private void LateUpdate()
	{
		this.DoUpdate();
	}

	// Token: 0x060022B5 RID: 8885 RVA: 0x000A32B0 File Offset: 0x000A14B0
	public void DoUpdate()
	{
		if (!this.valid)
		{
			this.Reset();
			return;
		}
		if (this.bone == null)
		{
			if (this.boneName == null || this.boneName.Length == 0)
			{
				return;
			}
			this.bone = this.skeletonRenderer.skeleton.FindBone(this.boneName);
			if (this.bone == null)
			{
				Debug.LogError("Bone not found: " + this.boneName, this);
				return;
			}
		}
		Skeleton skeleton = this.skeletonRenderer.skeleton;
		float num = (!(skeleton.flipX ^ skeleton.flipY)) ? 1f : -1f;
		if (this.cachedTransform.parent == this.skeletonTransform)
		{
			this.cachedTransform.localPosition = new Vector3(this.bone.worldX, this.bone.worldY, (!this.followZPosition) ? this.cachedTransform.localPosition.z : 0f);
			if (this.followBoneRotation)
			{
				Vector3 eulerAngles = this.cachedTransform.localRotation.eulerAngles;
				this.cachedTransform.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, this.bone.worldRotation * num);
			}
		}
		else
		{
			Vector3 position = this.skeletonTransform.TransformPoint(new Vector3(this.bone.worldX, this.bone.worldY, 0f));
			if (!this.followZPosition)
			{
				position.z = this.cachedTransform.position.z;
			}
			this.cachedTransform.position = position;
			if (this.followBoneRotation)
			{
				Vector3 eulerAngles2 = this.skeletonTransform.rotation.eulerAngles;
				this.cachedTransform.rotation = Quaternion.Euler(eulerAngles2.x, eulerAngles2.y, this.skeletonTransform.rotation.eulerAngles.z + this.bone.worldRotation * num);
			}
		}
	}

	// Token: 0x040019D3 RID: 6611
	[NonSerialized]
	public bool valid;

	// Token: 0x040019D4 RID: 6612
	public SkeletonRenderer skeletonRenderer;

	// Token: 0x040019D5 RID: 6613
	public Bone bone;

	// Token: 0x040019D6 RID: 6614
	public bool followZPosition = true;

	// Token: 0x040019D7 RID: 6615
	public bool followBoneRotation = true;

	// Token: 0x040019D8 RID: 6616
	[SpineBone("", "skeletonRenderer")]
	public string boneName;

	// Token: 0x040019D9 RID: 6617
	public bool resetOnAwake = true;

	// Token: 0x040019DA RID: 6618
	protected Transform cachedTransform;

	// Token: 0x040019DB RID: 6619
	protected Transform skeletonTransform;
}
