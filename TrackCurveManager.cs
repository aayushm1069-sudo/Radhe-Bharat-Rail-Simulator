using Godot;
using System;

public partial class TrackCurveManager : Area3D
{
	// Artist Inspector se set karega ki ye kis tarah ka curve hai
	[Export] public string CurveZoneType = "Forest"; // Forest, Fields, Tunnel, Station
	[Export] public float CurveSpeedLimitKMH = 45.0f; // Is mod par speed limit kitni hai (e.g. 45 km/h)
	[Export] public bool EnableWheelScreech = true;   // Kya is mod par patri ki aawaz aayegi?

	public override void _Ready()
	{
		// Jab train curve area ke andar enter karegi tab functions connect honge
		BodyEntered += OnTrainEnteredCurve;
		BodyExited += OnTrainExitedCurve;
	}

	private void OnTrainEnteredCurve(Node3D body)
	{
		// MainMenu script ka instance dhoondhna pure scene tree mein
		var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu");
		
		if (mainMenuNode != null)
		{
			GD.Print($"RBRS Curve System: Train entered {CurveZoneType} curve zone! Speed Limit: {CurveSpeedLimitKMH} KM/H");
			
			// 1. MainMenu ko alert bhejna curve ki speed limit enforce karne ke liye
			mainMenuNode.SetMeta("CurrentCurveSpeedLimit", CurveSpeedLimitKMH);

			// 2. Agar friction code pehle se aapne MainMenu me likha hai, toh use trigger karna
			if (EnableWheelScreech)
			{
				mainMenuNode.SetMeta("IsOnCurve", true);
				GD.Print("RBRS Audio: Curve Wheel Screech Sound Activated.");
			}
		}
	}

	private void OnTrainExitedCurve(Node3D body)
	{
		var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu");
		
		if (mainMenuNode != null)
		{
			GD.Print($"RBRS Curve System: Train safely exited {CurveZoneType} curve. Normal track speed resumed.");
			
			// Limit aur sound ko reset karna
			mainMenuNode.SetMeta("CurrentCurveSpeedLimit", 130.0f); // Default MPS limit (e.g. 130 km/h)
			mainMenuNode.SetMeta("IsOnCurve", false);
		}
	}
}
