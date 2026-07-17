/// <summary>스킬 활성화 배열과 상점 가격 배열의 인덱스로 사용하는 스킬 목록입니다.</summary>
[System.Serializable]
public enum Skill
{
    DokkebiJump = 0, // 공중 추가 점프
    Dash,            // 빠른 전진
    HeadButt,        // 약한 벽을 파괴하는 돌진 공격
    DokkebiFire,     // 공격력 1.2배 증가
    Amulet            // 적 처치 시 확률적으로 체력 회복
}
