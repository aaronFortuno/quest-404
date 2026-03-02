using Godot;

public partial class EndScreen : Control
{
	[Signal]
	public delegate void RestartRequestedEventHandler();

	private Label _titleLabel;
	private Label _endingTypeLabel;
	private RichTextLabel _endingTextLabel;
	private Button _restartButton;

	public override void _Ready()
	{
		_titleLabel = GetNode<Label>("MarginContainer/VBoxContainer/TitleLabel");
		_endingTypeLabel = GetNode<Label>("MarginContainer/VBoxContainer/EndingTypeLabel");
		_endingTextLabel = GetNode<RichTextLabel>("MarginContainer/VBoxContainer/TextPanel/MarginContainer/EndingTextLabel");
		_restartButton = GetNode<Button>("MarginContainer/VBoxContainer/RestartButton");

		_restartButton.Pressed += OnRestartPressed;
	}

	public void ShowEnding(StoryNode node)
	{
		if (node.EndingType == "good")
		{
			_endingTypeLabel.Text = "*** VICTORIA! ***";
			_endingTypeLabel.AddThemeColorOverride("font_color", new Color(1f, 1f, 0f));
			_restartButton.Text = "> Tornar a jugar (pitjor)";
		}
		else
		{
			_endingTypeLabel.Text = "--- HAS MORT ---";
			_endingTypeLabel.AddThemeColorOverride("font_color", new Color(1f, 0.2f, 0.2f));
			_restartButton.Text = "> Torna-ho a provar, perdedor";
		}

		_endingTextLabel.Text = node.Text;
		Visible = true;
		_restartButton.CallDeferred("grab_focus");
	}

	private void OnRestartPressed()
	{
		EmitSignal(SignalName.RestartRequested);
	}
}
