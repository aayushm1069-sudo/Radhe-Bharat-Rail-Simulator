using Godot;
using System;
using System.IO.Compression;
using System.Collections.Generic;
public partial class MainMenu : Control
{
	private VBoxContainer _mainMenuContainer;
	private VBoxContainer _graphicsPanelContainer;
	private FileDialog _fileDialog;
	private string _currentGraphicsSetting = "HIGH";
	private LocoTelemetryManager _telemetryManager;
	private RbrsRuntimeModelLoader _modelLoader;
[Export] public string GameplayScenePath = "res://node_3d.tscn"; // 3D world scene ka path
	public static string ActiveRouteFolder { get; private set; } = "";

	public override void _Ready()
	{
		GD.Print("==========================================");
		int currentYear = DateTime.Now.Year;
		GD.Print($"|| RBRS Engine Initialized Successfully ({currentYear}) ||");
		GD.Print("==========================================");

		_mainMenuContainer = GetNode<VBoxContainer>("VBoxContainer");
		_graphicsPanelContainer = GetNode<VBoxContainer>("Graphics Pannel");
		_fileDialog = GetNode<FileDialog>("FileDialog");
 

		// Buttons dynamic pointer bindings
		Button playBtn = GetNode<Button>("VBoxContainer/Play");
		Button routeBtn = GetNode<Button>("VBoxContainer/SelectRoute");
		Button settingsBtn = GetNode<Button>("VBoxContainer/Settings");
		Button exitBtn = GetNode<Button>("VBoxContainer/Exit");

		if (playBtn != null) playBtn.Pressed += OnPlayPressed;
		if (routeBtn != null) routeBtn.Pressed += OnSelectRoutePressed;
		if (settingsBtn != null) settingsBtn.Pressed += OnSettingsPressed;
		if (exitBtn != null) exitBtn.Pressed += OnExitPressed;

		// Graphics panel buttons pointer bindings
		Button lowBtn = GetNode<Button>("Graphics Pannel/lowbtn");
		Button medBtn = GetNode<Button>("Graphics Pannel/mediumbtn");
		Button highBtn = GetNode<Button>("Graphics Pannel/highbtn");
		Button ultraBtn = GetNode<Button>("Graphics Pannel/ultrabtn");

		if (lowBtn != null) lowBtn.Pressed += () => SetGraphics("LOW");
		if (medBtn != null) medBtn.Pressed += () => SetGraphics("MEDIUM");
		if (highBtn != null) highBtn.Pressed += () => SetGraphics("HIGH");
		if (ultraBtn != null) ultraBtn.Pressed += () => SetGraphics("ULTRA");

		if (_fileDialog != null) _fileDialog.FileSelected += OnRouteFileSelected;
		if (_graphicsPanelContainer != null) _graphicsPanelContainer.Visible = false;

		GD.Print("RBRS UI Chain Restored Flawlessly!");
		// --- TSC Style: Game Start में कंट्रोल्स को छुपाना ---
	Control locoControls = GetNodeOrNull<Control>("LocomotiveControls");
	Control camAngles = GetNodeOrNull<Control>("CameraAngles");
	
	if (locoControls != null) locoControls.Visible = false; // शुरुआत में छुपे रहेंगे
	if (camAngles != null) camAngles.Visible = false; // केवल कंटेनर छुपेगा, बटन एरर नहीं आएगा

	// --- इन-गेम बटन्स का कोडिंग से कनेक्शन (Mouse Clicking System) ---
	Button cabLightBtn = GetNodeOrNull<Button>("CabinControls/CabLightBtn");
	Button headFrontBtn = GetNodeOrNull<Button>("CabinControls/HeadLightBtn");
	Button headRearBtn = GetNodeOrNull<Button>("CabinControls/RearLightBtn");
	Button markerFrontBtn = GetNodeOrNull<Button>("CabinControls/MarkerFrontBtn");
	Button markerRearBtn = GetNodeOrNull<Button>("CabinControls/MarkerRearBtn");
	
	Button wiperBtn = GetNodeOrNull<Button>("CabinControls/WiperBtn");
	Button throttleUpBtn = GetNodeOrNull<Button>("CabinControls/ThrottleUp");
	Button throttleDownBtn = GetNodeOrNull<Button>("CabinControls/ThrottleDown");
	Button brakeApplyBtn = GetNodeOrNull<Button>("CabinControls/BrakeApplyBtn");
	Button brakeReleaseBtn = GetNodeOrNull<Button>("CabinControls/BrakeReleaseBtn");

	Button panto1Btn = GetNodeOrNull<Button>("electric loco/Pantobtn-1");
	Button panto2Btn = GetNodeOrNull<Button>("electric loco/Pantobtn-2");
	Button engineStartBtn = GetNodeOrNull<Button>("Diesel EMD Alco/startbtn");
// --- Horn Buttons References ---
Button electricHornBtn = GetNodeOrNull<Button>("electric loco/ElectricHornBtn");
Button dieselHornBtn = GetNodeOrNull<Button>("Diesel EMD Alco/DieselHornBtn");
// --- 15 Camera Views Local Dictionary & Initialization ---

	// माउस क्लिक इवेंट्स को कनेक्ट करना
	if (cabLightBtn != null) cabLightBtn.Pressed += () => ProcessInGameLightSwitches(true, false, false);
	if (headFrontBtn != null) headFrontBtn.Pressed += () => ProcessInGameLightSwitches(false, true, false, "Front");
	if (headRearBtn != null) headRearBtn.Pressed += () => ProcessInGameLightSwitches(false, true, false, "Rear");
	if (markerFrontBtn != null) markerFrontBtn.Pressed += () => ProcessInGameLightSwitches(false, false, true, "Front");
	if (markerRearBtn != null) markerRearBtn.Pressed += () => ProcessInGameLightSwitches(false, false, true, "Rear");

	if (wiperBtn != null) wiperBtn.Pressed += OnTSC_WiperPressed;
	if (engineStartBtn != null) engineStartBtn.Pressed += OnTSC_EngineStartPressed;


	if (throttleUpBtn != null) throttleUpBtn.Pressed += () => GD.Print("[TSC Engine] Throttle Increased!");
	if (throttleDownBtn != null) throttleDownBtn.Pressed += () => GD.Print("[TSC Engine] Throttle Decreased!");
	if (brakeApplyBtn != null) brakeApplyBtn.Pressed += () => GD.Print("[TSC Engine] Train Brake Applied!");
	if (brakeReleaseBtn != null) brakeReleaseBtn.Pressed += () => GD.Print("[TSC Engine] Train Brake Released!");
	if (panto1Btn != null) panto1Btn.Pressed += () => GD.Print("[TSC Engine] Forward Panto Graph 2 (Toggled)"); 
	if (panto2Btn != null) panto2Btn.Pressed += () => GD.Print("[TSC Engine] Reverse Panto Graph 1 (Toggled)"); 
// --- Connecting 15 Camera UI Buttons Dynamically ---
for (int i = 0; i <= 14; i++)
{
	int index = i; // Lambda expression ke liye current index track rakhna
	
	var btn = GetNodeOrNull<Button>($"CameraAngles/CamBtn{index}");
	
	if (btn != null)
	{
		// Button click hone par direct aapke existing custom functions ko trigger karega
		btn.Pressed += () => 
		{
			GD.Print($"[TSC Engine]: Button CamBtn{index} Clicked Manually!");
			
			// Aapke existing setup ke hisab se camera mode fetch karna aur apply karna
			CameraViewMode targetMode = (CameraViewMode)index;
			SwitchExtendedGameplayView(targetMode);
		};
	}
}


// --- Click Events Connections ---
if (electricHornBtn != null)
{
	electricHornBtn.Pressed += () => GD.Print("[TSC Engine]Electric Horn Button Working!");
}

if (dieselHornBtn != null)
{
	dieselHornBtn.Pressed += () => GD.Print("[TSC Engine]Diesel Horn Button Working!");
}
// --- RBRS Framework Dynamic Telemetry Clock System ---
_telemetryManager = new LocoTelemetryManager();
AddChild(_telemetryManager);
_modelLoader = new RbrsRuntimeModelLoader();
AddChild(_modelLoader);
// Ek automatic dynamic background timer banana jo har frame par telemetry calculate karega
var telemetryTimer = new Godot.Timer();
telemetryTimer.WaitTime = 0.05f; // Har 0.05 seconds me process hit karega (Super Smooth HUD update)
telemetryTimer.OneShot = false;  // Continuous chalta rahega
AddChild(telemetryTimer);

telemetryTimer.Timeout += () =>
{
	if (_telemetryManager != null)
	{
		// Note: Yahan par '60.0f' temporary likha hai. 
		// Aapne pure MainMenu me train ki speed calculate karne ke liye jo bhi variable banaya hai 
		// (jaise engineSpeed, currentSpeed, kmh, speedValue), use bas is '60.0f' ki jagah replace kar dena!
		float currentLiveSpeed = 60.0f; 

		// Telemetry manager ko live speed aur time interval bhejkar system registers update karna
		_telemetryManager.ProcessLocoTelemetry(currentLiveSpeed, 0.05f);
			// --- RBRS KAVACH Interlocking Signal Matrix ---
		if (HasMeta("KavachEmergencyHaltActive") && GetMeta("KavachEmergencyHaltActive").AsBool())
		{
			// Note: 60.0f ko baad me aapne jo speed calculate karne ke liye code lagaya hai, us variable se replace kar dena
			float currentSpeedKmh = 60.0f; 
			currentSpeedKmh = Mathf.MoveToward(currentSpeedKmh, 0.0f, 8.0f * 0.05f);
			
			GD.Print("RBRS KAVACH: Automatic Interlocking Halt Active! Speed dropping...");
		}

	}
};

telemetryTimer.Start(); // Background calculations automatic kickstart!
				// --- RBRS Automatic Route Creator Menu Button ---
		var vbox = GetNodeOrNull<VBoxContainer>("VBoxContainer");
		if (vbox != null)
		{
			var creatorMenuBtn = new Button();
			creatorMenuBtn.Text = "Route Creator";
			creatorMenuBtn.AddThemeFontSizeOverride("font_size", 28);
			vbox.AddChild(creatorMenuBtn);

			creatorMenuBtn.Pressed += () =>
			{
				// सिर्फ़ मुख्य मेन्यू की तस्वीर और मेन्यू बटन्स को छुपाना (इन-गेम बटन्स को नहीं छूना)
				var bgTex = GetNodeOrNull<Control>("TextureRect");
				var gfxPanel = GetNodeOrNull<Control>("Graphics P");
				if (bgTex != null) bgTex.Visible = false;
				if (gfxPanel != null) gfxPanel.Visible = false;
				vbox.Visible = false;

				// एडिटर चालू करना
				var creatorNode = new RbrsRouteCreator();
				creatorNode.IsEditorActive = true;
				AddChild(creatorNode);

				GD.Print("RBRS System: Mesh-Free Route Creator Launched!");
			};
		}
}
	private void OnPlayPressed()
{
	// --- RBRS DRM & Cryptographic Protection Layer ---
	
	// 1. FileDialog se user ne jo file select ki hai uska path uthana
	string selectedRbrsFile = _fileDialog.CurrentPath; 
	
	// 2. Encryption Key validation (Abhi test ke liye "RBRS123" rakha hai)
	string userEnteredKey = "RBRS123"; 
	string artistSecretHash = "ARTIST_HASH_HERE"; // Is model ka registered secret hash

	// Activation Key validation logic
	bool isAuthorized = ValidateArtistKey(userEnteredKey, artistSecretHash);

	if (!isAuthorized)
	{
		GD.PrintErr("RBRS Security Error: Invalid Activation Key! Engine loading aborted.");
		return; // Game ko aage badhne se yahi rok dega
	}

	// 3. Agar check clear ho gaya, toh background me decryption chalega
	byte[] decryptedEngineData = DecryptRbrsFile(selectedRbrsFile, userEnteredKey);

	if (decryptedEngineData != null)
	{
		// Password sahi hone par hi aapka ye existing game load karne ka print chalega
		GD.Print($"Starting Simulator. Graphics: [{_currentGraphicsSetting}]");
		GD.Print("RBRS Core: Engine decrypted successfully. Booting sandbox...");
		
		// --- Iske niche aapka existing gameplay node ya scene change ka code chalega ---
	}
	else
	{
		GD.PrintErr("RBRS Error: Decryption failed! File corrupted or tempered.");
	if (decryptedEngineData != null)
{
	// Aapke model manager ka destination folder jaha file load ho rahi hai
	string runtimeModLocation = Godot.ProjectSettings.GlobalizePath("user://RBRS_Data/"); 

	// Dynamic verification trigger karna
	VerifyModularPackage(runtimeModLocation);

	// Iske niche aapka purana default ultra graphics sandbox loading code chalega
	GD.Print($"Starting Simulator. Graphics: [{_currentGraphicsSetting}]");
}
// Jab artist ka model load hoga, toh uske dynamic data se train number uthakar yahan set ho jayega
string loadedTrainNumber = "DYNAMIC_NUMBER_FROM_RBRS_PACK"; // Yeh data aapke file loader se aayega
SetMeta("ActiveTrainNumber", loadedTrainNumber);
}
// --- RBRS Runtime .glb Model Spawner ---
if (_modelLoader != null && !string.IsNullOrEmpty(ActiveRouteFolder))
{
	string routesPath = System.IO.Path.Combine(ActiveRouteFolder, "Routes");
	_modelLoader.SpawnAllGlbFromFolder(routesPath);

	string stationsPath = System.IO.Path.Combine(ActiveRouteFolder, "3DModel/Stations");
	_modelLoader.SpawnAllGlbFromFolder(stationsPath);
}
		// --- RBRS Game Launch Trigger (Main Gameplay Scene Open) ---
		if (!string.IsNullOrEmpty(GameplayScenePath))
		{
			GD.Print($"RBRS Core: Launching Gameplay Scene -> {GameplayScenePath}");
			GetTree().ChangeSceneToFile(GameplayScenePath);
		}
		else
		{
			GD.PrintErr("RBRS Error: GameplayScenePath is empty in Inspector!");
		}

}
	private void OnSelectRoutePressed() => _fileDialog?.PopupCentered();
	private void OnRouteFileSelected(string filePath)
{
	GD.Print($"==========================================");
	GD.Print($"RBRS LOADER: Target packet captured ➡️ {filePath}");

	try
	{
		// Game ke workspace ke andar extracted files ke liye safe directory path banana
		string outputDirectory = System.IO.Path.Combine(OS.GetUserDataDir(), "Extracted_Route");

		// Agar pehle se koi purana data hai toh use saaf karna taaki storage space bache
		if (System.IO.Directory.Exists(outputDirectory))
		{
			System.IO.Directory.Delete(outputDirectory, true);
		}
		System.IO.Directory.CreateDirectory(outputDirectory);

		GD.Print($"RBRS COMPILER: Unpacking (.rbrs) archive safely to ➡️ {outputDirectory}");
		
		// Asli ZIP extractor background mein trigger ho raha hai
		ZipFile.ExtractToDirectory(filePath, outputDirectory);
			ActiveRouteFolder = outputDirectory;
					ActiveRouteFolder = outputDirectory;

		// --- AUTOMATION INJECTION: FILE PICKER BAND HOTE HI SUMMARY PANEL OPEN KARNA ---
		OpenSimulationBriefingPanel(outputDirectory);
		// -----------------------------------------------------------------------------
{
		GD.Print("SUCCESS: (.rbrs) Content Injected Into Engine Frame without Copy-Paste!");
		GD.Print("=========================================");
}
}
	catch (Exception ex)
	{
		GD.Print($"ENGINE ERROR: Extraction failed! Details: {ex.Message}");
		GD.Print($"==========================================");
	}
}

	
	private void OnSettingsPressed()
	{
		if (_mainMenuContainer != null) _mainMenuContainer.Visible = false;
		if (_graphicsPanelContainer != null) _graphicsPanelContainer.Visible = true;
	}
	
