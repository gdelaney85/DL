using System;
using UnityEngine;

// Token: 0x02000953 RID: 2387
public class DebugSnapShotObjectPanel : IDebugPanel
{
	// Token: 0x06004584 RID: 17796 RVA: 0x0012EF2C File Offset: 0x0012D12C
	public DebugSnapShotObjectPanel(AdminPanel rootPanel, IDebugPanel parentPanel, Type type) : base(rootPanel, parentPanel)
	{
		this._type = type;
	}

	// Token: 0x06004585 RID: 17797 RVA: 0x0012EF40 File Offset: 0x0012D140
	public override void OnEnable()
	{
		if (this._type.Equals(typeof(Shader)))
		{
			this.LoadShaders();
		}
		else if (this._type.Equals(typeof(Texture)))
		{
			this.LoadTexture();
		}
		else if (this._type.Equals(typeof(Mesh)))
		{
			this.LoadMesh();
		}
		else if (this._type.Equals(typeof(AudioClip)))
		{
			this.LoadAudioClip();
		}
		else if (this._type.Equals(typeof(AnimationClip)))
		{
			this.LoadAnimationClip();
		}
		else if (this._type.Equals(typeof(Animator)))
		{
			this.LoadAnimator();
		}
		else if (this._type.Equals(typeof(Animation)))
		{
			this.LoadAnimation();
		}
	}

