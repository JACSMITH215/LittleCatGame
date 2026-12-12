using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; } // Instancia unica del AudioManager en la escena.

    public AudioSource bgmSource;                                //
    public AudioSource sfxSource;                                //   
    public AudioClip startMusicClip;                              //   

    [SerializeField] private AudioSource soundFXObject;
    [SerializeField] private AudioClip menuTickSound;

    //
    // Metodo que se llama al despertar el objeto.
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    // Metodo que se llama al destruir el objeto.
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Metodo que se llama al inicio del codigo.
    private void Start()
    {
        PlayAudio(startMusicClip, true);
    }

    //
    // Metodo para reproducir la musica.
    public void PlayAudio(AudioClip audioClip, bool isLoop)
    {
        if (audioClip != null)
        {
            bgmSource.clip = audioClip;
            bgmSource.loop = isLoop;
            bgmSource.Play();
        }
    }

    public void PlayAudioIfNoPlaying(AudioClip audioClip, bool isLoop)
    {
        if (audioClip != null)
        {
            if(audioClip.name != bgmSource.clip.name){
                bgmSource.clip = audioClip;
                bgmSource.loop = isLoop;
                bgmSource.Play();
            }
        }
    }

    // Metodo para reproducir los efectos de sonido.
    public void PlayAudioShot(AudioClip audioClip)
    {
        sfxSource.PlayOneShot(audioClip);
    }

    public void PlayMenuTickSound()
    {
        PlaySoundFXClip(menuTickSound, new Vector3(0,0,0));
    }

    public void PlaySoundFXClip(AudioClip audioClip, Vector3 position){
        AudioSource audioSource = Instantiate(soundFXObject, position, Quaternion.identity);

        audioSource.PlayOneShot(audioClip);

        float clipLength = audioClip.length;

        Destroy(audioSource.gameObject, clipLength);
    }

    // Metodo para detener la musica.
    public void StopAudio()
    {
        bgmSource.Stop();
        bgmSource.clip = null;
        bgmSource.loop = false;
    }
}