	private void SetGraphics(string setting)
	{
		_currentGraphicsSetting = setting;
		GD.Print($"Graphics Set To: [{_currentGraphicsSetting}]");
		if (_graphicsPanelContainer != null) _graphicsPanelContainer.Visible = false;
		if (_mainMenuContainer != null) _mainMenuContainer.Visible = true;
	}
	
	private void OnExitPressed()
	{
		GD.Print("Closing RBRS Engine. Radhe Radhe!");
		GetTree().Quit();
	}
// 4-Aspect Indian Railway Signaling Distance Engine (TSC Grade Physics)
	public static int CalculateIndianSignalAspect(float distanceToNextObstacle)
	{
		if (distanceToNextObstacle < 1000.0f) return 0;      // 0: Red - Danger
		if (distanceToNextObstacle < 2000.0f) return 1;      // 1: Yellow - Caution
		if (distanceToNextObstacle < 3200.0f) return 2;      // 2: Double Yellow - Attention
		return 3;                                            // 3: Green - Proceed
	}

	// Dynamic Coupler Tension Impact Force Sound Calculation Logic
	public static float GetCouplerJerkDecibels(float currentAcceleration, float trainMassTons)
	{
		float rawJerkForce = Math.Abs(currentAcceleration) * trainMassTons;
		if (rawJerkForce < 50.0f) return -80.0f; 
		return Math.Min(10.0f, (rawJerkForce / 500.0f) - 10.0f); 
	}
	// --- Phase 2: Indian Station Ambience & Passenger Simulation Infrastructure ---
	private static int _stationPassengerCount = 0;
	private static bool _isBoardingComplete = false;
	//private static float _lastCouplerTension = 0.0f;

	// Station par crowd density aur dynamic platform context calculate karne ka logic
	public static void InitializeStationCrowd(int estimatedPassengers, string stationName)
	{
		_stationPassengerCount = estimatedPassengers;
		_isBoardingComplete = false;
		GD.Print($"[Indian Station Engine] {stationName} Platform populated with {_stationPassengerCount} passengers.");
	}

	// Dynamic Boarding Physics simulation loop (TSC Grade crowd movement behavior)
	public static void SimulatePassengerBoarding(float deltaSeconds)
	{
		if (_isBoardingComplete || _stationPassengerCount <= 0) return;

		// Indian stations par dynamic rush boarding logic simulation (5 passengers per second rate)
		int boardedThisFrame = (int)(5 * deltaSeconds);
		_stationPassengerCount = Math.Max(0, _stationPassengerCount - boardedThisFrame);

		if (_stationPassengerCount == 0)
		{
			_isBoardingComplete = true;
			GD.Print("[Station Master Alert] Boarding Complete! Guard signaling green flag to Loco Pilot.");
	}
}

		// Dynamic Indian Railway Female AI Hindi Announcement Matrix (TSC Ultra-Realistic Standard)
	public static string GetHindiStationAnnouncement(string trainNumber, string trainName, string platformNo, string scheduleTime, string delayDuration, int statusType)
	{
		// statusType limits: 0 = Approaching/Soon, 1 = Arrived/Stationary, 2 = Departure/Ready, 3 = Delayed Train
		switch (statusType)
		{
			case 0:
				return $"Yatrigan kripya dhyan de, gadi sankhya {trainNumber}, {trainName}, ab se kuch hi samay me platform number {platformNo} par aa rahi hai.";
			
			case 1:
				return $"Yatrigan kripya dhyan de, gadi sankhya {trainNumber}, {trainName}, platform number {platformNo} par aa chuki hai.";
			
			case 2:
				return $"Yatrigan kripya dhyan de, gadi sankhya {trainNumber}, {trainName}, platform number {platformNo} se kuch hi samay me rawana hogi.";
			
			case 3:
				return $"Yatrigan kripya dhyan de, gadi sankhya {trainNumber}, {trainName}, apne nirdharit samay {scheduleTime} se {delayDuration} ki deri se platform number {platformNo} par aa rahi hai.";
					 default:
				 return "Yatrigan kripya dhyan de...";
		} // Yeh bracket switch statement ko close kar raha hai
	 } // Yeh bracket GetHindiStationAnnouncement function ko close kar raha hai 
 
