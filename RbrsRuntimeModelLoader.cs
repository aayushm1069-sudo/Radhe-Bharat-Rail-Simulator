using Godot;
using System;
using System.IO;

public partial class RbrsRuntimeModelLoader : Node3D
{
	// यह फंक्शन किसी भी फोल्डर से सभी .glb मॉडल्स को ढूंढकर 3D सीन में स्पॉन करेगा
	public void SpawnAllGlbFromFolder(string folderPath)
	{
		if (!Directory.Exists(folderPath))
		{
			GD.Print($"RBRS Model Loader: Folder not found -> {folderPath}");
			return;
		}

		string[] files = Directory.GetFiles(folderPath, "*.glb");
		if (files.Length == 0)
		{
			GD.Print($"RBRS Model Loader: No .glb models found in -> {folderPath}");
			return;
		}

		foreach (string glbPath in files)
		{
			LoadSingleGlbModel(glbPath);
		}
	}

	// Godot 4 के GltfDocument इंजन से रियल-टाइम में .glb लोड करने का तरीका
	private void LoadSingleGlbModel(string filePath)
	{
		var gltfDocument = new GltfDocument();
		var gltfState = new GltfState();

		Error error = gltfDocument.AppendFromFile(filePath, gltfState);

		if (error == Error.Ok)
		{
			Node generatedScene = gltfDocument.GenerateScene(gltfState);
			if (generatedScene is Node3D modelNode)
			{
				modelNode.Name = Path.GetFileNameWithoutExtension(filePath);
				AddChild(modelNode);
				GD.Print($"RBRS 3D Engine: Successfully spawned .glb model -> {modelNode.Name}");
			}
		}
		else
		{
			GD.PrintErr($"RBRS Model Loader Error: Failed to load {Path.GetFileName(filePath)} | Error Code: {error}");
		}
	}
}
