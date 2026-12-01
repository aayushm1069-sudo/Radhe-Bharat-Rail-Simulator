using Godot;
using System;

public partial class LocoThrottle : Area3D
{
	[Export] private Node3D _throttleLeverMesh; 
	[Export] private float _minRotation = -45.0f; 
	[Export] private float _maxRotation = 45.0f;  

	private bool _isDragging = false;
	private float _throttlePercent = 0.0f; 
	
	public float CurrentThrottle => _throttlePercent;

	public override void _Ready()
	{
		UpdateLeverVisuals();
	}

	public override void _InputEvent(Camera3D camera, InputEvent @event, Vector3 position, Vector3 normal, int shapeIdx)
	{
		if (@event is InputEventMouseButton mouseBtn && mouseBtn.ButtonIndex == MouseButton.Left)
		{
			_isDragging = mouseBtn.Pressed;
		}

		if (_isDragging && @event is InputEventMouseMotion mouseMotion)
		{
			float deltaMove = -mouseMotion.Relative.Y * 0.5f; 
			_throttlePercent = Mathf.Clamp(_throttlePercent + deltaMove, 0.0f, 100.0f);

			UpdateLeverVisuals();
			GD.Print($"RBRS Core: Throttle Power -> {Mathf.RoundToInt(_throttlePercent)}%");
		 // --- BRIDGE CODE FOR THROTTLE ---
			var mainMenuNode = GetNodeOrNull<MainMenu>("/root/Main Menu");
			if (mainMenuNode != null)
			{
				// Yahan throttle input link hoga
		}
	}
}
	private void UpdateLeverVisuals()
	{
		if (_throttleLeverMesh == null) return;
		float targetAngle = Mathf.Lerp(_minRotation, _maxRotation, _throttlePercent / 100.0f);
		Vector3 currentRot = _throttleLeverMesh.RotationDegrees;
		currentRot.X = targetAngle;
		_throttleLeverMesh.RotationDegrees = currentRot;
	}
}