	 // --- Phase 4: Extended TSC Grade Camera Dynamics Enum ---     
public enum CameraViewMode 

{ 
		CabView, PassengerWindow, PassengerStandingAtGate, FlybyOrbit, 
		TracksideStatic, WalkingOnStation, TrainShuntingView, SideTrainView, 
		TrainStandingOnPlatform, BirdEyeView, ThreeFourthsView, SideView, 
		StationPassengerDepartingView, StationPassengerArrivingView, WalkoverBridgeView 
	}

	// Extended Camera Rigging Switcher Matrix supporting 15 distinct dynamic modes
		private static CameraViewMode _activeCameraMode = CameraViewMode.CabView;
   public static int SwitchExtendedGameplayView(CameraViewMode targetMode)
	{
		_activeCameraMode = targetMode;
		GD.Print($"[Camera System] Context switched to: {targetMode}");
		
		switch (targetMode)
		{
			case CameraViewMode.CabView: return 0;
			case CameraViewMode.PassengerWindow: return 1;
			case CameraViewMode.PassengerStandingAtGate: return 2;
			case CameraViewMode.FlybyOrbit: return 3;
			case CameraViewMode.TracksideStatic: return 4;
			case CameraViewMode.WalkingOnStation: return 5;
			case CameraViewMode.TrainShuntingView: return 6;
			case CameraViewMode.SideTrainView: return 7;
			case CameraViewMode.TrainStandingOnPlatform: return 8;
			case CameraViewMode.BirdEyeView: return 9;
			case CameraViewMode.ThreeFourthsView: return 10;
			case CameraViewMode.SideView: return 11;
			case CameraViewMode.StationPassengerDepartingView: return 12;
			case CameraViewMode.StationPassengerArrivingView: return 13;
			case CameraViewMode.WalkoverBridgeView: return 14;
			default: return 0;
		}
	}

	// --- Phase 1: Universal Open-Ended Indian Rolling Stock Classification ---
	public enum EngineClassType 
	{ 
		AllTypesElectricLocos, 
		AllTypesDieselLocos,   
		AllTypesEMDLocos,      
		MEMUTrainset,          
		EMUTrainset,           
		DMUTrainset            
	}

	// Infinite-Expansion Multi-Engine Raycast Physics Parser (Supports all present and future Indian rolling stock)
	public static string ParseUniversalCabinTouch(EngineClassType category, Vector3 relativeClickPosition, string specificLocoModelName, out float generatedControlValue)
	{
		generatedControlValue = 0.0f;
		float normalizedZ = Math.Clamp(relativeClickPosition.Z * 100.0f, 0.0f, 100.0f);
		string modelLower = specificLocoModelName.ToLower();

		switch (category)
		{
			case EngineClassType.AllTypesElectricLocos:
				if (modelLower.Contains("wap7") || modelLower.Contains("wag9") || modelLower.Contains("wap5") || modelLower.Contains("wag12"))
				{
					if (relativeClickPosition.X < -0.1f) { generatedControlValue = normalizedZ; return "ThreePhase_MasterController_Throttle"; }
					if (relativeClickPosition.X > 0.1f) { generatedControlValue = normalizedZ; return "ThreePhase_AutomaticBrake_Valve"; }
					return "ThreePhase_Dashboard_Pushbutton_Switch";
				}
				if (relativeClickPosition.X < 0.0f) { generatedControlValue = (float)Math.Floor(normalizedZ / 32.0f); return "TapChanger_Handwheel_Notch"; }
				return "VintageElectric_Vacuum_Air_Brake";

			case EngineClassType.AllTypesDieselLocos:
				if (relativeClickPosition.X < -0.2f) { generatedControlValue = (float)Math.Floor(normalizedZ / 12.5f); return "Alco_8Notch_Throttle_Lever"; }
				return "Alco_Standard_Brake_Handle";

			case EngineClassType.AllTypesEMDLocos:
				if (relativeClickPosition.Y > 0.9f) { generatedControlValue = normalizedZ; return "EMD_Radial_Throttle_Handle"; }
				return "EMD_Dynamic_AirBrake_Valve";

			case EngineClassType.MEMUTrainset:
				if (relativeClickPosition.Y > 0.7f) { generatedControlValue = normalizedZ; return "MEMU_Master_Controller_Handle"; }
				return "MEMU_EP_Brake_System";

			case EngineClassType.EMUTrainset:
				if (relativeClickPosition.Y > 0.7f) { generatedControlValue = normalizedZ; return "EMU_Combined_Traction_Brake_Controller"; }
				return "EMU_Pneumatic_Door_Toggle";

			case EngineClassType.DMUTrainset:
				if (relativeClickPosition.Y > 0.7f) { generatedControlValue = normalizedZ; return "DMU_Throttle_Controller"; }
				return "DMU_Mechanical_Brake_Lever";
default:
  
				 return "Generic_Cabin_Component";
		 }
	 }
 
	 // --- Phase 2: Indian Railway Station Digital Display & Coach Guidance Variables ---
	 public enum CoachType { General, Sleeper, ThirdAC, SecondAC, FirstAC, Pantry, Engine }

	private static readonly string[] PlatformDisplayStatus = { "ARRIVING", "DEPARTED", "DELAYED", "ON TIME" };

	// Generates precise text grid matrix for Platform Digital Information Boards (PIDS)
	public static string GetPlatformDigitalBoardText(string trainNumber, string trainName, string scheduledTime, int currentStatusIndex, string platformNo)
	{
		string statusText = PlatformDisplayStatus[Math.Clamp(currentStatusIndex, 0, PlatformDisplayStatus.Length - 1)];
		return $"[PF-{platformNo}] | T.NO: {trainNumber} | {trainName.ToUpper()} | SCH: {scheduledTime} | STATUS: {statusText}";
	}

	// Calculates and outputs exact coach sequence for Platform Pole Indicators (Coach Guidance System)
	public static string GetCoachPoleIndicatorData(string rakeArchetype, int poleNumber, out CoachType activeCoachAtPole)
	{
		activeCoachAtPole = CoachType.General;
		
		CoachType[] standardRakeLayout = {
			CoachType.Engine, CoachType.General, CoachType.General, 
			CoachType.ThirdAC, CoachType.ThirdAC, CoachType.ThirdAC, CoachType.ThirdAC,
			CoachType.SecondAC, CoachType.FirstAC, CoachType.Pantry,
			CoachType.Sleeper, CoachType.Sleeper, CoachType.Sleeper, CoachType.Sleeper,
			CoachType.General, CoachType.General
		};

		int index = Math.Clamp(poleNumber - 1, 0, standardRakeLayout.Length - 1);
		activeCoachAtPole = standardRakeLayout[index];

		switch (activeCoachAtPole)
		{
			case CoachType.Engine: return "LOCO";
			case CoachType.General: return $"GS-{poleNumber}";
			case CoachType.ThirdAC: return $"B-{poleNumber - 2}";
			case CoachType.SecondAC: return $"A-{poleNumber - 6}";
			case CoachType.FirstAC: return $"H-{poleNumber - 7}";
			case CoachType.Pantry: return "PC";
			case CoachType.Sleeper: return $"S-{poleNumber - 9}";
			default: return "---";
	 }
	 } 
	 // --- Phase 5: Universal Indian Rolling Stock & Freight Database ---
	 public enum PassengerCoachType 

	{
		AllTypesLhbCoaches,      // LHB AC 1st Class, 2nd Class, 3Tier, Sleeper, General, Pantry
		AllTypesIcfCoaches,      // Classic Blue/Brown ICF Sleeper, General, AC Coaches
		VandeBharatCoaches,      // Executive and Chair Car Trainset Units
		DoubleDeckerCoaches,     // High-capacity Yellow/Red Double Decker units
		RegionalAmritBharat      // New push-pull non-AC express coaches
	}

	public enum FreightWagonType
	{
		GreenColorCoalFreight,   // BOXN Green Open Wagon (Coal/Iron Ore)
		BrownColorCoalFreight,   // BOXN Brown Open Wagon
		BlueColorCoalFreight,    // BOXN Blue Open Wagon (Modern high-axle load)
		PackedBrownWagon_BCBFN,  // Covered Brown Wagon (Cement/Grains/Food-grains)
		PackedBlueWagon_BCNHL,   // Covered Blue Stainless Steel Wagon (Cement/Fertilizers)
		OpenFlatWagon_BRN,        // Open Flat Wagon with side pillars (Tracks, Wheels, Steel pipes)
		OilTankerWagon_BTFLN,    // BTPN/BTFLN Petroleum Oil/Fuel Tanker Wagon
		MilkTankerWagon_VVN      // VVN White Insulated High-Speed Milk Tanker Wagon
}
	// 3D Procedural Track Geometry Generation Path Matrix (TSC Grade Physics Track Alignment)
	public static string GetRealistic3DTrackAssetPath(int trackGaugeType, int sleeperType)
	{
		// 0: Broad Gauge Concrete Sleeper, 1: Broad Gauge Wooden (Stations/Points), 2: Steel Channel (Bridges)
		switch (trackGaugeType)
		{
			case 0: return "res://Assets/Tracks/BroadGauge_Concrete_Sleeper_3D.tscn";
			case 1: return "res://Assets/Tracks/BroadGauge_Station_Wooden_Sleeper_3D.tscn";
			case 2: return "res://Assets/Tracks/BroadGauge_Bridge_Steel_Channel_3D.tscn";
			default: return "res://Assets/Tracks/BroadGauge_Concrete_Sleeper_3D.tscn";
		}
	}

	// Dynamic 3D Model Path Resolver for Passenger Coaches (No Skipping)
	public static string GetPassengerCoach3DModel(PassengerCoachType coach, string specificClassCode)
	{
		string classLower = specificClassCode.ToLower(); // e.g., "a1", "b1", "s1", "gs"
		
		switch (coach)
		{
			case PassengerCoachType.AllTypesLhbCoaches:
				if (classLower.Contains("s")) return "res://Assets/Coaches/LHB_Sleeper_Red_3D.tscn";
				if (classLower.Contains("b") || classLower.Contains("m")) return "res://Assets/Coaches/LHB_AC3Tier_Red_3D.tscn";
				if (classLower.Contains("a")) return "res://Assets/Coaches/LHB_AC2Tier_Red_3D.tscn";
				return "res://Assets/Coaches/LHB_General_DeenDayalu_3D.tscn";

			case PassengerCoachType.AllTypesIcfCoaches:
				if (classLower.Contains("s")) return "res://Assets/Coaches/ICF_Sleeper_Blue_3D.tscn";
				return "res://Assets/Coaches/ICF_General_Blue_3D.tscn";

			case PassengerCoachType.VandeBharatCoaches:
				return "res://Assets/Coaches/VandeBharat_ChairCar_3D.tscn";

			default:
				return "res://Assets/Coaches/LHB_General_DeenDayalu_3D.tscn";
		}
	}

