using UnityEngine;

public class BackGroundParallax : MonoBehaviour
{

    [SerializeField] private GameObject mainCamera;
    [SerializeField] private float parallaxOffset;//除了主相机自己移动外，背景层也主动向后移动，
                                                  //也不知道在视觉上为了起到什么效果
    private float xPosition;//当前背景所在x轴位置
    private float layerLength;//图层长度


    void Start()
    {
        mainCamera = GameObject.Find("Main Camera");
        parallaxOffset = -1f;
        xPosition = transform.position.x;
        layerLength = GetComponent<SpriteRenderer>().size.x;
    }

    void Update()
    {
        float moveToDistance = mainCamera.transform.position.x * parallaxOffset;
        transform.position = new Vector3(xPosition + moveToDistance, transform.position.y);
        float movedDistance = mainCamera.transform.position.x * (1 - parallaxOffset);
        if (movedDistance > xPosition + layerLength)
        {
            xPosition += layerLength;
        }
        else if (movedDistance < xPosition -layerLength)
        {
            xPosition -= layerLength;
        }
    }
}
