using Godot;
using System;

public partial class TrackSwitchPoint : Node3D
{
	// Artist inspector se physical track switch levers aur tracks assign karega
	[Export] private Node3D _switchLeverMesh;       // Lever jo cabin ya trackside ghumega
	[Export] private MeshInstance3D _tongueRailLeft; // Patli wali patri jo left move hoti hai
	[Export] private MeshInstance3D _tongueRailRight;// Patli wali patri jo right move hoti hai

	// Track Navigation Paths (Godot ke Path3D nodes jise train follow karti hai)
	[Export] private Path3D _mainTrackPath;   // Seedha jaane wala track path
	[Export] private Path3D _divergentPath;   // Divert (Turnout) hone wala track path

	// --- AUTOMATIC ROUTE CONFIGURATION ---
	[Export] public bool ShouldDivertForThisTrain = true; // Kya is train ko loop line pe bhejna hai?

	private bool _isDiverted = false; // False = Main Line, True = Loop Line

	public Path3D ActiveTrackPath => _isDiverted ? _divergentPath : _mainTrackPath;
	public bool IsDiverted => _isDiverted;

	public override void _Ready()
	{
		// 3D Engine Setup: Trigger zone se automatic train detect karna
		var triggerZone = GetNodeOrNull<Area3D>("DetectionZone");
		if (triggerZone != null)
		{
			triggerZone.BodyEntered += OnTrainApproachingInterlocking;
		}
		
		UpdateSwitchVisuals();
	}

	// --- DYNAMIC AUTOMATIC TRACK SWITCH LOGIC (No Hardcoding) ---
	private void OnTrainApproachingInterlocking(Node3D body)
	{
		// MainMenu script ka instance dhoondhna pure scene tree mein
		var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu"); // Aapke main scene ke root node ka exact naam
		
		if (mainMenuNode != null && mainMenuNode.HasMeta("ActiveTrainNumber"))
		{
			// MainMenu se dynamic active train number fetch hoga
			string currentLiveTrainNum = mainMenuNode.GetMeta("ActiveTrainNumber").ToString();

			if (!string.IsNullOrEmpty(currentLiveTrainNum))
			{
				// Automatic Track Change Decision based on Artist Layout configuration
				_isDiverted = ShouldDivertForThisTrain; 
				UpdateSwitchVisuals();
				
				GD.Print($"RBRS RRI System: [AUTOMATIC] Points successfully altered for Dynamic Train #{currentLiveTrainNum}. Route: {(_isDiverted ? "LOOP LINE" : "MAIN LINE")}");
			}
		}
	}

	private void UpdateSwitchVisuals()
	{
		// 1. Visual Switch Lever Rotation Simulation
		if (_switchLeverMesh != null)
		{
			float targetLeverAngle = _isDiverted ? 45.0f : -45.0f;
			Vector3 currentRot = _switchLeverMesh.RotationDegrees;
			currentRot.Z = targetLeverAngle;
			_switchLeverMesh.RotationDegrees = currentRot;
		}

		// 2. Tongue Rails Movement (Patri ka halka sa sarakna)
		if (_tongueRailLeft != null && _tongueRailRight != null)
		{
			Vector3 leftPos = _tongueRailLeft.Position;
			Vector3 rightPos = _tongueRailRight.Position;

			leftPos.X = _isDiverted ? -0.15f : 0.0f;
			rightPos.X = _isDiverted ? 0.0f : 0.15f;

			_tongueRailLeft.Position = leftPos;
			_tongueRailRight.Position = rightPos;
		}
	}
}