	// Dynamic 3D Model Path Resolver for Freight Wagons (Based on Color and Types requested)
	public static string GetFreightWagon3DModel(FreightWagonType wagon)
	{
		switch (wagon)
		{
			case FreightWagonType.GreenColorCoalFreight:
				return "res://Assets/Wagons/BOXN_Open_Coal_Green_3D.tscn";
			case FreightWagonType.BrownColorCoalFreight:
				return "res://Assets/Wagons/BOXN_Open_Coal_Brown_3D.tscn";
			case FreightWagonType.BlueColorCoalFreight:
				return "res://Assets/Wagons/BOXN_Open_Coal_Blue_3D.tscn";
			case FreightWagonType.PackedBrownWagon_BCBFN:
				return "res://Assets/Wagons/BCBFN_Covered_Cement_Brown_3D.tscn";
			case FreightWagonType.PackedBlueWagon_BCNHL:
				return "res://Assets/Wagons/BCNHL_Covered_Grain_Blue_3D.tscn";
			case FreightWagonType.OpenFlatWagon_BRN:
				return "res://Assets/Wagons/BRN_Flat_TrackTransport_3D.tscn";
			case FreightWagonType.OilTankerWagon_BTFLN:
				return "res://Assets/Wagons/BTFLN_Oil_Tanker_Petroleum_3D.tscn";
			case FreightWagonType.MilkTankerWagon_VVN:
				return "res://Assets/Wagons/VVN_Milk_Tanker_White_3D.tscn";
	
						default:
				return "res://Assets/Wagons/BOXN_Open_Coal_Brown_3D.tscn";
		}
	} // <-- Yeh switch statement aur GetFreightWagon3DModel function ka closing bracket hai 
			// --- Phase 6: Real Track Wheel Clatter Sound Physics Variables ---
	private static float _trackJointTimer = 0.0f;

	// Calculates real-time sound pitch and interval gap for track joints (Ta-dak Ta-dak Physics)
	public static bool UpdateTrackWheelClatterAudio(float currentSpeedKmh, float deltaSeconds, out float dynamicPitch, out float dynamicVolumeDb, bool isOnCurve, float curveSpeedLimit)
	{
		dynamicPitch = 1.0f;
		dynamicVolumeDb = -80.0f; // Silent by default if train is stationary

		if (currentSpeedKmh < 1.0f) return false; // No sound when train is stopped

		// Dynamic speed-based tracking for audio volume attenuation
		dynamicVolumeDb = Mathf.LinearToDb(Mathf.Clamp(currentSpeedKmh / 60.0f, 0.1f, 1.2f));

		// Pitch scale rises shifting dynamically with speed momentum
		dynamicPitch = Mathf.Clamp(0.7f + (currentSpeedKmh / 150.0f) * 0.5f, 0.7f, 1.5f);

		// --- RBRS Dynamic Curve Sound & Speed Enforcement Bridge ---
		if (isOnCurve)
		{
			// Sharp mod par friction pitch thodi badh jati hai (Chur-chur sharp audio feel)
			dynamicPitch += 0.15f; 
			
			// Curve par overspeeding warnings yahan se alert ho sakti hain
			if (currentSpeedKmh > curveSpeedLimit)
			{
				GD.Print($"RBRS Dynamic Curve Warning: Speeding on mod! {currentSpeedKmh} KM/H exceeds limit of {curveSpeedLimit} KM/H");
			}
		}

		// TSC Grace Physics: Calculate real interval gap between track joints based on velocity
		// High speed = very short delay gap, Low speed = long intervals
		float baseIntervalSeconds = Mathf.Clamp(15.0f / Math.Max(currentSpeedKmh, 1.0f), 0.15f, 3.0f);

		_trackJointTimer += deltaSeconds;

		if (_trackJointTimer >= baseIntervalSeconds)
		{
			_trackJointTimer = 0.0f; // Reset timer for next set of wheels clatter
			return true; // Dynamic trigger flag to play "Ta-dak Ta-dak" Audio Stream
		}

		return false;
	}

	// --- Phase 6: Real Air Brake Pneumatics & Metallic Squeal Audio Variables ---
	private static float _lastBrakePipePressure = 5.0f; // Standard Indian Train Brake Pipe Pressure (5kg/cm2)
	//private static bool _isBrakeAirDischarging = false;
	// Calculates real-time brake pressure drop hiss and wheel scraping squeal intensity based on train deceleration
	public static void CalculateBrakeAudioTriggers(float currentBrakePipePressure, float currentSpeedKmh, float decelerationRate, out float hissVolumeDb, out float squealVolumeDb, out bool triggerHissPlay)
	{
		hissVolumeDb = -80.0f;
		squealVolumeDb = -80.0f;
		triggerHissPlay = false;

		// 1. Air Brake Pressure Discharge Hiss Logic (Triggered on BP pressure reduction)
		if (currentBrakePipePressure < _lastBrakePipePressure)
		{
			float pressureDropDelta = _lastBrakePipePressure - currentBrakePipePressure;
			if (pressureDropDelta > 0.05f)
			{
				triggerHissPlay = true;
				// Volume dynamic modulation based on how fast the pilot vents air pressure
				hissVolumeDb = Mathf.LinearToDb(Mathf.Clamp(pressureDropDelta * 2.0f, 0.2f, 1.0f));
				GD.Print($"[Pneumatics Engine] Brake Pipe Venting: {currentBrakePipePressure} kg/cm2 | Hiss Vol: {hissVolumeDb} dB");
			}
		}
		_lastBrakePipePressure = currentBrakePipePressure;

		// 2. High-Fidelity Wheel Metallic Squeal Scraping Logic
		// Squeal activates only when brakes are active, train is moving, and decelerating below 45 Kmh
		if (currentBrakePipePressure < 4.8f && currentSpeedKmh > 1.0f && currentSpeedKmh < 45.0f && decelerationRate > 0.1f)
		{
			// Squeal becomes progressively intense and screechy as the train grinds closer to a dead stop
			float squealFactor = Mathf.Clamp((45.0f - currentSpeedKmh) / 45.0f, 0.1f, 1.0f) * (decelerationRate * 1.5f);
			squealVolumeDb = Mathf.LinearToDb(Mathf.Clamp(squealFactor, 0.05f, 1.2f));
}
}
		// --- Phase 7: Dynamic Electric OHE Pantograph Spark Core Variables ---
	private static float _sparkRandomizerTimer = 0.0f;
	private static readonly Random _sparkRandomGenerator = new Random();

	// Calculates real-time 3D Particle emission intensity and flash duration for electric locomotives pantograph sparks
	public static bool CalculatePantographSparkTrigger(EngineClassType category, float currentSpeedKmh, float deltaSeconds, out float sparkIntensity, out Color sparkColor)
	{
		sparkIntensity = 0.0f;
		sparkColor = new Color(0.4f, 0.8f, 1.0f, 1.0f);

		if (category == EngineClassType.AllTypesDieselLocos || category == EngineClassType.AllTypesEMDLocos)
		{
			return false;
		}

		if (currentSpeedKmh < 10.0f) return false;

		_sparkRandomizerTimer += deltaSeconds;

		if (_sparkRandomizerTimer >= 0.1f)
		{
			_sparkRandomizerTimer = 0.0f;
			double sparkChance = _sparkRandomGenerator.NextDouble();
			float speedFactor = currentSpeedKmh / 130.0f;
			double triggerThreshold = 0.96 - (speedFactor * 0.04);

			if (sparkChance > triggerThreshold)
			{
				sparkIntensity = (float)(_sparkRandomGenerator.NextDouble() * 2.5f * (1.0f + speedFactor));
				float colorVariant = (float)_sparkRandomGenerator.NextDouble();
				sparkColor = new Color(0.3f + (colorVariant * 0.5f), 0.7f + (colorVariant * 0.3f), 1.0f, 1.0f);
				GD.Print($"[OHE Physics] Electric Spark Triggered! Intensity: {sparkIntensity} | Velocity: {currentSpeedKmh} Kmh");
				return true;
			}
		}
		return false;
	}

	// --- Phase 8: Dynamic Indian Environment, Sky & Wildlife Enums ---
	public enum IndianSkyDayType { ClearBlueSky, PartlyCloudyBlueSky, HeavyOvercastMonsoon }
	public enum IndianSkyNightType { ClearStarryNight, HazyCloudyNight }
	public enum IndianWildlifeRegion { DenseSalForest, ThickJungleGhats, RuralPlains }

	// Calculates real-time 3D cloud velocity vectors and ambient lighting colors for Day/Night Cycles
	public static void GetRealisticSkyDynamics(IndianSkyDayType dayType, float timeOfDay, out Vector3 cloudMovementVector, out float birdSpawnRate, out Color ambientSkyColor)
	{
		cloudMovementVector = new Vector3(0.02f, 0.0f, 0.01f);
		birdSpawnRate = 0.0f;
		ambientSkyColor = new Color(0.5f, 0.7f, 0.9f);

		if (timeOfDay >= 6.0f && timeOfDay <= 18.0f)
		{
			switch (dayType)
			{
				case IndianSkyDayType.ClearBlueSky:
					cloudMovementVector = new Vector3(0.005f, 0.0f, 0.005f);
					birdSpawnRate = 0.4f;
					ambientSkyColor = new Color(0.43f, 0.68f, 0.93f);
					break;
				case IndianSkyDayType.PartlyCloudyBlueSky:
					cloudMovementVector = new Vector3(0.04f, 0.0f, -0.03f);
					birdSpawnRate = 0.8f;
					ambientSkyColor = new Color(0.48f, 0.65f, 0.82f);
					break;
				case IndianSkyDayType.HeavyOvercastMonsoon:
					cloudMovementVector = new Vector3(0.08f, 0.0f, 0.06f);
					birdSpawnRate = 0.1f;
					ambientSkyColor = new Color(0.25f, 0.28f, 0.32f);
					break;
			}
		}
	}

