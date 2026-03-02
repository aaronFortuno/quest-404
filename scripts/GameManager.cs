using Godot;
using System.Collections.Generic;

public partial class GameManager : Node
{
	private GameScreen _gameScreen;
	private EndScreen _endScreen;
	private AudioManager _audioManager;
	private Dictionary<string, StoryNode> _nodes;
	private ColorRect _flashRect;

	public override void _Ready()
	{
		_gameScreen = GetNode<GameScreen>("GameScreen");
		_endScreen = GetNode<EndScreen>("EndScreen");
		_audioManager = GetNode<AudioManager>("AudioManager");
		_flashRect = GetNode<ColorRect>("FlashRect");

		_nodes = StoryData.GetAllNodes();

		_gameScreen.ChoiceSelected += OnChoiceSelected;
		_endScreen.RestartRequested += RestartGame;

		_flashRect.Visible = false;
		_flashRect.Color = new Color(1, 1, 1, 0);

		LoadNode("node1");
	}

	private void LoadNode(string nodeId)
	{
		if (!_nodes.ContainsKey(nodeId))
		{
			GD.PrintErr($"Node not found: {nodeId}");
			return;
		}

		var node = _nodes[nodeId];

		if (node.IsEnding)
		{
			ShowEnding(node);
		}
		else
		{
			_gameScreen.Visible = true;
			_endScreen.Visible = false;
			_gameScreen.ShowNode(node);
		}
	}

	private void OnChoiceSelected(string nextNodeId)
	{
		_audioManager.PlayChoice();
		PlayFlash();
		LoadNode(nextNodeId);
	}

	private void ShowEnding(StoryNode node)
	{
		_gameScreen.Visible = false;
		_endScreen.Visible = true;
		_endScreen.ShowEnding(node);

		if (node.EndingType == "good")
			_audioManager.PlayVictory();
		else
			_audioManager.PlayDeath();
	}

	private void RestartGame()
	{
		_audioManager.PlayChoice();
		_audioManager.ResumeMusic();
		PlayFlash();
		LoadNode("node1");
	}

	private async void PlayFlash()
	{
		_flashRect.Visible = true;
		_flashRect.Color = new Color(1, 1, 1, 0.6f);

		var tween = CreateTween();
		tween.TweenProperty(_flashRect, "color", new Color(1, 1, 1, 0), 0.3);
		await ToSignal(tween, Tween.SignalName.Finished);

		_flashRect.Visible = false;
	}
}
