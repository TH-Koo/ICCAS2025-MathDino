# 🦖 Math Dino

[English](README.md) · [한국어](README_KO.md)

**Math Dino** ist der Prototyp eines Laufspiels, in dem Kinder zwischen 6 und 12 Jahren mit Dyskalkulie ihr Zahlenverständnis üben können. Die Spieler steuern den zehnjährigen San Kang und lösen Matheaufgaben, um aus einem Dinosaurierlabor zu entkommen.

## Demo und Screenshots

[▶ Math-Dino-Spieldemo auf YouTube ansehen](https://www.youtube.com/watch?v=sjU8qrGcGCc)

<table>
  <tr>
    <td align="center">
      <a href="docs/screenshots/main-menu.png"><img src="docs/screenshots/main-menu.png" width="185" alt="Startbildschirm von Math Dino mit Schaltflächen zum Spielen und Beenden"></a><br>
      <strong>Hauptmenü</strong>
    </td>
    <td align="center">
      <a href="docs/screenshots/running-quiz.png"><img src="docs/screenshots/running-quiz.png" width="158" alt="Die Spielfigur läuft bei einer Zählaufgabe auf die Antwortspuren zu"></a><br>
      <strong>Quiz im Laufspiel</strong>
    </td>
  </tr>
  <tr>
    <td align="center">
      <a href="docs/screenshots/boss-battle.png"><img src="docs/screenshots/boss-battle.png" width="189" alt="Ein Dinosaurier steht unter einer Frage zu Zahlwörtern mit zwei Antwortmöglichkeiten"></a><br>
      <strong>Dinosaurierkampf</strong>
    </td>
    <td align="center">
      <a href="docs/screenshots/results-screen.png"><img src="docs/screenshots/results-screen.png" width="166" alt="Die Ergebnisanzeige zeigt Rückmeldung, Punktzahl und richtige Antworten nach Fragetyp"></a><br>
      <strong>Ergebnisse und Rückmeldung</strong>
    </td>
  </tr>
</table>

## Spielablauf

- Laufe durch das Labor und wechsle auf die Spur mit der richtigen Antwort. Eine richtige Antwort bringt 10 Sekunden zusätzliche Zeit, eine falsche kostet 5 Sekunden.
- Übe, Zahlen und Zahlwörter zu erkennen, Mengen zu vergleichen und einfache Rechenaufgaben zu lösen.
- Löse Matheaufgaben im Kampf gegen den Dinosaurier. Nach dem Spiel kannst du deine Ergebnisse ansehen und im Fehlerheft falsche Antworten nachschlagen.

## Geschichte

Bei einem Schulausflug verirrt sich San in einem Dinosauriermuseum. Ein rätselhafter Aufzug bringt ihn in ein geheimes Forschungslabor, in dem eine Explosion die Dinosaurier befreit. Auf der Suche nach einem Ausweg löst San gemeinsam mit seiner Lehrerin, Frau Jane, Matheaufgaben.

## Entwicklung

| Punkt | Details |
| --- | --- |
| Engine | Unity `6000.1.9f1` |
| Programmiersprache | C# |
| Spielsprachen | Koreanisch, Englisch (USA und Vereinigtes Königreich) und Deutsch |
| Spielszenen | `MainMenu`, `GameScene`, `AnalysisScene` und `BossGame` |

Der aktuelle Prototyp verwendet Firebase Authentication und Cloud Firestore für die Anmeldung, das Laden von Quizfragen und das Speichern von Ergebnissen. Für Rückmeldungen bindet er Gemini ein.

Dieses Repository enthält das Unity-Projekt mit Szenen, C#-Skripten und Paketeinstellungen. Zum Spielen werden das Firebase SDK, ein Firebase-Entwicklungsprojekt und die externen Assets aus der [Einrichtungsanleitung (Koreanisch)](docs/setup.md) benötigt. Automatische Rückmeldungen lassen sich über einen HTTPS-Endpunkt aktivieren.

## Entwickler

Taehwan Koo, Bachelorstudent im Bereich Künstliche Intelligenz an der Fakultät für Informatik.
