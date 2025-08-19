using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections.Generic;
using System.Linq;

// By Keeghan Matthews & Mykaela Anne
public class SpeechSpawner : MonoBehaviour
{
    [Header("Spawn Prefabs")]
    public GameObject chairPrefab;
    public GameObject boxPrefab;
    public GameObject jugPrefab;
    public GameObject bookPrefab;
    public GameObject rockPrefab;
    public GameObject woodPlanksPrefab;
    public GameObject bottlePrefab;

    [Header("Toggleable Objects")]
    public GameObject cabin;
    public GameObject table;
    public GameObject cauldron;

    [Header("Skyboxes")]
    public Material daySkybox;
    public Material nightSkybox;
    public Material fullMoonSkybox;
    public Material sunsetSkybox;
    public Material sunriseSkybox;
    public Material nightfallSkybox;

    [Header("Weather Effects")]
    public GameObject rainEffect;
    public GameObject snowEffect;
    public GameObject hurricaneEffect;

    private KeywordRecognizer keywordRecognizer;
    private Dictionary<string, System.Action> actions;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Start()
    {
        actions = new Dictionary<string, System.Action>();

        // Spawn commands
        actions.Add("chair", () => SpawnItem(chairPrefab));
        actions.Add("box", () => SpawnItem(boxPrefab));
        actions.Add("jug", () => SpawnItem(jugPrefab));
        actions.Add("book", () => SpawnItem(bookPrefab));
        actions.Add("rock", () => SpawnItem(rockPrefab));
        actions.Add("wood planks", () => SpawnItem(woodPlanksPrefab));
        actions.Add("bottle", () => SpawnItem(bottlePrefab));

        // Toggle commands for cabin, table, cauldron
        actions.Add("cabin", ToggleCabin);
        actions.Add("table", ToggleTable);
        actions.Add("cauldron", ToggleCauldron);

        // Skybox commands
        actions.Add("day", SetDay);
        actions.Add("night", SetNight);
        actions.Add("fullmoon", SetFullMoon);
        actions.Add("sunset", SetSunset);
        actions.Add("sunrise", SetSunrise);
        actions.Add("nightfall", SetNightfall);

        // Weather commands
        actions.Add("rain", () => SetWeather("rain"));
        actions.Add("snow", () => SetWeather("snow"));
        actions.Add("hurricane", () => SetWeather("hurricane"));

        // Reset command
        actions.Add("reset", ResetEnvironment);

        keywordRecognizer = new KeywordRecognizer(actions.Keys.ToArray());
        keywordRecognizer.OnPhraseRecognized += OnRecognized;
        keywordRecognizer.Start();

        DisableAllWeather();
    }

    private void OnRecognized(PhraseRecognizedEventArgs args)
    {
        if (actions.ContainsKey(args.text))
            actions[args.text].Invoke();
    }

    private void SpawnItem(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Prefab is not assigned!");
            return;
        }

        // Spawn in front of player with slight randomness
        Vector3 spawnPos = transform.position + transform.forward * 2f + Random.insideUnitSphere * 0.5f;
        spawnPos.y = Mathf.Max(spawnPos.y, 1f);

        // Instantiate prefab
        GameObject spawned = Instantiate(prefab, spawnPos, Random.rotation);
        spawnedObjects.Add(spawned);

        // Ensure Rigidbody exists
        Rigidbody rb = spawned.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = spawned.AddComponent<Rigidbody>();
            rb.mass = 3f;
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        // Ensure Collider exists (MeshCollider if possible, otherwise BoxCollider)
        if (spawned.GetComponent<Collider>() == null)
        {
            MeshFilter meshFilter = spawned.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
            {
                MeshCollider mc = spawned.AddComponent<MeshCollider>();
                mc.convex = true; // Required for Rigidbody
            }
            else
            {
                spawned.AddComponent<BoxCollider>();
            }
        }

        // Add impulse so it "flies" forward
        Vector3 forceDir = (spawned.transform.position - transform.position).normalized;
        rb.AddForce(forceDir * 5f, ForceMode.Impulse);
    }

    // Toggle individual objects:
    private void ToggleCabin()
    {
        if (cabin != null)
        {
            bool newState = !cabin.activeSelf;
            cabin.SetActive(newState);
            Debug.Log("Cabin visibility set to: " + newState);
        }
    }

    private void ToggleTable()
    {
        if (table != null)
        {
            bool newState = !table.activeSelf;
            table.SetActive(newState);
            Debug.Log("Table visibility set to: " + newState);
        }
    }

    private void ToggleCauldron()
    {
        if (cauldron != null)
        {
            bool newState = !cauldron.activeSelf;
            cauldron.SetActive(newState);
            Debug.Log("Cauldron visibility set to: " + newState);
        }
    }

    // Skybox methods
    private void SetDay() { RenderSettings.skybox = daySkybox; DynamicGI.UpdateEnvironment(); }
    private void SetNight() { RenderSettings.skybox = nightSkybox; DynamicGI.UpdateEnvironment(); }
    private void SetFullMoon() { RenderSettings.skybox = fullMoonSkybox; DynamicGI.UpdateEnvironment(); }
    private void SetSunset() { RenderSettings.skybox = sunsetSkybox; DynamicGI.UpdateEnvironment(); }
    private void SetSunrise() { RenderSettings.skybox = sunriseSkybox; DynamicGI.UpdateEnvironment(); }
    private void SetNightfall() { RenderSettings.skybox = nightfallSkybox; DynamicGI.UpdateEnvironment(); }

    private void DisableAllWeather()
    {
        if (rainEffect != null) rainEffect.SetActive(false);
        if (snowEffect != null) snowEffect.SetActive(false);
        if (hurricaneEffect != null) hurricaneEffect.SetActive(false);
    }

    private void SetWeather(string weatherType)
    {
        DisableAllWeather();

        switch (weatherType)
        {
            case "rain": if (rainEffect != null) rainEffect.SetActive(true); break;
            case "snow": if (snowEffect != null) snowEffect.SetActive(true); break;
            case "hurricane": if (hurricaneEffect != null) hurricaneEffect.SetActive(true); break;
        }
    }

    private void ResetEnvironment()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        spawnedObjects.Clear();

        DisableAllWeather();

        RenderSettings.skybox = daySkybox;
        DynamicGI.UpdateEnvironment();

        RenderSettings.fog = false;
    }
}

