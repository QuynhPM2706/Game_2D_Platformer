using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events; // Bắt buộc phải có để dùng UnityAction

public class CharacterEvents
{
    // Sự kiện phát ra khi bất kỳ nhân vật nào (Player hoặc Quái) nhận sát thương
    // Tham số 1: GameObject bị đánh
    // Tham số 2: Lượng sát thương (int)
    public static UnityAction<GameObject, int> characterDamaged;

    // Sự kiện phát ra khi nhân vật được hồi máu
    // Tham số 1: GameObject được hồi máu
    // Tham số 2: Lượng máu được hồi (int)
    public static UnityAction<GameObject, int> characterHealed;
}