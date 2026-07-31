using UnityEngine;

public class Parallax : MonoBehaviour
{
    Material mat;

    public Vector2 speed;

    // Start is called before the first frame update
    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        mat.SetTextureOffset("_MainTex", mat.GetTextureOffset("_MainTex") + Time.deltaTime*speed);
    }
}
