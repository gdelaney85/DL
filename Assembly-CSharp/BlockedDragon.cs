using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C21 RID: 3105
public class BlockedDragon : MonoBehaviour
{
	// Token: 0x06005CE8 RID: 23784 RVA: 0x001A8AE8 File Offset: 0x001A6CE8
	public void setIdDragonUnlocked(int id)
	{
		if (id > 0)
		{
			this._idDragonUnlocked = id;
		}
		this.LoadDragonInCage();
	}

	// Token: 0x06005CE9 RID: 23785 RVA: 0x001A8B00 File Offset: 0x001A6D00
	private void LoadDragonInCage()
	{
		string prefabGUIName = GameData.Instance.GetDragonById(this._idDragonUnlocked).PrefabGUIName;
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(prefabGUIName)) as GameObject;
		SkinEffect componentInChildren = gameObject.GetComponentInChildren<SkinEffect>();
		if (componentInChildren)
		{
			componentInChildren.LoadDefaultShader = true;
		}
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero + Vector3.up * 0.2f;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		this._dragonUnlocked = gameObject;
		this._dragonUnlocked.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("Default"));
	}

	// Token: 0x06005CEA RID: 23786 RVA: 0x001A8BC4 File Offset: 0x001A6DC4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			GameObject gameObject = other.gameObject;
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
			gameObject.GetComponent<DragonCharacterController>().DragonMovementController.DisablePad();
			Camera.main.transform.LookAt(base.transform.position - Vector3.up * 2f);
			Camera main = Camera.main;
			if (main.GetComponent<CameraOrientativeTrigger>().enabled)
			{
				main.GetComponent<CameraOrientativeTrigger>().enabled = false;
			}
			else
			{
				main.GetComponent<CameraThirdPerson>().enabled = false;
			}
			Vector3 normalized = (Camera.main.transform.position - base.transform.position).normalized;
			iTween.MoveTo(main.gameObject, iTween.Hash(new object[]
			{
				"position",
				base.transform.position + normalized * 5f + Vector3.up * 3f,
				"time",
				2f,
				"oncomplete",
				"onDestroyCage",
				"oncompletetarget",
				base.gameObject
			}));
			if (PrototypeHelper.CanSendFunnelBossLevel())
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectCageLevel4);
			}
			SharedDataDragon.Instance.DragonUnlocked = this._idDragonUnlocked;
			GameController.instance.GameMode.GameWins(5f);
			MasterAudio.PlaySoundAndForget("EFFreeDragon", 1f, null, 0f, null);
		}
	}

	// Token: 0x06005CEB RID: 23787 RVA: 0x001A8D80 File Offset: 0x001A6F80
	private void onDestroyCage()
	{
		base.GetComponent<MeshRenderer>().enabled = false;
		Animator componentInChildren = this._dragonUnlocked.GetComponentInChildren<Animator>();
		componentInChildren.SetTrigger("LevelUp");
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load("sparkCoinUnlocked"), this._dragonUnlocked.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.localScale *= 4f;
	}

	// Token: 0x06005CEC RID: 23788 RVA: 0x001A8DF8 File Offset: 0x001A6FF8
	private IEnumerator AppearTextUnlocked()
	{
		yield return new WaitForSeconds(1f);
		GameObject text = UnityEngine.Object.Instantiate(Resources.Load("TextUnlocked"), this._dragonUnlocked.transform.position, this._dragonUnlocked.transform.rotation) as GameObject;
		text.transform.Rotate(Vector3.up * 180f);
		yield break;
	}

	// Token: 0x04004DBE RID: 19902
	private int _idDragonUnlocked = 1;

	// Token: 0x04004DBF RID: 19903
	private GameObject _dragonUnlocked;
}
