using System;
using UnityEngine;

// Token: 0x02000C40 RID: 3136
public class BallLightning : MonoBehaviour
{
	// Token: 0x06005E22 RID: 24098 RVA: 0x001AF9C8 File Offset: 0x001ADBC8
	public void destroyBall(float time)
	{
		UnityEngine.Object.Destroy(base.gameObject, time);
	}

	// Token: 0x06005E23 RID: 24099 RVA: 0x001AF9D8 File Offset: 0x001ADBD8
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter)
		{
			this._firstEnter = false;
			GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, base.gameObject, 10);
		}
		if (other.tag != "Enemy" && other.gameObject.layer != 10)
		{
			iTween.Stop(base.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04004E95 RID: 20117
	private bool _firstEnter = true;
}
