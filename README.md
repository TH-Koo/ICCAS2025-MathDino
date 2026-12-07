# 🦖 Math Dino

[한국어](README_KO.md) · [Deutsch](README_DE.md)

**Math Dino** is a running-action game prototype designed to give children aged 6 to 12 with developmental dyscalculia practice with numbers. Players control San Kang, a curious 10-year-old who solves math quizzes to escape a dinosaur research facility.

## Demo and screenshots

[▶ Watch the Math Dino gameplay demo on YouTube](https://www.youtube.com/watch?v=sjU8qrGcGCc)

<table>
  <tr>
    <td align="center">
      <a href="docs/screenshots/main-menu.png"><img src="docs/screenshots/main-menu.png" width="185" alt="Math Dino title screen with Play and Exit buttons"></a><br>
      <strong>Main menu</strong>
    </td>
    <td align="center">
      <a href="docs/screenshots/running-quiz.png"><img src="docs/screenshots/running-quiz.png" width="158" alt="The player runs toward the answer lanes for a counting question"></a><br>
      <strong>Running quiz</strong>
    </td>
  </tr>
  <tr>
    <td align="center">
      <a href="docs/screenshots/boss-battle.png"><img src="docs/screenshots/boss-battle.png" width="189" alt="A dinosaur stands beneath a number-word question with two answer buttons"></a><br>
      <strong>Dinosaur boss battle</strong>
    </td>
    <td align="center">
      <a href="docs/screenshots/results-screen.png"><img src="docs/screenshots/results-screen.png" width="166" alt="The results screen shows feedback, a score, and accuracy by question type"></a><br>
      <strong>Results and feedback</strong>
    </td>
  </tr>
</table>

## Gameplay

- Run through the facility and steer into the lane with the correct answer. A correct answer adds 10 seconds to the timer, and a wrong answer costs 5 seconds.
- Practice recognizing numbers and number words, comparing quantities, and doing basic arithmetic.
- Answer math questions in the dinosaur boss battle, then review your results and revisit wrong answers in the mistake notebook.

## Story

San Kang gets lost during a school trip to a dinosaur museum. A mysterious elevator takes him to a secret research facility, where an explosion sets the dinosaurs free. San and his teacher, Ms. Jane, solve math puzzles as they look for a way out.

## Development

| Item | Details |
| --- | --- |
| Engine | Unity `6000.1.9f1` |
| Language | C# |
| Localization | Korean, English (US and UK), and German |
| Game scenes | `MainMenu`, `GameScene`, `AnalysisScene`, and `BossGame` |

The current prototype uses Firebase Authentication and Cloud Firestore for sign-in, quizzes, and saved results. It also integrates Gemini to generate feedback.

This repository contains the Unity project, including its scenes, C# scripts, and package settings. To run the project, install the Firebase SDK, set up a development Firebase project, and restore the external assets listed in the [setup guide (Korean)](docs/setup.md). Automatic feedback requires an HTTPS endpoint.

## Developer

Taehwan Koo, undergraduate student majoring in AI in the School of Computer Science.
