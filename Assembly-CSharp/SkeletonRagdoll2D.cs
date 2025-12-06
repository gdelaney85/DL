using System;
using System.Collections;
using System.Collections.Generic;
using Spine;
using UnityEngine;

// Token: 0x02000416 RID: 1046
[RequireComponent(typeof(SkeletonRenderer))]
public class SkeletonRagdoll2D : MonoBehaviour
{
	// Token: 0x17000582 RID: 1410
	// (get) Token: 0x060022E4 RID: 8932 RVA: 0x000A5074 File Offset: 0x000A3274
	public Rigidbody2D RootRigidbody
	{
		get
		{
			return this.rootRigidbody;
		}
	}

	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x060022E5 RID: 8933 RVA: 0x000A507C File Offset: 0x000A327C
	public Vector3 RootOffset
	{
		get
		{
			return this.rootOffset;
		}
	}

	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x060022E6 RID: 8934 RVA: 0x000A508C File Offset: 0x000A328C
	public Vector3 EstimatedSkeletonPosition
	{
		get
		{
			return this.rootRigidbody.position - this.rootOffset;
		}
	}

	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x060022E7 RID: 8935 RVA: 0x000A50AC File Offset: 0x000A32AC
	public bool IsActive
	{
		get
		{
			return this.isActive;
		}
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x000A50B4 File Offset: 0x000A32B4
	private IEnumerator Start()
	{
		this.skeletonAnim = (ISkeletonAnimation)base.GetComponent<SkeletonRenderer>();
		if (SkeletonRagdoll2D.helper == null)
		{
			SkeletonRagdoll2D.helper = new GameObject("Helper").transform;
			SkeletonRagdoll2D.helper.hideFlags = HideFlags.HideInHierarchy;
		}
		if (this.applyOnStart)
		{
			yield return null;
			this.Apply();
		}
		yield break;
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x000A50D0 File Offset: 0x000A32D0
	public Coroutine SmoothMix(float target, float duration)
	{
		return base.StartCoroutine(this.SmoothMixCoroutine(target, duration));
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x000A50E0 File Offset: 0x000A32E0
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

	// Token: 0x060022EB RID: 8939 RVA: 0x000A5118 File Offset: 0x000A3318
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

	// Token: 0x060022EC RID: 8940 RVA: 0x000A51D4 File Offset: 0x000A33D4
	public Rigidbody2D[] GetRigidbodyArray()
	{
		if (!this.isActive)
		{
			return new Rigidbody2D[0];
		}
		Rigidbody2D[] array = new Rigidbody2D[this.boneTable.Count];
		int num = 0;
		foreach (Transform transform in this.boneTable.Values)
		{
			array[num] = transform.GetComponent<Rigidbody2D>();
			num++;
		}
		return array;
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x000A526C File Offset: 0x000A346C
	public Rigidbody2D GetRigidbody(string boneName)
	{
		Bone bone = this.skeleton.FindBone(boneName);
		if (bone == null)
		{
			return null;
		}
		if (this.boneTable.ContainsKey(bone))
		{
			return this.boneTable[bone].GetComponent<Rigidbody2D>();
		}
		return null;
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x000A52B4 File Offset: 0x000A34B4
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

	// Token: 0x060022EF RID: 8943 RVA: 0x000A535C File Offset: 0x000A355C
	public void Apply()
	{
		this.isActive = true;
		this.skeleton = this.skeletonAnim.Skeleton;
		this.mix = 1f;
		Bone bone = this.skeleton.FindBone(this.startingBoneName);
		this.startingBone = bone;
		this.RecursivelyCreateBoneProxies(bone);
		this.rootRigidbody = this.boneTable[bone].GetComponent<Rigidbody2D>();
		this.rootRigidbody.isKinematic = this.pinStartBone;
		this.rootRigidbody.mass = this.rootMass;
		List<Collider2D> list = new List<Collider2D>();
		foreach (KeyValuePair<Bone, Transform> keyValuePair in this.boneTable)
		{
			Bone key = keyValuePair.Key;
			Transform value = keyValuePair.Value;
			Transform transform = base.transform;
			list.Add(value.GetComponent<Collider2D>());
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
			Rigidbody2D component = transform.GetComponent<Rigidbody2D>();
			if (component != null)
			{
				HingeJoint2D hingeJoint2D = value.gameObject.AddComponent<HingeJoint2D>();
				hingeJoint2D.connectedBody = component;
				Vector3 v = transform.InverseTransformPoint(value.position);
				v.x *= 1f;
				hingeJoint2D.connectedAnchor = v;
				hingeJoint2D.GetComponent<Rigidbody2D>().mass = hingeJoint2D.connectedBody.mass * this.massFalloffFactor;
				hingeJoint2D.limits = new JointAngleLimits2D
				{
					min = -this.rotationLimit,
					max = this.rotationLimit
				};
				hingeJoint2D.useLimits = true;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (i != j)
				{
					Physics2D.IgnoreCollision(list[i], list[j]);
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

	// Token: 0x060022F0 RID: 8944 RVA: 0x000A57F8 File Offset: 0x000A39F8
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
		transform.localRotation = Quaternion.Euler(0f, 0f, (!b.WorldFlipX) ? b.WorldRotation : (-b.WorldRotation));
		transform.localScale = new Vector3(b.WorldScaleX, b.WorldScaleY, 0f);
		float length = b.Data.Length;
		List<Collider2D> list = this.AttachBoundingBoxRagdollColliders(b);
		if (length == 0f)
		{
			if (list.Count == 0)
			{
				CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
				circleCollider2D.radius = this.thickness / 2f;
			}
		}
		else if (list.Count == 0)
		{
			BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
			boxCollider2D.size = new Vector2(length, this.thickness);
			boxCollider2D.offset = new Vector2(((!b.WorldFlipX) ? length : (-length)) / 2f, 0f);
		}
		Rigidbody2D rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
		rigidbody2D.gravityScale = this.gravityScale;
		foreach (Bone b2 in b.Children)
		{
			this.RecursivelyCreateBoneProxies(b2);
		}
	}

	// Token: 0x060022F1 RID: 8945 RVA: 0x000A59D4 File Offset: 0x000A3BD4
	private List<Collider2D> AttachBoundingBoxRagdollColliders(Bone b)
	{
		List<Collider2D> list = new List<Collider2D>();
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
							PolygonCollider2D polygonCollider2D = SkeletonUtility.AddBoundingBoxAsComponent((BoundingBoxAttachment)attachment, gameObject, false);
							if (worldFlipX || worldFlipY)
							{
								Vector2[] points = polygonCollider2D.points;
								for (int i = 0; i < points.Length; i++)
								{
									if (worldFlipX)
									{
										Vector2[] array = points;
										int num = i;
										array[num].x = array[num].x * -1f;
									}
									if (worldFlipY)
									{
										Vector2[] array2 = points;
										int num2 = i;
										array2[num2].y = array2[num2].y * -1f;
									}
								}
								polygonCollider2D.points = points;
							}
							list.Add(polygonCollider2D);
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060022F2 RID: 8946 RVA: 0x000A5BC4 File Offset: 0x000A3DC4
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
			SkeletonRagdoll2D.helper.position = transform.position;
			SkeletonRagdoll2D.helper.rotation = transform.rotation;
			SkeletonRagdoll2D.helper.localScale = new Vector3((!flag) ? transform.localScale.x : (-transform.localScale.x), (!flag2) ? transform.localScale.y : (-transform.localScale.y), 1f);
			Vector3 position = value.position;
			position = SkeletonRagdoll2D.helper.InverseTransformPoint(position);
			key.X = Mathf.Lerp(key.X, position.x, this.mix);
			key.Y = Mathf.Lerp(key.Y, position.y, this.mix);
			Vector3 vector = SkeletonRagdoll2D.helper.InverseTransformDirection(value.right);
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

	// Token: 0x060022F3 RID: 8947 RVA: 0x000A5E60 File Offset: 0x000A4060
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

	// Token: 0x060022F4 RID: 8948 RVA: 0x000A5E98 File Offset: 0x000A4098
	private void OnDrawGizmosSelected()
	{
		if (this.isActive)
		{
			Gizmos.DrawWireSphere(base.transform.position, this.thickness * 1.2f);
			Vector3 vector = this.rootRigidbody.position - this.rootOffset;
			Gizmos.DrawLine(base.transform.position, vector);
			Gizmos.DrawWireSphere(vector, this.thickness * 1.2f);
		}
	}

	// Token: 0x04001A1A RID: 6682
	private static Transform helper;

	// Token: 0x04001A1B RID: 6683
	[SpineBone("", "")]
	[Header("Hierarchy")]
	public string startingBoneName = string.Empty;

	// Token: 0x04001A1C RID: 6684
	[SpineBone("", "")]
	public List<string> stopBoneNames = new List<string>();

	// Token: 0x04001A1D RID: 6685
	[Header("Parameters")]
	public bool applyOnStart;

	// Token: 0x04001A1E RID: 6686
	[Tooltip("Set RootRigidbody IsKinematic to true when Apply is called.")]
	public bool pinStartBone;

	// Token: 0x04001A1F RID: 6687
	public float gravityScale = 1f;

	// Token: 0x04001A20 RID: 6688
	[Tooltip("Warning!  You will have to re-enable and tune mix values manually if attempting to remove the ragdoll system.")]
	public bool disableIK = true;

	// Token: 0x04001A21 RID: 6689
	[Tooltip("If no BoundingBox Attachment is attached to a bone, this becomes the default Width or Radius of a Bone's ragdoll Rigidbody")]
	public float thickness = 0.125f;

	// Token: 0x04001A22 RID: 6690
	[Tooltip("Default rotational limit value.  Min is negative this value, Max is this value.")]
	public float rotationLimit = 20f;

	// Token: 0x04001A23 RID: 6691
	public float rootMass = 20f;

	// Token: 0x04001A24 RID: 6692
	[Range(0.01f, 1f)]
	[Tooltip("If your ragdoll seems unstable or uneffected by limits, try lowering this value.")]
	public float massFalloffFactor = 0.4f;

	// Token: 0x04001A25 RID: 6693
	[Tooltip("The layer assigned to all of the rigidbody parts.")]
	public int colliderLayer;

	// Token: 0x04001A26 RID: 6694
	[Range(0f, 1f)]
	public float mix = 1f;

	// Token: 0x04001A27 RID: 6695
	private Rigidbody2D rootRigidbody;

	// Token: 0x04001A28 RID: 6696
	private ISkeletonAnimation skeletonAnim;

	// Token: 0x04001A29 RID: 6697
	private Skeleton skeleton;

	// Token: 0x04001A2A RID: 6698
	private Dictionary<Bone, Transform> boneTable = new Dictionary<Bone, Transform>();

	// Token: 0x04001A2B RID: 6699
	private Bone startingBone;

	// Token: 0x04001A2C RID: 6700
	private Transform ragdollRoot;

	// Token: 0x04001A2D RID: 6701
	private Vector2 rootOffset;

	// Token: 0x04001A2E RID: 6702
	private bool isActive;
}
