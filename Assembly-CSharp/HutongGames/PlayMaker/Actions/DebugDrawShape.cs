using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000661 RID: 1633
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Draw Gizmos in the Scene View.")]
	public class DebugDrawShape : FsmStateAction
	{
		// Token: 0x06003560 RID: 13664 RVA: 0x000E8C44 File Offset: 0x000E6E44
		public override void Reset()
		{
			this.gameObject = null;
			this.shape = DebugDrawShape.ShapeType.Sphere;
			this.color = Color.grey;
			this.radius = 1f;
			this.size = new Vector3(1f, 1f, 1f);
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x000E8CA0 File Offset: 0x000E6EA0
		public override void OnDrawActionGizmos()
		{
			Transform transform = base.Fsm.GetOwnerDefaultTarget(this.gameObject).transform;
			if (transform == null)
			{
				return;
			}
			Gizmos.color = this.color.Value;
			switch (this.shape)
			{
			case DebugDrawShape.ShapeType.Sphere:
				Gizmos.DrawSphere(transform.position, this.radius.Value);
				break;
			case DebugDrawShape.ShapeType.Cube:
				Gizmos.DrawCube(transform.position, this.size.Value);
				break;
			case DebugDrawShape.ShapeType.WireSphere:
				Gizmos.DrawWireSphere(transform.position, this.radius.Value);
				break;
			case DebugDrawShape.ShapeType.WireCube:
				Gizmos.DrawWireCube(transform.position, this.size.Value);
				break;
			}
		}

		// Token: 0x04002666 RID: 9830
		[RequiredField]
		[Tooltip("Draw the Gizmo at a GameObject's position.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002667 RID: 9831
		[Tooltip("The type of Gizmo to draw:\nSphere, Cube, WireSphere, or WireCube.")]
		public DebugDrawShape.ShapeType shape;

		// Token: 0x04002668 RID: 9832
		[Tooltip("The color to use.")]
		public FsmColor color;

		// Token: 0x04002669 RID: 9833
		[Tooltip("Use this for sphere gizmos")]
		public FsmFloat radius;

		// Token: 0x0400266A RID: 9834
		[Tooltip("Use this for cube gizmos")]
		public FsmVector3 size;

		// Token: 0x02000662 RID: 1634
		public enum ShapeType
		{
			// Token: 0x0400266C RID: 9836
			Sphere,
			// Token: 0x0400266D RID: 9837
			Cube,
			// Token: 0x0400266E RID: 9838
			WireSphere,
			// Token: 0x0400266F RID: 9839
			WireCube
		}
	}
}
