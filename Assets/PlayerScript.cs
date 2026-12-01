using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerScript : MonoBehaviour
{
    public TextMeshProUGUI textManzanas;
    public TextMeshProUGUI textPinas;
    public TextMeshProUGUI textTimer;
    public TextMeshProUGUI textVidas;
    public GameObject corazon1, corazon2, corazon3;
    int vidas;
    float timer;
    int level_timer;
    int num_manzanas;
    int num_pinas;
    SpriteRenderer sprite;
    Rigidbody2D rigidbody;
    BoxCollider2D boxCollider;
    public LayerMask layerMask;
    public AudioClip efectoJugadorSalto;
    public AudioClip ejectoRecibirDano;
    public AudioClip efectoRecogerFruta;
    public AudioClip efectoMuerteDeJugador;
    public AudioClip llegarABanderaMeta;
    AudioSource audioSource;
    Animator animator;
    bool double_jump;
    bool hit;
    bool control;
    bool water;
    bool desparentar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        rigidbody = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        double_jump = false;
        hit = false;
        control = true;
        water = false;
        num_manzanas = 0;
        num_pinas = 0;
        vidas = 3;
        textVidas.SetText("" + PlayerPrefs.GetInt("vidas_jugador", 5));

        timer = Time.time;
        level_timer = 250;

        if (SceneManager.GetActiveScene().name == "NivelBonus")
        {
            level_timer = 20;
        }

        textTimer.SetText("" + level_timer);
    }

    // Update is called once per frame
    void Update()
    {
        if (desparentar)
        {
            transform.SetParent(null);
            desparentar = false;
        }

        //Timer
        if (Time.time > timer)
        {
            level_timer--;
            textTimer.SetText("" + level_timer);

            if (level_timer == 0)
            {
                if (SceneManager.GetActiveScene().name == "NivelBonus")
                {
                    SceneManager.LoadScene(1);
                    return;
                }

                int level_select = PlayerPrefs.GetInt("level_select");
                switch(level_select)
                {
                    case 1:
                    SceneManager.LoadScene(2);
                break;
                case 2:
                    SceneManager.LoadScene(3);
                break;
                case 3:
                    SceneManager.LoadScene(4);
                break;
                case 4:
                    SceneManager.LoadScene(5);
                break;
                }
            }
            timer++;
        }

        if (control)
        {
            //Control
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                sprite.flipX = true;

                if (Input.GetKey(KeyCode.LeftShift))
                {
                    rigidbody.linearVelocity = new Vector2(-10f, rigidbody.linearVelocity.y);
                    animator.speed = 2;
                }
                else
                {
                    rigidbody.linearVelocity = new Vector2(-5f, rigidbody.linearVelocity.y);
                    animator.speed = 1;
                }
            }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            sprite.flipX = false;

            if (Input.GetKey(KeyCode.LeftShift))
            {
                rigidbody.linearVelocity = new Vector2(10f, rigidbody.linearVelocity.y);
                animator.speed = 2;
            }
            else
            {
                rigidbody.linearVelocity = new Vector2(5f, rigidbody.linearVelocity.y);
                animator.speed = 1;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (water)
            {
                double_jump = true;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 4);    
                audioSource.PlayOneShot(efectoJugadorSalto);
            }
            else if (isGrounded())
            {
                double_jump = true;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 15f);  
                audioSource.PlayOneShot(efectoJugadorSalto);
            }
            else if (double_jump)
            {
                double_jump = false;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 15f);     
                audioSource.PlayOneShot(efectoJugadorSalto);
            }
        }
        }

        if (!hit)
        {
            //Animator
            if (isGrounded() && !Input.GetKey(KeyCode.LeftArrow)
            && !Input.GetKey(KeyCode.RightArrow))
            {
                animator.SetInteger("estado", 0);
            }
            else if (isGrounded() && (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.RightArrow)))
            {
                animator.SetInteger("estado", 1);
            }
            else if (rigidbody.linearVelocity.y > 0)
            {
                if (double_jump)
                   animator.SetInteger("estado", 2);
                else
                    animator.SetInteger("estado", 4);
            }
            else if (rigidbody.linearVelocity.y < 0)
            {
                animator.SetInteger("estado", 3);
            }
        }
    }

    public bool isGrounded()
    {
        return Physics2D.BoxCast(boxCollider.bounds.center, 
        boxCollider.bounds.size, 0, Vector2.down, 
        0.1f, layerMask);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Meta")
        {
            control = false;
            collision.gameObject.GetComponent<Animator>()
            .SetTrigger("metaend");
            Camera.main.GetComponent<AudioSource>().Stop();
            GameObject sonido = new GameObject("SonidoLlegarMeta");
            DontDestroyOnLoad(sonido);
            sonido.AddComponent<AudioSource>().PlayOneShot(llegarABanderaMeta);
        }

        if (collision.gameObject.tag == "Apple")
        {
            num_manzanas++;
            audioSource.PlayOneShot(efectoRecogerFruta);

            if (num_manzanas >= 5)
            {
                num_manzanas = 0;
                PlayerPrefs.SetInt("vidas_jugador", PlayerPrefs.GetInt("vidas_jugador", 5) + 1);
                textVidas.SetText("" + PlayerPrefs.GetInt("vidas_jugador"));
            }

            textManzanas.SetText("" + num_manzanas);
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.tag == "pina")
        {
            num_pinas++;
            audioSource.PlayOneShot(efectoRecogerFruta);

            if (num_pinas >= 5)
            {
                num_pinas = 0;

                if (vidas < 3)
                {
                    vidas++;
                    if (vidas == 2)
                        corazon2.SetActive(true);
                    else if (vidas == 3)
                        corazon3.SetActive(true);
                }
            }

            Destroy(collision.gameObject);
        }

        if (collision.gameObject.tag == "Spikehead")
        {
            collision.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            collision.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
            collision.gameObject.GetComponent<Rigidbody2D>().mass = 100;
            collision.gameObject.GetComponent<Rigidbody2D>().gravityScale = 10;

        }

        if (collision.gameObject.tag == "Trampoline")
        {
            collision.gameObject.GetComponent<Animator>().SetInteger("trampestado", 1);
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 35f);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
      if (collision.gameObject.tag == "Fan")
      {
            rigidbody.linearVelocity = new Vector2(0 , 4f);
      }  

      if (collision.gameObject.tag == "Water")
      {
            water = true;
            rigidbody.gravityScale = 0.5f;
      }  
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Trampoline")
        {
            collision.gameObject.GetComponent<Animator>().SetInteger("trampestado", 0);
        }

      if (collision.gameObject.tag == "Water")
      {
            water = false;
            rigidbody.gravityScale = 4;
      }  
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Rino")
        {
            if (!isGrounded())
            {
                collision.gameObject.GetComponent<Animator>().
                SetTrigger("rinoend");
                rigidbody.linearVelocity = 
                new Vector2(rigidbody.linearVelocity.x, 15);
            }
            else
            {
                recibirDano();
            }
        }

        if (collision.gameObject.tag == "Chicken")
        {
            if (!isGrounded())
            {
                collision.gameObject.GetComponent<Animator>().
                SetTrigger("chickenend");
                rigidbody.linearVelocity = 
                new Vector2(rigidbody.linearVelocity.x, 15);
            }
            else
            {
                recibirDano();
            }
        }

        if (collision.gameObject.tag == "Limite")
        {
            animator.SetTrigger("delete");
            audioSource.PlayOneShot(efectoMuerteDeJugador);
        }

        if (collision.gameObject.tag == "Fire" 
        || collision.gameObject.tag == "Spikehead")
        {
            recibirDano();
        }
    }

    void recibirDano()
    {
        if (vidas > 1)
        {
            vidas--;

            if (vidas == 2)
                corazon3.SetActive(false);
            else if (vidas == 1)
                corazon2.SetActive(false);

            control = false;
            hit = true;

            animator.SetInteger("estado", 5);
            audioSource.PlayOneShot(ejectoRecibirDano);

            if (sprite.flipX)
            {
                rigidbody.linearVelocity = 
                new Vector2(10f, 4f);
            }
            else
            {
                rigidbody.linearVelocity = 
                new Vector2(-10f, 4f);
            }
        }
        else
        {
            animator.SetTrigger("delete");
            audioSource.PlayOneShot(efectoMuerteDeJugador);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Plataforma")
        {
            transform.SetParent(collision.gameObject.transform);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Plataforma"
        && transform.parent == collision.gameObject.transform)
        {
            desparentar = true;
        }
    }

    public void gotoDesapperearing()
    {
        int vidas_totales = PlayerPrefs.GetInt("vidas_jugador", 5);
        vidas_totales--;

        if (vidas_totales <= 0)
        {
            PlayerPrefs.SetInt("vidas_jugador", 5);
            SceneManager.LoadScene(6);
            return;
        }

        PlayerPrefs.SetInt("vidas_jugador", vidas_totales);
        textVidas.SetText("" + vidas_totales);

        int level_select = PlayerPrefs.GetInt("level_select");
        switch(level_select)
        {
            case 1:
                SceneManager.LoadScene(2);
            break;
            case 2:
                SceneManager.LoadScene(3);
            break;
            case 3:
                SceneManager.LoadScene(4);
            break;
            case 4:
                SceneManager.LoadScene(5);
            break;
        }
        
    }

    public void gotoIdle()
    {
        control = true;
        hit = false;

        animator.SetInteger("estado", 0);
    }
}
