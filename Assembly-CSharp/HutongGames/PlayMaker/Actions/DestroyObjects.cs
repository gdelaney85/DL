using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200066D RID: 1645
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Destroys GameObjects in an array.")]
	public class DestroyObjects : FsmStateAction
	{
		// Token: 0x06003583 RID: 13699 RVA: 0x000E92C8 File Offset: 0x000E74C8
		public override void Reset()
		{
			this.gameObjects = null;
			this.delay = 0f;
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x000E92E4 File Offset: 0x000E74E4
		public override void OnEnter()
		{
			if (this.gameObjects.Values != null)
			{
				foreach (GameObject gameObject in this.gameObjects.Values)
				{
					if (gameObject != null)
					{
						if (this.delay.Value <= 0f)
						{
							UnityEngine.Object.Destroy(gameObject);
						}
						else
						{
							UnityEngine.Object.Destroy(gameObject, this.delay.Value);
						}
						if (this.detachChildren.Value)
						{
							gameObject.transform.DetachChildren();
						}
					}
				}
			}
			base.Finish();
		}

		// Token: 0x04002686 RID: 9862
		[RequiredField]
		[Tooltip("The GameObjects to destroy.")]
		[ArrayEditor(VariableType.GameObject, "", 0, 0, 65536)]
		public FsmArray gameObjects;

		// Token: 0x04002687 RID: 9863
		[HasFloatSlider(0f, 5f)]
		[Tooltip("Optional delay before destroying the Game Objects.")]
		public FsmFloat delay;

		// Token: 0x04002688 RID: 9864
		[Tooltip("Detach children before destroying the Game Objects.")]
		public FsmBool detachChildren;
	}
}
