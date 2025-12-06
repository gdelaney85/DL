using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000CAD RID: 3245
public class TubeAppear : MonoBehaviour
{
	// Token: 0x06006030 RID: 24624 RVA: 0x001BE5A4 File Offset: 0x001BC7A4
	private void Update()
	{
		if (this._applyForce)
		{
			this._movement = Vector3.Lerp(this._movement, this._desired, 0.1f);
			this._player.GetDragon().GetComponent<CharacterController>().Move(this._movement * Time.deltaTime);
		}
	}

	// Token: 0x06006031 RID: 24625 RVA: 0x001BE600 File Offset: 0x001BC800
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !this._isEntry)
		{
			this._isEntry = true;
			this._player = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			this._player.GetDragon().GetInputController().IgnoreInput = true;
			base.StartCoroutine(this.AppearInTube());
		}
	}

	// Token: 0x06006032 RID: 24626 RVA: 0x001BE670 File Offset: 0x001BC870
	public void AppearTube()
	{
		this._player.GetDragon().SetAnimatorTrigger("Jump");
		this._applyForce = true;
	}

	// Token: 0x06006033 RID: 24627 RVA: 0x001BE690 File Offset: 0x001BC890
	private IEnumerator AppearInTube()
	{
		yield return new WaitForSeconds(1f);
		this.Tube.GetComponent<BoxCollider>().enabled = false;
		this._player.GetDragon().transform.position = this.Tube.transform.position;
		yield return new WaitForSeconds(1f);
		this._player.GetDragon().transform.position = this.Tube.transform.position;
		this.AppearTube();
		this._movement = base.transform.forward * 10f + Vector3.up * 10f;
		this._desired = this._movement;
		this._isEntry = false;
		this._player.GetDragon().GetInputController().IgnoreInput = false;
		yield return new WaitForSeconds(1f);
		this.Tube.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		this._applyForce = false;
		yield break;
	}

	// Token: 0x0400516A RID: 20842
	public GameObject Tube;

	// Token: 0x0400516B RID: 20843
	private bool _isEntry;

	// Token: 0x0400516C RID: 20844
	private bool _applyForce;

	// Token: 0x0400516D RID: 20845
	private Vector3 _movement;

	// Token: 0x0400516E RID: 20846
	private Vector3 _desired;

	// Token: 0x0400516F RID: 20847
	private ProxyPlayer _player;
}
