using System;
using Spine;
using UnityEngine;

// Token: 0x02000423 RID: 1059
[ExecuteInEditMode]
[AddComponentMenu("Spine/SkeletonUtilityBone")]
public class SkeletonUtilityBone : MonoBehaviour
{
	// Token: 0x1700058A RID: 1418
	// (get) Token: 0x06002364 RID: 9060 RVA: 0x000A981C File Offset: 0x000A7A1C
	public bool NonUniformScaleWarning
	{
		get
		{
			return this.nonUniformScaleWarning;
		}
	}

	// Token: 0x06002365 RID: 9061 RVA: 0x000A9824 File Offset: 0x000A7A24
	public void Reset()
	{
		this.bone = null;
		this.cachedTransform = base.transform;
		this.valid = (this.skeletonUtility != null && this.skeletonUtility.skeletonRenderer != null && this.skeletonUtility.skeletonRenderer.valid);
		if (!this.valid)
		{
			return;
		}
		this.skeletonTransform = this.skeletonUtility.transform;
		this.skeletonUtility.OnReset -= this.HandleOnReset;
		this.skeletonUtility.OnReset += this.HandleOnReset;
		this.DoUpdate();
	}

	// Token: 0x06002366 RID: 9062 RVA: 0x000A98D8 File Offset: 0x000A7AD8
	private void OnEnable()
	{
		this.skeletonUtility = SkeletonUtility.GetInParent<SkeletonUtility>(base.transform);
		if (this.skeletonUtility == null)
		{
			return;
		}
		this.skeletonUtility.RegisterBone(this);
		this.skeletonUtility.OnReset += this.HandleOnReset;
	}

	// Token: 0x06002367 RID: 9063 RVA: 0x000A992C File Offset: 0x000A7B2C
	private void HandleOnReset()
	{
		this.Reset();
	}

	// Token: 0x06002368 RID: 9064 RVA: 0x000A9934 File Offset: 0x000A7B34
	private void OnDisable()
	{
		if (this.skeletonUtility != null)
		{
			this.skeletonUtility.OnReset -= this.HandleOnReset;
			this.skeletonUtility.UnregisterBone(this);
		}
	}