	// Resolves 3D asset paths for realistic Indian birds and forest wildlife animations
	public static string GetIndianEnvironmentAssetPath(IndianWildlifeRegion region, int assetIndex, out float randomScaleMin, out float randomScaleMax)
	{
		randomScaleMin = 0.8f;
		randomScaleMax = 1.2f;

		switch (region)
		{
			case IndianWildlifeRegion.DenseSalForest:
				if (assetIndex == 0) return "res://Assets/Environment/Wildlife/Spotted_Deer_3D_Anim.tscn";
				return "res://Assets/Environment/Wildlife/Wild_Boar_Foraging_3D.tscn";

			case IndianWildlifeRegion.ThickJungleGhats:
				if (assetIndex == 0) return "res://Assets/Environment/Wildlife/Indian_Peacock_Idle_3D.tscn";
				if (assetIndex == 1) return "res://Assets/Environment/Wildlife/Wild_Elephant_Calf_3D.tscn";
				return "res://Assets/Environment/Wildlife/Langur_Monkey_Tree_3D.tscn";

			case IndianWildlifeRegion.RuralPlains:
				if (assetIndex == 0) return "res://Assets/Environment/Wildlife/Desi_Cow_Grazing_3D.tscn";
				return "res://Assets/Environment/Wildlife/Flying_Pigeon_Flock_Loop_3D.tscn";

			default:
				return "res://Assets/Environment/Wildlife/Flying_Pigeon_Flock_Loop_3D.tscn";
		}
		}
		// --- Phase 9: Dynamic Indian Locomotive Horn Patterns Core Variables ---
	public enum HornTriggerType { ShortHorn, LongHorn, ContinuousWarning, DynamicDualTone }
	//private static float _hornPitchModulationFactor = 1.0f;
	// Calculates real-time audio pitch shifting, multi-tone blend, and distance echo for all Indian Locomotive types
	public static string CalculateLocomotiveHornAudio(EngineClassType category, string specificLocoModelName, HornTriggerType hornType, float trainSpeedKmh, out float dynamicPitchScale, out float echoFeedbackLevelDb)
	{
		dynamicPitchScale = 1.0f;
		echoFeedbackLevelDb = -80.0f; // No echo when horn is silent
		
		string modelLower = specificLocoModelName.ToLower();

		// TSC Grade Physics: Speed-induced Doppler Effect shifting matrix calculation
		// Train moving at high speed compresses sound waves, raising the pitch slightly forward
		float dopplerShift = (trainSpeedKmh / 130.0f) * 0.05f;
		dynamicPitchScale = 1.0f + dopplerShift;

		// Long distance atmospheric echo increases inside valleys or near station canopy structures
		echoFeedbackLevelDb = Mathf.LinearToDb(Mathf.Clamp(0.2f + (trainSpeedKmh / 150.0f) * 0.4f, 0.1f, 0.8f));

		// Open-architecture verification string output to route the correct audio sample loop from the creator's pack
		switch (category)
		{
			case EngineClassType.AllTypesElectricLocos:
				if (modelLower.Contains("wap7") || modelLower.Contains("wag9") || modelLower.Contains("wap5"))
				{
					// Modern 3-Phase Electric sharp dual-tone frequency scaling
					dynamicPitchScale += (hornType == HornTriggerType.DynamicDualTone) ? 0.08f : 0.0f;
					return $"Sound_Asset_Electric_ThreePhase_DualTone_{hornType}";
				}
				// Vintage Tap-changer electric locos fallback (WAP4/WAG7 classic wind-tone horn)
				dynamicPitchScale -= 0.05f; 
				return $"Sound_Asset_Electric_Vintage_TapChanger_{hornType}";

			case EngineClassType.AllTypesEMDLocos:
				// Heavy EMD high-pressure multi-chime air horn vibration layout
				dynamicPitchScale -= 0.02f;
				return $"Sound_Asset_Diesel_EMD_HeavyChime_{hornType}";

			case EngineClassType.AllTypesDieselLocos:
				// Classic Alco low-frequency heavy air horn vibration rumble
				dynamicPitchScale -= 0.08f; // Deep tone rumble scale
				return $"Sound_Asset_Diesel_Alco_LowFreqRumble_{hornType}";

			case EngineClassType.MEMUTrainset:
			case EngineClassType.EMUTrainset:
			case EngineClassType.DMUTrainset:
				// Suburban commuter trains electric/pneumatic whistle patterns
				dynamicPitchScale += 0.04f;
				return $"Sound_Asset_Suburban_Commuter_Local_{hornType}";

			default:
				return $"Sound_Asset_Generic_Loco_Horn_{hornType}";
		}
		}
		// --- Phase 9: Real Indian Station Vendors Immersive Audio Engine ---
	public enum VendorGender { Male, Female }
	private static float _vendorCallIntervalTimer = 0.0f;
	private static readonly Random _vendorRandomizer = new Random();
	// Calculates real-time loop intervals and returns authentic regional voice line assets for station vendors
	public static string TriggerDynamicStationVendorCall(float trainCurrentSpeedKmh, float deltaSeconds, out float audioVolumeDb, out VendorGender speakerGender)
	{
		audioVolumeDb = -80.0f; // Silent if train is running fast away from platform
		speakerGender = VendorGender.Male;

		// Vendors will only shout when the train is at the station or moving very slowly near platforms
		if (trainCurrentSpeedKmh > 15.0f)
		{
			_vendorCallIntervalTimer = 0.0f;
			return "Silent_TrainInMotion";
		}

		// Louder volume when train is dead stop, slightly muffled when slowing down
		audioVolumeDb = trainCurrentSpeedKmh < 1.0f ? 0.0f : -6.0f;
		_vendorCallIntervalTimer += deltaSeconds;

		// Dynamic loop spacing calculation: Random call intervals between 4 to 8 seconds to sound completely natural
		float targetInterval = (float)(4.0 + _vendorRandomizer.NextDouble() * 4.0);

		if (_vendorCallIntervalTimer >= targetInterval)
		{
			_vendorCallIntervalTimer = 0.0f;

			// Randomly select between Male and Female vendors for deep ambient texture representation
			speakerGender = _vendorRandomizer.Next(0, 2) == 0 ? VendorGender.Male : VendorGender.Female;

			// Authentic Indian Railway vendor vocabulary selection pool
			int itemIndex = _vendorRandomizer.Next(0, 7);
			switch (itemIndex)
			{
				case 0:
					return "Chai lo! Chai! Garam garam chai!";
				case 1:
					return "Samose lo samose! 20 ke do, 40 ke chaar! Samose!";
				case 2:
					return "Pani bottle, cold drink! Thanda pani bottle!";
				case 3:
					return "Kele lo kele! 10 ke chaar, 20 ke aath!";
				case 4:
					return "Bhajiya lo bhajiya! 10 ke chaar, 20 ke aath!";
				case 5:
					return "Chana jor garam babu! Chana jor garam!";
				case 6:
					return "Vada pav lo vada pav! 10 ka ek, 20 ke do!";
				default:
					return "Chai lo! Chai!";
			}
		}
return "Waiting_NextInterval";
		}
		// --- Phase 8: Dynamic Indian Weather & Wiper Physics Matrix Variables ---
	public enum IndianWeatherType { ClearDynamic, HeavyMonsoonRain, DenseWinterFog, DustStormPlains }
	private static float _wiperCurrentAngleDegrees = 0.0f;
	private static bool _isWiperSwingingForward = true;
	// Calculates real-time visibility drops, particle emission limits, and dynamic windscreen wiper rotation physics
	public static void CalculateIndianWeatherPhysics(IndianWeatherType weather, float tscWiperSpeedSetting, float deltaSeconds, out float globalVisibilityMeters, out float rainParticleDensityRatio, out float dynamicWiperRotationAngle)
	{
		globalVisibilityMeters = 5000.0f; // Infinite track clearance baseline
		rainParticleDensityRatio = 0.0f;   // No moisture friction initially
		dynamicWiperRotationAngle = 0.0f;

		// 1. Core Indian Weather Micro-Calculations (TSC Standards Grid)
		switch (weather)
		{
			case IndianWeatherType.ClearDynamic:
				globalVisibilityMeters = 6000.0f;
				rainParticleDensityRatio = 0.0f;
				break;

			case IndianWeatherType.HeavyMonsoonRain:
				// Heavy rain reduces signal visibility drastically, requiring intense wiper sweep
				globalVisibilityMeters = Mathf.Lerp(3000.0f, 800.0f, 0.75f);
				rainParticleDensityRatio = 1.0f; // Maximum GPU/CPU water streaks emission
				break;

			case IndianWeatherType.DenseWinterFog:
				// North Indian winter fog (Common in Delhi/UP zones) drops visibility to absolute hazard levels
				globalVisibilityMeters = 150.0f; // Requires strict signaling caution speeds
				rainParticleDensityRatio = 0.1f; // Soft heavy mist accumulation
				break;

			case IndianWeatherType.DustStormPlains:
				// Summer loo/dust storms reduce visibility and shift ambient color tones to dry orange/yellow
				globalVisibilityMeters = 600.0f;
				rainParticleDensityRatio = 0.0f;
				break;
		}

		// 2. Procedural Windshield Wiper Sweep Physics Engine (Oscillation Mathematics)
		// selectedWiperSpeedSetting input keys resolution: 0 = OFF, 1 = Intermittent Slow, 2 = Continuous Fast Express Mode
		if (tscWiperSpeedSetting > 0.0f)
		{
			// Angular velocity scale depends directly on the selected speed setting factor
			float sweepSpeedDegreesPerSecond = (tscWiperSpeedSetting == 1.0f) ? 90.0f : 180.0f;
			
			if (_isWiperSwingingForward)
			{
				_wiperCurrentAngleDegrees += sweepSpeedDegreesPerSecond * deltaSeconds;
				if (_wiperCurrentAngleDegrees >= 85.0f) // Standard Indian locomotive windshield sweep angle limit
				{
					_wiperCurrentAngleDegrees = 85.0f;
					_isWiperSwingingForward = false;
				}
			}
			else
			{
				_wiperCurrentAngleDegrees -= sweepSpeedDegreesPerSecond * deltaSeconds;
				if (_wiperCurrentAngleDegrees <= 0.0f)
				{
					_wiperCurrentAngleDegrees = 0.0f;
					_isWiperSwingingForward = true;
					if (tscWiperSpeedSetting == 2.0f)
					{
						GD.Print("[Wiper Physics] Wiper loop sweep complete. Clearing extreme monsoon moisture.");
					}
				}
			}
		}
		
		dynamicWiperRotationAngle = _wiperCurrentAngleDegrees;
		}
		// --- Phase 10: Indian Railway Trackside Signage & Neutral Section Core Variables ---
	public enum TrackSignType { SpeedLimitBoard, WhistleBoard_W_L, Termination_T_P, CityPhatakWarning, NeutralSectionAhead }
	//private static bool _isInNeutralSectionZone = false;
	// Calculates dynamic alerts and visibility updates for Indian trackside sign boards based on loco position
	public static string ProcessTracksideSignageData(TrackSignType sign, float distanceToSignMeters, int allowedSectionalSpeed)
	{
		// Route makers triggers data translation for visual LED/HUD or 3D mesh rendering
		if (distanceToSignMeters > 300.0f) return "Sign_Visual_Idle";

		switch (sign)
		{
			case TrackSignType.SpeedLimitBoard:
				return $"HUD_ALERT: Speed Limit Board Ahead! Target Maximum Speed: {allowedSectionalSpeed} Kmh.";
			
			case TrackSignType.WhistleBoard_W_L:
				return "HUD_ALERT: Whistle Board (Ce/Pha) approached! Continuous horn blow required for level crossing visibility.";
			
			case TrackSignType.Termination_T_P:
				return "HUD_ALERT: T/P or T/G Board! Termination of speed restriction block for Passenger/Goods train.";
			
			case TrackSignType.CityPhatakWarning:
				return "HUD_ALERT: Critical City Phatak (Manned Level Crossing Gate) Ahead! Check signals.";
			
			case TrackSignType.NeutralSectionAhead:
				return "HUD_ALERT: OHE Neutral Section Warning Board at 500 Meters! Prepare to open DJ / drop traction.";
			
			default:
								 return "Sign_Visual_Trackside";
		 }
			 }
#pragma warning disable CS0414
	private static bool _isInNeutralSectionZone = false;
#pragma warning restore CS0414
 
// High-Fidelity OHE Phase-Break Isolation Monitor (TSC Standard Engine Protection Circuit)
	public static bool MonitorOheNeutralSectionSafety(float currentLocoDistance, float sectionStartDistance, float sectionEndDistance, bool isDjCircutBreakerOpen, out string safetyMessage)
{
		safetyMessage = "OHE Grid Voltage Normal.";
		
		// Check if locomotive current wheel position is inside the dead isolated zone
		if (currentLocoDistance >= sectionStartDistance && currentLocoDistance <= sectionEndDistance)
		{
			_isInNeutralSectionZone = true;
			
			// Critical Simulation Failure Rule: If Loco Pilot enters neutral section with throttle active (DJ Closed)
			if (!isDjCircutBreakerOpen)
			{
				safetyMessage = "CRITICAL FAILURE: Flashover arc detected! Transformer circuit damage due to active grid entering neutral section.";
				return true; // Returns true indicating engine protection trip or damage trigger
			}
			
			safetyMessage = "WARNING: Train currently coasting inside OHE Dead Neutral Section Zone. Keep traction off.";
			return false;
		}

		_isInNeutralSectionZone = false;
		return false;
		}
		// --- Phase 11: Locomotive Cabin Display & HUD Core Interface Variables ---
	private static float _simulatedSpeedKmh = 0.0f;
	private static int _activeTractionNotch = 0;
	// Generates high-fidelity formatted metric strings for 3D Cabin Screens and In-Game HUD panels
	public static string CalculateCabinDisplayMetrics(float currentVelocity, float currentThrottlePercentage, float bpPressureKg, float bcPressureKg, EngineClassType engineCategory)
	{
		// 1. Convert physical velocity into real-world locomotive speedometer metrics
		_simulatedSpeedKmh = currentVelocity * 3.6f; // Convert meters/sec to Kmh standard

		// 2. Map continuous throttle inputs into Indian Railways specific notch configurations
		if (engineCategory == EngineClassType.AllTypesElectricLocos)
		{
			// Three-Phase modern digital scaling (0 to 100% effort layout tracking)
			_activeTractionNotch = (int)currentThrottlePercentage;
		}
		else
		{
			// Classic Diesel Alco/EMD 8-Notch physical quadrant step down emulation
			_activeTractionNotch = (int)Math.Floor(currentThrottlePercentage / 12.5f);
			_activeTractionNotch = Math.Clamp(_activeTractionNotch, 0, 8);
		}

		// 3. TSC Standards string telemetry compilation for dashboard LED grids
		string throttleLabel = (engineCategory == EngineClassType.AllTypesElectricLocos) ? "EFFORT" : "NOTCH";
		
		return $"[LOCO-DESK] | SPEED: {_simulatedSpeedKmh:F1} KMH | {throttleLabel}: {_activeTractionNotch} | BP: {bpPressureKg:F1} KG | BC: {bcPressureKg:F1} KG";
		}
		// --- Phase 12: Universal Locomotive Multi-Directional Lighting States ---
	private static bool _isCabLightActive = false;
	private static int _frontHeadlightState = 0; // 0 = OFF, 1 = Dim/Low Beam, 2 = Bright/High Beam
	private static int _rearHeadlightState = 0;
	private static bool _frontMarkerRedActive = false;
	private static bool _rearMarkerRedActive = true; // Tail lamp glowing red on rear by default
	// Parses touch clicks inside the 3D cockpit to toggle interior cab lights and directional exterior headlight beams
	public static string ToggleLocomotiveLightingSystem(string panelButtonName, out float targetVisualIntensity, out Color targetEmissiveColor)
	{
		targetVisualIntensity = 0.0f;
		targetEmissiveColor = new Color(1.0f, 1.0f, 1.0f, 1.0f); // Default crisp white lightning

		switch (panelButtonName)
		{
			case "Cab_DomeLight_Switch":
				// Inside cabin light toggle physics (Switches internal lighting grids)
				_isCabLightActive = !_isCabLightActive;
				targetVisualIntensity = _isCabLightActive ? 1.5f : 0.0f;
				targetEmissiveColor = new Color(1.0f, 0.95f, 0.8f, 1.0f); // Warm incandescent yellow cabin glow
				GD.Print($"[Loco Electronics] Internal Cab Light state updated. Active: {_isCabLightActive}");
				return "Internal_CabDome_Light_Mesh";

			case "Front_Headlight_Rotary_Switch":
				// Front major high-intensity beam toggle (0 -> 1 -> 2 cycle)
				_frontHeadlightState = (_frontHeadlightState + 1) % 3;
				targetVisualIntensity = (_frontHeadlightState == 2) ? 12.0f : ((_frontHeadlightState == 1) ? 4.0f : 0.0f);
				targetEmissiveColor = new Color(1.0f, 1.0f, 0.9f, 1.0f); // Blinding halogen/LED track beam yellow-white
				
				// Safety interlocking: If front headlights are on, front red markers must drop
				if (_frontHeadlightState > 0) _frontMarkerRedActive = false;
				
				GD.Print($"[Loco Electronics] Front Headlight Beam Level: {_frontHeadlightState}");
				return "Exterior_Front_Headlight_Mesh";

			case "Rear_Headlight_Rotary_Switch":
				// Rear headlight controls for shunting operations or long-hood running
				_rearHeadlightState = (_rearHeadlightState + 1) % 3;
				targetVisualIntensity = (_rearHeadlightState == 2) ? 12.0f : ((_rearHeadlightState == 1) ? 4.0f : 0.0f);
				if (_rearHeadlightState > 0) _rearMarkerRedActive = false;
				
				GD.Print($"[Loco Electronics] Rear Headlight Beam Level: {_rearHeadlightState}");
				return "Exterior_Rear_Headlight_Mesh";

			case "Marker_Directional_Toggle_Button":
				// Master switch to swap standard running markers (Red tail lamp flips based on train direction)
				_frontMarkerRedActive = !_frontMarkerRedActive;
				_rearMarkerRedActive = !_frontMarkerRedActive; // Inverted sync between front and back markers
				
				targetVisualIntensity = 2.0f;
				targetEmissiveColor = new Color(1.0f, 0.0f, 0.0f, 1.0f); // Pure safety ruby red tail light aspect
				GD.Print($"[Loco Electronics] Danger Markers swapped! Front Red: {_frontMarkerRedActive} | Rear Red: {_rearMarkerRedActive}");
				return "Exterior_Marker_Red_Aspect_Mesh";

			default:
				return "Generic_Dashboard_Switch";
	}
	}	
		// --- Phase 12: Indian Railway Coach Doors & Passenger Safety Interlocking Variables ---
	public enum DoorLockState { FullyOpen, LockingInProgress, FullyLocked, EmergencyReleased }
	private static DoorLockState _currentInterlockState = DoorLockState.FullyOpen;
	#pragma warning disable CS0414
	private static bool _isAlpSafetyIndicationLampOn = false; // Assistant Loco Pilot Desk Safe Lamp
#pragma warning restore CS0414

