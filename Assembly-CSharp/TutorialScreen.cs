using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D74 RID: 3444
public class TutorialScreen : MonoBehaviour
{
	// Token: 0x060067B9 RID: 26553 RVA: 0x001E6080 File Offset: 0x001E4280
	public void ReloadInfoScene(TutorialStepData step, bool hideLabelSkip, string textMentor, string nameElementToPoint, bool hasCreateInstance, float scaleFactor, bool forceDisappearElement, GameObject objectToPoint = null)
	{
		this._step = step;
		this.ReloadInfo(step, hideLabelSkip, textMentor, hasCreateInstance, scaleFactor, forceDisappearElement, nameElementToPoint, objectToPoint);
	}

	// Token: 0x060067BA RID: 26554 RVA: 0x001E60A8 File Offset: 0x001E42A8
	private void Awake()
	{
		this.EnableTextures();
	}

	// Token: 0x060067BB RID: 26555 RVA: 0x001E60B0 File Offset: 0x001E42B0
	private void Start()
	{
		this.EnabledCamera(false);
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, new Action(this.TapSkip));
	}

	// Token: 0x060067BC RID: 26556 RVA: 0x001E60E4 File Offset: 0x001E42E4
	private void EnableTextures()
	{
		this.mentorTexture.mainTexture = (Resources.Load("mentor_dragon") as Texture);
		if (this.Arrow.mainTexture == null)
		{
			this.Arrow.mainTexture = (Resources.Load("gr-arrow-tutorial") as Texture);
		}
		this.backgroundMentorSprite.mainTexture = (Resources.Load("bg_mentor") as Texture);
	}

	// Token: 0x060067BD RID: 26557 RVA: 0x001E6158 File Offset: 0x001E4358
	private void DisableTextures()
	{
		if (this.mentorTexture.mainTexture != null)
		{
			Resources.UnloadAsset(this.mentorTexture.mainTexture);
			this.mentorTexture.mainTexture = null;
		}
		if (this.backgroundMentorSprite.mainTexture != null)
		{
			Resources.UnloadAsset(this.backgroundMentorSprite.mainTexture);
			this.backgroundMentorSprite.mainTexture = null;
		}
	}

	// Token: 0x060067BE RID: 26558 RVA: 0x001E61CC File Offset: 0x001E43CC
	private void ReloadInfo(TutorialStepData step, bool hideLabelSkip, string textMentor, bool hasCreateInstance, float scaleFactor, bool forceDisappearElement, string nameElementToPoint, GameObject objectToPoint = null)
	{
		UIRoot root = this.GetRoot(base.transform);
		Vector3 endPositionArrow = (Vector3.right * (float)root.manualWidth + (float)root.manualHeight * Vector3.up) * 5E-05f;
		Vector3 eulerAngles = this.Arrow.transform.rotation.eulerAngles;
		eulerAngles.z = step.RotationAngle;
		this.Arrow.transform.rotation = Quaternion.Euler(eulerAngles);
		this.Arrow.gameObject.SetActive(hideLabelSkip);
		this._loadSkipScreen = !hideLabelSkip;
		if (hideLabelSkip)
		{
			this.OnPositionArrow(nameElementToPoint, step.PositionArrow, endPositionArrow, step.RotationAngle, hasCreateInstance, scaleFactor, forceDisappearElement, objectToPoint);
		}
		else
		{
			this._canPressWidget = false;
			ProxyPadController.Instance.PadNavigation.DisableFocus();
			ProxyPadController.Instance.PadNavigation.LockPress();
			ProxyPadController.Instance.PadNavigation.LockMovement();
			base.StartCoroutine(this.EnableButton());
		}
		this.LabelMentor.SetText(textMentor, false);
		if (this.TutorialScreenPosition.gameObject.activeSelf)
		{
			this.TutorialScreenPosition.ReloadPositions(step);
		}
	}

	// Token: 0x060067BF RID: 26559 RVA: 0x001E6308 File Offset: 0x001E4508
	public UIRoot GetRoot(Transform t)
	{
		UIRoot component = t.GetComponent<UIRoot>();
		return (!component) ? this.GetRoot(t.parent) : component;
	}

	// Token: 0x060067C0 RID: 26560 RVA: 0x001E633C File Offset: 0x001E453C
	public void HideMentor()
	{
		this.mentorTexture.gameObject.SetActive(false);
		this.backgroundMentorSprite.enabled = false;
	}

	// Token: 0x060067C1 RID: 26561 RVA: 0x001E635C File Offset: 0x001E455C
	public void HideScreenMentor()
	{
		this.BackgroundWidget.gameObject.SetActive(false);
		this.Arrow.gameObject.SetActive(false);
		this.backgroundMentorSprite.gameObject.SetActive(false);
		Collider component = this._widgetToPoint.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = false;
		}
		Collider[] componentsInChildren = this._widgetToPoint.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
	}

	// Token: 0x060067C2 RID: 26562 RVA: 0x001E63E4 File Offset: 0x001E45E4
	public Transform GetWidgetToPoint()
	{
		return this._widgetToPoint;
	}

	// Token: 0x060067C3 RID: 26563 RVA: 0x001E63EC File Offset: 0x001E45EC
	public void TapToSkip()
	{
		if (!this._canPressWidget)
		{
			return;
		}
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
	}

	// Token: 0x060067C4 RID: 26564 RVA: 0x001E6408 File Offset: 0x001E4608
	private static float DegToRad(float degrees)
	{
		return 3.1415927f * degrees / 180f;
	}

	// Token: 0x060067C5 RID: 26565 RVA: 0x001E6418 File Offset: 0x001E4618
	public void ChangeLayerObject(ContainerStorageItem cSI)
	{
		base.StartCoroutine(this.OnChangeLayer(cSI));
	}

	// Token: 0x060067C6 RID: 26566 RVA: 0x001E6428 File Offset: 0x001E4628
	public void ChangesInContainer(TutorialStepData step, bool enabled)
	{
		switch (step.TypeTutorial)
		{
		case TutorialManager.Tutorials.DRAGON_UPGRADE:
		case TutorialManager.Tutorials.POTION_EXPERIENCE:
		case TutorialManager.Tutorials.CHANGE_EPISODE:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND:
		case TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE_SECOND:
		case TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE:
			this.ApplyChangesInScrollView(enabled);
			break;
		case TutorialManager.Tutorials.BOOSTER_STORAGE:
			if (step.NameClass == "TutorialStepUseBoosterStorage")
			{
				this.TutorialScreenPosition.gameObject.SetActive(false);
			}
			break;
		case TutorialManager.Tutorials.BOOSTER_ATTACK:
			this.ApplyChangesBoosterAttack(enabled);
			break;
		case TutorialManager.Tutorials.FIRST_SESSION:
		case TutorialManager.Tutorials.FAST_TRACK:
			this.ApplyChangesFirstSession(enabled);
			break;
		}
	}

	// Token: 0x060067C7 RID: 26567 RVA: 0x001E64EC File Offset: 0x001E46EC
	public void ForcePositionTextInWidget()
	{
		Vector3 position = this.TextMentorContainer.transform.position;
		UIRoot root = this.GetRoot(base.transform);
		if (root == null || this._widgetToPoint == null)
		{
			return;
		}
		position.x = this._widgetToPoint.transform.position.x;
		position.x += 0.001f * (float)root.manualWidth;
		this.TextMentorContainer.transform.position = position;
	}

	// Token: 0x060067C8 RID: 26568 RVA: 0x001E6580 File Offset: 0x001E4780
	private void ApplyChangesDailyGoals(bool enabled)
	{
		Vector3 worldCoordinatesInDifferentsCameras = PrototypeHelper.GetWorldCoordinatesInDifferentsCameras(NodemapScenesController.Instance.NodeMapGUI.cameraObj.GetComponent<Camera>(), this.cameraTutorial.GetComponent<Camera>(), this._widgetPrevious.transform.position);
		this._widgetToPoint.transform.position = worldCoordinatesInDifferentsCameras;
		this._widgetToPoint.transform.localPosition = this._widgetToPoint.transform.localPosition - 164f * Vector3.forward;
		float d = 1f;
		this._widgetToPoint.transform.localScale = Vector3.one * d / Camera.main.orthographicSize;
		this.Arrow.transform.position = this._widgetToPoint.transform.position;
		this.ReloadArrow();
	}

	// Token: 0x060067C9 RID: 26569 RVA: 0x001E6660 File Offset: 0x001E4860
	private void ApplyChangesBoosterAttack(bool enabled)
	{
	}

	// Token: 0x060067CA RID: 26570 RVA: 0x001E6664 File Offset: 0x001E4864
	private void ApplyChangesBoosterChest(bool enabled)
	{
	}

	// Token: 0x060067CB RID: 26571 RVA: 0x001E6668 File Offset: 0x001E4868
	private void ApplyChangesBoosterStorage(bool enabled)
	{
	}

	// Token: 0x060067CC RID: 26572 RVA: 0x001E666C File Offset: 0x001E486C
	private void ApplyChangesInScrollView(bool enabled)
	{
		if (this._widgetPrevious != null)
		{
			UIScrollView componentInParent = this._widgetPrevious.transform.GetComponentInParent<UIScrollView>();
			if (componentInParent)
			{
				componentInParent.enabled = enabled;
			}
		}
	}

	// Token: 0x060067CD RID: 26573 RVA: 0x001E66B0 File Offset: 0x001E48B0
	private void ApplyChangesFirstSession(bool enabled)
	{
		this.ApplyChangesInScrollView(enabled);
		if (!(this._widgetPrevious != null) || !(this._widgetToPoint != null) || !this._widgetPrevious.GetComponent<InitScreenGameCellController>() || !this._widgetToPoint.GetComponent<InitScreenGameCellController>())
		{
			if (this._widgetPrevious != null && this._widgetToPoint != null && this._widgetPrevious.GetComponent<InitScreenWorldCellController>() && this._widgetToPoint.GetComponent<InitScreenWorldCellController>())
			{
				InitScreenWorldCellController component = this._widgetPrevious.GetComponent<InitScreenWorldCellController>();
				InitScreenWorldCellController component2 = this._widgetToPoint.GetComponent<InitScreenWorldCellController>();
				component2.setInitGameModeTutorial(component.GameMode, component.IdCampaing);
			}
		}
	}

	// Token: 0x060067CE RID: 26574 RVA: 0x001E678C File Offset: 0x001E498C
	private void ApplyChangesDragonBuy(bool enabled)
	{
	}

	// Token: 0x060067CF RID: 26575 RVA: 0x001E6790 File Offset: 0x001E4990
	public void EnabledCamera(bool enabled)
	{
		if (!enabled)
		{
			if (UIController.Instance != null)
			{
				UIController.Instance.LockCamera(true, false);
			}
		}
		else if (UIController.Instance != null && !UIController.Instance.HasViewControllersOpeneded())
		{
			UIController.Instance.UnlockCamera(false);
		}
	}

	// Token: 0x060067D0 RID: 26576 RVA: 0x001E67F0 File Offset: 0x001E49F0
	public void ChangeDepthArrow(int depth)
	{
		this.Arrow.depth = depth;
	}

	// Token: 0x060067D1 RID: 26577 RVA: 0x001E6800 File Offset: 0x001E4A00
	public void ShowParticlesResources(ResourceData[] resources)
	{
		if (resources == null)
		{
			return;
		}
		this._coroutineParticle = base.StartCoroutine(this.ThrowParticles(resources));
	}

	// Token: 0x060067D2 RID: 26578 RVA: 0x001E681C File Offset: 0x001E4A1C
	private IEnumerator ThrowParticles(ResourceData[] resources)
	{
		yield return new WaitForSeconds(0.5f);
		for (int i = 0; i < resources.Length; i++)
		{
			this.ThrowParticle(resources[i]);
			yield return new WaitForSeconds(0.3f);
		}
		yield break;
	}

	// Token: 0x060067D3 RID: 26579 RVA: 0x001E6848 File Offset: 0x001E4A48
	public void StopCoroutineParticle()
	{
		if (this._coroutineParticle != null)
		{
			base.StopCoroutine(this._coroutineParticle);
			this._coroutineParticle = null;
		}
	}

	// Token: 0x060067D4 RID: 26580 RVA: 0x001E6868 File Offset: 0x001E4A68
	private void ThrowParticle(ResourceData resource)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelFeedResource")) as GameObject;
		gameObject.transform.SetParent(base.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel9"));
		gameObject.GetComponentInChildren<UILabel>().SetText(PrototypeHelper.FormatValueWithPoints(resource.Value), false);
		gameObject.GetComponentInChildren<UISprite>().spriteName = GameResourcesManager.GetIconResource(resource);
	}

	// Token: 0x060067D5 RID: 26581 RVA: 0x001E68F8 File Offset: 0x001E4AF8
	private void ApplyChangesDragonUpgrade(bool enabled)
	{
		float d = (!ScreenResolution.Instance.IsAspectRatioBaseMobile) ? 1.1f : 1.35f;
		this._widgetToPoint.transform.localScale = Vector3.one * d;
	}

	// Token: 0x060067D6 RID: 26582 RVA: 0x001E6940 File Offset: 0x001E4B40
	private IEnumerator OnChangeLayer(ContainerStorageItem cSI)
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.2f));
		GameObject g = cSI.GetItem();
		if (g)
		{
			g.transform.ChangeLayerAndChildrens(base.transform.gameObject.layer);
		}
		yield break;
	}

	// Token: 0x060067D7 RID: 26583 RVA: 0x001E696C File Offset: 0x001E4B6C
	private static Vector3 GetPositionOffset(Vector3 localPosition, float angleArrow)
	{
		Vector3 result = localPosition;
		if (angleArrow < 0f)
		{
			angleArrow = 360f - angleArrow;
		}
		float num = Mathf.Cos(TutorialScreen.DegToRad(angleArrow));
		float num2 = Mathf.Sin(TutorialScreen.DegToRad(angleArrow));
		if (num2 <= 0.001f && (double)num2 >= -0.001)
		{
			result.x = 0f;
		}
		else if (angleArrow > 180f)
		{
			result.x *= -1f;
		}
		if (num <= 0.001f && num >= 0f)
		{
			result.y = 0f;
		}
		else if (angleArrow > 90f && angleArrow < 270f)
		{
			result.y *= -1f;
		}
		result.y *= -1f;
		return result;
	}

	// Token: 0x060067D8 RID: 26584 RVA: 0x001E6A58 File Offset: 0x001E4C58
	private void ReloadArrow()
	{
		UIRoot root = this.GetRoot(base.transform);
		Vector3 positionArrow = this._step.PositionArrow;
		Vector3 b = positionArrow.x * (float)root.manualWidth * Vector3.right + positionArrow.y * (float)root.manualHeight * Vector3.up;
		this.Arrow.transform.position = this._widgetToPoint.transform.position;
		this.Arrow.transform.localPosition += b;
		Vector3 position = this.Arrow.transform.position;
		Vector3 endPositionArrow = (Vector3.right * (float)root.manualWidth + (float)root.manualHeight * Vector3.up) * 5E-05f;
		Vector3 eulerAngles = this.Arrow.transform.rotation.eulerAngles;
		eulerAngles.z = this._step.RotationAngle;
		this.Arrow.transform.rotation = Quaternion.Euler(eulerAngles);
		this.OnPositionArrowReload(position, endPositionArrow, this._step.RotationAngle);
	}

	// Token: 0x060067D9 RID: 26585 RVA: 0x001E6B90 File Offset: 0x001E4D90
	private void OnPositionArrowReload(Vector3 positionArrow, Vector3 endPositionArrow, float rotationArrow)
	{
		iTween.Stop(this.Arrow.gameObject);
		this._startPosition = positionArrow;
		this._endPosition = TutorialScreen.GetPositionOffset(endPositionArrow, rotationArrow);
		iTween.MoveTo(this.Arrow.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition + this._endPosition,
			"time",
			0.45f,
			"easetype",
			iTween.EaseType.easeOutCubic,
			"oncomplete",
			"OnRestart",
			"oncompletetarget",
			base.gameObject,
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x060067DA RID: 26586 RVA: 0x001E6C5C File Offset: 0x001E4E5C
	private void OnPositionArrow(string nameElementToPoint, Vector3 localPosition, Vector3 endPositionArrow, float rotationArrow, bool hasCreateInstance, float scaleFactor, bool forceDisappearElement, GameObject objectToPoint = null)
	{
		GameObject gameObject = (!(objectToPoint != null)) ? GameObject.Find(nameElementToPoint) : objectToPoint;
		if (gameObject)
		{
			iTween.Stop(gameObject, true);
			this.Arrow.transform.position = gameObject.transform.position;
			UIRoot root = this.GetRoot(gameObject.transform);
			Vector3 b = localPosition.x * (float)root.manualWidth * Vector3.right + localPosition.y * (float)root.manualHeight * Vector3.up;
			this.Arrow.transform.localPosition += b;
			if (hasCreateInstance)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation) as GameObject;
				gameObject2.name = gameObject.name;
				UIButton component = gameObject2.GetComponent<UIButton>();
				UIWidget component2 = gameObject2.GetComponent<UIWidget>();
				if (component2)
				{
					component2.depth = this.BackgroundWidget.depth + 1;
					component2.SetAnchor(null);
					if (gameObject.GetComponent<UIWidget>())
					{
						component2.width = gameObject.GetComponent<UIWidget>().width;
						component2.height = gameObject.GetComponent<UIWidget>().height;
					}
				}
				if (component)
				{
					component.isEnabled = true;
					component.GetComponent<Collider>().enabled = true;
					component.defaultColor = Color.white;
				}
				this._widgetPrevious = gameObject.transform;
				this._widgetPrevious.gameObject.SetActive(!forceDisappearElement);
				gameObject2.transform.parent = base.transform.FindChild("Panel");
				gameObject2.transform.localScale = Vector3.one * scaleFactor;
				gameObject2.transform.position = gameObject.transform.position;
				this._widgetToPoint = gameObject2.transform;
				this._widgetToChangeLayer = this.GetParentPanel(gameObject2.transform);
				UnityEngine.Object.DestroyImmediate(this.BackgroundWidget.GetComponent<UIButton>());
				this._widgetToChangeLayer.ChangeLayerAndChildrens(this.Arrow.gameObject.layer);
				ProxyPadController.Instance.PadNavigation.FocusForTutorial(this._widgetToPoint.gameObject);
			}
			else
			{
				this._canPressWidget = false;
				this.TutorialScreenPosition.gameObject.SetActive(false);
				this.BackgroundSprite.gameObject.SetActive(false);
				this._widgetPrevious = gameObject.transform;
				this._layer = this._widgetPrevious.gameObject.layer;
				if (!this._widgetPrevious.GetComponent<UIPanel>())
				{
					this._addedPanel = true;
					UIPanel uipanel = this._widgetPrevious.gameObject.AddComponent<UIPanel>();
					uipanel.depth = 120;
				}
				this.GetParentPanel(this._widgetPrevious).ChangeLayerAndChildrens(this.Arrow.gameObject.layer);
				ProxyPadController.Instance.PadNavigation.FocusForTutorial(this._widgetPrevious.gameObject);
			}
		}
		this._startPosition = this.Arrow.transform.position;
		this._endPosition = TutorialScreen.GetPositionOffset(endPositionArrow, rotationArrow);
		this.Arrow.transform.localScale = this._scaleEndArrow;
		iTween.MoveTo(this.Arrow.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition + this._endPosition,
			"time",
			0.45f,
			"easetype",
			iTween.EaseType.easeOutCubic,
			"oncomplete",
			"OnRestart",
			"oncompletetarget",
			base.gameObject,
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x060067DB RID: 26587 RVA: 0x001E7044 File Offset: 0x001E5244
	private IEnumerator EnableButton()
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
		this._canPressWidget = true;
		this.LabelSkip.SetKey("tid_tutorial_tap_to_skip", false);
		yield break;
	}

	// Token: 0x060067DC RID: 26588 RVA: 0x001E7060 File Offset: 0x001E5260
	private void OnRestart()
	{
		iTween.MoveTo(this.Arrow.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition,
			"time",
			0.45f,
			"easetype",
			iTween.EaseType.linear,
			"oncomplete",
			"OnStart",
			"oncompletetarget",
			base.gameObject,
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x060067DD RID: 26589 RVA: 0x001E70FC File Offset: 0x001E52FC
	private void OnStart()
	{
		iTween.MoveTo(this.Arrow.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition + this._endPosition,
			"time",
			0.45f,
			"delay",
			0f,
			"easetype",
			iTween.EaseType.easeOutCubic,
			"oncomplete",
			"OnRestart",
			"oncompletetarget",
			base.gameObject,
			"ignoretimescale",
			true
		}));
	}

	// Token: 0x060067DE RID: 26590 RVA: 0x001E71B8 File Offset: 0x001E53B8
	public void RestorePreviousStateLayers()
	{
		if (this._widgetToChangeLayer != null)
		{
			if (this._widgetPrevious != null)
			{
				if (this._addedPanel)
				{
					UnityEngine.Object.Destroy(this._widgetPrevious.GetComponent<UIPanel>());
					this._addedPanel = false;
				}
				this._widgetPrevious.gameObject.SetActive(true);
			}
			UnityEngine.Object.Destroy(this._widgetToChangeLayer.gameObject);
		}
		else if (this._widgetPrevious)
		{
			if (this._addedPanel)
			{
				UnityEngine.Object.Destroy(this._widgetPrevious.GetComponent<UIPanel>());
				this._addedPanel = false;
			}
			this.GetParentPanel(this._widgetPrevious).ChangeLayerAndChildrens(this._layer);
		}
	}

	// Token: 0x060067DF RID: 26591 RVA: 0x001E7278 File Offset: 0x001E5478
	public void SetSizeTooltipShip(string name)
	{
		TooltipResize componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<TooltipResize>(this._widgetToPoint.transform);
		if (componentInChildrenRecursive)
		{
			componentInChildrenRecursive.cam = this.cameraTutorial.GetComponent<Camera>();
			componentInChildrenRecursive.ZoomOut = 1f;
		}
	}

	// Token: 0x060067E0 RID: 26592 RVA: 0x001E72C0 File Offset: 0x001E54C0
	private void OnDestroy()
	{
		this.EnabledCamera(true);
		this.DisableTextures();
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, new Action(this.TapSkip));
	}

	// Token: 0x060067E1 RID: 26593 RVA: 0x001E72FC File Offset: 0x001E54FC
	public void FlipArrow()
	{
		Vector3 eulerAngles = this.Arrow.transform.rotation.eulerAngles;
		eulerAngles.z *= -1f;
		this.Arrow.transform.rotation = Quaternion.Euler(eulerAngles);
		this._endPosition.x = this._endPosition.x * -1f;
	}

	// Token: 0x060067E2 RID: 26594 RVA: 0x001E7364 File Offset: 0x001E5564
	private Transform GetParentPanel(Transform child)
	{
		if (child.GetComponent<UIPanel>() || child.parent == null)
		{
			return child;
		}
		return this.GetParentPanel(child.parent);
	}

	// Token: 0x060067E3 RID: 26595 RVA: 0x001E73A0 File Offset: 0x001E55A0
	private void TapSkip()
	{
		if (this._canPressWidget && this._loadSkipScreen)
		{
			this.TapToSkip();
		}
	}

	// Token: 0x04005946 RID: 22854
	private const float kScaleArrow = 0.8f;

	// Token: 0x04005947 RID: 22855
	private const float kTimeMovementArrow = 0.45f;

	// Token: 0x04005948 RID: 22856
	private const float kDelayMovementArrow = 0f;

	// Token: 0x04005949 RID: 22857
	public UISprite BackgroundSprite;

	// Token: 0x0400594A RID: 22858
	public UIWidget BackgroundWidget;

	// Token: 0x0400594B RID: 22859
	public UIWidget TextMentorContainer;

	// Token: 0x0400594C RID: 22860
	public UITexture mentorTexture;

	// Token: 0x0400594D RID: 22861
	public UITexture backgroundMentorSprite;

	// Token: 0x0400594E RID: 22862
	public UITexture Arrow;

	// Token: 0x0400594F RID: 22863
	public UILabel LabelSkip;

	// Token: 0x04005950 RID: 22864
	public UILabel LabelMentor;

	// Token: 0x04005951 RID: 22865
	public TutorialScreenPositionMentor TutorialScreenPosition;

	// Token: 0x04005952 RID: 22866
	private Transform _widgetToChangeLayer;

	// Token: 0x04005953 RID: 22867
	private Transform _widgetToPoint;

	// Token: 0x04005954 RID: 22868
	private Transform _widgetPrevious;

	// Token: 0x04005955 RID: 22869
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04005956 RID: 22870
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x04005957 RID: 22871
	private Vector3 _scaleEndArrow = Vector3.one;

	// Token: 0x04005958 RID: 22872
	private int _layer = -1;

	// Token: 0x04005959 RID: 22873
	public GameObject cameraTutorial;

	// Token: 0x0400595A RID: 22874
	private TutorialStepData _step;

	// Token: 0x0400595B RID: 22875
	private bool _addedPanel;

	// Token: 0x0400595C RID: 22876
	private bool _canPressWidget = true;

	// Token: 0x0400595D RID: 22877
	private bool _loadSkipScreen;

	// Token: 0x0400595E RID: 22878
	private Coroutine _coroutineParticle;
}
