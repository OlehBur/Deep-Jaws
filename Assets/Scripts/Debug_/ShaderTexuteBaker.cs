#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class ShaderTextureBakerWindow : EditorWindow {
    private string textureName = "BakedTexture";
    private Material shaderMat;
    private Vector2Int textureSize = new Vector2Int(2048, 2048);
    private int imgCounter = 0;

    [MenuItem("Tools/Shader Texture Baker")]
    public static void ShowWindow() {
        GetWindow<ShaderTextureBakerWindow>("Texture Baker");
    }

    //interface
    void OnGUI() {
        GUILayout.Label("Shader Texture Baker Settings", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        textureName = EditorGUILayout.TextField("Texture Name", textureName);
        shaderMat = (Material)EditorGUILayout.ObjectField("Shader Material", shaderMat, typeof(Material), false);
        textureSize = EditorGUILayout.Vector2IntField("Texture Size", textureSize);

        EditorGUILayout.Space();

        GUI.enabled = shaderMat != null;
        if (GUILayout.Button("Bake Texture", GUILayout.Height(30)))
            Bake();
        GUI.enabled = true;

        if (shaderMat == null)
            EditorGUILayout.HelpBox("Please assign a Shader Material to start baking.", MessageType.Warning);
    }

    private void Bake() {
        const string ASSET_BAKED_FOLDER = "/Textures/Baked/";
        string folderPath = Application.dataPath + ASSET_BAKED_FOLDER;
        if (!Directory.Exists(folderPath)) {
            Directory.CreateDirectory(folderPath);
        }

        // render txtr logic
        RenderTexture renderTex = new RenderTexture(textureSize.x, textureSize.y, 0, RenderTextureFormat.ARGB32);
        renderTex.Create();

        Graphics.Blit(null, renderTex, shaderMat, 0); 

        Texture2D bakedTexture = new Texture2D(renderTex.width, renderTex.height, TextureFormat.ARGB32, false);
        RenderTexture.active = renderTex;
        bakedTexture.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
        bakedTexture.Apply();
        RenderTexture.active = null;

        //cleanup mem
        renderTex.Release();
        DestroyImmediate(renderTex);

        byte[] bytes = bakedTexture.EncodeToPNG();
        DestroyImmediate(bakedTexture);

        string finalName = !string.IsNullOrEmpty(textureName) ? textureName : shaderMat.name + "_" + imgCounter++;
        string fullPath = folderPath + finalName + ".png";

        File.WriteAllBytes(fullPath, bytes);

        // ctrl + R
        AssetDatabase.Refresh();

        string assetPath = $"Assets{ASSET_BAKED_FOLDER+finalName}.png";

        Object asset = AssetDatabase.LoadAssetAtPath<Object>(assetPath);

        if (asset != null) {
            Selection.activeObject = asset;      // select
            EditorGUIUtility.PingObject(asset);  // scroll to
        }

        Debug.Log($"[ShaderBaker] Texture saved to: Assets/Textures/Baked/{finalName}.png");
    }
}
#endif