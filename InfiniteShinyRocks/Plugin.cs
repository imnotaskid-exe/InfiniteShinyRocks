using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using GorillaExtensions;
using InfiniteShinyRocks.Components;
using TMPro;
using UnityEngine;

namespace InfiniteShinyRocks;

[BepInPlugin(Constants.GUID, Constants.Name, Constants.Version)]
public class Plugin : BaseUnityPlugin
{
    private AssetBundle bundle;
    private bool        isModdedOrNotConnected = true;
    private Coroutine   shinyRocksRoutine;

    private readonly List<GameObject> shinyRockPrefabs = [];

    private List<GameObject> spawnedShinyRocks = [];

    private void Start()
    {
        Stream bundleStream = Assembly.GetExecutingAssembly()
                                      .GetManifestResourceStream("InfiniteShinyRocks.Assets.shinyshinyrocks");

        bundle = AssetBundle.LoadFromStream(bundleStream);
        // ReSharper disable once PossibleNullReferenceException
        bundleStream.Close();

        GorillaTagger.OnPlayerSpawned(OnPlayerSpawned);

        NetworkSystem.Instance.OnJoinedRoomEvent +=
                () =>
                {
                    isModdedOrNotConnected = NetworkSystem.Instance.GameModeString.Contains("MODDED");

                    if (isModdedOrNotConnected)
                        return;

                    if (shinyRocksRoutine != null)
                    {
                        StopCoroutine(shinyRocksRoutine);
                        shinyRocksRoutine = null;
                    }

                    foreach(GameObject shinyRock in spawnedShinyRocks)
                        shinyRock.Destroy();
                    
                    spawnedShinyRocks.Clear();
                };

        NetworkSystem.Instance.OnReturnedToSinglePlayer += () => isModdedOrNotConnected = true;
    }

    private void OnPlayerSpawned()
    {
        GameObject shinyRocksParent = bundle.LoadAsset<GameObject>("AllTheRocks");

        Transform parent = shinyRocksParent.transform;
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child != null)
                shinyRockPrefabs.Add(child.gameObject);
        }
        
        GameObject button = Instantiate(bundle.LoadAsset<GameObject>("Button"));
        button.name                 = "Press for FREE shiny rocks!";
        button.transform.position   = new Vector3(-64.4f, 16.2f, -113.2366f);
        button.transform.rotation   = Quaternion.Euler(0f, 90f, 0f);
        button.transform.localScale = Vector3.one * 0.3f;
        
        button.transform.GetChild(0).gameObject.AddComponent<ButtonPresser>().OnPress += () => shinyRocksRoutine ??= StartCoroutine(
                                                                      StartShinyRockGenerationFlow());
    }

    private IEnumerator StartShinyRockGenerationFlow()
    {
        if (!isModdedOrNotConnected)
            yield break;
        
        while (true)
        {
            GameObject shinyRock = Instantiate(shinyRockPrefabs[Random.Range(0, shinyRockPrefabs.Count)]);
            shinyRock.transform.position   = new Vector3(-64f, 16.72f, -112.4f);
            shinyRock.transform.localScale = Vector3.one * 10f;
            
            shinyRock.GetComponent<MeshCollider>().convex = true;
            
            Rigidbody rb = shinyRock.GetOrAddComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.useGravity = true;
            
            spawnedShinyRocks.Add(shinyRock);

            if (shinyRock.TryGetComponent(out Renderer renderer))
                renderer.material.color = Random.ColorHSV();

            GameObject textObject = GameObject.Find("City_Pretty/UIParent/Text/CurrencyBoardValuesText_TMP");
            TextMeshPro tmp = textObject.GetComponent<TextMeshPro>();

            string[] lines = tmp.text.Split("\n");

            if (int.TryParse(lines[0], out int value))
            {
                value++;
                lines[0] = value.ToString();
                tmp.text = string.Join("\n", lines);
            }

            yield return new WaitForSeconds(0.05f);
        }
    }
}