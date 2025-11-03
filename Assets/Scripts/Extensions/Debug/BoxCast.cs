using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxCast : MonoBehaviour
{
    public static void DebugDrawBoxCast(Vector2 origin, Vector2 size, float angle, Vector2 direction, float distance, Color color)
    {
        // Tính ma trận xoay
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        // Nửa kích thước hộp
        Vector2 half = size * 0.5f;

        // Tính 4 điểm góc tại vị trí start
        Vector2[] corners = new Vector2[4];
        corners[0] = origin + (Vector2)(rotation * new Vector2(-half.x, -half.y));
        corners[1] = origin + (Vector2)(rotation * new Vector2(-half.x, half.y));
        corners[2] = origin + (Vector2)(rotation * new Vector2(half.x, half.y));
        corners[3] = origin + (Vector2)(rotation * new Vector2(half.x, -half.y));

        // Dời hộp tới end
        Vector2 move = direction.normalized * distance;
        Vector2[] moved = new Vector2[4];
        for (int i = 0; i < 4; i++)
            moved[i] = corners[i] + move;

        // Vẽ hộp start
        Debug.DrawLine(corners[0], corners[1], color);
        Debug.DrawLine(corners[1], corners[2], color);
        Debug.DrawLine(corners[2], corners[3], color);
        Debug.DrawLine(corners[3], corners[0], color);

        // Vẽ hộp end
        Debug.DrawLine(moved[0], moved[1], color);
        Debug.DrawLine(moved[1], moved[2], color);
        Debug.DrawLine(moved[2], moved[3], color);
        Debug.DrawLine(moved[3], moved[0], color);

        // Vẽ đường nối 2 hộp
        for (int i = 0; i < 4; i++)
            Debug.DrawLine(corners[i], moved[i], color);
    }

}
