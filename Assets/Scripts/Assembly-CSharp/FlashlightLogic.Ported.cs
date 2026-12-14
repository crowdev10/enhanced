using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FlashlightLogic.c (Granny 2 Enhanced, IL2CPP x64).
public partial class FlashlightLogic
{
		public FlashlightLogic() { Whiteis = true; FullyDarkColorItUp = true; MetallicValue = 1; AlwaysStandard = true; CastShadows = true; CheckTheOriginal = true; CanBumpChange = true; }
		// Flashlight mode ("FlashLightIsOn"): items get lit Standard materials so the flashlight shows them.
		private void Start()
		{
			if (Render == null && GetComponent<Renderer>() != null) Render = GetComponent<Renderer>();
			bool flashlight = PlayerPrefs.GetInt("FlashLightIsOn") == 1;
			if (Render && flashlight)
			{
				OriginalMaterials = Render.sharedMaterials;
				OriginalTextures = new Texture[OriginalMaterials.Length];
				for (int i = 0; i < OriginalMaterials.Length; i++)
					if (OriginalMaterials[i] != null) OriginalTextures[i] = OriginalMaterials[i].mainTexture;
			}
			if (!flashlight) { Destroy(GetComponent<FlashlightLogic>()); return; }
			foreach (Material m in Render.materials)
			{
				if (AlwaysStandard) m.shader = Shader.Find("Standard");
				else if (ShaderOptional != null) m.shader = ShaderOptional;
				if (CastShadows) { Render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; Render.receiveShadows = true; }
				if (FullyDarkColorItUp && !CustomColor)
				{
					Color c = Render.material.color;
					m.color = new Color(.4717f, .4717f, .4717f, c.a);
					m.SetFloat("_Metallic", MetallicValue);
					if (GlossDown) m.SetFloat("_Glossiness", 0);
				}
				else if (Whiteis && !FullyDarkColorItUp)
				{
					m.color = Color.white;
					if (GlossDown) m.SetFloat("_Glossiness", 0);
				}
				else if (CustomColor)
				{
					m.color = ColorMat;
					m.SetFloat("_Metallic", MetallicValue);
					if (GlossDown) m.SetFloat("_Glossiness", 0);
				}
				if (CutOut) m.SetFloat("_Mode", 1f);
				// Enhanced softens normal maps a little under the flashlight.
				if (CanBumpChange && m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap") != null && m.HasProperty("_BumpScale"))
					m.SetFloat("_BumpScale", Mathf.Max(0f, m.GetFloat("_BumpScale") - 0.3f));
			}
			if (!SecondaryMaterialColor) return;
			Render.materials[0].color = SecondaryOptionalColor;
		}
		// Keeps the original textures on the replacement materials.
		private void Update()
		{
			if (!CheckTheOriginal || !Render || OriginalMaterials == null) return;
			Material[] mats = Render.sharedMaterials;
			bool changed = false;
			for (int i = 0; i < mats.Length; i++)
			{
				if (mats[i] == null || i >= OriginalMaterials.Length || OriginalMaterials[i] == null) continue;
				Texture tex = OriginalMaterials[i].mainTexture;
				if (mats[i].mainTexture != tex) { mats[i].mainTexture = tex; changed = true; }
			}
			if (changed) Render.sharedMaterials = mats;
		}
}
