using Godot;
using System;

public partial class LocoInteractiveDoors : Area3D
{
	// --- Artist/Modder Configurable Settings ---
	[Export] public string AssetType = "LocoGate"; // LocoGate, CoachGate, SleeperWindow, GeneralWindow, AcWindow (Do Not Change)
	[Export] private Node3D _interactiveMesh;       // Door ya Window ka 3D model node
	[Export] private Vector3 _openRotationOffset = new Vector3(0, 90, 0); // Khulne par kitna ghumega (Doors ke liye)
	[Export] private Vector3 _openPositionOffset = new Vector3(0, -0.5f, 0); // Khulne par kitna niche sarkega (Windows ke liye sliding math)
	[Export] private float _animationSpeed = 4.0f;

	private bool _isOpen = false;
	private Vector3 _initialRotation;
	private Vector3 _initialPosition;
	private Vector3 _targetRotation;
	private Vector3 _targetPosition;

			public override void _Ready()
	{
		// AC Window safety lock check: Agar AC window hai to dynamic processing aur input dono band
		if (AssetType == "AcWindow")
		{
			GD.Print("RBRS Protection: AC Windows are factory-sealed. Click interaction disabled.");
			SetProcessInput(false); // Direct safe Godot method to disable clicks
			return;
		}

		if (_interactiveMesh != null)
		{
			_initialRotation = _interactiveMesh.RotationDegrees;
			_initialPosition = _interactiveMesh.Position;
			_targetRotation = _initialRotation;
			_targetPosition = _initialPosition;
		}

		// Mouse click event connect karna
		InputEvent += OnMeshClicked;
	}

	// --- MOUSE CLICK DETECTION (No Buttons Needed) ---
	private void OnMeshClicked(Node camera, InputEvent @event, Vector3 position, Vector3 normal, long shapeIdx)
	{
		if (@event is InputEventMouseButton mouseBtn && mouseBtn.ButtonIndex == MouseButton.Left && mouseBtn.Pressed)
		{
			// Departure ke waqt agar automatic gate closing system chal raha hai, toh gate open hone se rokna
			var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu");
			if (mainMenuNode != null && mainMenuNode.HasMeta("IsDepartureAuthorized") && mainMenuNode.GetMeta("IsDepartureAuthorized").AsBool())
			{
				if (AssetType == "LocoGate" || AssetType == "CoachGate")
				{
					GD.Print("RBRS Operations: Train is in departure protocol! Safety lock active, cannot open doors.");
					return; 
				}
			}

			// State Toggle (Open <-> Close)
			_isOpen = !_isOpen;
			
			if (_interactiveMesh != null)
			{
				if (AssetType == "LocoGate" || AssetType == "CoachGate")
				{
					// Doors aamtaur par rotate hote hain (Hinge rotation)
					_targetRotation = _isOpen ? _initialRotation + _openRotationOffset : _initialRotation;
					GD.Print($"RBRS Interactive: [{AssetType}] is now {(_isOpen ? "OPENED" : "CLOSED")} via direct mouse click.");
				}
				else if (AssetType == "SleeperWindow" || AssetType == "GeneralWindow")
				{
					// Indian sleeper/general windows up/down slide hoti hain (Position displacement)
					_targetPosition = _isOpen ? _initialPosition + _openPositionOffset : _initialPosition;
					GD.Print($"RBRS Interactive: [{AssetType}] is now {(_isOpen ? "OPENED/SLID" : "CLOSED")} via direct mouse click.");
				}
			}
		}
	}

	// Smooth transition loop framework
	public override void _PhysicsProcess(double delta)
	{
		if (_interactiveMesh == null || AssetType == "AcWindow") return;

		float deltaSeconds = (float)delta;

		// Smoothly model ko target rotation aur position par lekar jaana (Makkhan animation feel)
		_interactiveMesh.RotationDegrees = _interactiveMesh.RotationDegrees.Lerp(_targetRotation, _animationSpeed * deltaSeconds);
		_interactiveMesh.Position = _interactiveMesh.Position.Lerp(_targetPosition, _animationSpeed * deltaSeconds);
	}
}
