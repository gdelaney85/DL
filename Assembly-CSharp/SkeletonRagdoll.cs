using System;
using System.Collections;
using System.Collections.Generic;
using Spine;
using UnityEngine;

// Token: 0x02000415 RID: 1045
[RequireComponent(typeof(SkeletonRenderer))]
public class SkeletonRagdoll : MonoBehaviour
{
	// Token: 0x1700057E RID: 1406
	// (get) Token: 0x060022D3 RID: 8915 RVA: 0x000A41C8 File Offset: 0x000A23C8
	public Rigidbody RootRigidbody
	{
		get
		{
			return this.rootRigidbody;
		}
	}

	// Token: 0x1700057F RID: 1407
	// (get) Token: 0x060022D4 RID: 8916 RVA: 0x000A41D0 File Offset: 0x000A23D0
	public Vector3 RootOffset
	{
		get
		{
			return this.rootOffset;
		}
	}

	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x060022D5 RID: 8917 RVA: 0x000A41D8 File Offset: 0x000A23D8
	public Vector3 EstimatedSkeletonPosition
	{
		get
		{
			return this.rootRigidbody.position - this.rootOffset;
		}
	}

	// Token: 0x17000581 RID: 1409
	// (get) Token: 0x060022D6 RID: 8918 RVA: 0x000A41F0 File Offset: 0x000A23F0
	public bool IsActive
	{
		get
		{
			return this.isActive;
		}
	}

	// Token: 0x060022D7 RID: 8919 RVA: 0x000A41F8 File Offset: 0x000A23F8
	private IEnumerator Start()
	{
		this.skeletonAnim = (ISkeletonAnimation)base.GetComponent<SkeletonRenderer>();
		if (SkeletonRagdoll.helper == null)
		{
			SkeletonRagdoll.helper = new GameObject("Helper").transform;
			SkeletonRagdoll.helper.hideFlags = HideFlags.HideInHierarchy;
		}
		if (this.applyOnStart)
		{
			yield return null;
			this.Apply();
		}
		yield break;
	}

	// Token: 0x060022D8 RID: 8920 RVA: 0x000A4214 File Offset: 0x000A2414
	public Coroutine SmoothMix(float target, float duration)
	{
		return base.StartCoroutine(this.SmoothMixCoroutine(target, duration));
	}

	// Token: 0x060022D9 RID: 8921 RVA: 0x000A4224 File Offset: 0x000A2424
	private IEnumerator SmoothMixCoroutine(float target, float duration)
	{
		float startTime = Time.time;
		float startMix = this.mix;
		while (this.mix > 0f)
		{
			this.mix = Mathf.SmoothStep(startMix, target, (Time.time - startTime) / duration);
			yield return null;
		}
		yield break;
	}

	// Token: 0x060022DA RID: 8922 RVA: 0x000A425C File Offset: 0x000A245C
	public void SetSkeletonPosition(Vector3 worldPosition)
	{
		if (!this.isActive)
		{
			Debug.LogWarning("Can't call SetSkeletonPosition while Ragdoll is not active!");
			return;
		}
		Vector3 b = worldPosition - base.transform.position;
		base.transform.position = worldPosition;
		foreach (Transform transform in this.boneTable.Values)
		{
			transform.position -= b;
		}
		this.UpdateWorld(null);
		this.skeleton.UpdateWorldTransform();
	}

	// Token: 0x060022DB RID: 8923 RVA: 0x000A4318 File Offset: 0x000A2518
	public Rigidbody[] GetRigidbodyArray()
	{
		if (!this.isActive)
		{
			return new Rigidbody[0];
		}
		Rigidbody[] array = new Rigidbody[this.boneTable.Count];
		int num = 0;
		foreach (Transform transform in this.boneTable.Values)
		{
			array[num] = transform.GetComponent<Rigidbody>();
			num++;
		}
		return array;
	}

	// Token: 0x060022DC RID: 8924 RVA: 0x000A43B0 File Offset: 0x000A25B0
	public Rigidbody GetRigidbody(string boneName)
	{
		Bone bone = this.skeleton.FindBone(boneName);
		if (bone == null)
		{
			return null;
		}
		if (this.boneTable.ContainsKey(bone))
		{
			return this.boneTable[bone].GetComponent<Rigidbody>();
		}
		return null;
	}

