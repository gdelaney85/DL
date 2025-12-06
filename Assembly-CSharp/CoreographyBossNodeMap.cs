using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C26 RID: 3110
public class CoreographyBossNodeMap : MonoBehaviour
{
	// Token: 0x06005D00 RID: 23808 RVA: 0x001A91B8 File Offset: 0x001A73B8
	public void Init(Vector3 startPoint, Vector3 endPoint, float timeMovement, Action endCallback, GameObject endFocus, GameObject cage, Action endCallbackThrow)
	{
		this._startPointPlayer = startPoint + Vector3.up * 0.5f;
		this._endPoint = endPoint;
		this._endCallback = endCallback;
		this._timeMovement = timeMovement;
		this._endFocus = endFocus;
		this._callbackThrowCage = endCallbackThrow;
		this._nmcE = Camera.main.GetComponent<NodeMapCameraEffects>();
		this._nmcE.SetZoom(1f);
		this._dBE = (UnityEngine.Object.Instantiate(Resources.Load("DialogNodeMapGUI")) as GameObject).GetComponent<DialogBoxEffect>();
		GameObject gameObject = new GameObject("Panel");
		UIPanel uipanel = gameObject.AddComponent<UIPanel>();
		uipanel.depth = 42;
		gameObject.transform.SetParent(endFocus.transform.parent.parent);
		gameObject.transform.localPosition = Vector3.up;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUIScreenShot"));
		this._dBE.transform.SetParent(gameObject.transform);
		this._dBE.transform.localScale = Vector3.one * 0.6f;
		this._startPoint = base.transform.position + Vector3.up;
		base.transform.position = this._startPointPlayer;
		this._cage = cage;
		this._dBE.GetComponent<DialogEffectText>().EnableTopPeack();
		if (GameData.Instance.CurrentCampaignId == GameData.Instance.GetGlobalByKey("episode_funnel_boss_node_map", "episode_2").AsString)
		{
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroGoNodeMapFlora);
		}
	}

	// Token: 0x06005D01 RID: 23809 RVA: 0x001A9368 File Offset: 0x001A7568
	private void UpdateWaitDown()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.15f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.WAIT_L_BOSS;
			this._dBE.transform.position = base.transform.position + Vector3.right * 0.45f - Vector3.up * 0.05f;
			this._dBE.InitPosition();
			this._dBE.StartEffect(false);
			this.PlayDefaultButton(0f);
			this._dBE.GetComponent<DialogEffectText>().InitEffectKeyText("tid_intro_b_nodemap");
			this._startPoint = base.transform.position;
		}
	}

	// Token: 0x06005D02 RID: 23810 RVA: 0x001A943C File Offset: 0x001A763C
	private void PlayDefaultButton(float delay)
	{
		Action action = delegate()
		{
			MasterAudio.PlaySoundAndForget(ButtonSoundOnClick.ButtonSound.UIDefaultButton.ToString(), 1f, null, 0f, null);
		};
		if (delay > 0f)
		{
			base.StartCoroutine(this.OnPlayDefault(delay, action));
		}
		else
		{
			action();
		}
	}

	// Token: 0x06005D03 RID: 23811 RVA: 0x001A948C File Offset: 0x001A768C
	private IEnumerator OnPlayDefault(float delay, Action c)
	{
		yield return new WaitForSeconds(delay);
		if (c != null)
		{
			c();
		}
		yield break;
	}

	// Token: 0x06005D04 RID: 23812 RVA: 0x001A94BC File Offset: 0x001A76BC
	private void UpdateLeft()
	{
		this._delta += Time.deltaTime;
		float num = this._timeMovement * 0.3f;
		if (this._delta >= num)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.DOWN_CAGE;
			base.transform.position = Vector3.Lerp(this._startPoint, this._endPoint + Vector3.up * 0.2f, 1f);
		}
		else
		{
			base.transform.position = Vector3.Lerp(this._startPoint, this._endPoint + Vector3.up * 0.2f, this._delta / num);
			base.transform.position += Mathf.Sin(3.1415927f * (this._delta / (num * 0.5f))) * Vector3.up * 0.1f;
		}
	}

	// Token: 0x06005D05 RID: 23813 RVA: 0x001A95BC File Offset: 0x001A77BC
	private void UpdateWSecondMovement()
	{
		this._delta += Time.deltaTime;
		float num = this._timeMovement * 0.3f / 2f;
		if (this._delta >= num)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.DOWN_CAGE;
			base.transform.position = Vector3.Lerp(this._startPoint, this._endPoint + Vector3.up * 0.2f, 1f);
			this._startPoint = base.transform.position;
		}
		else
		{
			base.transform.position = Vector3.Lerp(this._startPoint, this._endPoint + Vector3.up * 0.2f, this._delta / num);
			base.transform.position += Mathf.Sin(3.1415927f * (this._delta / (num * 0.5f))) * Vector3.up * 0.1f;
		}
	}

	// Token: 0x06005D06 RID: 23814 RVA: 0x001A96D4 File Offset: 0x001A78D4
	private void UpdateCleanText()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.3f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.WAIT_L_BOSS;
			this.PlayDefaultButton(0f);
			this._dBE.GetComponent<DialogEffectText>().InitEffectKeyText("tid_intro_b_nodemap_b");
		}
	}

	// Token: 0x06005D07 RID: 23815 RVA: 0x001A973C File Offset: 0x001A793C
	private void UpdateWaitSecondText()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.3f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.LEFT_MIDDLE;
			this._dBE.StartEffect(true);
		}
	}

	// Token: 0x06005D08 RID: 23816 RVA: 0x001A9790 File Offset: 0x001A7990
	private void UpdateDownCage()
	{
		this._delta = 0f;
		this._phase = CoreographyBossNodeMap.PhaseMovement.WAIT_L;
		this._callbackThrowCage();
		this._startPoint = this._cage.transform.position;
	}

	// Token: 0x06005D09 RID: 23817 RVA: 0x001A97C8 File Offset: 0x001A79C8
	private void UpdateWaitLeft()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.3f * 0.25f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.UP;
			this._startPoint = base.transform.position;
			this._cage.transform.position = Vector3.Lerp(this._startPoint, this._endPoint - Vector3.up * 0.2f, 1f);
			iTween.ShakePosition(this._cage, iTween.Hash(new object[]
			{
				"amount",
				Vector3.up * 0.01f,
				"time",
				0.4f,
				"islocal",
				false
			}));
			this._endPoint += Vector3.right * 2f;
		}
		else
		{
			float num = Mathf.Clamp(this._delta / (this._timeMovement * 0.3f * 0.25f), 0f, 1f);
			num *= num;
			this._cage.transform.position = Vector3.Lerp(this._startPoint, this._endPoint - Vector3.up * 0.2f, num);
		}
	}

	// Token: 0x06005D0A RID: 23818 RVA: 0x001A9948 File Offset: 0x001A7B48
	private void UpdateUp()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.2f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.END_FOCUS;
			this._startPoint = Camera.main.transform.position;
			this._nmcE.SetBoss(null);
			base.transform.position = Vector3.Lerp(this._startPoint, this._endPoint, 1f);
		}
		else
		{
			base.transform.position = Vector3.Lerp(this._startPoint, this._endPoint, this._delta / (this._timeMovement * 0.2f));
		}
	}

	// Token: 0x06005D0B RID: 23819 RVA: 0x001A9A08 File Offset: 0x001A7C08
	private void UpdateEndFocus()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.2f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.WAIT_END_FOCUS;
			this._dBE.transform.position = this._endFocus.transform.position + Vector3.up * 0.2f + Vector3.right * 0.2f;
			this._dBE.InitPosition();
			this._dBE.StartEffect(false);
			this._dBE.GetComponent<DialogEffectText>().EnableBottomPeack();
			this.PlayDefaultButton(0.25f);
			this._dBE.GetComponent<DialogEffectText>().InitEffectKeyText("tid_intro_p_nodemap");
			if (GameData.Instance.CurrentCampaignId == GameData.Instance.GetGlobalByKey("episode_funnel_boss_node_map", "episode_2").AsString)
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroFloraTalks);
			}
		}
		else
		{
			Camera.main.transform.position = Vector3.Lerp(this._startPoint, this._endFocus.transform.position + Vector3.up, this._delta / (this._timeMovement * 0.2f));
			this._nmcE.LimitsCamera();
		}
	}

	// Token: 0x06005D0C RID: 23820 RVA: 0x001A9B74 File Offset: 0x001A7D74
	private void WaitEndFocus()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.25f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.FOCUS_PLAYER;
			this._dBE.StartEffect(true);
		}
		Camera.main.transform.position = this._endFocus.transform.position + Vector3.up;
		this._nmcE.LimitsCamera();
	}

	// Token: 0x06005D0D RID: 23821 RVA: 0x001A9C00 File Offset: 0x001A7E00
	private void UpdateFocusDragon()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this._timeMovement * 0.15f)
		{
			this._delta = 0f;
			this._phase = CoreographyBossNodeMap.PhaseMovement.NONE;
			if (this._endCallback != null)
			{
				this._endCallback();
			}
		}
		Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, this._endFocus.transform.position, 1.6f * Time.deltaTime);
		this._nmcE.LimitsCamera();
	}

	// Token: 0x06005D0E RID: 23822 RVA: 0x001A9CA8 File Offset: 0x001A7EA8
	private void UpdatePhase()
	{
		switch (this._phase)
		{
		case CoreographyBossNodeMap.PhaseMovement.WAIT_D:
			this.UpdateWaitDown();
			break;
		case CoreographyBossNodeMap.PhaseMovement.WAIT_L:
			this.UpdateWaitLeft();
			break;
		case CoreographyBossNodeMap.PhaseMovement.WAIT_L_SECOND_TEXT:
			this.UpdateCleanText();
			break;
		case CoreographyBossNodeMap.PhaseMovement.LEFT_MIDDLE:
			this.UpdateLeft();
			break;
		case CoreographyBossNodeMap.PhaseMovement.WAIT_L_BOSS:
			this.UpdateWaitSecondText();
			break;
		case CoreographyBossNodeMap.PhaseMovement.DOWN_CAGE:
			this.UpdateDownCage();
			break;
		case CoreographyBossNodeMap.PhaseMovement.LEFT_END:
			this.UpdateWSecondMovement();
			break;
		case CoreographyBossNodeMap.PhaseMovement.UP:
			this.UpdateUp();
			break;
		case CoreographyBossNodeMap.PhaseMovement.END_FOCUS:
			this.UpdateEndFocus();
			break;
		case CoreographyBossNodeMap.PhaseMovement.WAIT_END_FOCUS:
			this.WaitEndFocus();
			break;
		case CoreographyBossNodeMap.PhaseMovement.FOCUS_PLAYER:
			this.UpdateFocusDragon();
			break;
		}
	}

	// Token: 0x06005D0F RID: 23823 RVA: 0x001A9D7C File Offset: 0x001A7F7C
	private void Update()
	{
		this.UpdatePhase();
	}

	// Token: 0x04004DC9 RID: 19913
	private const float kPercFirstMovement = 0.2f;

	// Token: 0x04004DCA RID: 19914
	private const float kPercDelay = 0.15f;

	// Token: 0x04004DCB RID: 19915
	private const float kPercSecondMovement = 0.4f;

	// Token: 0x04004DCC RID: 19916
	private const float kPercSecondDelay = 0.3f;

	// Token: 0x04004DCD RID: 19917
	private const float kPercThirdDelay = 0.15f;

	// Token: 0x04004DCE RID: 19918
	private const float kPercThirdMovement = 0.2f;

	// Token: 0x04004DCF RID: 19919
	private const float kOffsetPositionInCage = 0.2f;

	// Token: 0x04004DD0 RID: 19920
	private const float kLerpCameraDragon = 1.6f;

	// Token: 0x04004DD1 RID: 19921
	private float _timeMovement = 3f;

	// Token: 0x04004DD2 RID: 19922
	private GameObject _endFocus;

	// Token: 0x04004DD3 RID: 19923
	private Vector3 _startPointPlayer = Vector3.zero;

	// Token: 0x04004DD4 RID: 19924
	private Vector3 _startPoint = Vector3.zero;

	// Token: 0x04004DD5 RID: 19925
	private Vector3 _endPoint = Vector3.zero;

	// Token: 0x04004DD6 RID: 19926
	private Action _endCallback;

	// Token: 0x04004DD7 RID: 19927
	private Action _callbackThrowCage;

	// Token: 0x04004DD8 RID: 19928
	private float _delta;

	// Token: 0x04004DD9 RID: 19929
	private NodeMapCameraEffects _nmcE;

	// Token: 0x04004DDA RID: 19930
	private DialogBoxEffect _dBE;

	// Token: 0x04004DDB RID: 19931
	private GameObject _cage;

	// Token: 0x04004DDC RID: 19932
	private CoreographyBossNodeMap.PhaseMovement _phase = CoreographyBossNodeMap.PhaseMovement.WAIT_D;

	// Token: 0x02000C27 RID: 3111
	private enum PhaseMovement
	{
		// Token: 0x04004DDF RID: 19935
		DOWN,
		// Token: 0x04004DE0 RID: 19936
		WAIT_D,
		// Token: 0x04004DE1 RID: 19937
		WAIT_L,
		// Token: 0x04004DE2 RID: 19938
		WAIT_L_SECOND_TEXT,
		// Token: 0x04004DE3 RID: 19939
		LEFT_MIDDLE,
		// Token: 0x04004DE4 RID: 19940
		WAIT_L_BOSS,
		// Token: 0x04004DE5 RID: 19941
		WAIT_MIDDLE,
		// Token: 0x04004DE6 RID: 19942
		DOWN_CAGE,
		// Token: 0x04004DE7 RID: 19943
		LEFT_END,
		// Token: 0x04004DE8 RID: 19944
		UP,
		// Token: 0x04004DE9 RID: 19945
		END_FOCUS,
		// Token: 0x04004DEA RID: 19946
		WAIT_END_FOCUS,
		// Token: 0x04004DEB RID: 19947
		FOCUS_PLAYER,
		// Token: 0x04004DEC RID: 19948
		NONE
	}
}
