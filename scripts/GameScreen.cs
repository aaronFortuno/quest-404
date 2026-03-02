using Godot;
using System;
using System.Collections.Generic;

public partial class GameScreen : Control
{
	[Signal]
	public delegate void ChoiceSelectedEventHandler(string nextNodeId);

	private Label _titleLabel;
	private RichTextLabel _textLabel;
	private VBoxContainer _choicesContainer;
	private Timer _typewriterTimer;

	private string _fullText = "";
	private int _charIndex = 0;
	private bool _isTyping = false;
	private List<Choice> _pendingChoices;

	private float _cursorBlinkTime = 0f;
	private bool _cursorVisible = true;

	public override void _Ready()
	{
		_titleLabel = GetNode<Label>("MarginContainer/VBoxContainer/TitleLabel");
		_textLabel = GetNode<RichTextLabel>("MarginContainer/VBoxContainer/TextPanel/MarginContainer/TextLabel");
		_choicesContainer = GetNode<VBoxContainer>("MarginContainer/VBoxContainer/ChoicesContainer");

		_typewriterTimer = new Timer();
		_typewriterTimer.WaitTime = 0.03;
		_typewriterTimer.Timeout += OnTypewriterTick;
		AddChild(_typewriterTimer);
	}

	public override void _Process(double delta)
	{
		if (_isTyping)
		{
			_cursorBlinkTime += (float)delta;
			if (_cursorBlinkTime >= 0.5f)
			{
				_cursorBlinkTime = 0f;
				_cursorVisible = !_cursorVisible;
				UpdateDisplayedText();
			}
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!Visible) return;

		if (_isTyping && @event.IsPressed() && !@event.IsEcho())
		{
			// Skip typewriter on any key/click except navigation keys
			if (@event is InputEventKey key)
			{
				if (key.Keycode != Key.Up && key.Keycode != Key.Down &&
					key.Keycode != Key.Left && key.Keycode != Key.Right &&
					key.Keycode != Key.Tab)
				{
					SkipTypewriter();
					GetViewport().SetInputAsHandled();
				}
			}
			else if (@event is InputEventMouseButton mb && mb.Pressed)
			{
				SkipTypewriter();
				GetViewport().SetInputAsHandled();
			}
		}
	}

	public void ShowNode(StoryNode node)
	{
		_textLabel.Text = "";
		ClearChoices();

		_fullText = node.Text;
		_charIndex = 0;
		_isTyping = true;
		_cursorVisible = true;
		_cursorBlinkTime = 0f;
		_pendingChoices = node.Choices;

		_typewriterTimer.Start();
	}

	private void OnTypewriterTick()
	{
		if (_charIndex < _fullText.Length)
		{
			_charIndex++;
			UpdateDisplayedText();
		}
		else
		{
			FinishTypewriter();
		}
	}

	private void SkipTypewriter()
	{
		_charIndex = _fullText.Length;
		FinishTypewriter();
	}

	private void FinishTypewriter()
	{
		_isTyping = false;
		_typewriterTimer.Stop();
		_textLabel.Text = _fullText;
		ShowChoices();
	}

	private void UpdateDisplayedText()
	{
		string displayed = _fullText.Substring(0, _charIndex);
		if (_isTyping && _cursorVisible)
			displayed += "_";
		_textLabel.Text = displayed;
	}

	private void ShowChoices()
	{
		if (_pendingChoices == null) return;

		var buttons = new List<Button>();

		for (int i = 0; i < _pendingChoices.Count; i++)
		{
			var choice = _pendingChoices[i];
			var button = new Button();
			button.Text = $"> {choice.Label}";
			button.Alignment = HorizontalAlignment.Left;
			button.FocusMode = FocusModeEnum.All;

			button.AddThemeColorOverride("font_color", new Color(0.67f, 0.67f, 0.67f));
			button.AddThemeColorOverride("font_hover_color", new Color(1f, 1f, 0f));
			button.AddThemeColorOverride("font_focus_color", new Color(1f, 1f, 0f));
			button.AddThemeColorOverride("font_pressed_color", new Color(1f, 1f, 1f));

			var styleNormal = new StyleBoxFlat();
			styleNormal.BgColor = new Color(0, 0, 0, 0);
			button.AddThemeStyleboxOverride("normal", styleNormal);

			var styleHover = new StyleBoxFlat();
			styleHover.BgColor = new Color(1, 1, 1, 0.1f);
			button.AddThemeStyleboxOverride("hover", styleHover);

			var stylePressed = new StyleBoxFlat();
			stylePressed.BgColor = new Color(1, 1, 1, 0.2f);
			button.AddThemeStyleboxOverride("pressed", stylePressed);

			var styleFocus = new StyleBoxFlat();
			styleFocus.BgColor = new Color(1, 1, 1, 0.1f);
			button.AddThemeStyleboxOverride("focus", styleFocus);

			string nextId = choice.NextNodeId;
			button.Pressed += () => OnChoicePressed(nextId);

			_choicesContainer.AddChild(button);
			buttons.Add(button);
		}

		// Set up focus neighbors so Up/Down arrows cycle through buttons
		for (int i = 0; i < buttons.Count; i++)
		{
			var prev = buttons[i == 0 ? buttons.Count - 1 : i - 1];
			var next = buttons[i == buttons.Count - 1 ? 0 : i + 1];

			buttons[i].FocusNeighborTop = prev.GetPath();
			buttons[i].FocusNeighborBottom = next.GetPath();
			buttons[i].FocusPrevious = prev.GetPath();
			buttons[i].FocusNext = next.GetPath();
		}

		// Focus first button by default
		if (buttons.Count > 0)
		{
			buttons[0].CallDeferred("grab_focus");
		}
	}

	private void ClearChoices()
	{
		foreach (var child in _choicesContainer.GetChildren())
		{
			child.QueueFree();
		}
	}

	private void OnChoicePressed(string nextNodeId)
	{
		EmitSignal(SignalName.ChoiceSelected, nextNodeId);
	}
}
