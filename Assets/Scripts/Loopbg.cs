using UnityEngine;

public class Loopbg : MonoBehaviour
{
    public float loopSpeed;
    public Renderer bgRenderer;
    void Update()
    {
        bgRenderer.material.mainTextureOffset += new Vector2(loopSpeed * Time.deltaTime, 0f);
    }
}
