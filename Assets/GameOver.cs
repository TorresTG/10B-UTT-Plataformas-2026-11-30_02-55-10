using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public AudioClip efectoGameOver;

    void Start()
    {
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.PlayOneShot(efectoGameOver);
    }

    public void botonContinuar()
    {
        SceneManager.LoadScene(0);
    }

    public void botonTitulo()
    {
        SceneManager.LoadScene(1);
    }
}