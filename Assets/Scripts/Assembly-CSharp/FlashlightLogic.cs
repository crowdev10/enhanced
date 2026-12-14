using UnityEngine;

public partial class FlashlightLogic : MonoBehaviour
{
	[Header("Core")]
	public Renderer Render;
	public Color ColorMat;
	public Color SecondaryOptionalColor;
	public Shader ShaderOptional;
	public Material[] OriginalMaterials;
	public Texture[] OriginalTextures;
	[Header("Values")]
	public bool Whiteis;
	public bool CustomColor;
	public bool FullyDarkColorItUp;
	public float MetallicValue;
	public bool AlwaysStandard;
	public bool CastShadows;
	public bool GlossDown;
	public bool SecondaryMaterialColor;
	public bool DisableEmission;
	public bool CheckTheOriginal;
	public bool CutOut;
	public bool CanBumpChange;
}
