using Godot;
using System;

public partial class LocoBrake : Area3D
{
	[Export] private Node3D _brakeHandleMesh; 
	[Export] private float _minRotation = 0.0f;   
	[Export] private float _maxRotation = 90.0f;  

	private bool _isDragging = false;
	private float _brakeApplication = 0.0f; 
	
	public float BrakePipePressure { get; private set; } = 5.0f; 
	public float CurrentBrakeForce => _brakeApplication;

	public override void _Ready()
	{
		UpdateBrakeVisuals();
	}

	public override void _InputEvent(Camera3D camera, InputEvent @event, Vector3 position, Vector3 normal, int shapeIdx)
	{
		if (@event is InputEventMouseButton mouseBtn && mouseBtn.ButtonIndex == MouseButton.Left)
		{
			_isDragging = mouseBtn.Pressed;
		}

		if (_isDragging && @event is InputEventMouseMotion mouseMotion)
		{
			float deltaMove = mouseMotion.Relative.Y * 0.5f; 
			_brakeApplication = Mathf.Clamp(_brakeApplication + deltaMove, 0.0f, 100.0f);
			BrakePipePressure = 5.0f - (_brakeApplication / 100.0f * 2.1f); 

			UpdateBrakeVisuals();
			GD.Print($"RBRS Core: Brake Applied -> {Mathf.RoundToInt(_brakeApplication)}% | BP Pressure -> {BrakePipePressure:F2} kg/cm²");
		// --- BRIDGE CODE: ISKO YAHAN FUNCTION KE ANDAR RAKHNA HAI ---
			var mainMenuNode = GetNodeOrNull<MainMenu>("/root/Main Menu"); // Apne Scene ke root name ke hisab se ("Main Menu" ya "MainMenu")
			if (mainMenuNode != null)
			{
				// Yahan aapka MainMenu ka sound ya physics sync karne ka dynamic system chalega
		}
		}
		}

	private void UpdateBrakeVisuals()
	{
		if (_brakeHandleMesh == null) return;
		float targetAngle = Mathf.Lerp(_minRotation, _maxRotation, _brakeApplication / 100.0f);
		Vector3 currentRot = _brakeHandleMesh.RotationDegrees;
		currentRot.Y = targetAngle; 
		_brakeHandleMesh.RotationDegrees = currentRot;
	}
}
