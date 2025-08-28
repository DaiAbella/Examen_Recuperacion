using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class BackgroundScroller : MonoBehaviour
{
    public enum Theme { Soleado, Atardecer, Noche }

    [Header("Texturas")]
    [SerializeField] Texture2D soleado;
    [SerializeField] Texture2D atardecer;
    [SerializeField] Texture2D noche;

    [Header("Scroll")]
    [SerializeField] float scrollSpeed = 0.2f;   
    [SerializeField] Vector2 tiling = new Vector2(1f, 1f); 

    [Header("Tema actual")]
    [SerializeField] Theme tema = Theme.Soleado;

    MeshRenderer mr;
    Material mat;
    string texProp; 
    Vector2 offset;

    void Awake()
    {
        mr = GetComponent<MeshRenderer>();
        mat = mr.material;
        texProp = mat.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex";

        AplicarTema(tema);
        mat.SetTextureScale(texProp, tiling);
        mat.mainTexture.wrapMode = TextureWrapMode.Repeat;
    }

    void Update()
    {
        offset.x = (offset.x + scrollSpeed * Time.deltaTime) % 1f;
        mat.SetTextureOffset(texProp, offset);

        // Cambios manuales para pruebas
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetTema(Theme.Soleado);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetTema(Theme.Atardecer);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetTema(Theme.Noche);
    }

    public void SetTema(Theme nuevo)
    {
        tema = nuevo;
        AplicarTema(tema);
    }

    void AplicarTema(Theme t)
    {
        Texture2D tex = soleado;
        if (t == Theme.Atardecer) tex = atardecer;
        else if (t == Theme.Noche) tex = noche;

        tex.wrapMode = TextureWrapMode.Repeat;
        mat.SetTexture(texProp, tex);
    }

    // Getter para el tema actual
    public Theme GetTema()
    {
        return tema;
    }
}
