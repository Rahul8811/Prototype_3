using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    private AudioSource playerAudio; 
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public float gravityModifier;
    public float jumpForce = 10;
    public bool isOnGround = true;
    public bool gameOver;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        Physics.gravity *= gravityModifier;
    }

    // Update is called once per frame
    void Update()
    {
         if(Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
         {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            //play jump animation
            playerAnim.SetTrigger("Jump_trig");
            //stop dirt particle on player jump
            dirtParticle.Stop();
            //play jump sound
            playerAudio.PlayOneShot(jumpSound,1f);
         }        
    }
    private void OnCollisionEnter(Collision collision)
    {
        
        if(collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            //start dirt particle on player land
            dirtParticle.Play();
        }
        else if(collision.gameObject.CompareTag("obstacles"))
        {
            gameOver = true;
            Debug.Log("Game Over");
            playerAnim.SetBool("Death_b",true);
            playerAnim.SetInteger("DeathType_int",1);
            //play explosion particle on player death
            explosionParticle.Play();
            //stop dirt particle on player death
            dirtParticle.Stop();
            //play crash sound
            playerAudio.PlayOneShot(crashSound,1f);
        }
    }
}
