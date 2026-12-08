using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BugRoomBuilder
{
    const string DataFolder = "Assets/BugsInScale/Data";

    // name, longest side (mm), size text, home, careful?, fact.  CHECK all facts before class use.
    static readonly string[][] Bugs =
    {
        new[]{"Ladybird","7","about 7 mm","Gardens and meadows","Harmless","It eats tiny plant pests called aphids."},
        new[]{"Wood Ant","7","about 7 mm","Forests","Can bite and spray acid","Many ants live together in a big nest."},
        new[]{"Tick","3","about 3 mm","Tall grass and bushes","Can carry diseases","It has eight legs, like a spider."},
        new[]{"Garden Spider","25","about 25 mm with legs","Gardens and forests","Mild venom, rarely bites people","It spins a round web."},
        new[]{"Bumblebee","15","about 15 mm","Meadows and gardens","Can sting","It helps flowers make seeds."},
        new[]{"Tiger Mosquito","7","about 7 mm","Warm places near still water","Can carry diseases","It has black and white stripes."},
        new[]{"Dragonfly","75","about 75 mm long","Near lakes and ponds","Harmless to people","It can hover in the air."},
        new[]{"Stag Beetle","60","up to about 70 mm","Old oak forests (not in Finland)","Harmless, but can pinch","Males have jaws that look like antlers."},
        new[]{"Peacock Butterfly","55","wings about 55 mm","Gardens and meadows","Harmless","The spots on its wings look like eyes."},
    };

    [MenuItem("Bugs In Scale/Build Room")]
    public static void Build()
    {
        if (GameObject.Find("BugRoom"))
        {
            Debug.LogWarning("BugRoom already exists. Delete it first to rebuild.");
            return;
        }
        var cam = Camera.main;
        if (!cam) { Debug.LogError("The scene needs a camera tagged MainCamera."); return; }

        var room = new GameObject("BugRoom").transform;

        // Seated player. The offset object holds the height; head tracking turns the camera.
        var seat = Empty("SeatedPlayer", room, new Vector3(0, 1.25f, 0));
        cam.transform.SetParent(seat, false);
        cam.transform.localPosition = Vector3.zero;
        cam.transform.localRotation = Quaternion.identity;
        cam.nearClipPlane = 0.05f;
        if (!cam.GetComponent<GazeReticle>()) cam.gameObject.AddComponent<GazeReticle>();

        Box("Floor", room, new Vector3(0, -0.05f, 1), new Vector3(5, 0.1f, 5), new Color(0.35f, 0.3f, 0.25f));
        Box("Wall", room, new Vector3(0, 1.5f, 2.1f), new Vector3(5, 3, 0.1f), new Color(0.5f, 0.5f, 0.5f));
        Box("Table", room, new Vector3(0, 0.72f, 0.65f), new Vector3(1.5f, 0.06f, 0.9f), new Color(0.5f, 0f, 0.07f));
        Hand("LeftHand", room, -0.17f, 1);
        Hand("RightHand", room, 0.17f, -1);

        var display = Empty("BugDisplay", room, Vector3.zero).gameObject.AddComponent<BugDisplay>();

        // Info card (left), angled towards the player
        var info = Empty("InfoCard", room, new Vector3(-1.0f, 1.45f, 1.85f));
        info.localRotation = Quaternion.Euler(0, -25, 0);
        Box("Card", info, Vector3.zero, new Vector3(0.65f, 0.6f, 0.02f), Color.white);
        display.titleText = Label(info, "Title", "Pick a bug!", new Vector3(0, 0.22f, -0.02f), new Vector2(0.58f, 0.1f), 0.7f);
        display.bodyText = Label(info, "Body", "Look at a picture until the circle is full.", new Vector3(0, -0.06f, -0.02f), new Vector2(0.58f, 0.43f), 0.4f);
        display.bodyText.alignment = TextAlignmentOptions.TopLeft;

        // Habitat map (right)
        var map = Empty("MapPanel", room, new Vector3(1.0f, 1.45f, 1.85f));
        map.localRotation = Quaternion.Euler(0, 25, 0);
        Box("Card", map, Vector3.zero, new Vector3(0.7f, 0.5f, 0.02f), Color.white);
        Label(map, "Header", "Where does it live?", new Vector3(0, 0.3f, -0.02f), new Vector2(0.7f, 0.08f), 0.45f).color = Color.white;
        var mapSprite = Empty("Map", map, new Vector3(0, 0, -0.02f));
        display.mapRenderer = mapSprite.gameObject.AddComponent<SpriteRenderer>();

        // True-scale spot: on the table just beside the left hand
        var spot = Empty("TrueScalePoint", room, new Vector3(-0.05f, 0.752f, 0.52f));
        display.trueScalePoint = spot;
        Label(room, "RealSizeLabel", "Real size", new Vector3(-0.05f, 0.753f, 0.62f), new Vector2(0.2f, 0.04f), 0.25f)
            .transform.localRotation = Quaternion.Euler(90, 0, 0);

        // Enlarged model and twisters (right side of table)
        display.enlargedPoint = Empty("EnlargedPoint", room, new Vector3(0.48f, 0.98f, 0.9f));
        TwisterButton(room, "TurnLeft", "<", new Vector3(0.29f, 0.8f, 0.82f), display.enlargedPoint, Vector3.up, 45);
        TwisterButton(room, "TurnRight", ">", new Vector3(0.67f, 0.8f, 0.82f), display.enlargedPoint, Vector3.up, -45);
        TwisterButton(room, "Tilt", "tilt", new Vector3(0.48f, 0.8f, 0.76f), display.enlargedPoint, Vector3.right, 45);

        // 3 x 3 picture wall
        var grid = Empty("PictureWall", room, new Vector3(0, 1.47f, 2.0f));
        var data = LoadOrCreateData();
        for (int i = 0; i < data.Length; i++)
        {
            var tile = Empty("Tile_" + data[i].bugName, grid, new Vector3((i % 3 - 1) * 0.33f, (1 - i / 3) * 0.33f, 0));
            var card = Box("Card", tile, Vector3.zero, new Vector3(0.3f, 0.3f, 0.02f), Color.white);
            tile.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.31f, 0.31f, 0.04f);
            var bt = tile.gameObject.AddComponent<BugTile>(); // also adds GazeSelectable
            bt.data = data[i];
            bt.display = display;
            bt.background = card;
            if (data[i].pictureSprite)
            {
                var pic = Empty("Picture", tile, new Vector3(0, 0, -0.015f));
                pic.gameObject.AddComponent<SpriteRenderer>().sprite = data[i].pictureSprite;
                BugDisplay.Fit(pic, data[i].pictureSprite, new Vector2(0.26f, 0.26f));
            }
            else Label(tile, "Name", data[i].bugName, new Vector3(0, 0, -0.015f), new Vector2(0.28f, 0.2f), 0.4f);
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(room.gameObject.scene);
        Debug.Log("Bug room built. Save the scene.");
    }

    static BugData[] LoadOrCreateData()
    {
        if (!AssetDatabase.IsValidFolder("Assets/BugsInScale")) AssetDatabase.CreateFolder("Assets", "BugsInScale");
        if (!AssetDatabase.IsValidFolder(DataFolder)) AssetDatabase.CreateFolder("Assets/BugsInScale", "Data");
        var result = new BugData[Bugs.Length];
        for (int i = 0; i < Bugs.Length; i++)
        {
            var b = Bugs[i];
            string path = $"{DataFolder}/{b[0]}.asset";
            var d = AssetDatabase.LoadAssetAtPath<BugData>(path);
            if (!d)
            {
                d = ScriptableObject.CreateInstance<BugData>();
                d.bugName = b[0];
                d.longestSideMm = float.Parse(b[1], System.Globalization.CultureInfo.InvariantCulture);
                d.sizeText = b[2]; d.habitat = b[3]; d.danger = b[4]; d.funFact = b[5];
                AssetDatabase.CreateAsset(d, path);
            }
            result[i] = d;
        }
        return result;
    }

    static Transform Empty(string name, Transform parent, Vector3 pos)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = pos;
        return t;
    }

    // Visual-only box (no collider, so it never blocks the gaze)
    static Renderer Box(string name, Transform parent, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = new Material(r.sharedMaterial) { color = color };
        return r;
    }

    static TMP_Text Label(Transform parent, string name, string text, Vector3 pos, Vector2 size, float fontSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshPro>();
        t.rectTransform.localPosition = pos;
        t.rectTransform.sizeDelta = size;
        t.text = text;
        t.fontSize = fontSize;
        t.color = Color.black;
        t.alignment = TextAlignmentOptions.Center;
        return t;
    }

    // Placeholder hands; swap for a real hand model of adult/child size
    static void Hand(string name, Transform room, float x, int thumbSide)
    {
        var hand = Empty(name, room, new Vector3(x, 0.763f, 0.45f));
        var skin = new Color(0.68f, 0.46f, 0.32f);
        Box("Palm", hand, Vector3.zero, new Vector3(0.065f, 0.022f, 0.07f), skin);
        for (int i = 0; i < 4; i++)
            Box("Finger", hand, new Vector3(-0.024f + i * 0.016f, 0, 0.062f), new Vector3(0.013f, 0.015f, 0.055f), skin);
        Box("Thumb", hand, new Vector3(0.042f * thumbSide, 0, 0.012f), new Vector3(0.016f, 0.017f, 0.05f), skin)
            .transform.localRotation = Quaternion.Euler(0, 35 * thumbSide, 0);
        Box("Arm", hand, new Vector3(0, 0, -0.14f), new Vector3(0.05f, 0.025f, 0.21f), skin);
    }

    static void TwisterButton(Transform room, string name, string text, Vector3 pos, Transform target, Vector3 axis, float speed)
    {
        var t = Empty(name, room, pos);
        Box("Button", t, Vector3.zero, new Vector3(0.11f, 0.08f, 0.03f), new Color(1f, 0.8f, 0.2f));
        Label(t, "Text", text, new Vector3(0, 0, -0.02f), new Vector2(0.11f, 0.08f), 0.4f);
        t.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.12f, 0.09f, 0.04f);
        var tw = t.gameObject.AddComponent<Twister>();
        tw.target = target;
        tw.axis = axis;
        tw.degreesPerSecond = speed;
    }
}
