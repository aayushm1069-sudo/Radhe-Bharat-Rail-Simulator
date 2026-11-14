using Godot;
using System;

public partial class RbrsAiTrafficManager : Node3D
{
	// --- DYNAMIC RUNTIME CONFIGURATION (No Hardcoding) ---
	// Artist Inspector me apni marzi se koi bhi custom category naam daal sakta hai, code me kuch bhi fix nahi hai
	[Export] public string TrainCategory = ""; 
	[Export] public float TargetScheduleSpeedKMH = 110.0f; // AI train ki default limit (Modder ise change kar sakta hai)
	
	[Export] private AudioStreamPlayer3D _aiHornPlayer;

	private float _currentAiSpeed = 0.0f;
	private bool _isSignalRed = false;

	public override void _Ready()
	{
		// 1. Initial speed set karna schedule ke hisab se
		_currentAiSpeed = TargetScheduleSpeedKMH;

		// 2. Agar artist ne engine package me category ka naam khali choda hai, toh framework safe default tag de dega
		if (string.IsNullOrEmpty(TrainCategory))
		{
			TrainCategory = "Custom_AI_Loco"; // Default fallback metadata tag to prevent system crash
		}

		// Visual interlocking signals connect karna dynamically
		var signalDetector = GetNodeOrNull<Area3D>("SignalDetector");
		if (signalDetector != null)
		{
			signalDetector.AreaEntered += (area) => OnSignalChanged(area, true);
			signalDetector.AreaExited += (area) => OnSignalChanged(area, false);
		}

		var crossingDetector = GetNodeOrNull<Area3D>("CrossingDetector");
		if (crossingDetector != null)
		{
			crossingDetector.BodyEntered += OnApproachStationOrCrossing;
		}

		GD.Print($"RBRS AI Engine: Dynamic Asset Registry Locked! Loaded Autonomous Category: [{TrainCategory}] with Scheduled MPS: {TargetScheduleSpeedKMH} KM/H");
	}

	public override void _PhysicsProcess(double delta)
	{
		float deltaSeconds = (float)delta;

		if (_isSignalRed)
		{
			// Red signal par automatic independent decelerating air brakes calculation
			_currentAiSpeed = Mathf.MoveToward(_currentAiSpeed, 0.0f, 4.0f * deltaSeconds);
		}
		else
		{
			// Green signal par automatic smoothly acceleration target velocity tak
			_currentAiSpeed = Mathf.MoveToward(_currentAiSpeed, TargetScheduleSpeedKMH, 2.0f * deltaSeconds);
		}

		var parentPathFollow = GetParent() as PathFollow3D;
		if (parentPathFollow != null && _currentAiSpeed > 0.0f)
		{
			float speedInMetersPerSecond = (_currentAiSpeed / 3600.0f) * 1000.0f;
			parentPathFollow.Progress += speedInMetersPerSecond * deltaSeconds;
		}
	}

	private void OnApproachStationOrCrossing(Node3D body)
	{
		if (_aiHornPlayer != null && !_aiHornPlayer.Playing)
		{
			// Dynamic console logging category string ke sath
			GD.Print($"RBRS AI Audio: [{TrainCategory}] playing continuous 3D doppler horn on crossing approach.");
			_aiHornPlayer.Play();
		}
	// --- Dynamic Gate Signal Linkage ---
// AI train jis phatak (LC Gate) ke area me enter karegi, uske script method ko hit karegi
var gateManager = body.GetNodeOrNull<RbrsGateAndInterlockingManager>("RbrsGateAndInterlockingManager");
if (gateManager != null)
{
	// Phatak manager ko bolna ki aage tracks par train active hai (Gate lock signal active)
	gateManager.SetOpposingTrafficStatus(true);
}
	}

	private void OnSignalChanged(Area3D area, bool isEnteringRedZone)
	{
		if (area.HasMeta("IsRedSignal"))
		{
			_isSignalRed = isEnteringRedZone;
			GD.Print($"RBRS AI Interlocking: [{TrainCategory}] updated signal state. IsRed: {_isSignalRed} | Live Speed: {_currentAiSpeed} KM/H");
		}
	}
}
