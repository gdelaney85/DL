using System;
using UnityEngine;

// Token: 0x0200095F RID: 2399
public class AttackHitbox : MonoBehaviour
{
	// Token: 0x0600462C RID: 17964 RVA: 0x00132024 File Offset: 0x00130224
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - this._enemy.transform.position, base.gameObject, this._enemy.GetComponent<IEnemy>().AttackPower);
		}
	}

	// Token: 0x040035FE RID: 13822
	public GameObject _enemy;
}
