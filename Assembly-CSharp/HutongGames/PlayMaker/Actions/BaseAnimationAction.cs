using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000631 RID: 1585
	public abstract class BaseAnimationAction : ComponentAction<Animation>
	{
		// Token: 0x06003482 RID: 13442 RVA: 0x000E5710 File Offset: 0x000E3910
		public override void OnActionTargetInvoked(object targetObject)
		{
			AnimationClip animationClip = targetObject as AnimationClip;
			if (animationClip == null)
			{
				return;
			}
			Animation component = base.Owner.GetComponent<Animation>();
			if (component != null)
			{
				component.AddClip(animationClip, animationClip.name);
			}
		}
	}
}
