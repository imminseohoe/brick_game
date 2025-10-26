using UnityEngine;

/// <summary>
/// 각 레벨의 디자인 데이터를 저장하는 클래스입니다.
/// System.Serializable 어트리뷰트를 통해 Unity Inspector 창에서 편집할 수 있습니다.
/// </summary>
[System.Serializable]
public class LevelData
{
    public string levelName;

    [Tooltip("레벨의 벽돌 배치를 텍스트로 정의합니다.\n'1': HP 1 벽돌\n'2': HP 2 벽돌\n'3': HP 3 벽돌\n' ': 빈 공간")]
    public string[] layout;
}
