using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DefaultExecutionOrder(-50)]
public sealed class AudioPauseMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider general;
    [SerializeField] private Slider music;
    [SerializeField] private Slider ambience;
    [SerializeField] private Slider effects;
    [SerializeField] private Button resume;

    private const string PrefsPrefix = "SoundScene.Audio.";
    private bool paused;
    private float previousTimeScale;
    private GameObject previousSelection;

    private void Start()
    {
        Configure(general, "GeneralVolume");
        Configure(music, "MusicVolume");
        Configure(ambience, "AmbienceVolume");
        Configure(effects, "FxVolume");
        resume.onClick.AddListener(Resume);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (paused)
        {
            Resume();
            return;
        }

        Pause();
    }

    private void Pause()
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        paused = true;
        panel.SetActive(true);
        if (EventSystem.current != null)
        {
            previousSelection = EventSystem.current.currentSelectedGameObject;
            EventSystem.current.SetSelectedGameObject(general.gameObject);
        }
    }

    private void OnDisable() => Resume();

    private void Resume()
    {
        if (!paused)
            return;
        Time.timeScale = previousTimeScale;
        paused = false;
        panel.SetActive(false);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(previousSelection);
        previousSelection = null;
        PlayerPrefs.Save();
    }

    private void Configure(Slider slider, string parameter)
    {
        float initial = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefsPrefix + parameter, 1f));
        slider.SetValueWithoutNotify(initial);
        ApplyVolume(parameter, initial);
        slider.onValueChanged.AddListener(value =>
        {
            ApplyVolume(parameter, value);
            PlayerPrefs.SetFloat(PrefsPrefix + parameter, value);
        });
    }

    private void ApplyVolume(string parameter, float value)
    {
        float decibels = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
        mixer.SetFloat(parameter, decibels);
    }
}
