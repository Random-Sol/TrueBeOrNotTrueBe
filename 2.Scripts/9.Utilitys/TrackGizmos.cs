using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackGizmos : MonoBehaviour
{
    [SerializeField] Color _lineColor = Color.yellow;

    void OnDrawGizmos() // 이벤트 시퀀스에서 맨윗부분쯤에 보이는 단계 미리보기를 하지 않아도 보임 // 빌드를 하면 사라짐 // 카메라워킹때도 사용
    {
        Gizmos.color = _lineColor;
        Transform[] points = GetComponentsInChildren<Transform>(); // *나를 포함*한 자신의 하위에있는놈들 다 찾아오는거

        int nextIndex = 1;

        Vector3 currpos = points[nextIndex].position;
        Vector3 nextpos;

        for (int n = 0; n <= points.Length; n++)
        {
            nextpos = (++nextIndex >= points.Length ? points[1].position : points[nextIndex].position);
            Gizmos.DrawLine(currpos, nextpos);
            currpos = nextpos;
        }
    }
}
