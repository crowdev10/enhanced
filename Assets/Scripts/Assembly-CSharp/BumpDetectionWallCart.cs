using UnityEngine;

public partial class BumpDetectionWallCart : MonoBehaviour
{
	public Rigidbody[] FirstPieces;
	public Rigidbody[] LastPieces;
	public AudioSource BumpAudio;
	public CartManager Cart;
	public AudioClip finalSmashSound;
	public ParticleSystem dustBump;
}