	// Token: 0x06004586 RID: 17798 RVA: 0x0012F04C File Offset: 0x0012D24C
	private void LoadMesh()
	{
		this._mesh = (Resources.FindObjectsOfTypeAll(typeof(Mesh)) as Mesh[]);
		Array.Sort<Mesh>(this._mesh, delegate(Mesh t1, Mesh t2)
		{
			int num = Profiler.GetRuntimeMemorySize(t1);
			int num2 = Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = t1.vertexCount;
			}
			if (num2 == 0)
			{
				num2 = t2.vertexCount;
			}
			if (num > num2)
			{
				return -1;
			}
			if (num == num2)
			{
				return 0;
			}
			return 1;
		});
	}

	// Token: 0x06004587 RID: 17799 RVA: 0x0012F09C File Offset: 0x0012D29C
	private void LoadAudioClip()
	{
		this._audioClip = (Resources.FindObjectsOfTypeAll(typeof(AudioClip)) as AudioClip[]);
		Array.Sort<AudioClip>(this._audioClip, delegate(AudioClip t1, AudioClip t2)
		{
			int num = Profiler.GetRuntimeMemorySize(t1);
			int num2 = Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = (int)t1.length;
			}
			if (num2 == 0)
			{
				num2 = (int)t2.length;
			}
			if (num > num2)
			{
				return -1;
			}
			if (num == num2)
			{
				return 0;
			}
			return 1;
		});
	}

	// Token: 0x06004588 RID: 17800 RVA: 0x0012F0EC File Offset: 0x0012D2EC
	private void LoadAnimationClip()
	{
		this._animationClip = (Resources.FindObjectsOfTypeAll(typeof(AnimationClip)) as AnimationClip[]);
		Array.Sort<AnimationClip>(this._animationClip, delegate(AnimationClip t1, AnimationClip t2)
		{
			int num = Profiler.GetRuntimeMemorySize(t1);
			int num2 = Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = (int)t1.length;
			}
			if (num2 == 0)
			{
				num2 = (int)t2.length;
			}
			if (num > num2)
			{
				return -1;
			}
			if (num == num2)
			{
				return 0;
			}
			return 1;
		});
	}

	// Token: 0x06004589 RID: 17801 RVA: 0x0012F13C File Offset: 0x0012D33C
	private void LoadShaders()
	{
		this._shaders = (Resources.FindObjectsOfTypeAll(typeof(Shader)) as Shader[]);
		this._materials = UnityEngine.Object.FindObjectsOfType<Material>();
		this._textures = UnityEngine.Object.FindObjectsOfType<UITexture>();
		this._sprite = UnityEngine.Object.FindObjectsOfType<UISprite>();
		this._systemParticle = UnityEngine.Object.FindObjectsOfType<ParticleSystem>();
		Array.Sort<Shader>(this._shaders, delegate(Shader t1, Shader t2)
		{
			int runtimeMemorySize = Profiler.GetRuntimeMemorySize(t1);
			int runtimeMemorySize2 = Profiler.GetRuntimeMemorySize(t2);
			if (runtimeMemorySize > runtimeMemorySize2)
			{
				return -1;
			}
			if (runtimeMemorySize == runtimeMemorySize2)
			{
				return 0;
			}
			return 1;
		});
	}

	// Token: 0x0600458A RID: 17802 RVA: 0x0012F1B8 File Offset: 0x0012D3B8
	private void LoadAnimator()
	{
		this._animator = (Resources.FindObjectsOfTypeAll(typeof(Animator)) as Animator[]);
		Array.Sort<Animator>(this._animator, delegate(Animator t1, Animator t2)
		{
			int runtimeMemorySize = Profiler.GetRuntimeMemorySize(t1);
			int runtimeMemorySize2 = Profiler.GetRuntimeMemorySize(t2);
			if (runtimeMemorySize > runtimeMemorySize2)
			{
				return -1;
			}
			if (runtimeMemorySize == runtimeMemorySize2)
			{
				return 0;
			}
			return 1;
		});
	}

	// Token: 0x0600458B RID: 17803 RVA: 0x0012F208 File Offset: 0x0012D408
	private void LoadAnimation()
	{
		this._animation = (Resources.FindObjectsOfTypeAll(typeof(Animation)) as Animation[]);
		Array.Sort<Animation>(this._animation, delegate(Animation t1, Animation t2)
		{
			int num = Profiler.GetRuntimeMemorySize(t1);
			int num2 = Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = (int)t1.clip.length;
			}
			if (num2 == 0)
			{
				num2 = (int)t2.clip.length;
			}
			if (num > num2)
			{
				return -1;
			}
			if (num == num2)
			{
				return 0;
			}
			return 1;
		});
	}

	// Token: 0x0600458C RID: 17804 RVA: 0x0012F258 File Offset: 0x0012D458
	private void LoadTexture()
	{
		this._ts = (Resources.FindObjectsOfTypeAll(typeof(Texture)) as Texture[]);
		Array.Sort<Texture>(this._ts, delegate(Texture t1, Texture t2)
		{
			int num = Profiler.GetRuntimeMemorySize(t1);
			int num2 = Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = t1.width * t1.height;
			}
			if (num2 == 0)
			{
				num2 = t2.width * t2.height;
			}
			if (num > num2)
			{
				return -1;
			}
			if (num == num2)
			{
				return 0;
			}
			return 1;
		});
	}

	// Token: 0x0600458D RID: 17805 RVA: 0x0012F2A8 File Offset: 0x0012D4A8
	public override void Start()
	{
	}

	// Token: 0x0600458E RID: 17806 RVA: 0x0012F2AC File Offset: 0x0012D4AC
	public override void OnDestroy()
	{
		this._shaders = null;
		this._ts = null;
		this._mesh = null;
		this._audioClip = null;
		this._animationClip = null;
		this._animator = null;
		this._animation = null;
		this._materials = null;
		this._textures = null;
		this._sprite = null;
		this._systemParticle = null;
		this._loadedSize = false;
		this.size = 0;
	}

	// Token: 0x0600458F RID: 17807 RVA: 0x0012F314 File Offset: 0x0012D514
	public override void OnDisable()
	{
		this._shaders = null;
		this._ts = null;
		this._mesh = null;
		this._audioClip = null;
		this._animationClip = null;
		this._animator = null;
		this._animation = null;
		this._materials = null;
		this._textures = null;
		this._sprite = null;
		this._systemParticle = null;
		this._loadedSize = false;
		this.size = 0;
	}

	// Token: 0x06004590 RID: 17808 RVA: 0x0012F37C File Offset: 0x0012D57C
	public override void Update()
	{
	}

	// Token: 0x06004591 RID: 17809 RVA: 0x0012F380 File Offset: 0x0012D580
	public override void OnGUI()
	{
		if (this._type.Equals(typeof(Shader)))
		{
			this.DrawInfoShaders();
		}
		else if (this._type.Equals(typeof(Texture)))
		{
			this.DrawInfoTextures();
		}
		else if (this._type.Equals(typeof(Mesh)))
		{
			this.DrawInfoMeshes();
		}
		else if (this._type.Equals(typeof(AudioClip)))
		{
			this.DrawInfoAudioClip();
		}
		else if (this._type.Equals(typeof(AnimationClip)))
		{
			this.DrawInfoAnimationClip();
		}
		else if (this._type.Equals(typeof(Animator)))
		{
			this.DrawInfoAnimator();
		}
		else if (this._type.Equals(typeof(Animation)))
		{
			this.DrawInfoAnimation();
		}
	}

	// Token: 0x06004592 RID: 17810 RVA: 0x0012F48C File Offset: 0x0012D68C
	private void DrawInfoShaders()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Shaders information!", new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Total size -> " + this.GetSize(this.size).ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (Shader shader in this._shaders)
		{
			if (shader != null)
			{
				int runtimeMemorySize = Profiler.GetRuntimeMemorySize(shader);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label(("Shader -> " + shader.name + " size -> " + this.GetSize(runtimeMemorySize)).ToString(), new GUILayoutOption[0]);
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label("Materials container shader :", new GUILayoutOption[0]);
				GUILayout.EndHorizontal();
				if (!this._loadedSize)
				{
					this.size += runtimeMemorySize;
				}
				foreach (Material material in this._materials)
				{
					if (material != null && material.shader == shader)
					{
						GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						GUILayout.Label("Material -> " + material.name, new GUILayoutOption[0]);
						GUILayout.EndHorizontal();
					}
				}
				foreach (UISprite uisprite in this._sprite)
				{
					if (uisprite != null && uisprite.shader == shader)
					{
						GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						GUILayout.Label("Sprite -> " + uisprite.name, new GUILayoutOption[0]);
						GUILayout.EndHorizontal();
					}
				}
				foreach (UITexture uitexture in this._textures)
				{
					if (uitexture != null && uitexture.shader == shader)
					{
						GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						GUILayout.Label("Texture -> " + uitexture.name, new GUILayoutOption[0]);
						GUILayout.EndHorizontal();
					}
				}
				foreach (ParticleSystem particleSystem in this._systemParticle)
				{
					if (particleSystem != null && particleSystem.GetComponent<Renderer>() && particleSystem.GetComponent<Renderer>().material != null && particleSystem.GetComponent<Renderer>().material.shader == shader)
					{
						GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						GUILayout.Label("Particle -> " + particleSystem.name, new GUILayoutOption[0]);
						GUILayout.EndHorizontal();
					}
				}
			}
		}
		this._loadedSize = true;
	}

	// Token: 0x06004593 RID: 17811 RVA: 0x0012F79C File Offset: 0x0012D99C
	private void DrawInfoTextures()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Textures information!", new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Total size -> " + this.GetSize(this.size).ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (Texture texture in this._ts)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (texture is Texture2D)
			{
				Texture2D texture2D = texture as Texture2D;
				if (texture2D != null)
				{
					int num = Profiler.GetRuntimeMemorySize(texture2D);
					if (num == 0)
					{
						num = texture2D.width * texture2D.height;
					}
					if (!this._loadedSize)
					{
						this.size += num;
					}
					GUILayout.Label(string.Concat(new object[]
					{
						("Texture -> " + texture2D.name + " size " + this.GetSize(num)).ToString(),
						" width : ",
						texture2D.width,
						"xheight :",
						texture2D.height
					}), new GUILayoutOption[0]);
				}
			}
			else if (texture is Texture3D)
			{
				Texture3D texture3D = texture as Texture3D;
				if (texture3D != null)
				{
					int num2 = Profiler.GetRuntimeMemorySize(texture3D);
					if (num2 == 0)
					{
						num2 = texture3D.width * texture3D.height;
					}
					if (!this._loadedSize)
					{
						this.size += num2;
					}
					GUILayout.Label(string.Concat(new object[]
					{
						("Texture -> " + texture3D.name + " size " + this.GetSize(num2)).ToString(),
						" width : ",
						texture3D.width,
						"xheight :",
						texture3D.height
					}), new GUILayoutOption[0]);
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.Box(texture, new GUILayoutOption[]
			{
				GUILayout.Width(128f),
				GUILayout.Height(128f)
			});
			GUILayout.EndHorizontal();
		}
		this._loadedSize = true;
	}

	// Token: 0x06004594 RID: 17812 RVA: 0x0012F9F4 File Offset: 0x0012DBF4
	private void DrawInfoMeshes()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Meshes information!", new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Total size -> " + this.GetSize(this.size).ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (Mesh mesh2 in this._mesh)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (mesh2 != null)
			{
				int num = Profiler.GetRuntimeMemorySize(mesh2);
				if (num == 0)
				{
					num = mesh2.vertexCount;
				}
				if (!this._loadedSize)
				{
					this.size += num;
				}
				GUILayout.Label(("Mesh -> " + mesh2.name + " size -> " + this.GetSize(num)).ToString(), new GUILayoutOption[0]);
			}
			GUILayout.EndHorizontal();
		}
		this._loadedSize = true;
	}

	// Token: 0x06004595 RID: 17813 RVA: 0x0012FAF4 File Offset: 0x0012DCF4
	private void DrawInfoAudioClip()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Audio clip information!", new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Total size -> " + this.GetSize(this.size).ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (AudioClip audioClip2 in this._audioClip)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (audioClip2 != null)
			{
				int num = Profiler.GetRuntimeMemorySize(audioClip2);
				if (num == 0)
				{
					num = (int)audioClip2.length;
				}
				if (!this._loadedSize)
				{
					this.size += num;
				}
				GUILayout.Label(("Audio clip -> " + audioClip2.name + " size -> " + this.GetSize(num)).ToString(), new GUILayoutOption[0]);
			}
			GUILayout.EndHorizontal();
		}
		this._loadedSize = true;
	}

	// Token: 0x06004596 RID: 17814 RVA: 0x0012FBF4 File Offset: 0x0012DDF4
	private void DrawInfoAnimationClip()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Animation clip information!", new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Total size -> " + this.GetSize(this.size).ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (AnimationClip animationClip2 in this._animationClip)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (animationClip2 != null)
			{
				int num = Profiler.GetRuntimeMemorySize(animationClip2);
				if (num == 0)
				{
					num = (int)animationClip2.length;
				}
				if (!this._loadedSize)
				{
					this.size += num;
				}
				GUILayout.Label(("Animation clip -> " + animationClip2.name + " size -> " + this.GetSize(num)).ToString(), new GUILayoutOption[0]);
			}
			GUILayout.EndHorizontal();
		}
		this._loadedSize = true;
	}

	// Token: 0x06004597 RID: 17815 RVA: 0x0012FCF4 File Offset: 0x0012DEF4
	private void DrawInfoAnimator()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Animator information!", new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Total size -> " + this.GetSize(this.size).ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (Animator animator2 in this._animator)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (animator2 != null)
			{
				int runtimeMemorySize = Profiler.GetRuntimeMemorySize(animator2);
				GUILayout.Label(("Animator -> " + animator2.name + " size -> " + this.GetSize(runtimeMemorySize)).ToString(), new GUILayoutOption[0]);
				if (!this._loadedSize)
				{
					this.size += runtimeMemorySize;
				}
			}
			GUILayout.EndHorizontal();
		}
		this._loadedSize = true;
	}

	// Token: 0x06004598 RID: 17816 RVA: 0x0012FDE8 File Offset: 0x0012DFE8
	private void DrawInfoAnimation()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Animation information!", new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label("Total size -> " + this.GetSize(this.size).ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
		foreach (Animation animation2 in this._animation)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (animation2 != null)
			{
				int runtimeMemorySize = Profiler.GetRuntimeMemorySize(animation2);
				GUILayout.Label(("Animation -> " + animation2.name + " size -> " + this.GetSize(runtimeMemorySize)).ToString(), new GUILayoutOption[0]);
				if (!this._loadedSize)
				{
					this.size += runtimeMemorySize;
				}
			}
			GUILayout.EndHorizontal();
		}
		this._loadedSize = true;
	}

	// Token: 0x06004599 RID: 17817 RVA: 0x0012FEDC File Offset: 0x0012E0DC
	private string GetSize(int size)
	{
		if (size < 1000)
		{
			return size + "B";
		}
		if (size >= 1000 && size < 1000000)
		{
			return ((float)size / 1000f).ToString("F2") + "KB";
		}
		return ((float)size / 1000000f).ToString("F2") + "MB";
	}

	// Token: 0x040035C9 RID: 13769
	private Shader[] _shaders;

	// Token: 0x040035CA RID: 13770
	private Texture[] _ts;

	// Token: 0x040035CB RID: 13771
	private Mesh[] _mesh;

	// Token: 0x040035CC RID: 13772
	private AudioClip[] _audioClip;

	// Token: 0x040035CD RID: 13773
	private AnimationClip[] _animationClip;

	// Token: 0x040035CE RID: 13774
	private Animator[] _animator;

	// Token: 0x040035CF RID: 13775
	private Animation[] _animation;

	// Token: 0x040035D0 RID: 13776
	private Material[] _materials;

	// Token: 0x040035D1 RID: 13777
	private UITexture[] _textures;

	// Token: 0x040035D2 RID: 13778
	private UISprite[] _sprite;

	// Token: 0x040035D3 RID: 13779
	private ParticleSystem[] _systemParticle;

	// Token: 0x040035D4 RID: 13780
	private Type _type;

	// Token: 0x040035D5 RID: 13781
	private int size;

	// Token: 0x040035D6 RID: 13782
	private bool _loadedSize;
}
