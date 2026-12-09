using UnityEditor;
using UnityEngine;

// Reduce el peso del APK: las texturas (hay ~3 GB sin comprimir) y el audio se comprimen solo para Android.
public class AndroidAssetOptimizer : AssetPostprocessor
{
	private void OnPreprocessTexture()
	{
		TextureImporter importer = (TextureImporter)assetImporter;
		TextureImporterPlatformSettings s = importer.GetPlatformTextureSettings("Android");
		s.name = "Android";
		s.overridden = true;
		s.maxTextureSize = 1024;
		s.format = TextureImporterFormat.ASTC_6x6;
		s.compressionQuality = 50;
		importer.SetPlatformTextureSettings(s);
	}

	private void OnPreprocessAudio()
	{
		AudioImporter importer = (AudioImporter)assetImporter;
		AudioImporterSampleSettings s = importer.GetOverrideSampleSettings("Android");
		s.loadType = AudioClipLoadType.CompressedInMemory;
		s.compressionFormat = AudioCompressionFormat.Vorbis;
		s.quality = 0.5f;
		importer.SetOverrideSampleSettings("Android", s);
	}
}
