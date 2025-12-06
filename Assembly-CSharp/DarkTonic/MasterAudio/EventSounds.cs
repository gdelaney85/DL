using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200020E RID: 526
	[AddComponentMenu("Dark Tonic/Master Audio/Event Sounds")]
	[AudioScriptOrder(-30)]
	public class EventSounds : MonoBehaviour, ICustomEventReceiver, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IDropHandler, IScrollHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, IMoveHandler, IInitializePotentialDragHandler, IBeginDragHandler, IEndDragHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x060010E1 RID: 4321 RVA: 0x000351FC File Offset: 0x000333FC
		private void Awake()
		{
			this._trans = base.transform;
			this._anim = base.GetComponent<Animator>();
			this._slider = base.GetComponent<Slider>();
			this._button = base.GetComponent<Button>();
			this._toggle = base.GetComponent<Toggle>();
			this.SpawnedOrAwake();
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0003524C File Offset: 0x0003344C
		protected virtual void SpawnedOrAwake()
		{
			this._isVisible = false;
			this._validMechanimStateChangedSounds.Clear();
			this._needsCoroutine = false;
			if (this.disableSounds || this._anim == null)
			{
				return;
			}
			for (int i = 0; i < this.mechanimStateChangedSounds.Count; i++)
			{
				AudioEventGroup audioEventGroup = this.mechanimStateChangedSounds[i];
				if (audioEventGroup.mechanimEventActive && !string.IsNullOrEmpty(audioEventGroup.mechanimStateName))
				{
					this._needsCoroutine = true;
					this._validMechanimStateChangedSounds.Add(audioEventGroup);
				}
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x000352EC File Offset: 0x000334EC
		private IEnumerator CoUpdate()
		{
			for (;;)
			{
				yield return MasterAudio.EndOfFrameDelay;
				for (int i = 0; i < this._validMechanimStateChangedSounds.Count; i++)
				{
					AudioEventGroup chg = this._validMechanimStateChangedSounds[i];
					if (!this._anim.GetCurrentAnimatorStateInfo(0).IsName(chg.mechanimStateName))
					{
						chg.mechEventPlayedForState = false;
					}
					else if (!chg.mechEventPlayedForState)
					{
						chg.mechEventPlayedForState = true;
						this.PlaySounds(chg, EventSounds.EventType.MechanimStateChanged);
					}
				}
			}
			yield break;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00035308 File Offset: 0x00033508
		private void Start()
		{
			this.CheckForIllegalCustomEvents();
			if (this.useStartSound)
			{
				this.PlaySounds(this.startSound, EventSounds.EventType.OnStart);
			}
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x00035328 File Offset: 0x00033528
		private void OnBecameVisible()
		{
			if (!this.useVisibleSound || this._isVisible)
			{
				return;
			}
			this._isVisible = true;
			this.PlaySounds(this.visibleSound, EventSounds.EventType.OnVisible);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x00035358 File Offset: 0x00033558
		private void OnBecameInvisible()
		{
			if (!this.useInvisibleSound)
			{
				return;
			}
			this._isVisible = false;
			this.PlaySounds(this.invisibleSound, EventSounds.EventType.OnInvisible);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x00035388 File Offset: 0x00033588
		private void OnEnable()
		{
			if (this._slider != null)
			{
				this._slider.onValueChanged.AddListener(new UnityAction<float>(this.SliderChanged));
			}
			if (this._button != null)
			{
				this._button.onClick.AddListener(new UnityAction(this.ButtonClicked));
			}
			if (this._toggle != null)
			{
				this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.ToggleChanged));
			}
			this.RegisterReceiver();
			if (this._needsCoroutine)
			{
				base.StopAllCoroutines();
				base.StartCoroutine(this.CoUpdate());
			}
			if (this.useEnableSound)
			{
				this.PlaySounds(this.enableSound, EventSounds.EventType.OnEnable);
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0003545C File Offset: 0x0003365C
		private void OnDisable()
		{
			if (this._slider != null)
			{
				this._slider.onValueChanged.RemoveListener(new UnityAction<float>(this.SliderChanged));
			}
			if (this._button != null)
			{
				this._button.onClick.RemoveListener(new UnityAction(this.ButtonClicked));
			}
			if (this._toggle != null)
			{
				this._toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.ToggleChanged));
			}
			this.UnregisterReceiver();
			if (!this.useDisableSound || MasterAudio.AppIsShuttingDown)
			{
				return;
			}
			this.PlaySounds(this.disableSound, EventSounds.EventType.OnDisable);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0003551C File Offset: 0x0003371C
		private void OnTriggerEnter2D(Collider2D other)
		{
			if (!this.useTriggerEnter2dSound)
			{
				return;
			}
			if (this.triggerEnter2dSound.useLayerFilter && !this.triggerEnter2dSound.matchingLayers.Contains(other.gameObject.layer))
			{
				return;
			}
			if (this.triggerEnter2dSound.useTagFilter && !this.triggerEnter2dSound.matchingTags.Contains(other.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.triggerEnter2dSound, EventSounds.EventType.OnTriggerEnter2D);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000355A8 File Offset: 0x000337A8
		private void OnTriggerExit2D(Collider2D other)
		{
			if (!this.useTriggerExit2dSound)
			{
				return;
			}
			if (this.triggerExit2dSound.useLayerFilter && !this.triggerExit2dSound.matchingLayers.Contains(other.gameObject.layer))
			{
				return;
			}
			if (this.triggerExit2dSound.useTagFilter && !this.triggerExit2dSound.matchingTags.Contains(other.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.triggerExit2dSound, EventSounds.EventType.OnTriggerExit2D);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x00035634 File Offset: 0x00033834
		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (!this.useCollision2dSound)
			{
				return;
			}
			if (this.collision2dSound.useLayerFilter && !this.collision2dSound.matchingLayers.Contains(collision.gameObject.layer))
			{
				return;
			}
			if (this.collision2dSound.useTagFilter && !this.collision2dSound.matchingTags.Contains(collision.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.collision2dSound, EventSounds.EventType.OnCollision2D);
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x000356C0 File Offset: 0x000338C0
		private void OnCollisionExit2D(Collision2D collision)
		{
			if (!this.useCollisionExit2dSound)
			{
				return;
			}
			if (this.collisionExit2dSound.useLayerFilter && !this.collisionExit2dSound.matchingLayers.Contains(collision.gameObject.layer))
			{
				return;
			}
			if (this.collisionExit2dSound.useTagFilter && !this.collisionExit2dSound.matchingTags.Contains(collision.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.collisionExit2dSound, EventSounds.EventType.OnCollisionExit2D);
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0003574C File Offset: 0x0003394C
		private void OnCollisionEnter(Collision collision)
		{
			if (!this.useCollisionSound)
			{
				return;
			}
			if (this.collisionSound.useLayerFilter && !this.collisionSound.matchingLayers.Contains(collision.gameObject.layer))
			{
				return;
			}
			if (this.collisionSound.useTagFilter && !this.collisionSound.matchingTags.Contains(collision.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.collisionSound, EventSounds.EventType.OnCollision);
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x000357D4 File Offset: 0x000339D4
		private void OnCollisionExit(Collision collision)
		{
			if (!this.useCollisionExitSound)
			{
				return;
			}
			if (this.collisionExitSound.useLayerFilter && !this.collisionExitSound.matchingLayers.Contains(collision.gameObject.layer))
			{
				return;
			}
			if (this.collisionExitSound.useTagFilter && !this.collisionExitSound.matchingTags.Contains(collision.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.collisionExitSound, EventSounds.EventType.OnCollisionExit);
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00035860 File Offset: 0x00033A60
		private void OnTriggerEnter(Collider other)
		{
			if (!this.useTriggerEnterSound)
			{
				return;
			}
			if (this.triggerSound.useLayerFilter && !this.triggerSound.matchingLayers.Contains(other.gameObject.layer))
			{
				return;
			}
			if (this.triggerSound.useTagFilter && !this.triggerSound.matchingTags.Contains(other.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.triggerSound, EventSounds.EventType.OnTriggerEnter);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x000358E8 File Offset: 0x00033AE8
		private void OnTriggerExit(Collider other)
		{
			if (!this.useTriggerExitSound)
			{
				return;
			}
			if (this.triggerExitSound.useLayerFilter && !this.triggerExitSound.matchingLayers.Contains(other.gameObject.layer))
			{
				return;
			}
			if (this.triggerExitSound.useTagFilter && !this.triggerExitSound.matchingTags.Contains(other.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.triggerExitSound, EventSounds.EventType.OnTriggerExit);
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x00035970 File Offset: 0x00033B70
		private void OnParticleCollision(GameObject other)
		{
			if (!this.useParticleCollisionSound)
			{
				return;
			}
			if (this.particleCollisionSound.useLayerFilter && !this.particleCollisionSound.matchingLayers.Contains(other.gameObject.layer))
			{
				return;
			}
			if (this.particleCollisionSound.useTagFilter && !this.particleCollisionSound.matchingTags.Contains(other.gameObject.tag))
			{
				return;
			}
			this.PlaySounds(this.particleCollisionSound, EventSounds.EventType.OnParticleCollision);
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x000359FC File Offset: 0x00033BFC
		public void OnPointerEnter(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityPointerEnterSound)
			{
				this.PlaySounds(this.unityPointerEnterSound, EventSounds.EventType.UnityPointerEnter);
			}
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00035A30 File Offset: 0x00033C30
		public void OnPointerExit(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityPointerExitSound)
			{
				this.PlaySounds(this.unityPointerExitSound, EventSounds.EventType.UnityPointerExit);
			}
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x00035A64 File Offset: 0x00033C64
		public void OnPointerDown(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityPointerDownSound)
			{
				this.PlaySounds(this.unityPointerDownSound, EventSounds.EventType.UnityPointerDown);
			}
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x00035A98 File Offset: 0x00033C98
		public void OnPointerUp(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityPointerUpSound)
			{
				this.PlaySounds(this.unityPointerUpSound, EventSounds.EventType.UnityPointerUp);
			}
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x00035ACC File Offset: 0x00033CCC
		private void OnDrag(Vector2 delta)
		{
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00035AD0 File Offset: 0x00033CD0
		public void OnDrag(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityDragSound)
			{
				this.PlaySounds(this.unityDragSound, EventSounds.EventType.UnityDrag);
			}
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x00035B04 File Offset: 0x00033D04
		private void OnDrop(GameObject go)
		{
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00035B08 File Offset: 0x00033D08
		public void OnDrop(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityDropSound)
			{
				this.PlaySounds(this.unityDropSound, EventSounds.EventType.UnityDrop);
			}
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x00035B3C File Offset: 0x00033D3C
		public void OnScroll(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityScrollSound)
			{
				this.PlaySounds(this.unityScrollSound, EventSounds.EventType.UnityScroll);
			}
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x00035B70 File Offset: 0x00033D70
		public void OnUpdateSelected(BaseEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityUpdateSelectedSound)
			{
				this.PlaySounds(this.unityUpdateSelectedSound, EventSounds.EventType.UnityUpdateSelected);
			}
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x00035BA4 File Offset: 0x00033DA4
		private void OnSelect(bool isSelected)
		{
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x00035BA8 File Offset: 0x00033DA8
		public void OnSelect(BaseEventData data)
		{
			if (this.IsSetToUGUI && this.useUnitySelectSound)
			{
				this.PlaySounds(this.unitySelectSound, EventSounds.EventType.UnitySelect);
			}
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x00035BDC File Offset: 0x00033DDC
		public void OnDeselect(BaseEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityDeselectSound)
			{
				this.PlaySounds(this.unityDeselectSound, EventSounds.EventType.UnityDeselect);
			}
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x00035C10 File Offset: 0x00033E10
		public void OnMove(AxisEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityMoveSound)
			{
				this.PlaySounds(this.unityMoveSound, EventSounds.EventType.UnityMove);
			}
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x00035C44 File Offset: 0x00033E44
		public void OnInitializePotentialDrag(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityInitializePotentialDragSound)
			{
				this.PlaySounds(this.unityInitializePotentialDragSound, EventSounds.EventType.UnityInitializePotentialDrag);
			}
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x00035C78 File Offset: 0x00033E78
		public void OnBeginDrag(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityBeginDragSound)
			{
				this.PlaySounds(this.unityBeginDragSound, EventSounds.EventType.UnityBeginDrag);
			}
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x00035CAC File Offset: 0x00033EAC
		public void OnEndDrag(PointerEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityEndDragSound)
			{
				this.PlaySounds(this.unityEndDragSound, EventSounds.EventType.UnityEndDrag);
			}
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x00035CE0 File Offset: 0x00033EE0
		public void OnSubmit(BaseEventData data)
		{
			if (this.IsSetToUGUI && this.useUnitySubmitSound)
			{
				this.PlaySounds(this.unitySubmitSound, EventSounds.EventType.UnitySubmit);
			}
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x00035D14 File Offset: 0x00033F14
		public void OnCancel(BaseEventData data)
		{
			if (this.IsSetToUGUI && this.useUnityCancelSound)
			{
				this.PlaySounds(this.unityCancelSound, EventSounds.EventType.UnityCancel);
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x00035D48 File Offset: 0x00033F48
		private void SliderChanged(float newValue)
		{
			if (!this.useUnitySliderChangedSound)
			{
				return;
			}
			this.unitySliderChangedSound.sliderValue = newValue;
			this.PlaySounds(this.unitySliderChangedSound, EventSounds.EventType.UnitySliderChanged);
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x00035D7C File Offset: 0x00033F7C
		private void ToggleChanged(bool newValue)
		{
			if (!this.useUnityToggleSound)
			{
				return;
			}
			this.PlaySounds(this.unityToggleSound, EventSounds.EventType.UnityToggle);
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00035D98 File Offset: 0x00033F98
		private void ButtonClicked()
		{
			if (this.useUnityButtonClickedSound)
			{
				this.PlaySounds(this.unityButtonClickedSound, EventSounds.EventType.UnityButtonClicked);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x00035DB4 File Offset: 0x00033FB4
		private bool IsSetToUGUI
		{
			get
			{
				return this.unityUIMode != EventSounds.UnityUIVersion.Legacy;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x00035DC4 File Offset: 0x00033FC4
		private bool IsSetToLegacyUI
		{
			get
			{
				return this.unityUIMode == EventSounds.UnityUIVersion.Legacy;
			}
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x00035DD0 File Offset: 0x00033FD0
		private void OnPress(bool isDown)
		{
			if (!this.showNGUI)
			{
				return;
			}
			if (isDown)
			{
				if (this.useNguiMouseDownSound)
				{
					this.PlaySounds(this.nguiMouseDownSound, EventSounds.EventType.NGUIMouseDown);
				}
			}
			else if (this.useNguiMouseUpSound)
			{
				this.PlaySounds(this.nguiMouseUpSound, EventSounds.EventType.NGUIMouseUp);
			}
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00035E28 File Offset: 0x00034028
		private void OnClick()
		{
			if (this.showNGUI && this.useNguiOnClickSound)
			{
				this.PlaySounds(this.nguiOnClickSound, EventSounds.EventType.NGUIOnClick);
			}
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00035E5C File Offset: 0x0003405C
		private void OnHover(bool isOver)
		{
			if (!this.showNGUI)
			{
				return;
			}
			if (isOver)
			{
				if (this.useNguiMouseEnterSound)
				{
					this.PlaySounds(this.nguiMouseEnterSound, EventSounds.EventType.NGUIMouseEnter);
				}
			}
			else if (this.useNguiMouseExitSound)
			{
				this.PlaySounds(this.nguiMouseExitSound, EventSounds.EventType.NGUIMouseExit);
			}
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x00035EB4 File Offset: 0x000340B4
		private void OnSpawned()
		{
			this.SpawnedOrAwake();
			if (this.showPoolManager && this.useSpawnedSound)
			{
				this.PlaySounds(this.spawnedSound, EventSounds.EventType.OnSpawned);
			}
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00035EE0 File Offset: 0x000340E0
		private void OnDespawned()
		{
			if (this.showPoolManager && this.useDespawnedSound)
			{
				this.PlaySounds(this.despawnedSound, EventSounds.EventType.OnDespawned);
			}
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x00035F14 File Offset: 0x00034114
		private void OnDrawGizmos()
		{
			if (this.showGizmo)
			{
				Gizmos.DrawIcon(base.transform.position, "MasterAudio Icon.png", true);
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00035F38 File Offset: 0x00034138
		private static bool CheckForRetriggerLimit(AudioEventGroup grp)
		{
			EventSounds.RetriggerLimMode retriggerLimitMode = grp.retriggerLimitMode;
			if (retriggerLimitMode != EventSounds.RetriggerLimMode.FrameBased)
			{
				if (retriggerLimitMode == EventSounds.RetriggerLimMode.TimeBased)
				{
					if (grp.triggeredLastTime > 0f && Time.time - grp.triggeredLastTime < grp.limitPerXSec)
					{
						return false;
					}
				}
			}
			else if (grp.triggeredLastFrame > 0 && Time.frameCount - grp.triggeredLastFrame < grp.limitPerXFrm)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x00035FB8 File Offset: 0x000341B8
		public void PlaySounds(AudioEventGroup eventGrp, EventSounds.EventType eType)
		{
			if (!EventSounds.CheckForRetriggerLimit(eventGrp))
			{
				return;
			}
			if (MasterAudio.SafeInstance == null)
			{
				return;
			}
			EventSounds.RetriggerLimMode retriggerLimitMode = eventGrp.retriggerLimitMode;
			if (retriggerLimitMode != EventSounds.RetriggerLimMode.FrameBased)
			{
				if (retriggerLimitMode == EventSounds.RetriggerLimMode.TimeBased)
				{
					eventGrp.triggeredLastTime = Time.time;
				}
			}
			else
			{
				eventGrp.triggeredLastFrame = Time.frameCount;
			}
			if (!MasterAudio.AppIsShuttingDown && MasterAudio.IsWarming)
			{
				AudioEvent aEvent = new AudioEvent();
				this.PerformSingleAction(eventGrp, aEvent, eType);
				return;
			}
			for (int i = 0; i < eventGrp.SoundEvents.Count; i++)
			{
				this.PerformSingleAction(eventGrp, eventGrp.SoundEvents[i], eType);
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x00036070 File Offset: 0x00034270
		private void PerformSingleAction(AudioEventGroup grp, AudioEvent aEvent, EventSounds.EventType eType)
		{
			if (this.disableSounds || MasterAudio.AppIsShuttingDown || MasterAudio.SafeInstance == null)
			{
				return;
			}
			bool flag = eType == EventSounds.EventType.UnitySliderChanged && aEvent.targetVolMode == AudioEvent.TargetVolumeMode.UseSliderValue;
			float volumePercentage = aEvent.volume;
			string soundType = aEvent.soundType;
			float? pitch = new float?(aEvent.pitch);
			if (!aEvent.useFixedPitch)
			{
				pitch = null;
			}
			MasterAudio.SoundSpawnLocationMode soundSpawnLocationMode = this.soundSpawnMode;
			if (eType == EventSounds.EventType.OnDisable || eType == EventSounds.EventType.OnDespawned)
			{
				soundSpawnLocationMode = MasterAudio.SoundSpawnLocationMode.CallerLocation;
			}
			bool flag2 = eType == EventSounds.EventType.OnMouseDrag;
			switch (aEvent.currentSoundFunctionType)
			{
			case MasterAudio.EventSoundFunctionType.PlaySound:
			{
				string variationName = null;
				if (aEvent.variationType == EventSounds.VariationType.PlaySpecific)
				{
					variationName = aEvent.variationName;
				}
				if (flag)
				{
					volumePercentage = grp.sliderValue;
				}
				switch (soundSpawnLocationMode)
				{
				case MasterAudio.SoundSpawnLocationMode.MasterAudioLocation:
					if (flag2)
					{
						PlaySoundResult playSoundResult = MasterAudio.PlaySound(soundType, volumePercentage, pitch, aEvent.delaySound, variationName, false, false);
					}
					else
					{
						MasterAudio.PlaySoundAndForget(soundType, volumePercentage, pitch, aEvent.delaySound, variationName);
					}
					break;
				case MasterAudio.SoundSpawnLocationMode.CallerLocation:
					if (flag2)
					{
						PlaySoundResult playSoundResult = MasterAudio.PlaySound3DAtTransform(soundType, this._trans, volumePercentage, pitch, aEvent.delaySound, variationName, false, false);
					}
					else
					{
						MasterAudio.PlaySound3DAtTransformAndForget(soundType, this._trans, volumePercentage, pitch, aEvent.delaySound, variationName);
					}
					break;
				case MasterAudio.SoundSpawnLocationMode.AttachToCaller:
					if (flag2)
					{
						PlaySoundResult playSoundResult = MasterAudio.PlaySound3DFollowTransform(soundType, this._trans, volumePercentage, pitch, aEvent.delaySound, variationName, false, false);
					}
					else
					{
						MasterAudio.PlaySound3DFollowTransformAndForget(soundType, this._trans, volumePercentage, pitch, aEvent.delaySound, variationName);
					}
					break;
				}
				break;
			}
			case MasterAudio.EventSoundFunctionType.GroupControl:
			{
				PlaySoundResult playSoundResult = new PlaySoundResult
				{
					ActingVariation = null,
					SoundPlayed = true,
					SoundScheduled = false
				};
				List<string> list = new List<string>();
				if (!aEvent.allSoundTypesForGroupCmd || MasterAudio.GroupCommandsWithNoAllGroupSelector.Contains(aEvent.currentSoundGroupCommand))
				{
					list.Add(aEvent.soundType);
				}
				else
				{
					list.AddRange(MasterAudio.RuntimeSoundGroupNames);
				}
				for (int i = 0; i < list.Count; i++)
				{
					string sType = list[i];
					switch (aEvent.currentSoundGroupCommand)
					{
					case MasterAudio.SoundGroupCommand.None:
						playSoundResult.SoundPlayed = false;
						break;
					case MasterAudio.SoundGroupCommand.FadeToVolume:
					{
						float newVolume = (!flag) ? aEvent.fadeVolume : grp.sliderValue;
						MasterAudio.FadeSoundGroupToVolume(sType, newVolume, aEvent.fadeTime, null);
						break;
					}
					case MasterAudio.SoundGroupCommand.FadeOutAllOfSound:
						MasterAudio.FadeOutAllOfSound(sType, aEvent.fadeTime);
						break;
					case MasterAudio.SoundGroupCommand.Mute:
						MasterAudio.MuteGroup(sType);
						break;
					case MasterAudio.SoundGroupCommand.Pause:
						MasterAudio.PauseSoundGroup(sType);
						break;
					case MasterAudio.SoundGroupCommand.Solo:
						MasterAudio.SoloGroup(sType);
						break;
					case MasterAudio.SoundGroupCommand.StopAllOfSound:
						MasterAudio.StopAllOfSound(sType);
						break;
					case MasterAudio.SoundGroupCommand.Unmute:
						MasterAudio.UnmuteGroup(sType);
						break;
					case MasterAudio.SoundGroupCommand.Unpause:
						MasterAudio.UnpauseSoundGroup(sType);
						break;
					case MasterAudio.SoundGroupCommand.Unsolo:
						MasterAudio.UnsoloGroup(sType);
						break;
					case MasterAudio.SoundGroupCommand.StopAllSoundsOfTransform:
						MasterAudio.StopAllSoundsOfTransform(this._trans);
						break;
					case MasterAudio.SoundGroupCommand.PauseAllSoundsOfTransform:
						MasterAudio.PauseAllSoundsOfTransform(this._trans);
						break;
					case MasterAudio.SoundGroupCommand.UnpauseAllSoundsOfTransform:
						MasterAudio.UnpauseAllSoundsOfTransform(this._trans);
						break;
					case MasterAudio.SoundGroupCommand.StopSoundGroupOfTransform:
						MasterAudio.StopSoundGroupOfTransform(this._trans, sType);
						break;
					case MasterAudio.SoundGroupCommand.PauseSoundGroupOfTransform:
						MasterAudio.PauseSoundGroupOfTransform(this._trans, sType);
						break;
					case MasterAudio.SoundGroupCommand.UnpauseSoundGroupOfTransform:
						MasterAudio.UnpauseSoundGroupOfTransform(this._trans, sType);
						break;
					case MasterAudio.SoundGroupCommand.FadeOutSoundGroupOfTransform:
						MasterAudio.FadeOutSoundGroupOfTransform(this._trans, sType, aEvent.fadeTime);
						break;
					case MasterAudio.SoundGroupCommand.RefillSoundGroupPool:
						MasterAudio.RefillSoundGroupPool(sType);
						break;
					}
				}
				break;
			}
			case MasterAudio.EventSoundFunctionType.BusControl:
			{
				PlaySoundResult playSoundResult = new PlaySoundResult
				{
					ActingVariation = null,
					SoundPlayed = true,
					SoundScheduled = false
				};
				List<string> list2 = new List<string>();
				if (!aEvent.allSoundTypesForBusCmd)
				{
					list2.Add(aEvent.busName);
				}
				else
				{
					list2.AddRange(MasterAudio.RuntimeBusNames);
				}
				for (int j = 0; j < list2.Count; j++)
				{
					string busName = list2[j];
					switch (aEvent.currentBusCommand)
					{
					case MasterAudio.BusCommand.None:
						playSoundResult.SoundPlayed = false;
						break;
					case MasterAudio.BusCommand.FadeToVolume:
					{
						float newVolume2 = (!flag) ? aEvent.fadeVolume : grp.sliderValue;
						MasterAudio.FadeBusToVolume(busName, newVolume2, aEvent.fadeTime, null);
						break;
					}
					case MasterAudio.BusCommand.Mute:
						MasterAudio.MuteBus(busName);
						break;
					case MasterAudio.BusCommand.Pause:
						MasterAudio.PauseBus(busName);
						break;
					case MasterAudio.BusCommand.Solo:
						MasterAudio.SoloBus(busName);
						break;
					case MasterAudio.BusCommand.Unmute:
						MasterAudio.UnmuteBus(busName);
						break;
					case MasterAudio.BusCommand.Unpause:
						MasterAudio.UnpauseBus(busName);
						break;
					case MasterAudio.BusCommand.Unsolo:
						MasterAudio.UnsoloBus(busName);
						break;
					case MasterAudio.BusCommand.Stop:
						MasterAudio.StopBus(busName);
						break;
					case MasterAudio.BusCommand.ChangeBusPitch:
						MasterAudio.ChangeBusPitch(busName, aEvent.pitch);
						break;
					case MasterAudio.BusCommand.ToggleMute:
						MasterAudio.ToggleMuteBus(busName);
						break;
					}
				}
				break;
			}
			case MasterAudio.EventSoundFunctionType.PlaylistControl:
			{
				PlaySoundResult playSoundResult = new PlaySoundResult
				{
					ActingVariation = null,
					SoundPlayed = true,
					SoundScheduled = false
				};
				if (string.IsNullOrEmpty(aEvent.playlistControllerName))
				{
					aEvent.playlistControllerName = "~only~";
				}
				switch (aEvent.currentPlaylistCommand)
				{
				case MasterAudio.PlaylistCommand.None:
					playSoundResult.SoundPlayed = false;
					break;
				case MasterAudio.PlaylistCommand.ChangePlaylist:
					if (string.IsNullOrEmpty(aEvent.playlistName))
					{
						Debug.Log("You have not specified a Playlist name for Event Sounds on '" + this._trans.name + "'.");
						playSoundResult.SoundPlayed = false;
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.ChangePlaylistByName(aEvent.playlistControllerName, aEvent.playlistName, aEvent.startPlaylist);
					}
					break;
				case MasterAudio.PlaylistCommand.FadeToVolume:
				{
					float targetVolume = (!flag) ? aEvent.fadeVolume : grp.sliderValue;
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.FadeAllPlaylistsToVolume(targetVolume, aEvent.fadeTime);
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.FadePlaylistToVolume(aEvent.playlistControllerName, targetVolume, aEvent.fadeTime);
					}
					break;
				}
				case MasterAudio.PlaylistCommand.PlayClip:
					if (string.IsNullOrEmpty(aEvent.clipName))
					{
						Debug.Log("You have not specified a clip name for Event Sounds on '" + this._trans.name + "'.");
						playSoundResult.SoundPlayed = false;
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						if (!MasterAudio.TriggerPlaylistClip(aEvent.playlistControllerName, aEvent.clipName))
						{
							playSoundResult.SoundPlayed = false;
						}
					}
					break;
				case MasterAudio.PlaylistCommand.PlayRandomSong:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.TriggerRandomClipAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.TriggerRandomPlaylistClip(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.PlayNextSong:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.TriggerNextClipAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.TriggerNextPlaylistClip(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.Pause:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.PauseAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.PausePlaylist(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.Resume:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.ResumeAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.ResumePlaylist(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.Stop:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.StopAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.StopPlaylist(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.Mute:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.MuteAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.MutePlaylist(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.Unmute:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.UnmuteAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.UnmutePlaylist(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.ToggleMute:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.ToggleMuteAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.ToggleMutePlaylist(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.Restart:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.RestartAllPlaylists();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.RestartPlaylist(aEvent.playlistControllerName);
					}
					break;
				case MasterAudio.PlaylistCommand.Start:
					if (!(aEvent.playlistControllerName == "[None]") && !(aEvent.playlistName == "[None]"))
					{
						MasterAudio.StartPlaylist(aEvent.playlistControllerName, aEvent.playlistName);
					}
					break;
				case MasterAudio.PlaylistCommand.StopLoopingCurrentSong:
					if (aEvent.allPlaylistControllersForGroupCmd)
					{
						MasterAudio.StopLoopingAllCurrentSongs();
					}
					else if (!(aEvent.playlistControllerName == "[None]"))
					{
						MasterAudio.StopLoopingCurrentSong();
					}
					break;
				}
				break;
			}
			case MasterAudio.EventSoundFunctionType.CustomEventControl:
			{
				PlaySoundResult playSoundResult2 = new PlaySoundResult();
				playSoundResult2.ActingVariation = null;
				playSoundResult2.SoundPlayed = false;
				playSoundResult2.SoundScheduled = false;
				if (eType == EventSounds.EventType.UserDefinedEvent)
				{
					Debug.LogError("Custom Event Receivers cannot fire events. Occured in Transform '" + base.name + "'.");
				}
				else
				{
					MasterAudio.CustomEventCommand currentCustomEventCommand = aEvent.currentCustomEventCommand;
					if (currentCustomEventCommand == MasterAudio.CustomEventCommand.FireEvent)
					{
						MasterAudio.FireCustomEvent(aEvent.theCustomEventName, this._trans.position, true);
					}
				}
				break;
			}
			case MasterAudio.EventSoundFunctionType.GlobalControl:
				switch (aEvent.currentGlobalCommand)
				{
				case MasterAudio.GlobalCommand.PauseMixer:
					MasterAudio.PauseMixer();
					break;
				case MasterAudio.GlobalCommand.UnpauseMixer:
					MasterAudio.UnpauseMixer();
					break;
				case MasterAudio.GlobalCommand.StopMixer:
					MasterAudio.StopMixer();
					break;
				case MasterAudio.GlobalCommand.StopEverything:
					MasterAudio.StopEverything();
					break;
				case MasterAudio.GlobalCommand.PauseEverything:
					MasterAudio.PauseEverything();
					break;
				case MasterAudio.GlobalCommand.UnpauseEverything:
					MasterAudio.UnpauseEverything();
					break;
				case MasterAudio.GlobalCommand.MuteEverything:
					MasterAudio.MuteEverything();
					break;
				case MasterAudio.GlobalCommand.UnmuteEverything:
					MasterAudio.UnmuteEverything();
					break;
				case MasterAudio.GlobalCommand.SetMasterMixerVolume:
				{
					float masterVolumeLevel = (!flag) ? aEvent.volume : grp.sliderValue;
					MasterAudio.MasterVolumeLevel = masterVolumeLevel;
					break;
				}
				case MasterAudio.GlobalCommand.SetMasterPlaylistVolume:
				{
					float playlistMasterVolume = (!flag) ? aEvent.volume : grp.sliderValue;
					MasterAudio.PlaylistMasterVolume = playlistMasterVolume;
					break;
				}
				}
				break;
			case MasterAudio.EventSoundFunctionType.UnityMixerControl:
			{
				MasterAudio.UnityMixerCommand currentMixerCommand = aEvent.currentMixerCommand;
				if (currentMixerCommand != MasterAudio.UnityMixerCommand.TransitionToSnapshot)
				{
					if (currentMixerCommand == MasterAudio.UnityMixerCommand.TransitionToSnapshotBlend)
					{
						List<AudioMixerSnapshot> list3 = new List<AudioMixerSnapshot>();
						List<float> list4 = new List<float>();
						AudioMixer audioMixer = null;
						for (int k = 0; k < aEvent.snapshotsToBlend.Count; k++)
						{
							AudioEvent.MA_SnapshotInfo ma_SnapshotInfo = aEvent.snapshotsToBlend[k];
							if (!(ma_SnapshotInfo.snapshot == null))
							{
								if (audioMixer == null)
								{
									audioMixer = ma_SnapshotInfo.snapshot.audioMixer;
								}
								else if (audioMixer != ma_SnapshotInfo.snapshot.audioMixer)
								{
									Debug.LogError(string.Concat(new string[]
									{
										"Snapshot '",
										ma_SnapshotInfo.snapshot.name,
										"' isn't in the same Audio Mixer as the previous snapshot in EventSounds on GameObject '",
										base.name,
										"'. Please make sure all the Snapshots to blend are on the same mixer."
									}));
									break;
								}
								list3.Add(ma_SnapshotInfo.snapshot);
								list4.Add(ma_SnapshotInfo.weight);
							}
						}
						if (list3.Count > 0)
						{
							Debug.Log("trans");
							audioMixer.TransitionToSnapshots(list3.ToArray(), list4.ToArray(), aEvent.snapshotTransitionTime);
						}
					}
				}
				else
				{
					AudioMixerSnapshot snapshotToTransitionTo = aEvent.snapshotToTransitionTo;
					if (snapshotToTransitionTo != null)
					{
						snapshotToTransitionTo.audioMixer.TransitionToSnapshots(new AudioMixerSnapshot[]
						{
							snapshotToTransitionTo
						}, new float[]
						{
							1f
						}, aEvent.snapshotTransitionTime);
					}
				}
				break;
			}
			case MasterAudio.EventSoundFunctionType.PersistentSettingsControl:
				switch (aEvent.currentPersistentSettingsCommand)
				{
				case MasterAudio.PersistentSettingsCommand.SetBusVolume:
				{
					List<string> list5 = new List<string>();
					if (!aEvent.allSoundTypesForBusCmd)
					{
						list5.Add(aEvent.busName);
					}
					else
					{
						list5.AddRange(MasterAudio.RuntimeBusNames);
					}
					for (int l = 0; l < list5.Count; l++)
					{
						string busName2 = list5[l];
						float vol = (!flag) ? aEvent.volume : grp.sliderValue;
						PersistentAudioSettings.SetBusVolume(busName2, vol);
					}
					break;
				}
				case MasterAudio.PersistentSettingsCommand.SetGroupVolume:
				{
					List<string> list6 = new List<string>();
					if (!aEvent.allSoundTypesForGroupCmd)
					{
						list6.Add(aEvent.soundType);
					}
					else
					{
						list6.AddRange(MasterAudio.RuntimeSoundGroupNames);
					}
					for (int m = 0; m < list6.Count; m++)
					{
						string grpName = list6[m];
						float vol2 = (!flag) ? aEvent.volume : grp.sliderValue;
						PersistentAudioSettings.SetGroupVolume(grpName, vol2);
					}
					break;
				}
				case MasterAudio.PersistentSettingsCommand.SetMixerVolume:
				{
					float value = (!flag) ? aEvent.volume : grp.sliderValue;
					PersistentAudioSettings.MixerVolume = new float?(value);
					break;
				}
				case MasterAudio.PersistentSettingsCommand.SetMusicVolume:
				{
					float value2 = (!flag) ? aEvent.volume : grp.sliderValue;
					PersistentAudioSettings.MusicVolume = new float?(value2);
					break;
				}
				case MasterAudio.PersistentSettingsCommand.MixerMuteToggle:
					if (PersistentAudioSettings.MixerMuted != null)
					{
						PersistentAudioSettings.MixerMuted = new bool?(!PersistentAudioSettings.MixerMuted.Value);
					}
					else
					{
						PersistentAudioSettings.MixerMuted = new bool?(true);
					}
					break;
				case MasterAudio.PersistentSettingsCommand.MusicMuteToggle:
					if (PersistentAudioSettings.MusicMuted != null)
					{
						PersistentAudioSettings.MusicMuted = new bool?(!PersistentAudioSettings.MusicMuted.Value);
					}
					else
					{
						PersistentAudioSettings.MusicMuted = new bool?(true);
					}
					break;
				}
				break;
			}
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x00036F60 File Offset: 0x00035160
		private void LogIfCustomEventMissing(AudioEventGroup eventGroup)
		{
			if (!this.logMissingEvents)
			{
				return;
			}
			if (eventGroup.isCustomEvent && (!eventGroup.customSoundActive || string.IsNullOrEmpty(eventGroup.customEventName)))
			{
				return;
			}
			for (int i = 0; i < eventGroup.SoundEvents.Count; i++)
			{
				AudioEvent audioEvent = eventGroup.SoundEvents[i];
				if (audioEvent.currentSoundFunctionType == MasterAudio.EventSoundFunctionType.CustomEventControl)
				{
					string theCustomEventName = audioEvent.theCustomEventName;
					if (!MasterAudio.CustomEventExists(theCustomEventName))
					{
						MasterAudio.LogWarning(string.Concat(new string[]
						{
							"Transform '",
							base.name,
							"' is set up to receive or fire Custom Event '",
							theCustomEventName,
							"', which does not exist in Master Audio."
						}));
					}
				}
			}
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x00037024 File Offset: 0x00035224
		public void CheckForIllegalCustomEvents()
		{
			if (this.useStartSound)
			{
				this.LogIfCustomEventMissing(this.startSound);
			}
			if (this.useVisibleSound)
			{
				this.LogIfCustomEventMissing(this.visibleSound);
			}
			if (this.useInvisibleSound)
			{
				this.LogIfCustomEventMissing(this.invisibleSound);
			}
			if (this.useCollisionSound)
			{
				this.LogIfCustomEventMissing(this.collisionSound);
			}
			if (this.useCollisionExitSound)
			{
				this.LogIfCustomEventMissing(this.collisionExitSound);
			}
			if (this.useTriggerEnterSound)
			{
				this.LogIfCustomEventMissing(this.triggerSound);
			}
			if (this.useTriggerExitSound)
			{
				this.LogIfCustomEventMissing(this.triggerExitSound);
			}
			if (this.useMouseEnterSound)
			{
				this.LogIfCustomEventMissing(this.mouseEnterSound);
			}
			if (this.useMouseExitSound)
			{
				this.LogIfCustomEventMissing(this.mouseExitSound);
			}
			if (this.useMouseClickSound)
			{
				this.LogIfCustomEventMissing(this.mouseClickSound);
			}
			if (this.useMouseDragSound)
			{
				this.LogIfCustomEventMissing(this.mouseDragSound);
			}
			if (this.useMouseUpSound)
			{
				this.LogIfCustomEventMissing(this.mouseUpSound);
			}
			if (this.useNguiMouseDownSound)
			{
				this.LogIfCustomEventMissing(this.nguiMouseDownSound);
			}
			if (this.useNguiMouseUpSound)
			{
				this.LogIfCustomEventMissing(this.nguiMouseUpSound);
			}
			if (this.useNguiOnClickSound)
			{
				this.LogIfCustomEventMissing(this.nguiOnClickSound);
			}
			if (this.useNguiMouseEnterSound)
			{
				this.LogIfCustomEventMissing(this.nguiMouseEnterSound);
			}
			if (this.useNguiMouseExitSound)
			{
				this.LogIfCustomEventMissing(this.nguiMouseExitSound);
			}
			if (this.useSpawnedSound)
			{
				this.LogIfCustomEventMissing(this.spawnedSound);
			}
			if (this.useDespawnedSound)
			{
				this.LogIfCustomEventMissing(this.despawnedSound);
			}
			if (this.useEnableSound)
			{
				this.LogIfCustomEventMissing(this.enableSound);
			}
			if (this.useDisableSound)
			{
				this.LogIfCustomEventMissing(this.disableSound);
			}
			if (this.useCollision2dSound)
			{
				this.LogIfCustomEventMissing(this.collision2dSound);
			}
			if (this.useCollisionExit2dSound)
			{
				this.LogIfCustomEventMissing(this.collisionExit2dSound);
			}
			if (this.useTriggerEnter2dSound)
			{
				this.LogIfCustomEventMissing(this.triggerEnter2dSound);
			}
			if (this.useTriggerExit2dSound)
			{
				this.LogIfCustomEventMissing(this.triggerExit2dSound);
			}
			if (this.useParticleCollisionSound)
			{
				this.LogIfCustomEventMissing(this.particleCollisionSound);
			}
			if (this.useUnitySliderChangedSound)
			{
				this.LogIfCustomEventMissing(this.unitySliderChangedSound);
			}
			if (this.useUnityButtonClickedSound)
			{
				this.LogIfCustomEventMissing(this.unityButtonClickedSound);
			}
			if (this.useUnityPointerDownSound)
			{
				this.LogIfCustomEventMissing(this.unityPointerDownSound);
			}
			if (this.useUnityDragSound)
			{
				this.LogIfCustomEventMissing(this.unityDragSound);
			}
			if (this.useUnityDropSound)
			{
				this.LogIfCustomEventMissing(this.unityDropSound);
			}
			if (this.useUnityPointerUpSound)
			{
				this.LogIfCustomEventMissing(this.unityPointerUpSound);
			}
			if (this.useUnityPointerEnterSound)
			{
				this.LogIfCustomEventMissing(this.unityPointerEnterSound);
			}
			if (this.useUnityPointerExitSound)
			{
				this.LogIfCustomEventMissing(this.unityPointerExitSound);
			}
			if (this.useUnityScrollSound)
			{
				this.LogIfCustomEventMissing(this.unityScrollSound);
			}
			if (this.useUnityUpdateSelectedSound)
			{
				this.LogIfCustomEventMissing(this.unityUpdateSelectedSound);
			}
			if (this.useUnitySelectSound)
			{
				this.LogIfCustomEventMissing(this.unitySelectSound);
			}
			if (this.useUnityDeselectSound)
			{
				this.LogIfCustomEventMissing(this.unityDeselectSound);
			}
			if (this.useUnityMoveSound)
			{
				this.LogIfCustomEventMissing(this.unityMoveSound);
			}
			if (this.useUnityInitializePotentialDragSound)
			{
				this.LogIfCustomEventMissing(this.unityInitializePotentialDragSound);
			}
			if (this.useUnityBeginDragSound)
			{
				this.LogIfCustomEventMissing(this.unityBeginDragSound);
			}
			if (this.useUnityEndDragSound)
			{
				this.LogIfCustomEventMissing(this.unityEndDragSound);
			}
			if (this.useUnitySubmitSound)
			{
				this.LogIfCustomEventMissing(this.unitySubmitSound);
			}
			if (this.useUnityCancelSound)
			{
				this.LogIfCustomEventMissing(this.unityCancelSound);
			}
			for (int i = 0; i < this.userDefinedSounds.Count; i++)
			{
				AudioEventGroup eventGroup = this.userDefinedSounds[i];
				this.LogIfCustomEventMissing(eventGroup);
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00037458 File Offset: 0x00035658
		public void ReceiveEvent(string customEventName, Vector3 originPoint)
		{
			for (int i = 0; i < this.userDefinedSounds.Count; i++)
			{
				AudioEventGroup audioEventGroup = this.userDefinedSounds[i];
				if (audioEventGroup.customSoundActive && !string.IsNullOrEmpty(audioEventGroup.customEventName))
				{
					if (audioEventGroup.customEventName.Equals(customEventName))
					{
						this.PlaySounds(audioEventGroup, EventSounds.EventType.UserDefinedEvent);
					}
				}
			}
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x000374D0 File Offset: 0x000356D0
		public bool SubscribesToEvent(string customEventName)
		{
			for (int i = 0; i < this.userDefinedSounds.Count; i++)
			{
				AudioEventGroup audioEventGroup = this.userDefinedSounds[i];
				if (audioEventGroup.customSoundActive && !string.IsNullOrEmpty(audioEventGroup.customEventName) && audioEventGroup.customEventName.Equals(customEventName))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x00037538 File Offset: 0x00035738
		public void RegisterReceiver()
		{
			if (this.userDefinedSounds.Count > 0)
			{
				MasterAudio.AddCustomEventReceiver(this, this._trans);
			}
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00037558 File Offset: 0x00035758
		public void UnregisterReceiver()
		{
			if (this.userDefinedSounds.Count > 0)
			{
				MasterAudio.RemoveCustomEventReceiver(this);
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x00037574 File Offset: 0x00035774
		public IList<AudioEventGroup> GetAllEvents()
		{
			return this.userDefinedSounds.AsReadOnly();
		}

		// Token: 0x040009DC RID: 2524
		public bool showGizmo;

		// Token: 0x040009DD RID: 2525
		public MasterAudio.SoundSpawnLocationMode soundSpawnMode = MasterAudio.SoundSpawnLocationMode.AttachToCaller;

		// Token: 0x040009DE RID: 2526
		public bool disableSounds;

		// Token: 0x040009DF RID: 2527
		public bool showPoolManager;

		// Token: 0x040009E0 RID: 2528
		public bool showNGUI;

		// Token: 0x040009E1 RID: 2529
		public EventSounds.UnityUIVersion unityUIMode = EventSounds.UnityUIVersion.uGUI;

		// Token: 0x040009E2 RID: 2530
		public bool logMissingEvents = true;

		// Token: 0x040009E3 RID: 2531
		public static List<string> LayerTagFilterEvents = new List<string>
		{
			EventSounds.EventType.OnCollision.ToString(),
			EventSounds.EventType.OnTriggerEnter.ToString(),
			EventSounds.EventType.OnTriggerExit.ToString(),
			EventSounds.EventType.OnCollision2D.ToString(),
			EventSounds.EventType.OnTriggerEnter2D.ToString(),
			EventSounds.EventType.OnTriggerExit2D.ToString(),
			EventSounds.EventType.OnParticleCollision.ToString(),
			EventSounds.EventType.OnCollisionExit.ToString(),
			EventSounds.EventType.OnCollisionExit2D.ToString()
		};

		// Token: 0x040009E4 RID: 2532
		public static List<MasterAudio.PlaylistCommand> PlaylistCommandsWithAll = new List<MasterAudio.PlaylistCommand>
		{
			MasterAudio.PlaylistCommand.FadeToVolume,
			MasterAudio.PlaylistCommand.Pause,
			MasterAudio.PlaylistCommand.PlayNextSong,
			MasterAudio.PlaylistCommand.PlayRandomSong,
			MasterAudio.PlaylistCommand.Resume,
			MasterAudio.PlaylistCommand.Stop,
			MasterAudio.PlaylistCommand.Mute,
			MasterAudio.PlaylistCommand.Unmute,
			MasterAudio.PlaylistCommand.ToggleMute,
			MasterAudio.PlaylistCommand.Restart,
			MasterAudio.PlaylistCommand.StopLoopingCurrentSong
		};

		// Token: 0x040009E5 RID: 2533
		public AudioEventGroup startSound;

		// Token: 0x040009E6 RID: 2534
		public AudioEventGroup visibleSound;

		// Token: 0x040009E7 RID: 2535
		public AudioEventGroup invisibleSound;

		// Token: 0x040009E8 RID: 2536
		public AudioEventGroup collisionSound;

		// Token: 0x040009E9 RID: 2537
		public AudioEventGroup collisionExitSound;

		// Token: 0x040009EA RID: 2538
		public AudioEventGroup triggerSound;

		// Token: 0x040009EB RID: 2539
		public AudioEventGroup triggerExitSound;

		// Token: 0x040009EC RID: 2540
		public AudioEventGroup mouseEnterSound;

		// Token: 0x040009ED RID: 2541
		public AudioEventGroup mouseExitSound;

		// Token: 0x040009EE RID: 2542
		public AudioEventGroup mouseClickSound;

		// Token: 0x040009EF RID: 2543
		public AudioEventGroup mouseUpSound;

		// Token: 0x040009F0 RID: 2544
		public AudioEventGroup mouseDragSound;

		// Token: 0x040009F1 RID: 2545
		public AudioEventGroup spawnedSound;

		// Token: 0x040009F2 RID: 2546
		public AudioEventGroup despawnedSound;

		// Token: 0x040009F3 RID: 2547
		public AudioEventGroup enableSound;

		// Token: 0x040009F4 RID: 2548
		public AudioEventGroup disableSound;

		// Token: 0x040009F5 RID: 2549
		public AudioEventGroup collision2dSound;

		// Token: 0x040009F6 RID: 2550
		public AudioEventGroup collisionExit2dSound;

		// Token: 0x040009F7 RID: 2551
		public AudioEventGroup triggerEnter2dSound;

		// Token: 0x040009F8 RID: 2552
		public AudioEventGroup triggerExit2dSound;

		// Token: 0x040009F9 RID: 2553
		public AudioEventGroup particleCollisionSound;

		// Token: 0x040009FA RID: 2554
		public AudioEventGroup nguiOnClickSound;

		// Token: 0x040009FB RID: 2555
		public AudioEventGroup nguiMouseDownSound;

		// Token: 0x040009FC RID: 2556
		public AudioEventGroup nguiMouseUpSound;

		// Token: 0x040009FD RID: 2557
		public AudioEventGroup nguiMouseEnterSound;

		// Token: 0x040009FE RID: 2558
		public AudioEventGroup nguiMouseExitSound;

		// Token: 0x040009FF RID: 2559
		public AudioEventGroup unitySliderChangedSound;

		// Token: 0x04000A00 RID: 2560
		public AudioEventGroup unityButtonClickedSound;

		// Token: 0x04000A01 RID: 2561
		public AudioEventGroup unityPointerDownSound;

		// Token: 0x04000A02 RID: 2562
		public AudioEventGroup unityDragSound;

		// Token: 0x04000A03 RID: 2563
		public AudioEventGroup unityPointerUpSound;

		// Token: 0x04000A04 RID: 2564
		public AudioEventGroup unityPointerEnterSound;

		// Token: 0x04000A05 RID: 2565
		public AudioEventGroup unityPointerExitSound;

		// Token: 0x04000A06 RID: 2566
		public AudioEventGroup unityDropSound;

		// Token: 0x04000A07 RID: 2567
		public AudioEventGroup unityScrollSound;

		// Token: 0x04000A08 RID: 2568
		public AudioEventGroup unityUpdateSelectedSound;

		// Token: 0x04000A09 RID: 2569
		public AudioEventGroup unitySelectSound;

		// Token: 0x04000A0A RID: 2570
		public AudioEventGroup unityDeselectSound;

		// Token: 0x04000A0B RID: 2571
		public AudioEventGroup unityMoveSound;

		// Token: 0x04000A0C RID: 2572
		public AudioEventGroup unityInitializePotentialDragSound;

		// Token: 0x04000A0D RID: 2573
		public AudioEventGroup unityBeginDragSound;

		// Token: 0x04000A0E RID: 2574
		public AudioEventGroup unityEndDragSound;

		// Token: 0x04000A0F RID: 2575
		public AudioEventGroup unitySubmitSound;

		// Token: 0x04000A10 RID: 2576
		public AudioEventGroup unityCancelSound;

		// Token: 0x04000A11 RID: 2577
		public AudioEventGroup unityToggleSound;

		// Token: 0x04000A12 RID: 2578
		public List<AudioEventGroup> userDefinedSounds = new List<AudioEventGroup>();

		// Token: 0x04000A13 RID: 2579
		public List<AudioEventGroup> mechanimStateChangedSounds = new List<AudioEventGroup>();

		// Token: 0x04000A14 RID: 2580
		public bool useStartSound;

		// Token: 0x04000A15 RID: 2581
		public bool useVisibleSound;

		// Token: 0x04000A16 RID: 2582
		public bool useInvisibleSound;

		// Token: 0x04000A17 RID: 2583
		public bool useCollisionSound;

		// Token: 0x04000A18 RID: 2584
		public bool useCollisionExitSound;

		// Token: 0x04000A19 RID: 2585
		public bool useTriggerEnterSound;

		// Token: 0x04000A1A RID: 2586
		public bool useTriggerExitSound;

		// Token: 0x04000A1B RID: 2587
		public bool useMouseEnterSound;

		// Token: 0x04000A1C RID: 2588
		public bool useMouseExitSound;

		// Token: 0x04000A1D RID: 2589
		public bool useMouseClickSound;

		// Token: 0x04000A1E RID: 2590
		public bool useMouseUpSound;

		// Token: 0x04000A1F RID: 2591
		public bool useMouseDragSound;

		// Token: 0x04000A20 RID: 2592
		public bool useSpawnedSound;

		// Token: 0x04000A21 RID: 2593
		public bool useDespawnedSound;

		// Token: 0x04000A22 RID: 2594
		public bool useEnableSound;

		// Token: 0x04000A23 RID: 2595
		public bool useDisableSound;

		// Token: 0x04000A24 RID: 2596
		public bool useCollision2dSound;

		// Token: 0x04000A25 RID: 2597
		public bool useCollisionExit2dSound;

		// Token: 0x04000A26 RID: 2598
		public bool useTriggerEnter2dSound;

		// Token: 0x04000A27 RID: 2599
		public bool useTriggerExit2dSound;

		// Token: 0x04000A28 RID: 2600
		public bool useParticleCollisionSound;

		// Token: 0x04000A29 RID: 2601
		public bool useNguiOnClickSound;

		// Token: 0x04000A2A RID: 2602
		public bool useNguiMouseDownSound;

		// Token: 0x04000A2B RID: 2603
		public bool useNguiMouseUpSound;

		// Token: 0x04000A2C RID: 2604
		public bool useNguiMouseEnterSound;

		// Token: 0x04000A2D RID: 2605
		public bool useNguiMouseExitSound;

		// Token: 0x04000A2E RID: 2606
		public bool useUnitySliderChangedSound;

		// Token: 0x04000A2F RID: 2607
		public bool useUnityButtonClickedSound;

		// Token: 0x04000A30 RID: 2608
		public bool useUnityPointerDownSound;

		// Token: 0x04000A31 RID: 2609
		public bool useUnityDragSound;

		// Token: 0x04000A32 RID: 2610
		public bool useUnityPointerUpSound;

		// Token: 0x04000A33 RID: 2611
		public bool useUnityPointerEnterSound;

		// Token: 0x04000A34 RID: 2612
		public bool useUnityPointerExitSound;

		// Token: 0x04000A35 RID: 2613
		public bool useUnityDropSound;

		// Token: 0x04000A36 RID: 2614
		public bool useUnityScrollSound;

		// Token: 0x04000A37 RID: 2615
		public bool useUnityUpdateSelectedSound;

		// Token: 0x04000A38 RID: 2616
		public bool useUnitySelectSound;

		// Token: 0x04000A39 RID: 2617
		public bool useUnityDeselectSound;

		// Token: 0x04000A3A RID: 2618
		public bool useUnityMoveSound;

		// Token: 0x04000A3B RID: 2619
		public bool useUnityInitializePotentialDragSound;

		// Token: 0x04000A3C RID: 2620
		public bool useUnityBeginDragSound;

		// Token: 0x04000A3D RID: 2621
		public bool useUnityEndDragSound;

		// Token: 0x04000A3E RID: 2622
		public bool useUnitySubmitSound;

		// Token: 0x04000A3F RID: 2623
		public bool useUnityCancelSound;

		// Token: 0x04000A40 RID: 2624
		public bool useUnityToggleSound;

		// Token: 0x04000A41 RID: 2625
		private Slider _slider;

		// Token: 0x04000A42 RID: 2626
		private Toggle _toggle;

		// Token: 0x04000A43 RID: 2627
		private Button _button;

		// Token: 0x04000A44 RID: 2628
		private bool _isVisible;

		// Token: 0x04000A45 RID: 2629
		private bool _needsCoroutine;

		// Token: 0x04000A46 RID: 2630
		private Transform _trans;

		// Token: 0x04000A47 RID: 2631
		private readonly List<AudioEventGroup> _validMechanimStateChangedSounds = new List<AudioEventGroup>();

		// Token: 0x04000A48 RID: 2632
		private Animator _anim;

		// Token: 0x0200020F RID: 527
		public enum UnityUIVersion
		{
			// Token: 0x04000A4A RID: 2634
			Legacy,
			// Token: 0x04000A4B RID: 2635
			uGUI
		}

		// Token: 0x02000210 RID: 528
		public enum EventType
		{
			// Token: 0x04000A4D RID: 2637
			OnStart,
			// Token: 0x04000A4E RID: 2638
			OnVisible,
			// Token: 0x04000A4F RID: 2639
			OnInvisible,
			// Token: 0x04000A50 RID: 2640
			OnCollision,
			// Token: 0x04000A51 RID: 2641
			OnTriggerEnter,
			// Token: 0x04000A52 RID: 2642
			OnTriggerExit,
			// Token: 0x04000A53 RID: 2643
			OnMouseEnter,
			// Token: 0x04000A54 RID: 2644
			OnMouseClick,
			// Token: 0x04000A55 RID: 2645
			OnSpawned,
			// Token: 0x04000A56 RID: 2646
			OnDespawned,
			// Token: 0x04000A57 RID: 2647
			OnEnable,
			// Token: 0x04000A58 RID: 2648
			OnDisable,
			// Token: 0x04000A59 RID: 2649
			OnCollision2D,
			// Token: 0x04000A5A RID: 2650
			OnTriggerEnter2D,
			// Token: 0x04000A5B RID: 2651
			OnTriggerExit2D,
			// Token: 0x04000A5C RID: 2652
			OnParticleCollision,
			// Token: 0x04000A5D RID: 2653
			UserDefinedEvent,
			// Token: 0x04000A5E RID: 2654
			OnCollisionExit,
			// Token: 0x04000A5F RID: 2655
			OnCollisionExit2D,
			// Token: 0x04000A60 RID: 2656
			OnMouseUp,
			// Token: 0x04000A61 RID: 2657
			OnMouseExit,
			// Token: 0x04000A62 RID: 2658
			OnMouseDrag,
			// Token: 0x04000A63 RID: 2659
			NGUIOnClick,
			// Token: 0x04000A64 RID: 2660
			NGUIMouseDown,
			// Token: 0x04000A65 RID: 2661
			NGUIMouseUp,
			// Token: 0x04000A66 RID: 2662
			NGUIMouseEnter,
			// Token: 0x04000A67 RID: 2663
			NGUIMouseExit,
			// Token: 0x04000A68 RID: 2664
			MechanimStateChanged,
			// Token: 0x04000A69 RID: 2665
			UnitySliderChanged,
			// Token: 0x04000A6A RID: 2666
			UnityButtonClicked,
			// Token: 0x04000A6B RID: 2667
			UnityPointerDown,
			// Token: 0x04000A6C RID: 2668
			UnityPointerUp,
			// Token: 0x04000A6D RID: 2669
			UnityPointerEnter,
			// Token: 0x04000A6E RID: 2670
			UnityPointerExit,
			// Token: 0x04000A6F RID: 2671
			UnityDrag,
			// Token: 0x04000A70 RID: 2672
			UnityDrop,
			// Token: 0x04000A71 RID: 2673
			UnityScroll,
			// Token: 0x04000A72 RID: 2674
			UnityUpdateSelected,
			// Token: 0x04000A73 RID: 2675
			UnitySelect,
			// Token: 0x04000A74 RID: 2676
			UnityDeselect,
			// Token: 0x04000A75 RID: 2677
			UnityMove,
			// Token: 0x04000A76 RID: 2678
			UnityInitializePotentialDrag,
			// Token: 0x04000A77 RID: 2679
			UnityBeginDrag,
			// Token: 0x04000A78 RID: 2680
			UnityEndDrag,
			// Token: 0x04000A79 RID: 2681
			UnitySubmit,
			// Token: 0x04000A7A RID: 2682
			UnityCancel,
			// Token: 0x04000A7B RID: 2683
			UnityToggle
		}

		// Token: 0x02000211 RID: 529
		public enum VariationType
		{
			// Token: 0x04000A7D RID: 2685
			PlaySpecific,
			// Token: 0x04000A7E RID: 2686
			PlayRandom
		}

		// Token: 0x02000212 RID: 530
		public enum PreviousSoundStopMode
		{
			// Token: 0x04000A80 RID: 2688
			None,
			// Token: 0x04000A81 RID: 2689
			Stop,
			// Token: 0x04000A82 RID: 2690
			FadeOut
		}

		// Token: 0x02000213 RID: 531
		public enum RetriggerLimMode
		{
			// Token: 0x04000A84 RID: 2692
			None,
			// Token: 0x04000A85 RID: 2693
			FrameBased,
			// Token: 0x04000A86 RID: 2694
			TimeBased
		}
	}
}
