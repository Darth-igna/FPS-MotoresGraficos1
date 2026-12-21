using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [SerializeField] private float musicVolume = 0.3f;

    void Start()
    {
        if (music == null)
            return;

        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.volume = musicVolume;
        source.Play();
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }
}
