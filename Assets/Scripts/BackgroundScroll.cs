using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("스크롤 설정")]
    [Tooltip("텍스쳐의 스크롤 속도가 얼마나 빠른지 설정합니다.")]
    public float scrollSpeed;

    [Header("레퍼런스")]
    [Tooltip("스크롤할 메인 텍스쳐의 렌더러를 설정합니다.")]
    public MeshRenderer meshRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        meshRenderer.material.mainTextureOffset += new Vector2(scrollSpeed * Time.deltaTime, 0);
    }
}