	// Token: 0x06002369 RID: 9065 RVA: 0x000A9978 File Offset: 0x000A7B78
	public void DoUpdate()
	{
		if (!this.valid)
		{
			this.Reset();
			return;
		}
		Skeleton skeleton = this.skeletonUtility.skeletonRenderer.skeleton;
		if (this.bone == null)
		{
			if (this.boneName == null || this.boneName.Length == 0)
			{
				return;
			}
			this.bone = skeleton.FindBone(this.boneName);
			if (this.bone == null)
			{
				Debug.LogError("Bone not found: " + this.boneName, this);
				return;
			}
		}
		float num = (!(skeleton.flipX ^ skeleton.flipY)) ? 1f : -1f;
		float num2 = 0f;
		if (this.flip && (this.flipX || this.flipX != this.bone.flipX) && this.bone.parent != null)
		{
			num2 = this.bone.parent.WorldRotation * -2f;
		}
		if (this.mode == SkeletonUtilityBone.Mode.Follow)
		{
			if (this.flip)
			{
				this.flipX = this.bone.flipX;
			}
			if (this.position)
			{
				this.cachedTransform.localPosition = new Vector3(this.bone.x, this.bone.y, 0f);
			}
			if (this.rotation)
			{
				if (this.bone.Data.InheritRotation)
				{
					if (this.bone.FlipX)
					{
						this.cachedTransform.localRotation = Quaternion.Euler(0f, 180f, this.bone.rotationIK - num2);
					}
					else
					{
						this.cachedTransform.localRotation = Quaternion.Euler(0f, 0f, this.bone.rotationIK);
					}
				}
				else
				{
					Vector3 eulerAngles = this.skeletonTransform.rotation.eulerAngles;
					this.cachedTransform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, this.skeletonTransform.rotation.eulerAngles.z + this.bone.worldRotation * num);
				}
			}
			if (this.scale)
			{
				this.cachedTransform.localScale = new Vector3(this.bone.scaleX, this.bone.scaleY, (float)((!this.bone.worldFlipX) ? 1 : -1));
				this.nonUniformScaleWarning = (this.bone.scaleX != this.bone.scaleY);
			}
		}
		else if (this.mode == SkeletonUtilityBone.Mode.Override)
		{
			if (this.transformLerpComplete)
			{
				return;
			}
			if (this.parentReference == null)
			{
				if (this.position)
				{
					this.bone.x = Mathf.Lerp(this.bone.x, this.cachedTransform.localPosition.x, this.overrideAlpha);
					this.bone.y = Mathf.Lerp(this.bone.y, this.cachedTransform.localPosition.y, this.overrideAlpha);
				}
				if (this.rotation)
				{
					float num3 = Mathf.LerpAngle(this.bone.Rotation, this.cachedTransform.localRotation.eulerAngles.z, this.overrideAlpha) + num2;
					if (this.flip)
					{
						if (!this.flipX && this.bone.flipX)
						{
							num3 -= num2;
						}
						if (num3 >= 360f)
						{
							num3 -= 360f;
						}
						else if (num3 <= -360f)
						{
							num3 += 360f;
						}
					}
					this.bone.Rotation = num3;
					this.bone.RotationIK = num3;
				}
				if (this.scale)
				{
					this.bone.scaleX = Mathf.Lerp(this.bone.scaleX, this.cachedTransform.localScale.x, this.overrideAlpha);
					this.bone.scaleY = Mathf.Lerp(this.bone.scaleY, this.cachedTransform.localScale.y, this.overrideAlpha);
					this.nonUniformScaleWarning = (this.bone.scaleX != this.bone.scaleY);
				}
				if (this.flip)
				{
					this.bone.flipX = this.flipX;
				}
			}
			else
			{
				if (this.transformLerpComplete)
				{
					return;
				}
				if (this.position)
				{
					Vector3 vector = this.parentReference.InverseTransformPoint(this.cachedTransform.position);
					this.bone.x = Mathf.Lerp(this.bone.x, vector.x, this.overrideAlpha);
					this.bone.y = Mathf.Lerp(this.bone.y, vector.y, this.overrideAlpha);
				}
				if (this.rotation)
				{
					float num4 = Mathf.LerpAngle(this.bone.Rotation, Quaternion.LookRotation((!this.flipX) ? Vector3.forward : (Vector3.forward * -1f), this.parentReference.InverseTransformDirection(this.cachedTransform.up)).eulerAngles.z, this.overrideAlpha) + num2;
					if (this.flip)
					{
						if (!this.flipX && this.bone.flipX)
						{
							num4 -= num2;
						}
						if (num4 >= 360f)
						{
							num4 -= 360f;
						}
						else if (num4 <= -360f)
						{
							num4 += 360f;
						}
					}
					this.bone.Rotation = num4;
					this.bone.RotationIK = num4;
				}
				if (this.scale)
				{
					this.bone.scaleX = Mathf.Lerp(this.bone.scaleX, this.cachedTransform.localScale.x, this.overrideAlpha);
					this.bone.scaleY = Mathf.Lerp(this.bone.scaleY, this.cachedTransform.localScale.y, this.overrideAlpha);
					this.nonUniformScaleWarning = (this.bone.scaleX != this.bone.scaleY);
				}
				if (this.flip)
				{
					this.bone.flipX = this.flipX;
				}
			}
			this.transformLerpComplete = true;
		}
	}

	// Token: 0x0600236A RID: 9066 RVA: 0x000AA064 File Offset: 0x000A8264
	public void FlipX(bool state)
	{
		if (state != this.flipX)
		{
			this.flipX = state;
			if (this.flipX && Mathf.Abs(base.transform.localRotation.eulerAngles.y) > 90f)
			{
				this.skeletonUtility.skeletonAnimation.LateUpdate();
				return;
			}
			if (!this.flipX && Mathf.Abs(base.transform.localRotation.eulerAngles.y) < 90f)
			{
				this.skeletonUtility.skeletonAnimation.LateUpdate();
				return;
			}
		}
		this.bone.FlipX = state;
		base.transform.RotateAround(base.transform.position, this.skeletonUtility.transform.up, 180f);
		Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
		eulerAngles.x = 0f;
		eulerAngles.y = (float)((!this.bone.FlipX) ? 0 : 180);
		base.transform.localRotation = Quaternion.Euler(eulerAngles);
	}

	// Token: 0x0600236B RID: 9067 RVA: 0x000AA1A0 File Offset: 0x000A83A0
	public void AddBoundingBox(string skinName, string slotName, string attachmentName)
	{
		SkeletonUtility.AddBoundingBox(this.bone.skeleton, skinName, slotName, attachmentName, base.transform, true);
	}

	// Token: 0x0600236C RID: 9068 RVA: 0x000AA1C8 File Offset: 0x000A83C8
	private void OnDrawGizmos()
	{
		if (this.NonUniformScaleWarning)
		{
			Gizmos.DrawIcon(base.transform.position + new Vector3(0f, 0.128f, 0f), "icon-warning");
		}
	}

	// Token: 0x04001A83 RID: 6787
	[NonSerialized]
	public bool valid;

	// Token: 0x04001A84 RID: 6788
	[NonSerialized]
	public SkeletonUtility skeletonUtility;

	// Token: 0x04001A85 RID: 6789
	[NonSerialized]
	public Bone bone;

	// Token: 0x04001A86 RID: 6790
	public SkeletonUtilityBone.Mode mode;

	// Token: 0x04001A87 RID: 6791
	public bool zPosition = true;

	// Token: 0x04001A88 RID: 6792
	public bool position;

	// Token: 0x04001A89 RID: 6793
	public bool rotation;

	// Token: 0x04001A8A RID: 6794
	public bool scale;

	// Token: 0x04001A8B RID: 6795
	public bool flip;

	// Token: 0x04001A8C RID: 6796
	public bool flipX;

	// Token: 0x04001A8D RID: 6797
	[Range(0f, 1f)]
	public float overrideAlpha = 1f;

	// Token: 0x04001A8E RID: 6798
	public string boneName;

	// Token: 0x04001A8F RID: 6799
	public Transform parentReference;

	// Token: 0x04001A90 RID: 6800
	[HideInInspector]
	public bool transformLerpComplete;

	// Token: 0x04001A91 RID: 6801
	protected Transform cachedTransform;

	// Token: 0x04001A92 RID: 6802
	protected Transform skeletonTransform;

	// Token: 0x04001A93 RID: 6803
	private bool nonUniformScaleWarning;

	// Token: 0x02000424 RID: 1060
	public enum Mode
	{
		// Token: 0x04001A95 RID: 6805
		Follow,
		// Token: 0x04001A96 RID: 6806
		Override
	}
}