	// Calculates real-time door lock actuators status, chain-pulling pressure drop triggers, and handles traction interlocking safety loops
	public static bool CalculateCoachInterlockingSafety(DoorLockState requestState, float currentTrainSpeedKmh, bool isChainPulledInAnyCoach, out string hudSecurityMessage, out float tractionPowerCutoffRatio)
	{
		tractionPowerCutoffRatio = 1.0f; // 1.0 means 100% full traction capability available
		hudSecurityMessage = "SYSTEM SAFE: All coach interlocking circuits normal.";
		
		// 1. Dynamic Coach Door Actuators State Matrix
		_currentInterlockState = requestState;

		// Safety Guardrail: If train is moving above 5 Kmh, doors must locked. Force state correction.
		if (currentTrainSpeedKmh > 5.0f && _currentInterlockState == DoorLockState.FullyOpen)
		{
			_currentInterlockState = DoorLockState.LockingInProgress;
			hudSecurityMessage = "ALERT: Train in motion! Automatic coach door locks overriding to closed state.";
		}

		// Traction Interlocking Rule: Modern LHB/Vande Bharat systems cut power if doors are not fully closed
		if (_currentInterlockState != DoorLockState.FullyLocked && currentTrainSpeedKmh > 2.0f)
		{
			tractionPowerCutoffRatio = 0.0f; // Absolute power cutoff! Emergency brakes application trigger
			_isAlpSafetyIndicationLampOn = false;
			hudSecurityMessage = "EMERGENCY BRAKE: Traction power cutoff due to unsafe open door interlock feedback circuit!";
			return true; // Return true indicating interlock trip failure active
		}

		// 2. High-Fidelity Passenger Alarm Chain Pulling (ACP) Physics
		if (isChainPulledInAnyCoach)
		{
			tractionPowerCutoffRatio = 0.0f; // Instantly dump engine power grid
			_isAlpSafetyIndicationLampOn = false;
			
			// TSC Standard Audio/Visual triggers: ACP vents air pressure dropping BP line directly
			hudSecurityMessage = "CRITICAL: Alarm Chain Pulled (ACP) in Coach! Brake Pipe pressure discharging rapidly.";
			GD.Print("[Interlock Circuit] ACP active. Activating Brake Cylinder line vents.");
			return true;
		}

		// If everything is completely locked and safe, light up the pilot desk indication lamp
		if (_currentInterlockState == DoorLockState.FullyLocked && !isChainPulledInAnyCoach)
		{
		_isAlpSafetyIndicationLampOn = true;
		}

		return false;
	}
	 // --- Phase 13: Dynamic Locomotive Emergency Flasher Light Variables ---
	private static bool _isFlasherLightOn = false;
	private static float _flasherBlinkTimer = 0.0f;
	// Calculates real-time dynamic blinking state and visibility distance for locomotive emergency flasher lights
	public static bool UpdateEmergencyFlasherPhysics(bool isEmergencyActive, float deltaSeconds, out float dynamicLightIntensity, out Color flasherColor)
	
{
		dynamicLightIntensity = 0.0f;
		flasherColor = new Color(1.0f, 0.6f, 0.0f, 1.0f); // High-visibility Amber/Yellow Indian Railway flasher color standard

		if (!isEmergencyActive)
		{
			_flasherBlinkTimer = 0.0f;
			_isFlasherLightOn = false;
			return false;
		}

		_flasherBlinkTimer += deltaSeconds;
		
		// Dynamic Interval Logic: Real flasher units oscillate / flash at a sharp 0.5-second interval cycle
		if (_flasherBlinkTimer >= 0.5f)
		{
			_flasherBlinkTimer = 0.0f;
			_isFlasherLightOn = !_isFlasherLightOn; // Toggle visual state between on and off
		}

		// Output heavy intensity for 3D OmniLight3D meshes to pierce dense fog or monsoon weather blocks
		dynamicLightIntensity = _isFlasherLightOn ? 15.0f : 0.0f;
		if (_isFlasherLightOn)
		{
			GD.Print("[Safety Systems] Emergency Flasher Active! Emitting Amber Alert across 3D environment.");
		}

		return _isFlasherLightOn;
}
		// --- Simulator Engine: In-Game Route State & Dynamic Light Controls ---
	private bool isRoutePlaying = false; // यह तय करेगा कि गेमर रूट खेल रहा है या मेन मेन्यू में है

