using Godot;
using System;

public partial class RbrsGateAndInterlockingManager : Node3D
{
	// --- Artist/Modder Configurable Properties ---
	[Export] public bool IsDayTime = true; // Din me Flags (Jhandi), Raat me Lamps (Lalten)
	[Export] private AudioStreamPlayer3D _gateWarningAudioPlayer; // "Train aa rahi hai phatak paar na kare"
	[Export] private Node3D _pointsmanMesh;
	[Export] private Node3D _gatemanMesh;

	private bool _isOpposingTrainComing = false;
	private float _trainDistanceToGateMeters = 999.0f;

	public override void _Ready()
	{
		// Invisible Detection Area: Phatak se thodi doori par player train detect karne ke liye
		var gateTriggerZone = GetNodeOrNull<Area3D>("GateTriggerZone");
		if (gateTriggerZone != null)
		{
			gateTriggerZone.BodyEntered += OnTrainApproachingGateZone;
			gateTriggerZone.BodyExited += OnTrainClearedGateZone;
		}

		EvaluateGateSafetyProtocols();
	}

	// --- DYNAMIC INTERLOCKING ENGINE ---
	public void SetOpposingTrafficStatus(bool isIncomingTrafficDetected)
	{
		_isOpposingTrainComing = isIncomingTrafficDetected;
		EvaluateGateSafetyProtocols();
	}

	public override void _PhysicsProcess(double delta)
	{
		// Real-time tracking check: Phatak se 5 metre ki doori par train automatic rokne ka logic
		if (_isOpposingTrainComing && _trainDistanceToGateMeters <= 5.0f)
		{
			var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu");
			if (mainMenuNode != null)
			{
				// MainMenu ke register ko alert bhejna taaki automatic emergency brakes lag sakein
				mainMenuNode.SetMeta("KavachEmergencyHaltActive", true);
				GD.Print("RBRS Operations: Opposing train detected ahead. Train forced to halt 5 meters before LC Gate!");
			}
		}
	}

	private void OnTrainApproachingGateZone(Node3D body)
	{
		// Phatak band hone ka unique automatic voice announcement alarm play hona
		if (_gateWarningAudioPlayer != null && !_gateWarningAudioPlayer.Playing)
		{
			GD.Print("RBRS Audio: LC Gate Alarm - 'Train aa rahi hai kripya phatak paar na kare'");
			_gateWarningAudioPlayer.Play();
		}

		_trainDistanceToGateMeters = 20.0f; // Temporary simulator framework tracker distance
		EvaluateGateSafetyProtocols();
	}

	private void OnTrainClearedGateZone(Node3D body)
	{
		// Train crossing khatam hote hi teeno taraf se signals (Pointsman, Gateman, SM) green ho jayenge
		_isOpposingTrainComing = false;
		
		EvaluateGateSafetyProtocols();
		
		var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu");
		if (mainMenuNode != null)
		{
			mainMenuNode.SetMeta("KavachEmergencyHaltActive", false);
			mainMenuNode.SetMeta("IsDepartureAuthorized", true); // Dynamic authorization cleared!
		}
		
		GD.Print("RBRS Operations: Train crossed safely. Gateman, Pointsman & SM signals turned to GREEN.");
	}

	private void EvaluateGateSafetyProtocols()
	{
		if (_isOpposingTrainComing)
		{
			// Red Signal Exchange Logic (Aage se train aa rahi hai)
			GD.Print($"RBRS Visuals: Gateman displaying RED {(IsDayTime ? "FLAG" : "LAMP SIGNAL")} due to oncoming traffic protection.");
			UpdateStaffVisuals(false);
		}
		else
		{
			// Clean Green Route Clear Signals (Rasta ekdam saaf hai)
			GD.Print($"RBRS Visuals: Gateman displaying GREEN {(IsDayTime ? "FLAG" : "LAMP SIGNAL")}. Track is isolated and safe.");
			UpdateStaffVisuals(true);
		}
	}

	private void UpdateStaffVisuals(bool isGreen)
	{
		// Artist jab mesh banayenge, toh ye visually unke 3D model ke haath ya rotation ko badal dega
		if (_gatemanMesh != null)
		{
			_gatemanMesh.RotationDegrees = isGreen ? new Vector3(0, 90, 0) : new Vector3(90, 0, 0);
		}
		if (_pointsmanMesh != null)
		{
			_pointsmanMesh.RotationDegrees = isGreen ? new Vector3(0, 90, 0) : new Vector3(90, 0, 0);
		}
	}
}
