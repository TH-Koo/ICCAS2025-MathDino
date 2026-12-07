using System;
using System.Collections.Generic;

// Boss 게임 전체 결과 데이터
[System.Serializable]
public class BossGameResultData
{
    public string user_id;     // 사용자 ID
    public string language;    // 사용자 언어 설정 (ko_KR 등)
    public int play_time_ms;   // 전체 플레이 시간 (ms)
    public DateTime timestamp; // 게임 종료 시각 (추가됨)

    public List<BossGameResult> results = new List<BossGameResult>(); // 개별 퀴즈 결과 리스트
}

// Boss 게임 개별 퀴즈 결과
[System.Serializable]
public class BossGameResult
{
    public string quiz_id;         // 퀴즈 ID
    public int selected_index;     // 선택한 인덱스 (1 또는 2)
    public bool correct;           // 정답 여부
    public float response_time;    // 응답 시간 (초)
}
