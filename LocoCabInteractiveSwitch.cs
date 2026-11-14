using Godot;
using System;

public partial class LocoCabInteractiveSwitch : Area3D
{
	// --- सभी केबिन और बाहरी लाइट्स के फंक्शन्स ---
	public enum SwitchActionType 
	{ 
		HornLow, 
		HornHigh, 
		CabLight, 
		TopHeadlight,       // इंजन की मुख्य ऊपर वाली हेडलाइट
		RearHeadlight,      // पीछे वाली हेडलाइट
		FrontMarkerLights,  // आगे की छोटी मार्कर लाइट्स (White/Red)
		RearMarkerLights,   // पीछे की छोटी मार्कर लाइट्स
		FrontSmallLights,   // आगे की बफ़र/छोटी लाइट्स
		RearSmallLights,    // पीछे की छोटी लाइट्स
		Wipers 
	}

	[Export] public SwitchActionType ButtonFunction = SwitchActionType.TopHeadlight;

	// 3D स्विच का मेश (क्लिक करने पर घूमने/दबने के लिए)
	[Export] private Node3D _switchButtonMesh;

	// ऑडियो, लाइट्स (एक या एक से ज़्यादा लाइट्स के लिए Array), और वाइपर रेफ़रेंस
	[Export] private AudioStreamPlayer3D _hornAudioPlayer;
	[Export] private Light3D[] _targetLights; // एक साथ 2 या 4 छोटी लाइट्स ऑन/ऑफ करने के लिए
	[Export] private Node3D _wiperLeftMesh;
	[Export] private Node3D _wiperRightMesh;

	private bool _isSwitchOn = false;
	private float _wiperTimer = 0.0f;

	public override void _Ready()
	{
		// शुरुआत में सभी लाइट्स बंद रखना
		UpdateLightsState(false);
		InputEvent += OnCabSwitchClicked;
	}

	private void OnCabSwitchClicked(Node camera, InputEvent @event, Vector3 position, Vector3 normal, long shapeIdx)
	{
		if (@event is InputEventMouseButton mouseBtn && mouseBtn.ButtonIndex == MouseButton.Left)
		{
			// 1. हॉर्न पुश-बटन (दबाए रखने तक बजेगा)
			if (ButtonFunction == SwitchActionType.HornLow || ButtonFunction == SwitchActionType.HornHigh)
			{
				if (mouseBtn.Pressed)
				{
					if (_hornAudioPlayer != null && !_hornAudioPlayer.Playing)
					{
						_hornAudioPlayer.PitchScale = (ButtonFunction == SwitchActionType.HornHigh) ? 1.15f : 0.85f;
						_hornAudioPlayer.Play();
					}
					AnimateSwitchVisual(true);
					GD.Print($"RBRS Cab Control: [{ButtonFunction}] Honking Active!");
				}
				else
				{
					if (_hornAudioPlayer != null) _hornAudioPlayer.Stop();
					AnimateSwitchVisual(false);
				}
				return;
			}

			// 2. टॉगल स्विच (सभी लाइट्स और वाइपर्स के लिए)
			if (mouseBtn.Pressed)
			{
				_isSwitchOn = !_isSwitchOn;
				AnimateSwitchVisual(_isSwitchOn);

				if (ButtonFunction == SwitchActionType.Wipers)
				{
					GD.Print($"RBRS Cab Control: Wipers turned {(_isSwitchOn ? "ON" : "OFF")}");
				}
				else
				{
					// सभी जुड़ी हुई लाइट्स (Top, Rear, Marker, Small) को एक साथ ON या OFF करना
					UpdateLightsState(_isSwitchOn);
					GD.Print($"RBRS Cab Lighting: [{ButtonFunction}] turned {(_isSwitchOn ? "ON" : "OFF")}");
				}
			}
		}
	}

	// एक ही स्विच से जुड़ी एक या ज़्यादा लाइट्स को कंट्रोल करना
	private void UpdateLightsState(bool state)
	{
		if (_targetLights == null) return;

		foreach (Light3D light in _targetLights)
		{
			if (light != null)
			{
				light.Visible = state;
			}
		}
	}

	private void AnimateSwitchVisual(bool active)
	{
		if (_switchButtonMesh != null)
		{
			Vector3 rot = _switchButtonMesh.RotationDegrees;
			rot.X = active ? 25.0f : -25.0f;
			_switchButtonMesh.RotationDegrees = rot;
		}
	}

	public override void _Process(double delta)
	{
		if (ButtonFunction == SwitchActionType.Wipers && _isSwitchOn)
		{
			_wiperTimer += (float)delta * 4.0f;
			float wiperAngle = Mathf.Sin(_wiperTimer) * 45.0f;

			if (_wiperLeftMesh != null)
				_wiperLeftMesh.RotationDegrees = new Vector3(0, 0, wiperAngle);
			if (_wiperRightMesh != null)
				_wiperRightMesh.RotationDegrees = new Vector3(0, 0, wiperAngle);
		}
	}
}
