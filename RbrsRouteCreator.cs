using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

public partial class RbrsRouteCreator : Node3D
{
	[Export] public bool IsEditorActive = false;
	[Export] public float TrackSnapGridSize = 2.0f;
	[Export] public float CameraFlySpeed = 50.0f;
	[Export] private PackedScene _lightweightTrackSegmentPrefab;

	[Export] public int CurrentEditorMode = 0; 
	[Export] public string SelectedGlbModelName = "Station_Platform.glb";

	private List<Vector3> _trackControlPoints = new List<Vector3>();
	private List<string> _placed3DPropsData = new List<string>();
	private Path3D _activeEditorPath;
	private Camera3D _editorCamera;
	private LineEdit _routeNameInput;
	private Label _modeStatusLabel;
	private CanvasLayer _editorCanvas;

	public override void _Ready()
	{
		if (!IsEditorActive)
		{
			SetProcessInput(false);
			SetProcess(false);
			return;
		}

		// 1. एडिटर के लिए अपना 3D कैमरा, रोशनी और आसमान बनाना
		SetupEnvironmentAndCamera();

		// 2. एडिटर के लिए बड़ा हरा 3D मैदान (Ground) बनाना
		CreateEditorGround();

		_activeEditorPath = new Path3D();
		_activeEditorPath.Curve = new Curve3D();
		AddChild(_activeEditorPath);

		BuildCreatorAutoUI();
		GD.Print("RBRS Route Creator: 3D Ground, Camera & UI Ready!");
	}

	private void SetupEnvironmentAndCamera()
	{
		_editorCamera = new Camera3D();
		_editorCamera.Position = new Vector3(0, 25, 40);
		_editorCamera.RotationDegrees = new Vector3(-30, 0, 0);
		AddChild(_editorCamera);
		_editorCamera.MakeCurrent();

		var sunLight = new DirectionalLight3D();
		sunLight.RotationDegrees = new Vector3(-45, 45, 0);
		AddChild(sunLight);

		// नीला आसमान (WorldEnvironment) ताकि बैकग्राउंड काला न दिखे
		var worldEnv = new WorldEnvironment();
		var env = new Godot.Environment();
		env.BackgroundMode = Godot.Environment.BGMode.Color;
		env.BackgroundColor = new Color(0.53f, 0.81f, 0.92f); // आसमानी नीला रंग
		worldEnv.Environment = env;
		AddChild(worldEnv);
	}

	private void CreateEditorGround()
	{
		var groundBody = new StaticBody3D();
		var meshInstance = new MeshInstance3D();
		var planeMesh = new PlaneMesh();
		planeMesh.Size = new Vector2(5000, 5000);
		
		var mat = new StandardMaterial3D();
		mat.AlbedoColor = new Color(0.22f, 0.48f, 0.22f); // हरियाली वाला हरा मैदान
		planeMesh.Material = mat;
		meshInstance.Mesh = planeMesh;

		var colShape = new CollisionShape3D();
		var boxShape = new BoxShape3D();
		boxShape.Size = new Vector3(5000, 0.2f, 5000);
		colShape.Shape = boxShape;

		groundBody.AddChild(meshInstance);
		groundBody.AddChild(colShape);
		AddChild(groundBody);
	}

	private void BuildCreatorAutoUI()
	{
		_editorCanvas = new CanvasLayer();
		_editorCanvas.Layer = 10;
		AddChild(_editorCanvas);

		var topBar = new HBoxContainer();
		topBar.Position = new Vector2(20, 20);
		_editorCanvas.AddChild(topBar);
topBar.MouseFilter = Control.MouseFilterEnum.Ignore;

		_routeNameInput = new LineEdit();
		_routeNameInput.PlaceholderText = "Enter New Route Name...";
		_routeNameInput.CustomMinimumSize = new Vector2(220, 35);
		topBar.AddChild(_routeNameInput);
_routeNameInput.TextSubmitted += (text) => { _routeNameInput.ReleaseFocus(); };

		var switchModeBtn = new Button();
		switchModeBtn.Text = " Switch Mode (Tab) ";
		switchModeBtn.Pressed += ToggleEditorMode;
		topBar.AddChild(switchModeBtn);

		var undoBtn = new Button();
		undoBtn.Text = " Undo (Z) ";
		undoBtn.Pressed += UndoLastAction;
		topBar.AddChild(undoBtn);

		var exportRbrsBtn = new Button();
		exportRbrsBtn.Text = " Export as .rbrs ";
		exportRbrsBtn.Pressed += OnExportButtonPressed;
		topBar.AddChild(exportRbrsBtn);

		var exitEditorBtn = new Button();
		exitEditorBtn.Text = " Exit to Menu ";
		exitEditorBtn.Pressed += ExitRouteCreator;
		topBar.AddChild(exitEditorBtn);

		_modeStatusLabel = new Label();
		_modeStatusLabel.Position = new Vector2(20, 65);
		_modeStatusLabel.Text = "Active Mode: TRACK LAYING (Left-Click on ground to place tracks | WASD + Shift to Fly | Right-Click to Look)";
		_editorCanvas.AddChild(_modeStatusLabel);
	_modeStatusLabel.MouseFilter = Control.MouseFilterEnum.Ignore;
}

