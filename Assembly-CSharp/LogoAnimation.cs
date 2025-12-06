using System;
using Spine;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020008AA RID: 2218
public class LogoAnimation : MonoBehaviour
{
	// Token: 0x06003F16 RID: 16150 RVA: 0x0010E47C File Offset: 0x0010C67C
	public void Start()
	{
		if (this.skeletonAnimation == null)
		{
			return;
		}
		this.skeletonAnimation.state.End += delegate(Spine.AnimationState A_1, int A_2)
		{
			this.LaunchGame();
		};
	}

	// Token: 0x06003F17 RID: 16151 RVA: 0x0010E4B8 File Offset: 0x0010C6B8
	private void LaunchGame()
	{
		SceneManager.LoadSceneAsync("StartScene");
	}

	// Token: 0x04003155 RID: 12629
	public SkeletonAnimation skeletonAnimation;
}
