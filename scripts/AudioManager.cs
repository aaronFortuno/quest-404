using Godot;

public partial class AudioManager : Node
{
	private AudioStreamPlayer _musicPlayer;
	private AudioStreamPlayer _sfxPlayer;

	private AudioStream _sfxChoice;
	private AudioStream _sfxVictory;
	private AudioStream _sfxDeath;
	private bool _musicStopped = false;

	public override void _Ready()
	{
		_musicPlayer = new AudioStreamPlayer();
		_musicPlayer.Bus = "Master";
		_musicPlayer.VolumeDb = -6;
		_musicPlayer.Finished += OnMusicFinished;
		AddChild(_musicPlayer);

		_sfxPlayer = new AudioStreamPlayer();
		_sfxPlayer.Bus = "Master";
		_sfxPlayer.VolumeDb = -3;
		AddChild(_sfxPlayer);

		_sfxChoice = GD.Load<AudioStream>("res://audio/sfx_choice.wav");
		_sfxVictory = GD.Load<AudioStream>("res://audio/sfx_victory.wav");
		_sfxDeath = GD.Load<AudioStream>("res://audio/sfx_death.wav");

		var music = GD.Load<AudioStream>("res://audio/music_loop.wav");
		if (music != null)
		{
			_musicPlayer.Stream = music;
			_musicPlayer.Play();
		}
	}

	private void OnMusicFinished()
	{
		if (!_musicStopped)
		{
			_musicPlayer.Play();
		}
	}

	public void PlayChoice()
	{
		if (_sfxChoice != null)
		{
			_sfxPlayer.Stream = _sfxChoice;
			_sfxPlayer.Play();
		}
	}

	public void PlayVictory()
	{
		_musicStopped = true;
		_musicPlayer.Stop();
		if (_sfxVictory != null)
		{
			_sfxPlayer.Stream = _sfxVictory;
			_sfxPlayer.Play();
		}
	}

	public void PlayDeath()
	{
		if (_sfxDeath != null)
		{
			_sfxPlayer.Stream = _sfxDeath;
			_sfxPlayer.Play();
		}
	}

	public void ResumeMusic()
	{
		_musicStopped = false;
		if (!_musicPlayer.Playing)
		{
			_musicPlayer.Play();
		}
	}
}