		private void ExitRouteCreator()
	{
		var mainMenu = GetParent();
		if (mainMenu != null)
		{
			// सिर्फ़ मुख्य मेन्यू की तस्वीर और मेन्यू बटन्स वापस दिखाना
			var bgTex = mainMenu.GetNodeOrNull<Control>("TextureRect");
			var vbox = mainMenu.GetNodeOrNull<Control>("VBoxContainer");
			var gfxPanel = mainMenu.GetNodeOrNull<Control>("Graphics P");

			if (bgTex != null) bgTex.Visible = true;
			if (vbox != null) vbox.Visible = true;
			if (gfxPanel != null) gfxPanel.Visible = true;
		}

		if (_editorCanvas != null) _editorCanvas.QueueFree();
		QueueFree();
		GD.Print("RBRS System: Cleanly exited back to Main Menu.");
	}
	private void ToggleEditorMode()
	{
		CurrentEditorMode = (CurrentEditorMode == 0) ? 1 : 0;
		if (_modeStatusLabel != null)
		{
			_modeStatusLabel.Text = (CurrentEditorMode == 0) 
				? "Active Mode: TRACK LAYING (Left-Click to lay track)" 
				: $"Active Mode: 3D PROP PLACEMENT ({SelectedGlbModelName})";
		}
	}

	public override void _Process(double delta)
	{
		if (!IsEditorActive || _editorCamera == null) return;

		Vector3 moveDir = Vector3.Zero;
		if (Input.IsKeyPressed(Key.W)) moveDir -= _editorCamera.GlobalTransform.Basis.Z;
		if (Input.IsKeyPressed(Key.S)) moveDir += _editorCamera.GlobalTransform.Basis.Z;
		if (Input.IsKeyPressed(Key.A)) moveDir -= _editorCamera.GlobalTransform.Basis.X;
		if (Input.IsKeyPressed(Key.D)) moveDir += _editorCamera.GlobalTransform.Basis.X;
		if (Input.IsKeyPressed(Key.E)) moveDir += Vector3.Up;
		if (Input.IsKeyPressed(Key.Q)) moveDir -= Vector3.Up;

		float speedMultiplier = Input.IsKeyPressed(Key.Shift) ? 5.0f : 1.0f;
		_editorCamera.GlobalPosition += moveDir.Normalized() * CameraFlySpeed * speedMultiplier * (float)delta;
	}

		public override void _Input(InputEvent @event)
	{
		if (!IsEditorActive || _editorCamera == null) return;

		// Tab दबाने पर मोड बदलना
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && keyEvent.Keycode == Key.Tab)
		{
			ToggleEditorMode();
		}

		// Right-Click दबाकर माउस हिलाने से कैमरा चारों तरफ घूमेगा
		if (@event is InputEventMouseMotion mouseMotion && Input.IsMouseButtonPressed(MouseButton.Right))
		{
			_editorCamera.RotateY(-mouseMotion.Relative.X * 0.004f);
			_editorCamera.RotateObjectLocal(Vector3.Right, -mouseMotion.Relative.Y * 0.004f);
		}

