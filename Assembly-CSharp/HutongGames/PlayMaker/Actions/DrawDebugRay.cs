using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000676 RID: 1654
	[Tooltip("Draws a line from a Start point in a direction. Specify the start point as Game Objects or Vector3 world positions. If both are specified, position is used as a local offset from the Object's position.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DrawDebugRay : FsmStateAction
	{
		// Token: 0x060035A1 RID: 13729 RVA: 0x000E96B4 File Offset: 0x000E78B4
		public override void Reset()
		{
			this.fromObject = new FsmGameObject
			{
				UseVariable = true
			};
			this.fromPosition = new FsmVector3
			{
				UseVariable = true
			};
			this.direction = new FsmVector3
			{
				UseVariable = true
			};
			this.color = Color.white;
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x000E9710 File Offset: 0x000E7910
		public override void OnUpdate()
		{
			Vector3 position = ActionHelpers.GetPosition(this.fromObject, this.fromPosition);
			Debug.DrawRay(position, this.direction.Value, this.color.Value);
		}

		// Token: 0x0400269A RID: 9882
		[Tooltip("Draw ray from a GameObject.")]
		public FsmGameObject fromObject;

		// Token: 0x0400269B RID: 9883
		[Tooltip("Draw ray from a world position, or local offset from GameObject if provided.")]
		public FsmVector3 fromPosition;

		// Token: 0x0400269C RID: 9884
		[Tooltip("Direction vector of ray.")]
		public FsmVector3 direction;

		// Token: 0x0400269D RID: 9885
		[Tooltip("The color of the ray.")]
		public FsmColor color;
	}
}
