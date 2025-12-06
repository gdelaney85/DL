using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C2F RID: 3119
public class NodeMapCameraEffects : MonoBehaviour
{
	// Token: 0x17000B1E RID: 2846
	// (get) Token: 0x06005D49 RID: 23881 RVA: 0x001AB31C File Offset: 0x001A951C
	// (set) Token: 0x06005D48 RID: 23880 RVA: 0x001AB310 File Offset: 0x001A9510
	public bool FirtsTimetutorial
	{
		get
		{
			return this._firtsTimetutorial;
		}
		set
		{
			this._firtsTimetutorial = value;
		}
	}

	// Token: 0x06005D4A RID: 23882 RVA: 0x001AB324 File Offset: 0x001A9524
	private void OnDestroy()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.OnLockCamera -= this.SetLockCamera;
		}
	}

	// Token: 0x06005D4B RID: 23883 RVA: 0x001AB358 File Offset: 0x001A9558
	private void OnEnable()
	{
		this._firtsTimetutorial = false;
	}

	// Token: 0x06005D4C RID: 23884 RVA: 0x001AB364 File Offset: 0x001A9564
	private IEnumerator ApplyPan()
	{
		this._applyPan = false;
		yield return new WaitForSeconds(0.2f);
		this._offsetElasticity = Vector3.zero;
		this._maxOffsetElasticity = Vector3.zero;
		this._applyPan = true;
		yield break;
	}

	// Token: 0x17000B1F RID: 2847
	// (get) Token: 0x06005D4D RID: 23885 RVA: 0x001AB380 File Offset: 0x001A9580
	// (set) Token: 0x06005D4E RID: 23886 RVA: 0x001AB388 File Offset: 0x001A9588
	public bool IgnoreInput
	{
		get
		{
			return this._ignoreInput;
		}
		set
		{
			this._ignoreInput = value;
		}
	}

	// Token: 0x06005D4F RID: 23887 RVA: 0x001AB394 File Offset: 0x001A9594
	public void Init()
	{
		UIController.Instance.OnLockCamera -= this.SetLockCamera;
		UIController.Instance.OnLockCamera += this.SetLockCamera;
		string suffix = string.Empty;
		if (ScreenResolution.Instance.IsAspectRatioBaseMobile)
		{
			this._maxScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_out", this._maxScaleZoom);
			this._minScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_in", this._minScaleZoom);
			this._defaultScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_default", this._defaultScaleZoom);
			suffix = "_mobile";
		}
		else
		{
			this._maxScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_out_ipad", this._maxScaleZoom);
			this._minScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_in_ipad", this._minScaleZoom);
			this._defaultScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_default_ipad", this._defaultScaleZoom);
			suffix = "_tablet";
		}
		this._orthoZoomSpeed = GameData.Instance.GetGlobalNodeMapByKey("speed_zoom_nodemap_camera", this._orthoZoomSpeed);
		this._orthoZoomSpeed = ((!RenderData.IsLowDevice) ? GameData.Instance.GetGlobalNodeMapByKey("speed_zoom_nodemap_camera_hd", this._orthoZoomSpeed) : this._orthoZoomSpeed);
		this._speedPanZoomIn = GameData.Instance.GetGlobalNodeMapByKey("speed_pan_zoom_in_nodemap_camera", this._speedPanZoomIn);
		this._speedPanZoomOut = GameData.Instance.GetGlobalNodeMapByKey("speed_pan_zoom_out_nodemap_camera", this._speedPanZoomOut);
		this._elasticity = GameData.Instance.GetGlobalNodeMapByKey("elasticity_spring_nodemap_camera", this._elasticity);
		this._elasticityPan = GameData.Instance.GetGlobalNodeMapByKey("elasticity_pan_nodemap_camera", this._elasticityPan);
		this._marginThreshold = GameData.Instance.GetGlobalNodeMapByKey("elasticity_spring_pan", this._marginThreshold);
		this.prevSize = ((!this.LoadCinematicBoss() && !ProxyPadController.Instance.PadControlManager.GamePadIsConnected()) ? this._defaultScaleZoom : this._maxScaleZoom);
		this._offsetElasticity = Vector3.zero;
		this._maxOffsetElasticity = Vector3.zero;
		this._lastPosition = Vector3.one * -10000f;
		base.StartCoroutine(this.ApplyPan());
		this._camera3d = base.transform.GetChild(0).GetComponent<Camera>();
		this._camera2dTop = base.transform.GetChild(1).GetComponent<Camera>();
		this.AssignMargins(suffix);
		this.InitPlayer();
		this.InitCamera();
		this.CheckPrioritiesInNodeMap();
		if (this.LoadCinematicBoss())
		{
			UIController.Instance.LockCamera(false, false);
		}
		else if (!UIController.Instance.HasViewControllersOpeneded())
		{
			UIController.Instance.UnlockCamera(false);
		}
		else
		{
			UIController.Instance.LockCamera(false, false);
		}
	}

	// Token: 0x06005D50 RID: 23888 RVA: 0x001AB664 File Offset: 0x001A9864
	private void InitPlayer()
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			this._player = SharedDataDragon.Instance.nodeMapController.Player;
		}
	}

	// Token: 0x06005D51 RID: 23889 RVA: 0x001AB69C File Offset: 0x001A989C
	private void InitCamera()
	{
		this.MainCamera.orthographicSize = this._defaultScaleZoom;
		this._camera3d.orthographicSize = this._defaultScaleZoom;
		this._camera2dTop.orthographicSize = this._defaultScaleZoom;
		if (this._player != null)
		{
			if (SharedDataDragon.Instance.nodeMapController.NodemapUnlocked)
			{
				this.MainCamera.transform.position = this._player.transform.position;
			}
			else
			{
				this.MainCamera.transform.position = SharedDataDragon.Instance.nodeMapController.nodemapContainer.transform.position;
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			this.GetMaxPositionsCameraWithZooms(ref num, ref num2, ref num3, ref num4);
			Vector3 localPosition = this.MainCamera.transform.localPosition;
			localPosition.x = Mathf.Min(localPosition.x, num2 + num2 * this._marginThreshold);
			localPosition.x = Mathf.Max(localPosition.x, num + num * this._marginThreshold);
			localPosition.y = Mathf.Min(localPosition.y, num3 + num3 * this._marginThreshold);
			localPosition.y = Mathf.Max(localPosition.y, num4 + num4 * this._marginThreshold);
			this.MainCamera.transform.localPosition = localPosition;
		}
	}

	// Token: 0x06005D52 RID: 23890 RVA: 0x001AB810 File Offset: 0x001A9A10
	private void AssignMargins(string suffix)
	{
		this._marginLeftZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_left_zoom_in" + suffix, 0f);
		this._marginRightZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_right_zoom_in" + suffix, 0f);
		this._marginTopZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_top_zoom_in" + suffix, 0f);
		this._marginBottomZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_down_zoom_in" + suffix, 0f);
		this._marginLeftZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_left_zoom_out" + suffix, 0f);
		this._marginRightZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_right_zoom_out" + suffix, 0f);
		this._marginTopZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_top_zoom_out" + suffix, 0f);
		this._marginBottomZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_down_zoom_out" + suffix, 0f);
	}

	// Token: 0x06005D53 RID: 23891 RVA: 0x001AB920 File Offset: 0x001A9B20
	private bool LoadCinematicBoss()
	{
		return UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId);
	}

	// Token: 0x06005D54 RID: 23892 RVA: 0x001AB938 File Offset: 0x001A9B38
	private void CheckPrioritiesInNodeMap()
	{
		if (!TutorialManager.Instance)
		{
			return;
		}
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			if (TutorialManager.Instance.GetTypeTutorial() == TutorialManager.Tutorials.DRAGON_BUY)
			{
				TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			}
			return;
		}
		SharedDataDragon instance = SharedDataDragon.Instance;
		NodemapScenesController instance2 = NodemapScenesController.Instance;
		if (instance.HasMoveOn)
		{
			if (!this._walk && !this._openplay)
			{
				this._walk = true;
				instance.nodeMapController.StartWalkDragon();
			}
			return;
		}
		if (!this._walk && !this._openplay && this.LoadCinematicBoss())
		{
			this._openplay = true;
			this._firtsTimetutorial = true;
			this._ignoreInput = true;
			instance.nodeMapController.ExecuteCinematic(delegate
			{
				this._openplay = false;
				this._firtsTimetutorial = false;
				this._ignoreInput = false;
				this.CheckPrioritiesInNodeMap();
			});
		}
		else if (NodeMapHelper.ContinuingCampaign)
		{
			this.OpenLevelPopup(NodeMapHelper.OverrideCurrentLevel);
			NodeMapHelper.ContinuingCampaign = false;
		}
		else if (!this._openplay && !this._openNoLives && (this._walk || (instance.GoToCampaignData && NodeMapHelper.IsFirstSessionEpisodes())) && instance2 != null && instance2.CanShowPopup(null) == null)
		{
			if (UserState.Instance.HasNoLives && ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives))
			{
				this._openNoLives = true;
				PopupEffectNoLivesWatchVideoAd popupEffectNoLivesWatchVideoAd = instance.nodeMapPopUpController.ShowPopUpNoLivesWatchVideo();
				popupEffectNoLivesWatchVideoAd.SetOnCloseDelegate(delegate(bool openedVideo)
				{
					if (!openedVideo && SharedDataDragon.Instance.CanRecommendFacebookConnect())
					{
						UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
					}
				});
			}
			else
			{
				CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
				if (currentCampaign != null && !currentCampaign.IsLocked)
				{
					int clickedLevel = instance.nodeMapController.GetClickedLevel();
					this.OpenLevelPopup(clickedLevel);
				}
			}
		}
		else if (!NodeMapHelper.IsFirstSessionEpisodes() && instance.CanOpenPopupAfterEvent() && (!this._openplay || !this._openNoLives))
		{
			GameData.Instance.GetPriorityPopupData().OpenPopups();
		}
	}

	// Token: 0x06005D55 RID: 23893 RVA: 0x001ABB5C File Offset: 0x001A9D5C
	public void OpenLevelPopup(int level)
	{
		SharedDataDragon instance = SharedDataDragon.Instance;
		this.OpenedPlay();
		instance.OpenPopupAfterEvent(false);
		instance.nodeMapPopUpController.OpenPlay(level);
	}

	// Token: 0x06005D56 RID: 23894 RVA: 0x001ABB88 File Offset: 0x001A9D88
	public void OpenedPlay()
	{
		this._openplay = true;
		this._walk = false;
		SharedDataDragon.Instance.GoToCampaignData = false;
	}

	// Token: 0x06005D57 RID: 23895 RVA: 0x001ABBA4 File Offset: 0x001A9DA4
	private void CheckFollowDragon()
	{
		if (SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapController != null && SharedDataDragon.Instance.nodeMapController.MovingPlayer() && this._player)
		{
			this.MainCamera.transform.position = Vector3.Lerp(this.MainCamera.transform.position, this._player.transform.position, 0.99f);
		}
	}

	// Token: 0x06005D58 RID: 23896 RVA: 0x001ABC30 File Offset: 0x001A9E30
	private void CheckFollowBoss()
	{
		if (SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapController != null && this._boss)
		{
			this.MainCamera.transform.position = Vector3.Lerp(this.MainCamera.transform.position, this._boss.transform.position + Vector3.up, 0.9f);
		}
	}

	// Token: 0x06005D59 RID: 23897 RVA: 0x001ABCB0 File Offset: 0x001A9EB0
	private void Update()
	{
		this.CheckPrioritiesInNodeMap();
		this.CheckFollowDragon();
		this.CheckFollowBoss();
		if (!this._ignoreInput && base.enabled)
		{
			this.CheckZoom();
			if (!this._applyZoom)
			{
				this.CheckPan();
			}
			this.CheckSpring();
		}
		this.CheckFollowPointer();
		this.LimitsCamera();
	}

	// Token: 0x06005D5A RID: 23898 RVA: 0x001ABD10 File Offset: 0x001A9F10
	private void CheckFollowPointer()
	{
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			IPadNavigationUI padNavigation = ProxyPadController.Instance.PadNavigation;
			if (padNavigation.highlightController.TypeHightLight == TypeHightLightEnum.NODE && padNavigation.focusObject != null)
			{
				this.MainCamera.transform.position = Vector3.Lerp(this.MainCamera.transform.position, padNavigation.focusObject.transform.position, 0.01f);
			}
		}
	}

	// Token: 0x06005D5B RID: 23899 RVA: 0x001ABD98 File Offset: 0x001A9F98
	public void SetZoom(float lerp)
	{
		this.MainCamera.orthographicSize = Mathf.Lerp(this._minScaleZoom, this._maxScaleZoom, lerp);
		this._camera3d.orthographicSize = this.MainCamera.orthographicSize;
		this._camera2dTop.orthographicSize = this.MainCamera.orthographicSize;
	}

	// Token: 0x06005D5C RID: 23900 RVA: 0x001ABDF0 File Offset: 0x001A9FF0
	public void SetDirectZoom(float zoom)
	{
		this.MainCamera.orthographicSize = zoom;
		this._camera3d.orthographicSize = this.MainCamera.orthographicSize;
		this._camera2dTop.orthographicSize = this.MainCamera.orthographicSize;
	}

	// Token: 0x06005D5D RID: 23901 RVA: 0x001ABE38 File Offset: 0x001AA038
	public void FreezeCameraInCinematic()
	{
		this._ignoreInput = true;
	}

	// Token: 0x06005D5E RID: 23902 RVA: 0x001ABE44 File Offset: 0x001AA044
	public float GetLerpSizeOrthographicCamera()
	{
		float orthographicSize = this.MainCamera.orthographicSize;
		return 1f - (orthographicSize - this._maxScaleZoom) / (this._minScaleZoom - this._maxScaleZoom);
	}

	// Token: 0x06005D5F RID: 23903 RVA: 0x001ABE7C File Offset: 0x001AA07C
	public void SetBoss(GameObject boss)
	{
		this._boss = boss;
	}

	// Token: 0x06005D60 RID: 23904 RVA: 0x001ABE88 File Offset: 0x001AA088
	private void ZoomInEditor()
	{
		if (Input.GetKeyDown(KeyCode.Minus))
		{
			float num = 0.1f + this.MainCamera.GetComponent<Camera>().orthographicSize;
			num = Mathf.Max(num, this._minScaleZoom);
			num = Mathf.Min(num, this._maxScaleZoom);
			this.SetZoom(num);
			base.StopCoroutine(this.CanApplyPan());
			this._applyZoom = true;
		}
		else if (Input.GetKeyDown(KeyCode.Plus))
		{
			float num2 = this.MainCamera.GetComponent<Camera>().orthographicSize - 0.1f;
			num2 = Mathf.Max(num2, this._minScaleZoom);
			num2 = Mathf.Min(num2, this._maxScaleZoom);
			this.SetZoom(num2);
			this._applyZoom = true;
			base.StopCoroutine(this.CanApplyPan());
		}
		else if (this._applyZoom)
		{
			base.StartCoroutine(this.CanApplyPan());
		}
	}

	// Token: 0x06005D61 RID: 23905 RVA: 0x001ABF68 File Offset: 0x001AA168
	private void ZoomMobile()
	{
		if (Input.touchCount == 2)
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			if (touch.phase == TouchPhase.Moved && touch2.phase == TouchPhase.Moved)
			{
				Vector2 a = touch.position - touch.deltaPosition;
				Vector2 b = touch2.position - touch2.deltaPosition;
				float magnitude = (a - b).magnitude;
				float magnitude2 = (touch.position - touch2.position).magnitude;
				float num = magnitude - magnitude2;
				float num2 = this.MainCamera.orthographicSize;
				num2 += num * this._orthoZoomSpeed * Time.deltaTime;
				num2 = Mathf.Max(num2, this._minScaleZoom);
				num2 = Mathf.Min(num2, this._maxScaleZoom);
				this.SetDirectZoom(num2);
				this._applyZoom = true;
				base.StopCoroutine(this.CanApplyPan());
			}
			else if (touch.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Ended)
			{
				base.StartCoroutine(this.CanApplyPan());
			}
		}
		else if (this._applyZoom)
		{
			base.StartCoroutine(this.CanApplyPan());
		}
	}

	// Token: 0x06005D62 RID: 23906 RVA: 0x001AC0AC File Offset: 0x001AA2AC
	private void CheckZoom()
	{
		this.ZoomMobile();
	}

	// Token: 0x06005D63 RID: 23907 RVA: 0x001AC0B4 File Offset: 0x001AA2B4
	private IEnumerator CanApplyPan()
	{
		yield return new WaitForSeconds(0.1f);
		if (this._applyZoom)
		{
			this._applyZoom = false;
		}
		yield break;
	}

	// Token: 0x06005D64 RID: 23908 RVA: 0x001AC0D0 File Offset: 0x001AA2D0
	private void MovePan(Vector3 delta)
	{
		if (this._lastPosition.x > -5000f && this._applyPan)
		{
			this._offsetElasticity += this.getNewMovement(delta * -1f);
			this._maxOffsetElasticity = this._offsetElasticity;
		}
	}

	// Token: 0x06005D65 RID: 23909 RVA: 0x001AC12C File Offset: 0x001AA32C
	public void LimitsCamera()
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		this.GetMaxPositionsCameraWithZooms(ref num, ref num2, ref num3, ref num4);
		Vector3 localPosition = this.MainCamera.transform.localPosition;
		localPosition.x = Mathf.Min(localPosition.x, num2 + num2 * this._marginThreshold);
		localPosition.x = Mathf.Max(localPosition.x, num + num * this._marginThreshold);
		localPosition.y = Mathf.Min(localPosition.y, num3 + num3 * this._marginThreshold);
		localPosition.y = Mathf.Max(localPosition.y, num4 + num4 * this._marginThreshold);
		this.MainCamera.transform.localPosition = localPosition;
	}

	// Token: 0x06005D66 RID: 23910 RVA: 0x001AC1F8 File Offset: 0x001AA3F8
	private Vector3 getNewMovement(Vector3 deltaNormalized)
	{
		Vector3 result = Vector4.zero;
		float num = this.GetLerpSizeOrthographicCamera();
		num = Mathf.Lerp(this._speedPanZoomOut, this._speedPanZoomIn, num);
		result.x = deltaNormalized.x * num * ScreenResolution.Instance.GetFactorToMoveInScreenWidth();
		result.y = deltaNormalized.y * num * ScreenResolution.Instance.GetFactorToMoveInScreenHeight();
		return result;
	}

	// Token: 0x06005D67 RID: 23911 RVA: 0x001AC264 File Offset: 0x001AA464
	private void CheckPanInMobile()
	{
		if (Input.touchCount == 1)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase != TouchPhase.Moved)
			{
				this._lastPosition = touch.position;
			}
			else if (touch.phase == TouchPhase.Moved)
			{
				Vector3 delta = touch.deltaPosition;
				Vector3 vector = new Vector3(touch.position.x, touch.position.y, 0f);
				delta = vector - this._lastPosition;
				this.MovePan(delta);
				this._lastPosition = vector;
			}
		}
	}

	// Token: 0x06005D68 RID: 23912 RVA: 0x001AC308 File Offset: 0x001AA508
	private void CheckPanInEditor()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this._lastPosition = Input.mousePosition;
		}
		if (Input.GetMouseButton(0))
		{
			Vector3 delta = Vector3.zero;
			delta = Input.mousePosition - this._lastPosition;
			this.MovePan(delta);
			this._lastPosition = Input.mousePosition;
		}
	}

	// Token: 0x06005D69 RID: 23913 RVA: 0x001AC360 File Offset: 0x001AA560
	private void CheckPan()
	{
		this.CheckPanInMobile();
		if (this._maxOffsetElasticity.sqrMagnitude > 0f)
		{
			this.MainCamera.transform.localPosition += this._offsetElasticity;
			this._offsetElasticity = Vector3.Lerp(this._offsetElasticity, Vector3.zero, this._elasticityPan * Mathf.Max(0.15f, this._offsetElasticity.sqrMagnitude / this._maxOffsetElasticity.sqrMagnitude));
		}
	}

	// Token: 0x06005D6A RID: 23914 RVA: 0x001AC3E8 File Offset: 0x001AA5E8
	private void GetMaxPositionsCameraWithZooms(ref float marginLeft, ref float marginRight, ref float marginTop, ref float marginBottom)
	{
		float lerpSizeOrthographicCamera = this.GetLerpSizeOrthographicCamera();
		float num = 1f - this._marginThreshold;
		marginLeft = Mathf.Lerp(this._marginLeftZoomIn, this._marginLeftZoomOut, lerpSizeOrthographicCamera) * num;
		marginRight = Mathf.Lerp(this._marginRightZoomIn, this._marginRightZoomOut, lerpSizeOrthographicCamera) * num;
		marginTop = Mathf.Lerp(this._marginTopZoomIn, this._marginTopZoomOut, lerpSizeOrthographicCamera) * num;
		marginBottom = Mathf.Lerp(this._marginBottomZoomIn, this._marginBottomZoomOut, lerpSizeOrthographicCamera) * num;
	}

	// Token: 0x06005D6B RID: 23915 RVA: 0x001AC464 File Offset: 0x001AA664
	private void CheckSpring()
	{
		Vector3 localPosition = this.MainCamera.transform.localPosition;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		this.GetMaxPositionsCameraWithZooms(ref num, ref num2, ref num3, ref num4);
		if (localPosition.x < num)
		{
			localPosition.x = Mathf.Lerp(localPosition.x, num, this._elasticity);
		}
		else if (localPosition.x > num2)
		{
			localPosition.x = Mathf.Lerp(localPosition.x, num2, this._elasticity);
		}
		if (localPosition.y > num3)
		{
			localPosition.y = Mathf.Lerp(localPosition.y, num3, this._elasticity);
		}
		else if (localPosition.y < num4)
		{
			localPosition.y = Mathf.Lerp(localPosition.y, num4, this._elasticity);
		}
		this.MainCamera.transform.localPosition = localPosition;
	}

	// Token: 0x06005D6C RID: 23916 RVA: 0x001AC564 File Offset: 0x001AA764
	private void SetLockCamera(bool value, bool disableCamera, bool resetPos)
	{
		if (this.IgnoreInput == value || base.transform == null)
		{
			return;
		}
		if (!value && resetPos)
		{
			base.transform.localPosition = this.prevPosition;
			this.SetDirectZoom(this.prevSize);
		}
		else
		{
			this.prevSize = base.GetComponent<Camera>().orthographicSize;
			this.prevPosition = base.transform.localPosition;
			if (resetPos)
			{
				this.SetDirectZoom(this._defaultScaleZoom);
				base.transform.localPosition = Vector3.zero;
			}
		}
		this.IgnoreInput = value;
		if (disableCamera)
		{
			base.enabled = !value;
		}
	}

	// Token: 0x04004E08 RID: 19976
	private const float kStartBadPosition = -5000f;

	// Token: 0x04004E09 RID: 19977
	private const float kFactorStartZoom = 1.5f;

	// Token: 0x04004E0A RID: 19978
	private const float kStopElasticity = 0f;

	// Token: 0x04004E0B RID: 19979
	private const float kFactorSpeedMinPan = 0.15f;

	// Token: 0x04004E0C RID: 19980
	private float _maxScaleZoom = 1f;

	// Token: 0x04004E0D RID: 19981
	private float _minScaleZoom = 0.8f;

	// Token: 0x04004E0E RID: 19982
	private float _defaultScaleZoom = 1f;

	// Token: 0x04004E0F RID: 19983
	private float _orthoZoomSpeed = 0.1f;

	// Token: 0x04004E10 RID: 19984
	private float _speedPanZoomIn = 0.0635f;

	// Token: 0x04004E11 RID: 19985
	private float _speedPanZoomOut = 0.189f;

	// Token: 0x04004E12 RID: 19986
	private float _elasticity = 0.1f;

	// Token: 0x04004E13 RID: 19987
	private float _elasticityPan = 0.4f;

	// Token: 0x04004E14 RID: 19988
	private float _marginThreshold = 0.85f;

	// Token: 0x04004E15 RID: 19989
	private bool _applyZoom;

	// Token: 0x04004E16 RID: 19990
	private bool _ignoreInput;

	// Token: 0x04004E17 RID: 19991
	public Camera MainCamera;

	// Token: 0x04004E18 RID: 19992
	private Vector3 _offsetElasticity = Vector3.zero;

	// Token: 0x04004E19 RID: 19993
	private Vector3 _maxOffsetElasticity = Vector3.zero;

	// Token: 0x04004E1A RID: 19994
	private Vector3 _restorePosition;

	// Token: 0x04004E1B RID: 19995
	private Vector3 _newPosition;

	// Token: 0x04004E1C RID: 19996
	private Camera _camera3d;

	// Token: 0x04004E1D RID: 19997
	private Camera _camera2dTop;

	// Token: 0x04004E1E RID: 19998
	private bool _walk;

	// Token: 0x04004E1F RID: 19999
	private bool _firtsTimetutorial;

	// Token: 0x04004E20 RID: 20000
	private bool _openplay;

	// Token: 0x04004E21 RID: 20001
	private bool _openNoLives;

	// Token: 0x04004E22 RID: 20002
	private Vector3 _lastPosition = Vector3.one * -10000f;

	// Token: 0x04004E23 RID: 20003
	private bool _applyPan;

	// Token: 0x04004E24 RID: 20004
	private Vector3 prevPosition;

	// Token: 0x04004E25 RID: 20005
	private float prevSize = 1f;

	// Token: 0x04004E26 RID: 20006
	private float _marginLeftZoomOut = -1000f;

	// Token: 0x04004E27 RID: 20007
	private float _marginRightZoomOut = 1000f;

	// Token: 0x04004E28 RID: 20008
	private float _marginTopZoomOut = 1000f;

	// Token: 0x04004E29 RID: 20009
	private float _marginBottomZoomOut = -1000f;

	// Token: 0x04004E2A RID: 20010
	private float _marginLeftZoomIn = -1000f;

	// Token: 0x04004E2B RID: 20011
	private float _marginRightZoomIn = 1000f;

	// Token: 0x04004E2C RID: 20012
	private float _marginTopZoomIn = -1000f;

	// Token: 0x04004E2D RID: 20013
	private float _marginBottomZoomIn = 1000f;

	// Token: 0x04004E2E RID: 20014
	private GameObject _player;

	// Token: 0x04004E2F RID: 20015
	public GameObject _boss;
}