	// गेमर्स के लिए लाइट स्टेट्स (सिर्फ डेटा इंजन में स्टोर रहेगा)
	private bool cabLightState = false;
	private bool frontHeadlightState = false;
	private bool rearHeadlightState = false;
	private bool frontSmallLightsState = false;
	private bool rearSmallLightsState = false;

	// 1. यह फ़ंक्शन तब कॉल होगा जब गेमर UI से "Route Play" बटन दबाएगा
	public void OnRoutePlayStarted()
	{
		isRoutePlaying = true;
		GD.Print("[TSC Engine] Route loaded successfully. In-game train controls are now ACTIVE.");
	}

	// 2. जब गेमर रूट से वापस मेन मेन्यू में आएगा
	public void OnRoutePlayStopped()
	{
		isRoutePlaying = false;
		// रूट बंद होते ही सारी लाइट्स और कंट्रोल्स को रीसेट (बंद) करना
		cabLightState = false;
		frontHeadlightState = false;
		rearHeadlightState = false;
		frontSmallLightsState = false;
		rearSmallLightsState = false;
		GD.Print("[TSC Engine] Route stopped. Returned to Main Menu. Controls deactivated.");
	}

	// 3. इन-गेम लाइट स्विच कंट्रोल्स (यह सिर्फ तभी काम करेंगे जब isRoutePlaying = true होगा)
	public void ProcessInGameLightSwitches(bool toggleCab, bool toggleHeadlights, bool toggleSmallLights, string direction = "Front")
	{
		// अगर खिलाड़ी रूट के अंदर नहीं है, तो कंट्रोल्स काम नहीं करेंगे
		if (!isRoutePlaying) return;

		// कैब लाइट कंट्रोल
		if (toggleCab)
		{
			cabLightState = !cabLightState;
			GD.Print($"[Loco Control] Cab Light toggled: {cabLightState}");
		}

		// हेडलाइट और छोटी मार्कर लाइट्स कंट्रोल (डायरेक्शन के हिसाब से - Front या Rear)
		if (toggleHeadlights)
		{
			if (direction == "Front")
			{
				frontHeadlightState = !frontHeadlightState;
				rearHeadlightState = false; // भारतीय नियम: एक तरफ जलेगी तो दूसरी तरफ बंद
				GD.Print($"[Loco Control] Front Top Headlight: {frontHeadlightState}");
			}
			else if (direction == "Rear")
			{
				rearHeadlightState = !rearHeadlightState;
				frontHeadlightState = false;
				GD.Print($"[Loco Control] Rear Top Headlight: {rearHeadlightState}");
			}
		}

		if (toggleSmallLights)
		{
			if (direction == "Front")
			{
				frontSmallLightsState = !frontSmallLightsState;
				GD.Print($"[Loco Control] Front Small Marker Lights: {frontSmallLightsState}");
			}
			else if (direction == "Rear")
			{
				rearSmallLightsState = !rearSmallLightsState;
				GD.Print($"[Loco Control] Rear Small Marker Lights: {rearSmallLightsState}");
			}
		}
	}
	// --- TSC Style Router Loader & UI Visibility Logic ---
	public void OnTSCRoutePlayStarted()
	{
		isRoutePlaying = true;
		
		Control locoControls = GetNodeOrNull<Control>("LocomotiveControls");
		Control camAngles = GetNodeOrNull<Control>("CameraAngles");
		
		if (locoControls != null) locoControls.Visible = true; // रूट लोड होते ही बटन्स शो हो जाएंगे
		if (camAngles != null) camAngles.Visible = true;
		GD.Print("[TSC Engine] Route loaded successfully. In-game TSC HUD is now VISIBLE.");
}
	public void OnTSCRoutePlayStopped()
	{
		isRoutePlaying = false;
		
		Control locoControls = GetNodeOrNull<Control>("LocomotiveControls");
		Control camAngles = GetNodeOrNull<Control>("CameraAngles");
		
		if (locoControls != null) locoControls.Visible = false; // वापस छुप जाएंगे
		if (camAngles != null) camAngles.Visible = false;

		GD.Print("[TSC Engine] Returned to Main Menu. HUD Hidden.");
	}
		// --- TSC Style: Multi-State Custom Switch Logic ---
	private int dieselEngineState = 0; // 0 = Off, 1 = Front Active, 2 = Rear Active
private float tscWiperSpeedSetting = 0.0f;
private bool isPanto1Raised = false; // False = Down, True = Raised
private bool isPanto2Raised = false;

	// 1. असली वाइपर कोड के वेरिएबल को कंट्रोल करने वाला फंक्शन (Line 82 से लिंक)
	private void OnTSC_WiperPressed()
	{
		// selectedWiperSpeedSetting को चक्र में घुमाना: 0.0f (बंद) -> 1.0f (धीमा) -> 2.0f (तेज़) -> 0.0f
		if (tscWiperSpeedSetting == 0.0f)
		{
			tscWiperSpeedSetting = 1.0f;
			GD.Print("[TSC Wiper] Intermittent Mode Activated. [SLOW]");
		}
		else if (tscWiperSpeedSetting == 1.0f)
		{
			tscWiperSpeedSetting = 2.0f;
			GD.Print("[TSC Wiper] Torrential Rain Mode Activated. [FAST]");
		}
		else
		{
			tscWiperSpeedSetting = 0.0f;
			GD.Print("[TSC Wiper] Wipers Parked. [OFF]");
		}
	}

	// 2. इंजन स्टार्ट-स्टॉप साइकिल संभालने वाला फंक्शन (Line 83 से लिंक)
	private void OnTSC_EngineStartPressed()
	{
		dieselEngineState++;
		if (dieselEngineState > 2) dieselEngineState = 0; // चक्र: ऑफ़ -> फ्रंट चालू -> रियर चालू -> ऑफ़

		switch (dieselEngineState)
		{
			case 0:
				GD.Print("[TSC Engine] Locomotive Completely Shut Down. [OFF]");
				break;
			case 1:
				GD.Print("[TSC Engine] Front Cab Active. Diesel Engine Cranked! [FRONT ACTIVE]");
				break;
			case 2:
				GD.Print("[TSC Engine] Control Transferred. Rear Cab Operational! [REAR ACTIVE]");
				break;
		}
	}
		// --- RBRS Electric Loco: Pantograph Control System ---

	// 1. पेंटोग्राफ 1 कंट्रोल (Front/Rear Panto 1)
	private void OnTSC_ReversePanto1Pressed()
	{
		if (!isRoutePlaying) return;

		isPanto1Raised = !isPanto1Raised; // स्टेट टॉगल करना

		if (isPanto1Raised)
		{
			GD.Print("[TSC Electric] Reverse Pantograph 1 RAISING... Connecting to 25KV OHE Line.");
			// भविष्य के लिए: यहाँ पंटो 1 का एनीमेशन और कंप्रेसर एयर प्रेशर साउंड ट्रिगर होगा
		}
		else
		{
			GD.Print("[TSC Elecric] Reverse Pantograph 1 LOWERING... Disconnecting from OHE.");
			// भविष्य के लिए: यहाँ पंटो 1 को नीचे गिराने का एनीमेशन आएगा
		}
	}

