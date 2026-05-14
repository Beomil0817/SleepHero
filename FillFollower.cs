using UnityEngine;
using UnityEngine.UI;

public class FillFollower : MonoBehaviour
{
    [Header("타겟 (Filled 이미지)")]
    public Image fillImage;

    [Header("따라다닐 오브젝트 (핸들, 아이콘 등)")]
    public RectTransform follower;

    [Header("최대 거리 (예: 500)")]
    public float maxValue = 500f;

    public float currentValue = 0f;
    public float _speed;

    void Update()
    {
        if (fillImage == null || follower == null)
            return;

        // fillAmount 계산 (0~1 사이로 제한)
        float fill = Mathf.Clamp01(currentValue / maxValue);
        fillImage.fillAmount = fill;

        // 이미지 정보
        RectTransform fillRect = fillImage.rectTransform;
        Rect rect = fillRect.rect;

        // Fill Origin 방향에 따른 x좌표 계산
        float xPos;
        if (fillImage.fillOrigin == (int)Image.OriginHorizontal.Right)
        {
            xPos = Mathf.Lerp(rect.xMax, rect.xMin, fill);
        }
        else
        {
            xPos = Mathf.Lerp(rect.xMin, rect.xMax, fill);
        }

        /*
        // follower 이동
        Vector3 newPos = follower.localPosition;
        newPos.x = xPos;
        follower.localPosition = newPos;
        */

        Vector3 newPos = follower.localPosition;
        newPos.x = xPos;
        //follower.localPosition = newPos;
        follower.localPosition = Vector3.MoveTowards(follower.localPosition, newPos, _speed);
    }
}
