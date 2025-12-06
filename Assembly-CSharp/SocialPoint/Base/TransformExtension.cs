using System;
using System.Linq;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004AB RID: 1195
	public static class TransformExtension
	{
		// Token: 0x06002715 RID: 10005 RVA: 0x000B99A0 File Offset: 0x000B7BA0
		public static void RotateYToDir(this Transform transform, Vector3 dir, float stepSize)
		{
			float yangleToDir = transform.GetYAngleToDir(dir.normalized);
			transform.RotateY(yangleToDir * stepSize);
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x000B99C4 File Offset: 0x000B7BC4
		public static void RotateYToPoint(this Transform transform, Vector3 point, float stepSize)
		{
			float yangleToDir = transform.GetYAngleToDir((point - transform.position).normalized);
			transform.RotateY(yangleToDir * stepSize);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x000B99F8 File Offset: 0x000B7BF8
		public static void RotateY(this Transform transform, float deltaAngle)
		{
			Quaternion rhs = Quaternion.AngleAxis(deltaAngle, new Vector3(0f, 1f, 0f));
			Quaternion rotation = transform.rotation * rhs;
			transform.rotation = rotation;
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x000B9A34 File Offset: 0x000B7C34
		public static float GetYAngleToPoint(this Transform transform, Vector3 point)
		{
			return transform.GetYAngleToDir((point - transform.position).normalized);
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x000B9A60 File Offset: 0x000B7C60
		public static float GetYAngleToDir(this Transform transform, Vector3 dir)
		{
			dir.Normalize();
			float x = Vector3.Dot(dir, transform.forward.normalized);
			float y = Vector3.Dot(dir, transform.right.normalized);
			float num = Mathf.Atan2(y, x);
			return TransformExtension.kRadianToAngle * num;
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x000B9AB4 File Offset: 0x000B7CB4
		public static void ResetLocalTransform(this Transform transform)
		{
			transform.localScale = Vector3.one;
			transform.localEulerAngles = Vector3.zero;
			transform.localPosition = Vector3.zero;
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x000B9AE4 File Offset: 0x000B7CE4
		public static Transform GetChildRecursive(this Transform trans, string name)
		{
			Component[] componentsInChildren = trans.GetComponentsInChildren(typeof(Transform), true);
			for (int i = 0; i < componentsInChildren.Count<Component>(); i++)
			{
				Transform transform = componentsInChildren[i] as Transform;
				if (transform.name == name)
				{
					return transform;
				}
			}
			return null;
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x000B9B38 File Offset: 0x000B7D38
		public static bool IsPrefab(this Transform This)
		{
			GameObject gameObject = new GameObject();
			bool result;
			try
			{
				gameObject.transform.parent = This.parent;
				int siblingIndex = This.GetSiblingIndex();
				This.SetSiblingIndex(int.MaxValue);
				if (This.GetSiblingIndex() == 0)
				{
					result = true;
				}
				else
				{
					This.SetSiblingIndex(siblingIndex);
					result = false;
				}
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
			return result;
		}

		// Token: 0x04001C2C RID: 7212
		private static float kRadianToAngle = 57.295776f;
	}
}
