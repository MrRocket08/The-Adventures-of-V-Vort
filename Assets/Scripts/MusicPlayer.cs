using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

// THE FOLLOWING SCRIPT was generated with the use of Claude Code

// Menu: the bass line plays its intro once, then loops for as long as the menu is up.
// Game: the main song's opening is the same as the bass line, so it starts at the bass's
// current position (on the audio clock, dspTime) and the two quickly crossfade.
// Retry: the old music fades out, then one pass of the plain bass leads into the main song.
public class MusicPlayer : MonoBehaviour
{
    [Header("Main Song (game + death screen)")]
    [FormerlySerializedAs("mainLoop")]
    [SerializeField] private AudioClip mainSong;    // The Adventures of VVort

    [Header("Bass Line (start menu)")]
    [SerializeField] private AudioClip menuIntro;   // VVort Bass
    [SerializeField] private AudioClip menuLoop;    // VVort Bass Loop

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
    [Tooltip("Seconds the previous game's music takes to fade out when Retry is pressed.")]
    [SerializeField] private float retryFadeTime = 1f;
    [Tooltip("Seconds the menu bass and main song overlap when Start is pressed.")]
    [SerializeField] private float crossfadeTime = 0.25f;

    // Anything closer than this to "now" can't be scheduled reliably by the audio thread
    private const double ScheduleLeadTime = 0.05;

    private AudioSource bassIntroSource, bassLoopSource, mainSource;
    private double bassIntroStartTime;  // dspTime when the plain bass begins
    private double bassLoopStartTime;   // dspTime when the bass loop's first pass begins
    private bool bassPlaying;
    private Coroutine crossfade;

    // Lazily set up, since GameMaster may ask for music before this object's Awake has run
    void EnsureSources()
    {
        if (mainSource != null) return;

        bassIntroSource = CreateSource(false);
        bassLoopSource = CreateSource(true);
        mainSource = CreateSource(true);

        // Load clip data up front so scheduled clips start exactly on time
        foreach (AudioClip clip in new[] { mainSong, menuIntro, menuLoop })
            if (clip != null) clip.LoadAudioData();
    }

    AudioSource CreateSource(bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.volume = volume;
        return source;
    }

    static double Length(AudioClip clip) => (double) clip.samples / clip.frequency;

    public void PlayMenuMusic()
    {
        EnsureSources();
        StopAll();

        double start = AudioSettings.dspTime + 0.1;
        bassIntroStartTime = start;
        if (menuIntro != null)
        {
            bassIntroSource.clip = menuIntro;
            bassIntroSource.PlayScheduled(start);
            start += Length(menuIntro);
        }
        if (menuLoop != null)
        {
            bassLoopSource.clip = menuLoop;
            bassLoopSource.PlayScheduled(start);
        }

        bassLoopStartTime = start;
        bassPlaying = menuIntro != null || menuLoop != null;
    }

    // The main song opens with the same 7.93s as the bass line, so instead of waiting for the
    // bass to finish, start the main song at the matching spot in that opening and crossfade.
    // If no bass is playing, the main song just starts from the top.
    public void PlayGameMusic()
    {
        EnsureSources();
        if (mainSong == null) return;

        StopCrossfade();
        double switchTime = AudioSettings.dspTime + ScheduleLeadTime;
        double offset = 0;  // seconds into the main song to start from

        if (bassPlaying && switchTime >= bassIntroStartTime)
        {
            offset = BassPositionAt(switchTime);
            bassPlaying = false;
            mainSource.volume = 0f;
            crossfade = StartCoroutine(Crossfade(switchTime));
        }
        else
        {
            // Bass hasn't actually started yet (or isn't playing): nothing to blend with
            bassIntroSource.Stop();
            bassLoopSource.Stop();
            bassPlaying = false;
            mainSource.volume = volume;
        }

        mainSource.Stop();
        mainSource.clip = mainSong;
        mainSource.timeSamples = (int) (offset * mainSong.frequency);
        mainSource.PlayScheduled(switchTime);
    }

    // How far (in seconds) the bass is into its current pass at the given dspTime
    double BassPositionAt(double time)
    {
        if (time < bassLoopStartTime || menuLoop == null)
            return time - bassIntroStartTime;   // still in the plain intro

        double loopLength = Length(menuLoop);
        return (time - bassLoopStartTime) % loopLength;
    }

    // Once the main song is audible, ramp it up while the bass ramps down
    IEnumerator Crossfade(double startTime)
    {
        while (AudioSettings.dspTime < startTime) yield return null;

        AudioSource[] bass = { bassIntroSource, bassLoopSource };
        double t;
        while ((t = (AudioSettings.dspTime - startTime) / crossfadeTime) < 1.0)
        {
            // Linear works here: the two signals are nearly identical, so their sum stays level
            mainSource.volume = volume * (float) t;
            foreach (AudioSource source in bass) source.volume = volume * (1f - (float) t);
            yield return null;
        }

        mainSource.volume = volume;
        foreach (AudioSource source in bass)
        {
            source.Stop();
            source.volume = volume;
        }
        crossfade = null;
    }

    void StopCrossfade()
    {
        if (crossfade != null) StopCoroutine(crossfade);
        crossfade = null;
    }

    // After Retry: one pass of the plain bass clip, then straight into the main song loop
    public void PlayRetryMusic()
    {
        EnsureSources();
        StopAll();

        double start = AudioSettings.dspTime + 0.1;
        if (menuIntro != null)
        {
            bassIntroSource.clip = menuIntro;
            bassIntroSource.PlayScheduled(start);
            start += Length(menuIntro);
        }
        if (mainSong != null)
        {
            mainSource.clip = mainSong;
            mainSource.PlayScheduled(start);
        }
    }

    // Fades out everything that's playing, then stops it. Uses unscaled time because
    // the game is paused (timeScale 0) on the death screen. Yield on it to wait for the fade.
    public IEnumerator FadeOut()
    {
        EnsureSources();
        StopCrossfade();
        AudioSource[] sources = { bassIntroSource, bassLoopSource, mainSource };
        float[] startVolumes = new float[sources.Length];
        for (int i = 0; i < sources.Length; i++) startVolumes[i] = sources[i].volume;

        for (float t = 0f; t < retryFadeTime; t += Time.unscaledDeltaTime)
        {
            for (int i = 0; i < sources.Length; i++)
                sources[i].volume = startVolumes[i] * (1f - t / retryFadeTime);
            yield return null;
        }

        StopAll();
        foreach (AudioSource source in sources)
            source.volume = volume;
    }

    void StopAll()
    {
        StopCrossfade();
        bassIntroSource.Stop();
        bassLoopSource.Stop();
        mainSource.Stop();
        bassPlaying = false;
    }
}
