using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000428 RID: 1064
public class SkeletonUtilityKinematicShadow : MonoBehaviour
{
	// Token: 0x0600237B RID: 9083 RVA: 0x000AA8C8 File Offset: 0x000A8AC8
	private void Start()
	{
		this.shadowRoot = UnityEngine.Object.Instantiate<GameObject>(base.gameObject);
		if (this.hideShadow)
		{
			this.shadowRoot.hideFlags = HideFlags.HideInHierarchy;
		}
		if (this.parent == null)
		{
			this.shadowRoot.transform.parent = base.transform.root;
		}
		else
		{
			this.shadowRoot.transform.parent = this.parent;
		}
		this.shadowTable = new Dictionary<Transform, Transform>();
		UnityEngine.Object.Destroy(this.shadowRoot.GetComponent<SkeletonUtilityKinematicShadow>());
		this.shadowRoot.transform.position = base.transform.position;
		this.shadowRoot.transform.rotation = base.transform.rotation;
		Vector3 b = base.transform.TransformPoint(Vector3.right);
		float d = Vector3.Distance(base.transform.position, b);
		this.shadowRoot.transform.localScale = Vector3.one;
		Joint[] componentsInChildren = this.shadowRoot.GetComponentsInChildren<Joint>();
		foreach (Joint joint in componentsInChildren)
		{
			joint.connectedAnchor *= d;
		}
		Joint[] componentsInChildren2 = base.GetComponentsInChildren<Joint>();
		foreach (Joint obj in componentsInChildren2)
		{
			UnityEngine.Object.Destroy(obj);
		}
		Rigidbody[] componentsInChildren3 = base.GetComponentsInChildren<Rigidbody>();
		foreach (Rigidbody obj2 in componentsInChildren3)
		{
			UnityEngine.Object.Destroy(obj2);
		}
		Collider[] componentsInChildren4 = base.GetComponentsInChildren<Collider>();
		foreach (Collider obj3 in componentsInChildren4)
		{
			UnityEngine.Object.Destroy(obj3);
		}
		SkeletonUtilityBone[] componentsInChildren5 = this.shadowRoot.GetComponentsInChildren<SkeletonUtilityBone>();
		SkeletonUtilityBone[] componentsInChildren6 = base.GetComponentsInChildren<SkeletonUtilityBone>();
		foreach (SkeletonUtilityBone skeletonUtilityBone in componentsInChildren6)
		{
			if (!(skeletonUtilityBone.gameObject == base.gameObject))
			{
				foreach (SkeletonUtilityBone skeletonUtilityBone2 in componentsInChildren5)
				{
					if (!(skeletonUtilityBone2.GetComponent<Rigidbody>() == null))
					{
						if (skeletonUtilityBone2.boneName == skeletonUtilityBone.boneName)
						{
							this.shadowTable.Add(skeletonUtilityBone2.transform, skeletonUtilityBone.transform);
							break;
						}
					}
				}
			}
		}
		foreach (SkeletonUtilityBone obj4 in componentsInChildren5)
		{
			UnityEngine.Object.Destroy(obj4);
		}
	}

	// Token: 0x0600237C RID: 9084 RVA: 0x000AAB98 File Offset: 0x000A8D98
	private void FixedUpdate()
	{
		this.shadowRoot.GetComponent<Rigidbody>().MovePosition(base.transform.position);
		this.shadowRoot.GetComponent<Rigidbody>().MoveRotation(base.transform.rotation);
		foreach (KeyValuePair<Transform, Transform> keyValuePair in this.shadowTable)
		{
			keyValuePair.Value.localPosition = keyValuePair.Key.localPosition;
			keyValuePair.Value.localRotation = keyValuePair.Key.localRotation;
		}
	}

	// Token: 0x04001AAC RID: 6828
	public bool hideShadow = true;

	// Token: 0x04001AAD RID: 6829
	public Transform parent;

	// Token: 0x04001AAE RID: 6830
	private Dictionary<Transform, Transform> shadowTable;

	// Token: 0x04001AAF RID: 6831
	private GameObject shadowRoot;
}
