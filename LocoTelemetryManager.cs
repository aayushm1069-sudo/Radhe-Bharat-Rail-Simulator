	using Godot;
using System;
using System.Collections.Generic;

public partial class LocoTelemetryManager : Node
{
	// --- Route & Station Structure Info ---
	public struct StationStop
	{
		public string StationName;
		public float DistanceFromStartKM; 
		public bool IsStopage;            
	}

	private List<StationStop> _routeTimeTable = new List<StationStop>();
	
	// Live Telemetry Variables
	private float _totalRouteDistanceKM = 0.0f;
	private float _currentDistanceCoveredKM = 0.0f;
	private float _liveSpeedKmh = 0.0f;

	public override void _Ready()
	{
		LoadRouteConfiguration();
	}

	// --- Dynamic Route & TimeTable Loader Engine (No Hardcoding) ---
	public void LoadRouteConfiguration()
	{
		var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu");
		if (mainMenuNode == null) return;

		string routeConfigPath = "user://RBRS_Data/Routes/CurrentRoute/TimeTable.cfg";

		if (System.IO.File.Exists(routeConfigPath))
		{
			string[] lines = System.IO.File.ReadAllLines(routeConfigPath);
			
			foreach (string line in lines)
			{
				string[] data = line.Split(',');
				if (data.Length >= 3)
				{
					_routeTimeTable.Add(new StationStop 
					{ 
						StationName = data[0].Trim(), 
						DistanceFromStartKM = float.Parse(data[1].Trim()), 
						IsStopage = bool.Parse(data[2].Trim()) 
					});
				}
			}

			GD.Print($"RBRS Telemetry: Dynamic route configuration loaded successfully! Total stations parsed: {_routeTimeTable.Count}");
		}
		else
		{
			GD.PrintErr("RBRS Error: TimeTable.cfg missing in route package! Creating default sandbox nodes.");
			_routeTimeTable.Add(new StationStop { StationName = "Station A (Start)", DistanceFromStartKM = 0.0f, IsStopage = true });
			_routeTimeTable.Add(new StationStop { StationName = "Station B (Terminus)", DistanceFromStartKM = 50.0f, IsStopage = true });
		}

		if (_routeTimeTable.Count > 0)
		{
			_totalRouteDistanceKM = _routeTimeTable[_routeTimeTable.Count - 1].DistanceFromStartKM;
		}
	}

	// --- Dynamic Telemetry Processor (Called inside background timer) ---
	public void ProcessLocoTelemetry(float currentSpeedKmh, float deltaSeconds)
	{
		_liveSpeedKmh = currentSpeedKmh;

		float distanceThisFrame = (_liveSpeedKmh / 3600.0f) * deltaSeconds;
		_currentDistanceCoveredKM = Mathf.Clamp(_currentDistanceCoveredKM + distanceThisFrame, 0.0f, _totalRouteDistanceKM);

		UpdateUpcomingStationAndSpeedLimit();
	}

	private void UpdateUpcomingStationAndSpeedLimit()
	{
		StationStop upcomingStop = new StationStop { StationName = "Terminus Reached", DistanceFromStartKM = _totalRouteDistanceKM };
		
		foreach (var station in _routeTimeTable)
		{
			if (station.DistanceFromStartKM > _currentDistanceCoveredKM)
			{
				upcomingStop = station;
				break;
			}
		}

		var mainMenuNode = GetNodeOrNull<Control>("/root/Main Menu");
		if (mainMenuNode != null)
		{
			mainMenuNode.SetMeta("LiveSpeedKMH", _liveSpeedKmh);
			mainMenuNode.SetMeta("DistanceCoveredKM", _currentDistanceCoveredKM);
			mainMenuNode.SetMeta("DistanceRemainingKM", _totalRouteDistanceKM - _currentDistanceCoveredKM);
			mainMenuNode.SetMeta("UpcomingStation", upcomingStop.StationName);
			mainMenuNode.SetMeta("TotalStationsCount", _routeTimeTable.Count);
			
			float mapProgressRatio = _totalRouteDistanceKM > 0.0f ? _currentDistanceCoveredKM / _totalRouteDistanceKM : 0.0f;
			mainMenuNode.SetMeta("RouteMapProgressRatio", mapProgressRatio);
		}
	}
}
