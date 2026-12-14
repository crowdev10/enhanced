using UnityEngine;
using UnityEngine.UI;

public partial class CartHide : MonoBehaviour
{
	public PlayerStatus PlayerStatus;
	public bool InCart;
	public bool Near;
	public Image ButtonSprite;
	public Sprite InSprite;
	public Sprite OutSprite;
	public AudioSource Audio;
	public Transform PlayerNewPos;
	public GameObject Player;
	public GameObject OriginalCam;
	public GameObject CamInside;
	public GameObject CamHand;
	public float TimerAgain;
	public float MaxAgain;
	public FollowHand Handheld;
	public Canvas Canvas;
	public PickRay RayP;
	public PlayerStatus StatusPL;
	public AI_Slendrina AISlendrina;
	public CartManager CartShit;
}