		// Left-Click से ज़मीन पर ट्रैक या 3D मॉडल रखना
		if (@event is InputEventMouseButton mouseBtn && mouseBtn.Pressed && mouseBtn.ButtonIndex == MouseButton.Left)
		{
			// यदि माउस ऊपर की टूलबार (Y < 90 pixels) पर क्लिक कर रहा है, तो ज़मीन पर ट्रैक न बिछाएं
			if (mouseBtn.Position.Y < 90.0f) return;

			// टेक्स्ट बॉक्स से फ़ोकस हटाना ताकि WASD तुरंत काम करे
			if (_routeNameInput != null) _routeNameInput.ReleaseFocus();

			Vector3? worldClickPos = GetGroundClickPosition(mouseBtn.Position);
			if (worldClickPos.HasValue)
			{
				if (CurrentEditorMode == 0)
					AddTrackPoint(worldClickPos.Value);
				else
					Place3DModelProp(worldClickPos.Value);
			}
		}
		else if (@event is InputEventKey undoKey && undoKey.Pressed && undoKey.Keycode == Key.Z)
		{
			UndoLastAction();
		}
	}

	private Vector3? GetGroundClickPosition(Vector2 screenPos)
	{
		// सीधे कैमरे के व्यूपोर्ट से किरण (Ray) भेजना ताकि 100% ज़मीन से टकराए
		Viewport vp = _editorCamera.GetViewport();
		Vector3 rayOrigin = _editorCamera.ProjectRayOrigin(screenPos);
		Vector3 rayEnd = rayOrigin + _editorCamera.ProjectRayNormal(screenPos) * 4000.0f;

		var spaceState = _editorCamera.GetWorld3D().DirectSpaceState;
		var query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);
		query.CollideWithAreas = false;
		query.CollideWithBodies = true;

		var result = spaceState.IntersectRay(query);

		if (result.Count > 0)
		{
			Vector3 hitPos = (Vector3)result["position"];
			if (CurrentEditorMode == 0)
			{
				hitPos.X = Mathf.Snapped(hitPos.X, TrackSnapGridSize);
				hitPos.Z = Mathf.Snapped(hitPos.Z, TrackSnapGridSize);
			}
			return hitPos;
		}
		return null;
	}

	private void AddTrackPoint(Vector3 point)
	{
		_trackControlPoints.Add(point);
		_activeEditorPath.Curve.AddPoint(point);

		var visualTrack = new MeshInstance3D();
		var box = new BoxMesh();
		box.Size = new Vector3(1.8f, 0.2f, 2.0f);
		var mat = new StandardMaterial3D();
		mat.AlbedoColor = new Color(0.3f, 0.3f, 0.35f);
		box.Material = mat;
		visualTrack.Mesh = box;
		visualTrack.Position = point + new Vector3(0, 0.1f, 0);
		AddChild(visualTrack);

		GD.Print($"RBRS Editor: Track point #{_trackControlPoints.Count} laid at {point}");
	}

	private void Place3DModelProp(Vector3 position)
	{
		string propRecord = $"{SelectedGlbModelName},{position.X},{position.Y},{position.Z},0";
		_placed3DPropsData.Add(propRecord);

		var propMarker = new MeshInstance3D();
		var cylinder = new CylinderMesh();
		cylinder.TopRadius = 1.5f;
		cylinder.BottomRadius = 1.5f;
		cylinder.Height = 3.0f;
		propMarker.Mesh = cylinder;
		propMarker.Position = position + new Vector3(0, 1.5f, 0);
		AddChild(propMarker);

		GD.Print($"RBRS Editor: Placed 3D Model [{SelectedGlbModelName}] at {position}");
	}

	private void UndoLastAction()
	{
		if (CurrentEditorMode == 0 && _trackControlPoints.Count > 0)
		{
			int lastIndex = _trackControlPoints.Count - 1;
			_trackControlPoints.RemoveAt(lastIndex);
			_activeEditorPath.Curve.RemovePoint(lastIndex);
			GD.Print("RBRS Editor: Last track point removed.");
		}
		else if (CurrentEditorMode == 1 && _placed3DPropsData.Count > 0)
		{
			_placed3DPropsData.RemoveAt(_placed3DPropsData.Count - 1);
			GD.Print("RBRS Editor: Last 3D model removed.");
		}
	}

	private void OnExportButtonPressed()
	{
string rName = (_routeNameInput != null && !string.IsNullOrWhiteSpace(_routeNameInput.Text))
? _routeNameInput.Text.Trim()
: "Custom_RBRS_Route";
ExportRouteToRbrsPackage(rName);
}
	public void ExportRouteToRbrsPackage(string routeName)
	{
		string baseUserDir = OS.GetUserDataDir();
		string tempFolder = Path.Combine(baseUserDir, "Temp_Route_Build");
		string routesSubFolder = Path.Combine(tempFolder, "Routes");

		if (Directory.Exists(tempFolder)) Directory.Delete(tempFolder, true);
		Directory.CreateDirectory(routesSubFolder);

		List<string> trackLines = new List<string>();
		foreach (Vector3 pt in _trackControlPoints)
		{
			trackLines.Add($"{pt.X},{pt.Y},{pt.Z}");
		}
		File.WriteAllLines(Path.Combine(routesSubFolder, "MeshFreeTrackLayout.cfg"), trackLines);
		File.WriteAllLines(Path.Combine(routesSubFolder, "Placed3DModels.cfg"), _placed3DPropsData);

		// सीधे यूज़र के Desktop पर .rbrs फ़ाइल सेव करना ताकि आसानी से मिल जाए
		string desktopPath = OS.GetSystemDir(OS.SystemDir.Desktop);
		string finalRbrsPath = Path.Combine(desktopPath, $"{routeName}.rbrs");
		if (File.Exists(finalRbrsPath)) File.Delete(finalRbrsPath);

		ZipFile.CreateFromDirectory(tempFolder, finalRbrsPath);
		
		// एक्सपोर्ट होते ही Windows फ़ोल्डर अपने आप खोल देना
		OS.ShellOpen(desktopPath);
		GD.Print($"RBRS SUCCESS: .rbrs package exported directly to Desktop -> {finalRbrsPath}");
	}
}
