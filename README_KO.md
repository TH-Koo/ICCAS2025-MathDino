# 🦖 Math Dino

[English](README.md) · [Deutsch](README_DE.md)

**Math Dino**는 발달성 난산증을 겪는 6~12세 아동의 수 개념 연습을 돕기 위해 설계한 러닝 액션 게임 프로토타입입니다. 플레이어는 10살 주인공 강 산이 되어 수학 퀴즈를 풀며 공룡 연구소를 탈출합니다.

## 데모 영상과 게임 화면

[▶ YouTube에서 Math Dino 플레이 영상 보기](https://www.youtube.com/watch?v=sjU8qrGcGCc)

<table>
  <tr>
    <td align="center">
      <a href="docs/screenshots/main-menu.png"><img src="docs/screenshots/main-menu.png" width="185" alt="Math Dino 제목과 플레이 및 종료 버튼이 있는 시작 화면"></a><br>
      <strong>메인 메뉴</strong>
    </td>
    <td align="center">
      <a href="docs/screenshots/running-quiz.png"><img src="docs/screenshots/running-quiz.png" width="158" alt="개수 세기 문제를 풀기 위해 정답 레인으로 달리는 주인공"></a><br>
      <strong>러닝 퀴즈</strong>
    </td>
  </tr>
  <tr>
    <td align="center">
      <a href="docs/screenshots/boss-battle.png"><img src="docs/screenshots/boss-battle.png" width="189" alt="수 단어 문제와 두 개의 답 버튼 사이에 서 있는 공룡"></a><br>
      <strong>공룡 보스전</strong>
    </td>
    <td align="center">
      <a href="docs/screenshots/results-screen.png"><img src="docs/screenshots/results-screen.png" width="166" alt="피드백, 점수, 문제 유형별 정답률을 보여주는 결과 화면"></a><br>
      <strong>결과와 피드백</strong>
    </td>
  </tr>
</table>

## 게임 방식

- 연구소를 달리며 정답이 있는 레인으로 이동합니다. 정답을 고르면 제한 시간이 10초 늘어나고, 오답을 고르면 5초 줄어듭니다.
- 숫자와 수 단어 알아보기, 수량 비교, 기초 연산을 연습합니다.
- 공룡 보스전에서도 수학 문제를 풀고, 결과 화면과 오답 노트에서 플레이 기록을 돌아볼 수 있습니다.

## 이야기

공룡 박물관 견학 중 길을 잃은 강 산은 수상한 엘리베이터를 타고 비밀 연구소에 들어갑니다. 폭발로 공룡들이 풀려나자, 강 산은 제인 선생님과 함께 수학 문제를 풀며 탈출구를 찾습니다.

## 개발 환경

| 항목 | 내용 |
| --- | --- |
| 엔진 | Unity `6000.1.9f1` |
| 개발 언어 | C# |
| 지원 언어 | 한국어, 영어(미국·영국), 독일어 |
| 게임 씬 | `MainMenu`, `GameScene`, `AnalysisScene`, `BossGame` |

최신 프로토타입에서는 Firebase Authentication과 Cloud Firestore로 로그인, 퀴즈 조회, 결과 저장을 지원합니다. 피드백 생성에는 Gemini를 연동했습니다.

이 저장소에는 Unity 씬, C# 스크립트, 패키지 설정이 포함돼 있습니다. 플레이하려면 Firebase SDK와 개발용 Firebase를 설정하고 [실행 안내](docs/setup.md)에 나열한 외부 에셋을 로컬에 복원하세요. 자동 피드백은 HTTPS 서버를 연결하면 켤 수 있습니다.

## 개발자

구태환, 소프트웨어학부 인공지능 전공 학부생.
