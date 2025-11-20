using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TeleportPoint : MonoBehaviour
{
    [Header("Configuración del punto")]
    public string pointName = "Destino";
    public Color baseColor = new Color(0f, 0.6f, 1f);
    public Color highlightColor = Color.white;
    public float baseRadius = 0.25f;  // radio del teleporter
    public float topRadius = 0.7f;    // radio del texto holográfico
    public float height = 1.5f;       // altura del trapecio
    public float textYOffset = 1.5f;  // altura del texto sobre el teleporter

    private Renderer rend;
    private GameObject nameTag;
    private TextMesh textMesh;
    private GameObject trapecio;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.EnableKeyword("_EMISSION");
            rend.material.SetColor("_EmissionColor", baseColor * 0.5f);
        }

        // Texto holográfico flotante
        nameTag = new GameObject("NameTag_" + pointName);
        textMesh = nameTag.AddComponent<TextMesh>();
        textMesh.text = pointName;
        textMesh.characterSize = 0.02f;
        textMesh.fontSize = 200;
        textMesh.color = Color.white;
        textMesh.fontStyle = FontStyle.Bold;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        nameTag.SetActive(false);

        // Crear trapecio transparente
        trapecio = new GameObject("HoloTrapecio_" + pointName);
        MeshFilter mf = trapecio.AddComponent<MeshFilter>();
        MeshRenderer mr = trapecio.AddComponent<MeshRenderer>();
        mf.mesh = CreateTrapezoidMesh();

        // Intentar cargar el material Vidrio desde Assets/Resources/Vidrio.mat
        Material vidrioMat = Resources.Load<Material>("Vidrio");

        if (vidrioMat != null)
        {
            // Crear una instancia para no modificar el asset original
            mr.material = new Material(vidrioMat);
        }
        else
        {
            // Si no se encuentra, usar un material transparente de respaldo
            Material mat = new Material(Shader.Find("Standard"));
            mat.SetColor("_Color", new Color(baseColor.r, baseColor.g, baseColor.b, 0.2f));
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", baseColor * 0.4f);

            // Configurar modo transparente
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;

            mr.material = mat;
            Debug.LogWarning("⚠️ No se encontró Resources/Vidrio.mat — usando material transparente por defecto.");
        }

        trapecio.SetActive(false);
    }

    void Update()
    {
        if (Camera.main == null) return;

        if (nameTag.activeSelf)
        {
            // Posición del texto 1.3 unidades por encima del teleporter
            Vector3 textPos = transform.position + Vector3.up * textYOffset;

            // Mantiene el texto siempre orientado hacia la cámara
            nameTag.transform.position = textPos;
            nameTag.transform.LookAt(Camera.main.transform);
            nameTag.transform.Rotate(0, 180, 0);

            // Posicionar el trapecio entre el teleporter y el texto
            Vector3 mid = (transform.position + textPos) / 2f;
            trapecio.transform.position = mid;
            trapecio.transform.up = (textPos - transform.position).normalized;
            trapecio.transform.localScale = new Vector3(1f, height / 2f, 1f);
        }
    }

    public void SetHighlight(bool state)
    {
        if (rend != null)
        {
            Color targetColor = state ? highlightColor : baseColor;
            rend.material.SetColor("_EmissionColor", targetColor * 0.7f);
        }

        nameTag.SetActive(state);
        trapecio.SetActive(state);
    }

    // Genera el mesh del trapecio
    Mesh CreateTrapezoidMesh()
    {
        Mesh mesh = new Mesh();

        float halfHeight = height / 2f;

        Vector3[] vertices = new Vector3[8]
        {
            new Vector3(-baseRadius, -halfHeight, -baseRadius),
            new Vector3(baseRadius, -halfHeight, -baseRadius),
            new Vector3(baseRadius, -halfHeight, baseRadius),
            new Vector3(-baseRadius, -halfHeight, baseRadius),

            new Vector3(-topRadius, halfHeight, -topRadius),
            new Vector3(topRadius, halfHeight, -topRadius),
            new Vector3(topRadius, halfHeight, topRadius),
            new Vector3(-topRadius, halfHeight, topRadius)
        };

        int[] triangles = new int[]
        {
            0,1,2, 0,2,3, // base inferior
            4,6,5, 4,7,6, // base superior
            0,4,5, 0,5,1, // lado 1
            1,5,6, 1,6,2, // lado 2
            2,6,7, 2,7,3, // lado 3
            3,7,4, 3,4,0  // lado 4
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        return mesh;
    }
}
