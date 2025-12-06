using System;
using UnityEngine;

// Token: 0x02000C41 RID: 3137
public class BallLightningNetwork : MonoBehaviour
{
	// Token: 0x06005E25 RID: 24101 RVA: 0x001AFA98 File Offset: 0x001ADC98
	public void destroyBall(float time)
	{
		UnityEngine.Object.Destroy(base.gameObject, time);
	}

	// Token: 0x06005E26 RID: 24102 RVA: 0x001AFAA8 File Offset: 0x001ADCA8
	public void setGodMode(bool godMode)
	{
		this._godMode = godMode;
	}

	// Token: 0x06005E27 RID: 24103 RVA: 0x001AFAB4 File Offset: 0x001ADCB4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter && !other.GetComponent<LifePlayer>().Dead)
		{
			this._firstEnter = false;
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.SetAnimatorTrigger("Hit");
			component.GetCollisionController().HitByEnemyProjectile(component.transform.position - base.transform.position, base.gameObject, 10);
			UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("explosionElectric", ResourcesFolderPathHelper.ENEMY_PARTICLES)), component.transform.position + Vector3.up, Quaternion.identity);
		}
		if (other.tag != "Enemy" && other.gameObject.layer != 10 && !this._godMode)
		{
			iTween.Stop(base.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04004E96 RID: 20118
	private bool _godMode;

	// Token: 0x04004E97 RID: 20119
	private bool _firstEnter = true;
}