	// Token: 0x060022DD RID: 8925 RVA: 0x000A43F8 File Offset: 0x000A25F8
	public void Remove()
	{
		this.isActive = false;
		foreach (Transform transform in this.boneTable.Values)
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		UnityEngine.Object.Destroy(this.ragdollRoot.gameObject);
		this.boneTable.Clear();
		this.skeletonAnim.UpdateWorld -= this.UpdateWorld;
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x000A44A0 File Offset: 0x000A26A0
	public void Apply()
	{
		this.isActive = true;
		this.skeleton = this.skeletonAnim.Skeleton;
		this.mix = 1f;
		Bone bone = this.skeleton.FindBone(this.startingBoneName);
		this.startingBone = bone;
		this.RecursivelyCreateBoneProxies(bone);
		this.rootRigidbody = this.boneTable[bone].GetComponent<Rigidbody>();
		this.rootRigidbody.isKinematic = this.pinStartBone;
		this.rootRigidbody.mass = this.rootMass;
		List<Collider> list = new List<Collider>();
		foreach (KeyValuePair<Bone, Transform> keyValuePair in this.boneTable)
		{
			Bone key = keyValuePair.Key;
			Transform value = keyValuePair.Value;
			Transform transform = base.transform;
			list.Add(value.GetComponent<Collider>());
			if (key != this.startingBone)
			{
				Bone parent = key.Parent;
				transform = this.boneTable[parent];
			}
			else
			{
				this.ragdollRoot = new GameObject("RagdollRoot").transform;
				this.ragdollRoot.parent = base.transform;
				if (key == this.skeleton.RootBone)
				{
					this.ragdollRoot.localPosition = new Vector3(key.WorldX, key.WorldY, 0f);
					this.ragdollRoot.localRotation = Quaternion.Euler(0f, 0f, this.GetCompensatedRotationIK(key));
					transform = this.ragdollRoot;
				}
				else
				{
					this.ragdollRoot.localPosition = new Vector3(key.Parent.WorldX, key.Parent.WorldY, 0f);
					this.ragdollRoot.localRotation = Quaternion.Euler(0f, 0f, this.GetCompensatedRotationIK(key.Parent));
					transform = this.ragdollRoot;
				}
				this.rootOffset = value.position - base.transform.position;
			}
			Rigidbody component = transform.GetComponent<Rigidbody>();
			if (component != null)
			{
				HingeJoint hingeJoint = value.gameObject.AddComponent<HingeJoint>();
				hingeJoint.connectedBody = component;
				Vector3 connectedAnchor = transform.InverseTransformPoint(value.position);
				connectedAnchor.x *= 1f;
				hingeJoint.connectedAnchor = connectedAnchor;
				hingeJoint.axis = Vector3.forward;
				hingeJoint.GetComponent<Rigidbody>().mass = hingeJoint.connectedBody.mass * this.massFalloffFactor;
				hingeJoint.limits = new JointLimits
				{
					min = -this.rotationLimit,
					max = this.rotationLimit
				};
				hingeJoint.useLimits = true;
				hingeJoint.enableCollision = this.enableJointCollision;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (i != j)
				{
					Physics.IgnoreCollision(list[i], list[j]);
				}
			}
		}
		SkeletonUtilityBone[] componentsInChildren = base.GetComponentsInChildren<SkeletonUtilityBone>();
		if (componentsInChildren.Length > 0)
		{
			List<string> list2 = new List<string>();
			foreach (SkeletonUtilityBone skeletonUtilityBone in componentsInChildren)
			{
				if (skeletonUtilityBone.mode == SkeletonUtilityBone.Mode.Override)
				{
					list2.Add(skeletonUtilityBone.gameObject.name);
					UnityEngine.Object.Destroy(skeletonUtilityBone.gameObject);
				}
			}
			if (list2.Count > 0)
			{
				string text = "Destroyed Utility Bones: ";
				for (int l = 0; l < list2.Count; l++)
				{
					text += list2[l];
					if (l != list2.Count - 1)
					{
						text += ",";
					}
				}
				Debug.LogWarning(text);
			}
		}
		if (this.disableIK)
		{
			foreach (IkConstraint ikConstraint in this.skeleton.IkConstraints)
			{
				ikConstraint.Mix = 0f;
			}
		}
		this.skeletonAnim.UpdateWorld += this.UpdateWorld;
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x000A494C File Offset: 0x000A2B4C
	private void RecursivelyCreateBoneProxies(Bone b)
	{
		if (this.stopBoneNames.Contains(b.Data.Name))
		{
			return;
		}
		GameObject gameObject = new GameObject(b.Data.Name);
		gameObject.layer = this.colliderLayer;
		Transform transform = gameObject.transform;
		this.boneTable.Add(b, transform);
		transform.parent = base.transform;
		transform.localPosition = new Vector3(b.WorldX, b.WorldY, 0f);
		transform.localRotation = Quaternion.Euler(0f, 0f, (!(b.WorldFlipX ^ b.WorldFlipY)) ? b.WorldRotation : (-b.WorldRotation));
		transform.localScale = new Vector3(b.WorldScaleX, b.WorldScaleY, 1f);
		float length = b.Data.Length;
		List<Collider> list = this.AttachBoundingBoxRagdollColliders(b);
		if (length == 0f)
		{
			if (list.Count == 0)
			{
				SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
				sphereCollider.radius = this.thickness / 2f;
			}
		}
		else if (list.Count == 0)
		{
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.size = new Vector3(length, this.thickness, this.thickness);
			boxCollider.center = new Vector3(((!b.WorldFlipX) ? length : (-length)) / 2f, 0f);
		}
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.constraints = RigidbodyConstraints.FreezePositionZ;
		foreach (Bone b2 in b.Children)
		{
			this.RecursivelyCreateBoneProxies(b2);
		}
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x000A4B30 File Offset: 0x000A2D30
	private List<Collider> AttachBoundingBoxRagdollColliders(Bone b)
	{
		List<Collider> list = new List<Collider>();
		Transform transform = this.boneTable[b];
		GameObject gameObject = transform.gameObject;
		Skin skin = this.skeleton.Skin;
		if (skin == null)
		{
			skin = this.skeleton.Data.DefaultSkin;
		}
		bool worldFlipX = b.WorldFlipX;
		bool worldFlipY = b.WorldFlipY;
		List<Attachment> list2 = new List<Attachment>();
		foreach (Slot slot in this.skeleton.Slots)
		{
			if (slot.Bone == b)
			{
				skin.FindAttachmentsForSlot(this.skeleton.Slots.IndexOf(slot), list2);
				foreach (Attachment attachment in list2)
				{
					if (attachment is BoundingBoxAttachment)
					{
						if (attachment.Name.ToLower().Contains("ragdoll"))
						{
							BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
							Bounds boundingBoxBounds = SkeletonUtility.GetBoundingBoxBounds((BoundingBoxAttachment)attachment, this.thickness);
							boxCollider.center = boundingBoxBounds.center;
							boxCollider.size = boundingBoxBounds.size;
							if (worldFlipX || worldFlipY)
							{
								Vector3 center = boxCollider.center;
								if (worldFlipX)
								{
									center.x *= -1f;
								}
								if (worldFlipY)
								{
									center.y *= -1f;
								}
								boxCollider.center = center;
							}
							list.Add(boxCollider);
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x000A4D20 File Offset: 0x000A2F20
	private void UpdateWorld(SkeletonRenderer skeletonRenderer)
	{
		foreach (KeyValuePair<Bone, Transform> keyValuePair in this.boneTable)
		{
			Bone key = keyValuePair.Key;
			Transform value = keyValuePair.Value;
			Transform transform = base.transform;
			Bone parent;
			bool flag;
			bool flag2;
			if (key != this.startingBone)
			{
				parent = key.Parent;
				transform = this.boneTable[parent];
				flag = parent.WorldFlipX;
				flag2 = parent.WorldFlipY;
			}
			else
			{
				parent = key.Parent;
				transform = this.ragdollRoot;
				if (key.Parent != null)
				{
					flag = key.worldFlipX;
					flag2 = key.WorldFlipY;
				}
				else
				{
					flag = key.Skeleton.FlipX;
					flag2 = key.Skeleton.FlipY;
				}
			}
			bool flag3 = flag ^ flag2;
			SkeletonRagdoll.helper.position = transform.position;
			SkeletonRagdoll.helper.rotation = transform.rotation;
			SkeletonRagdoll.helper.localScale = new Vector3((!flag) ? transform.localScale.x : (-transform.localScale.x), (!flag2) ? transform.localScale.y : (-transform.localScale.y), 1f);
			Vector3 position = value.position;
			position = SkeletonRagdoll.helper.InverseTransformPoint(position);
			key.X = Mathf.Lerp(key.X, position.x, this.mix);
			key.Y = Mathf.Lerp(key.Y, position.y, this.mix);
			Vector3 vector = SkeletonRagdoll.helper.InverseTransformDirection(value.right);
			float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			if (key.WorldFlipX ^ key.WorldFlipY)
			{
				num *= -1f;
			}
			if (parent != null && (key.WorldFlipX ^ key.WorldFlipY) != flag3)
			{
				num -= this.GetCompensatedRotationIK(parent) * 2f;
			}
			key.Rotation = Mathf.Lerp(key.Rotation, num, this.mix);
			key.RotationIK = Mathf.Lerp(key.rotationIK, num, this.mix);
		}
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x000A4FBC File Offset: 0x000A31BC
	private float GetCompensatedRotationIK(Bone b)
	{
		Bone parent = b.Parent;
		float num = b.RotationIK;
		while (parent != null)
		{
			num += parent.RotationIK;
			parent = parent.parent;
		}
		return num;
	}

	// Token: 0x04001A04 RID: 6660
	private static Transform helper;

	// Token: 0x04001A05 RID: 6661
	[Header("Hierarchy")]
	[SpineBone("", "")]
	public string startingBoneName = string.Empty;

	// Token: 0x04001A06 RID: 6662
	[SpineBone("", "")]
	public List<string> stopBoneNames = new List<string>();

	// Token: 0x04001A07 RID: 6663
	[Header("Parameters")]
	public bool applyOnStart;

	// Token: 0x04001A08 RID: 6664
	[Tooltip("Set RootRigidbody IsKinematic to true when Apply is called.")]
	public bool pinStartBone;

	// Token: 0x04001A09 RID: 6665
	[Tooltip("Enable Collision between adjacent ragdoll elements (IE: Neck and Head)")]
	public bool enableJointCollision;

	// Token: 0x04001A0A RID: 6666
	public bool useGravity = true;

	// Token: 0x04001A0B RID: 6667
	[Tooltip("Warning!  You will have to re-enable and tune mix values manually if attempting to remove the ragdoll system.")]
	public bool disableIK = true;

	// Token: 0x04001A0C RID: 6668
	[Tooltip("If no BoundingBox Attachment is attached to a bone, this becomes the default Width or Radius of a Bone's ragdoll Rigidbody")]
	public float thickness = 0.125f;

	// Token: 0x04001A0D RID: 6669
	[Tooltip("Default rotational limit value.  Min is negative this value, Max is this value.")]
	public float rotationLimit = 20f;

	// Token: 0x04001A0E RID: 6670
	public float rootMass = 20f;

	// Token: 0x04001A0F RID: 6671
	[Range(0.01f, 1f)]
	[Tooltip("If your ragdoll seems unstable or uneffected by limits, try lowering this value.")]
	public float massFalloffFactor = 0.4f;

	// Token: 0x04001A10 RID: 6672
	[Tooltip("The layer assigned to all of the rigidbody parts.")]
	public int colliderLayer;

	// Token: 0x04001A11 RID: 6673
	[Range(0f, 1f)]
	public float mix = 1f;

	// Token: 0x04001A12 RID: 6674
	private Rigidbody rootRigidbody;

	// Token: 0x04001A13 RID: 6675
	private ISkeletonAnimation skeletonAnim;

	// Token: 0x04001A14 RID: 6676
	private Skeleton skeleton;

	// Token: 0x04001A15 RID: 6677
	private Dictionary<Bone, Transform> boneTable = new Dictionary<Bone, Transform>();

	// Token: 0x04001A16 RID: 6678
	private Bone startingBone;

	// Token: 0x04001A17 RID: 6679
	private Transform ragdollRoot;

	// Token: 0x04001A18 RID: 6680
	private Vector3 rootOffset;

	// Token: 0x04001A19 RID: 6681
	private bool isActive;
}
