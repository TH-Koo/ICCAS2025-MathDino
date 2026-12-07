# Math Dino 업로드 및 로컬 실행

ZIP을 새 폴더에 푼 뒤 `Assets/`, `Packages/`, `ProjectSettings/`, `docs/`, `.gitignore`, README 3개를 함께 복사합니다. 복사 위치는 기존 저장소의 `README.md`가 있는 루트입니다.

## GitHub에 올리기

Windows에서는 `C:\git`처럼 경로가 짧은 폴더에서 작업하면 Unity 에셋의 긴 파일 경로로 인한 오류를 줄일 수 있습니다.

```powershell
git clone https://github.com/TH-Koo/ICCAS2025-Diary.git
cd ICCAS2025-Diary
git config core.longpaths true
git switch -c unity-project-import

# 여기에 압축을 푼 파일과 폴더를 복사합니다.
git add -- .gitignore Assets Packages ProjectSettings docs README.md README_KO.md README_DE.md
git diff --cached --stat
git commit -m "Import Math Dino Unity project and demo"
git push -u origin unity-project-import
```

GitHub에서 `unity-project-import`를 `main`으로 보내는 pull request를 열 수 있습니다.

## Unity에서 실행하기

1. Unity Hub에서 **6000.1.9f1**로 프로젝트 폴더를 엽니다.
2. 원본 프로젝트의 Firebase Unity SDK 버전은 **13.0.0**입니다. 동일 릴리스의 `FirebaseAuth.unitypackage`와 `FirebaseFirestore.unitypackage`를 **Assets → Import Package → Custom Package**에서 설치합니다. 자체 개발용 Firebase 프로젝트에서 앱을 등록하고, 플랫폼에 맞는 `google-services.json` 또는 `GoogleService-Info.plist`를 로컬 `Assets/`에 추가합니다. Android는 Unity의 Player Settings에 등록한 패키지 이름을 Firebase 앱 등록에도 사용합니다. [Firebase SDK 릴리스](https://github.com/firebase/firebase-unity-sdk/releases/tag/v13.0.0) · [Unity용 Firebase 설정](https://firebase.google.com/docs/unity/setup)
3. 개발용 Firebase에서 이메일/비밀번호 인증과 Cloud Firestore를 설정합니다. 러닝 퀴즈와 보스전은 `quizzes` 컬렉션을 조회하므로, 해당 컬렉션에 테스트 문제를 넣어야 합니다. 문서에서 읽는 필드는 `quiz_id`, 언어별 `question_ko_KR`·`question_en_US`·`question_en_UK`·`question_de_DE`, 그리고 `option1`, `option2`, `answer`, `correctIndex`, `category`, `level`입니다. 세부 값은 `Assets/Scripts/FirestoreQuizLoader.cs`와 `Assets/Scripts/BossGameFirestoreQuizLoader.cs`에서 확인할 수 있습니다.
4. 데모와 같은 외형 및 소리를 재현하려면 아래 목록에서 사용 권한이 있는 에셋을 로컬에 복원합니다. 원래 경로와 `.meta` 파일을 함께 복원하면 기존 씬의 참조를 유지할 수 있습니다. 에셋 설정 후 `Assets/Scenes/MainMenu.unity`에서 시작합니다.

### 로컬에서 복원하는 에셋

| 유형 | 경로 |
| --- | --- |
| 배경과 UI 패키지 | `Assets/SciFi Warehouse Kit/`, `Assets/Cosmic_Retro_Computer_1_FREE/`, `Assets/Supercyan Character Pack Free Sample/`, `Assets/UI Icons/`, `Assets/_Barking_Dog/` |
| 애니메이션 모델과 텍스처 | `Assets/` 바로 아래의 `dino_roar*.fbx`, `dino_roar_fin.fbm/`, `Pain Gesture.fbx`, `Pain Gesture*.fbm/`, `player_run_inplace.fbx`, `player_sad.fbx`, `Running*.fbx`, `Sad Idle.fbx`, `Silly Dancing.fbx` |
| 음원과 효과음 | `Assets/Audio/` |
| 대용량 글꼴 아틀라스 | `Assets/font/New_Paperlogy-7Bold SDF.asset` |

포함된 Paperlogy 글꼴의 라이선스는 [Paperlogy-OFL.txt](Paperlogy-OFL.txt)에 있습니다.

### 선택 사항인 자동 피드백

공개용 프로젝트에서 자동 피드백 주소는 비어 있습니다. 기능을 켜려면 `GeminiRequester` 컴포넌트의 **Feedback Endpoint**에 직접 운영하는 HTTPS 서버 주소를 설정합니다. 서버는 `POST` 요청으로 `{"prompt":"..."}`를 받고 `{"text":"..."}`를 반환합니다. Gemini 키는 서버에만 설정합니다.
