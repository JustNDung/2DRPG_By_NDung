using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] private float sfxMinimumDistance;
    [SerializeField] private AudioSource[] sfx;
    [SerializeField] private AudioSource[] bgm;
    public bool playBGM;
    private int bgmIndex;
    private bool canPlaySFX;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            if (transform.parent == null && !Ashfall.ChapterSession.Active) DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        Invoke("AllowSFX", 1f);
    }

    private void Update() {
        if (!playBGM)
        {
            StopAllBGM();
        } 
        else {
            if (!bgm[bgmIndex].isPlaying)
            {
                PlayBGM(bgmIndex);
            }
        }
    }

    public void PlaySFX(int index, Transform source)
    {
        if (!canPlaySFX)
        {
            return;
        }

        if (sfx[index].isPlaying)
        {
            return;
        }

        if (source != null && Vector2.Distance(PlayerManager.instance.player.transform.position, source.position) > sfxMinimumDistance)
        {
            return;
        }

        if (index < sfx.Length)
        {
            sfx[index].pitch = Random.Range(0.9f, 1.1f);
            sfx[index].Play();
        } 
    }

    public void StopSFX(int index) {
        if (index < sfx.Length)
        {
            sfx[index].Stop();
        }
    }

    public void StopSFXWithTime(int index) {
        StartCoroutine(DecreaseVolume(sfx[index]));
    }

    private IEnumerator DecreaseVolume(AudioSource audioSource) {
        float defaultVolume = audioSource.volume;
        while (audioSource.volume > 0.1f)
        {
            audioSource.volume -= defaultVolume * .2f;
            yield return new WaitForSeconds(.6f);

            if (audioSource.volume <= 0.1f) {
                audioSource.Stop();
                audioSource.volume = defaultVolume;
                break;
            }
        }
    }

    public void PlayRandomBGM() {
        bgmIndex = Random.Range(0, bgm.Length);
        PlayBGM(bgmIndex);
    }

    public void PlayBGM(int index) {
        this.bgmIndex = index;

        StopAllBGM();
        bgm[bgmIndex].Play();
    }

    public void StopAllBGM() {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i].Stop();
        }   
    }

    private void AllowSFX() {
        canPlaySFX = true;
    }
}
