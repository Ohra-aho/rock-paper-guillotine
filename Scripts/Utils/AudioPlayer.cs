using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    public string type;
    public AudioClip clip;
    public bool loop = false;
    public bool ongoing = false;
    public bool mute = false;
    public float volume = 1f;
    public float volume_modifier = 1f;
    public float pitch = 1;
    public float stereo_pan;
	public float fade_timer = 1f;

    SoundSettings settings;

	public List<AudioClip> clips;

    
    // Start is called before the first frame update
    void Start()
    {
        //Add audio source
        if(!gameObject.GetComponent<AudioSource>()) gameObject.AddComponent<AudioSource>();
        settings = GameObject.Find("EventSystem").GetComponent<SoundSettings>();

        //Set parameters
        GetComponent<AudioSource>().clip = clip;
        GetComponent<AudioSource>().playOnAwake = false;
        GetComponent<AudioSource>().pitch = pitch;
        GetComponent<AudioSource>().panStereo = stereo_pan;
        if (loop) GetComponent<AudioSource>().loop = true;
        if (ongoing) GetComponent<AudioSource>().Play();
    }

    private void Update()
    {
        if (settings.pause) GetComponent<AudioSource>().Pause();
        else if (!settings.pause && !GetComponent<AudioSource>().isPlaying) GetComponent<AudioSource>().UnPause();

        Upkeep();
    }

    public void Upkeep()
    {
        //Get sound targets from settings and adapt to them
        List<SoundTarget> soundTargets = settings.soundTargets;
        for (int i = 0; i < soundTargets.Count; i++)
        {
            if (soundTargets[i].name == type)
            {
                mute = soundTargets[i].mute;
                volume = soundTargets[i].volume;
            }
        }
		for(int i = 0; i < soundTargets.Count; i++)
		{
			if(soundTargets[i].name == "Master volume")
			{
				volume *= soundTargets[i].volume;
				if(soundTargets[i].mute) mute = soundTargets[i].mute;
				break;
			}
		}
        GetComponent<AudioSource>().mute = mute;
        GetComponent<AudioSource>().volume = volume * volume_modifier;
    }

    public void StopLoop()
    {
        if(GetComponent<AudioSource>()) GetComponent<AudioSource>().loop = false;
    }

    public void PlayClip()
    {
        GetComponent<AudioSource>().loop = loop; 
        GetComponent<AudioSource>().Play();
    }

    public void PauseClip()
    {
        if(GetComponent<AudioSource>()) GetComponent<AudioSource>().Pause();
    }

    public void StopClip()
    {
        if(GetComponent<AudioSource>()) GetComponent<AudioSource>().Stop();
    }

	Coroutine fading;
	IEnumerator FadeOutRoutine()
	{
		float time_increments = fade_timer / 10f;
		float volume_increments = volume_modifier / 10f;
		while(volume_modifier > 0)
		{
			volume_modifier -= volume_increments;			
			yield return new WaitForSeconds(time_increments);	
		}
		if(volume_modifier < 0)
		{
			volume_modifier = 0;
		}
		yield return true;
		StopCoroutine(fading);
	}

	IEnumerator FadeInRoutine(float target_volume)
	{
		float time_increments = fade_timer / 10f;
		float volume_increments = target_volume / 10f;
	
		while(volume_modifier < target_volume)
		{
			volume_modifier += volume_increments;
			yield return new WaitForSeconds(time_increments);
		}
		if(volume_modifier > target_volume)
		{
			volume_modifier = target_volume;
			yield return true;
			StopCoroutine(fading);
		} else if(volume_modifier == target_volume)
		{
			yield return true;
			StopCoroutine(fading);
		}
	}

	public void FadeOut()
	{
		fading = StartCoroutine(FadeOutRoutine());
	}

	public void FadeIn(float target_volume)
	{
		fading = StartCoroutine(FadeInRoutine(target_volume));
	}
}