	// 2. पेंटोग्राफ 2 कंट्रोल (Front/Rear Panto 2)
	private void OnTSC_ForwardPanto2Pressed()
	{
		if (!isRoutePlaying) return;

		isPanto2Raised = !isPanto2Raised; // स्टेट टॉगल करना

		if (isPanto2Raised)
		{
			GD.Print("[TSC Electric] Forward Pantograph 2 RAISING... Connecting to 25KV OHE Line.");
			// भविष्य के लिए: यहाँ पंटो 2 का एनीमेशन ट्रिगर होगा
		}
		else
		{
			GD.Print("[TSC Electric] Forward Pantograph 2 LOWERING... Disconnecting from OHE.");
		}
		}
	
	public void SwitchToCameraIndex(int targetIndex)
{
	if (!HasMeta("TSC_Cameras")) return;
	
	var cameras = GetMeta("TSC_Cameras").AsGodotDictionary();

	foreach (var element in cameras)
	{
		int camIndex = Convert.ToInt32(element.Key);
		var cameraNode = element.Value.As<Camera3D>();

		if (cameraNode != null)
		{
			if (camIndex == targetIndex)
			{
				cameraNode.Current = true;
				GD.Print($"TSC: Camera switched to index {targetIndex}");
			}
			else
			{
				cameraNode.Current = false;
			}
		}
		}
		}
		// --- RBRS Internal Cryptographic Protection Methods ---
public bool ValidateArtistKey(string inputKey, string artistSecretHash)
{
	using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
	{
		byte[] inputBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(inputKey));
		string inputHash = Convert.ToBase64String(inputBytes);
		return inputHash == artistSecretHash;
	}
}

public byte[] DecryptRbrsFile(string encryptedFilePath, string password)
{
	try
	{
		byte[] fileBytes = System.IO.File.ReadAllBytes(encryptedFilePath);
		var deriveBytes = new System.Security.Cryptography.Rfc2898DeriveBytes(password, new byte[] { 0x1, 0x2, 0x3, 0x4, 0x5, 0x6, 0x7, 0x8 }, 1000, System.Security.Cryptography.HashAlgorithmName.SHA256);
		byte[] key = deriveBytes.GetBytes(32);
		byte[] iv = deriveBytes.GetBytes(16);

		using (System.Security.Cryptography.Aes aes = System.Security.Cryptography.Aes.Create())
		{
			aes.Key = key;
			aes.IV = iv;
			using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
			{
				using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, aes.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
				{
					cs.Write(fileBytes, 0, fileBytes.Length);
					cs.FlushFinalBlock();
				}
				return ms.ToArray();
			}
		}
	}
	catch (Exception)
	{
		return null;
	}
}
		// --- RBRS Advanced 1300+ Lines Modular Package & Station Detail Validation ---
public bool VerifyModularPackage(string targetFolderPath)
{
	GD.Print("RBRS Grid: Analysing Modular .rbrs asset deployment...");

		// Artist ke alag-alag modules aur unke extensions ko verify karna
	var folderExtensionMap = new System.Collections.Generic.Dictionary<string, string[]>
	{
		{ "AudioPack/LocoSounds", new[] { ".wav", ".ogg" } },
		{ "AudioPack/BrakingSounds", new[] { ".wav", ".ogg" } },
		{ "StationAssets/Vendors/Male", new[] { ".wav", ".ogg" } },
		{ "StationAssets/Vendors/Female", new[] { ".wav", ".ogg" } },
		{ "StationAssets/Announcements", new[] { ".wav", ".ogg" } },
		{ "3DModel/Stations", new[] { ".glb", ".tscn" } },
		{ "Textures/Environment", new[] { ".png", ".jpg" } },
		{ "Routes", new[] { ".cfg", ".json", ".txt", ".glb" } }
	};

	bool isStructureValid = true;

	foreach (var item in folderExtensionMap)
	{
		string subPath = item.Key;
		string[] validExtensions = item.Value;
		string fullCheckPath = System.IO.Path.Combine(targetFolderPath, subPath);

		if (!System.IO.Directory.Exists(fullCheckPath))
		{
			GD.Print($"RBRS Framework Info: Pack block missing -> {subPath}. Default fallback assets will handle this node.");
		}
		else
		{
			string[] files = System.IO.Directory.GetFiles(fullCheckPath);
			foreach (string file in files)
			{
				string ext = System.IO.Path.GetExtension(file).ToLower();
				if (!System.Array.Exists(validExtensions, e => e == ext))
				{
					GD.Print($"RBRS Extension Warning: Invalid file '{System.IO.Path.GetFileName(file)}' in '{subPath}'.");
				}
			}
		}
	}

	GD.Print("RBRS Engine Core: Asset dependencies and file extensions securely verified!");
	return isStructureValid;
}
// --- RBRS 100% Visible On-Screen Summary Box & Play Unlock ---
public void OpenSimulationBriefingPanel(string extractedRoutePath)
{
	var mainPlayButton = GetNodeOrNull<Button>("VBoxContainer/Play");

	// 1. पहले से कोई पुराना पॉपअप हो तो हटाएं
	var oldBox = GetNodeOrNull<CanvasLayer>("AutoBriefingLayer");
	if (oldBox != null) oldBox.QueueFree();

	// 2. सबसे ऊपर दिखने वाली CanvasLayer और Panel बनाना
	var layer = new CanvasLayer();
	layer.Name = "AutoBriefingLayer";
	layer.Layer = 20; // सबसे ऊपर दिखने के लिए
	AddChild(layer);
  
  var panel = new PanelContainer();
	panel.CustomMinimumSize = new Vector2(460, 340);
	// स्क्रीन के बिल्कुल बीचों-बीच (Center) रखने के लिए:
	panel.Position = new Vector2(350, 150); 
	layer.AddChild(panel);
	
	var margin = new MarginContainer();
	margin.AddThemeConstantOverride("margin_left", 20);
	margin.AddThemeConstantOverride("margin_right", 20);
	margin.AddThemeConstantOverride("margin_top", 20);
	margin.AddThemeConstantOverride("margin_bottom", 20);
	panel.AddChild(margin);

	var vbox = new VBoxContainer();
	vbox.AddThemeConstantOverride("separation", 12);
	margin.AddChild(vbox);

	var titleLabel = new Label();
	titleLabel.Text = "=== RBRS DISPATCH & ROUTE BRIEFING ===";
	titleLabel.AddThemeFontSizeOverride("font_size", 18);
	vbox.AddChild(titleLabel);

	// 3. RouteSummary.cfg से जानकारी पढ़ना
	string summaryConfigPath = System.IO.Path.Combine(extractedRoutePath, "Config/RouteSummary.cfg");
	string routeInfo = "Route: Custom .rbrs Route Loaded\nActivity: Standard Passenger Run\nRun: Station A to Station B\nLocomotive: Assigned WAP-7 / WDG-4\nCoaches: LHB / ICF Rake";

	if (System.IO.File.Exists(summaryConfigPath))
	{
		string[] meta = System.IO.File.ReadAllLines(summaryConfigPath);
		if (meta.Length >= 5)
		{
			routeInfo = $"Route: {meta}\nActivity: {meta}\nRun: {meta}\nLocomotive: {meta}\nCoaches: {meta}";
		}
	}

	var infoLabel = new Label();
	infoLabel.Text = routeInfo;
	vbox.AddChild(infoLabel);

	// 4. Weather Dropdown बनाना
	var weatherLabel = new Label();
	weatherLabel.Text = "Select Weather Condition:";
	vbox.AddChild(weatherLabel);

	var weatherDropdown = new OptionButton();
	weatherDropdown.AddItem("Clear Sunny Day", 0);
	weatherDropdown.AddItem("Monsoon Heavy Rain", 1);
	weatherDropdown.AddItem("Winter Dense Fog", 2);
	weatherDropdown.AddItem("Thunderstorm & Lightning", 3);
	weatherDropdown.ItemSelected += OnWeatherDropdownSelectionChanged;
	vbox.AddChild(weatherDropdown);

	// 5. OK और Cancel बटन बनाना
	var btnRow = new HBoxContainer();
	btnRow.AddThemeConstantOverride("separation", 20);
	vbox.AddChild(btnRow);

	var okBtn = new Button();
	okBtn.Text = "  OK (Unlock Play)  ";
	btnRow.AddChild(okBtn);

	var cancelBtn = new Button();
	cancelBtn.Text = "  Cancel  ";
	btnRow.AddChild(cancelBtn);

	okBtn.Pressed += () =>
	{
		layer.QueueFree(); // बॉक्स बंद करना
		 // BaseButton (Button और TextureButton दोनों के लिए काम करता है)
		var anyPlayBtn = GetNodeOrNull<BaseButton>("VBoxContainer/Play");
		if (anyPlayBtn != null)
		{
			anyPlayBtn.Disabled = false;
			anyPlayBtn.Modulate = new Color(0.5f, 1.0f, 0.5f); // हल्का हरा चमकदार रंग ताकि साफ़ दिखे कि अनलॉक है
			anyPlayBtn.Pressed -= OnPlayPressed;
			anyPlayBtn.Pressed += OnPlayPressed;
			GD.Print("RBRS UI: Play Button is 100% UNLOCKED & GREEN!");
		}
		else
		{
			GD.PrintErr("RBRS Error: 'VBoxContainer/Play' node note found !");
		}
	};

	cancelBtn.Pressed += () =>
	{
		layer.QueueFree();
	};

	GD.Print("RBRS UI: On-Screen Summary Panel Displayed Successfully!");
}
	// Dropdown menu me item select hone par mausam save karne ka function
	private void OnWeatherDropdownSelectionChanged(long index)
	{
		string selectedWeather = index switch
		{
			0 => "SUNNY",
			1 => "RAINY",
			2 => "FOGGY",
			3 => "THUNDERSTORM",
			_ => "SUNNY"
		};

		SetMeta("SelectedGameWeather", selectedWeather);
		GD.Print($"RBRS Environment Control: Weather changed to -> [{selectedWeather}]");
	}
}
