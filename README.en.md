<div align="center">

<img src="docs/brand/app-icon.svg" width="112" height="112" alt="vivi app icon">

# vivi

[한국어](README.md) · **English**

**An installable web app for violin practice**

Learn where the notes are on the fingerboard, drill note reading and fingering, and use a tuner, long-tone check, metronome and ear training, all in one place.<br>
Install it on a phone or tablet in the practice room and use it without a network connection.

[![Build & Deploy](https://github.com/chanos-dev/vivi/actions/workflows/deploy.yml/badge.svg)](https://github.com/chanos-dev/vivi/actions/workflows/deploy.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-512BD4)
![PWA](https://img.shields.io/badge/PWA-installable-2563EB)

[**Open the app**](https://chanos-dev.github.io/vivi/)

<br>

<img src="docs/screenshots/home.png" width="180" alt="Home">
<img src="docs/screenshots/fingerboard.png" width="180" alt="Fingerboard Map">
<img src="docs/screenshots/note-reading-quiz.png" width="180" alt="Note Reading Quiz">
<img src="docs/screenshots/tuner.png" width="180" alt="Tuner">
<img src="docs/screenshots/long-tone.png" width="180" alt="Long Tones">
<img src="docs/screenshots/metronome.png" width="180" alt="Metronome">
<img src="docs/screenshots/ear-training.png" width="180" alt="Ear Training">

<sub>The screenshots show the Korean interface. The app follows your device language and also has an English interface.</sub>

</div>

## What is vivi?

A developer with no music background took up the violin as a hobby and built this app for their own practice.
It is not a tool for professional players. It is for beginners, to learn the confusing parts one at a time.

A violin fingerboard has no markings, so you have to learn which spot is which note by hand and by ear.
vivi helps with that: see the spots, memorize them with quizzes, hear a note and name it, and check your real sound with the tuner.

## Features

### Fingerboard Map

Shows the finger spots on the fingerboard for 1st through 7th position.

- Tap a spot to see its note name, string, position, finger number and frequency, and to hear the note.
- Pick a key signature to fill in only the notes that belong to that key.
- Spots that go by two names (F♯ and G♭) show both.

### Note Reading Quiz

Name the note drawn on the staff. This trains you to recognize a note the moment you see it.

### Fingering Quiz

Look at a note on the staff and pick the string, position and finger that play it. If a note can be fingered more than one way, any of them is correct.

Both quizzes can be adjusted like this (Long Tones and Ear Training use the same range and modes):

- **Range:** strings, position range, and whether to include accidentals (♯ · ♭)
- **Mode:** a round of 10 questions, or endless mode that continues until you stop
- **Results:** correct answers, streak, and stars (at 50 · 70 · 90% accuracy)

### Tuner

Shows which note the microphone hears and how sharp or flat it is.

- A meter shows the note name and the offset in cents, with a message such as "In tune" or "12 cents flat".
- A graph of the last 5 seconds shows whether your pitch is steady.
- You can play reference tones for the G, D, A and E strings.
- The in-tune range can be set to ±10, ±5 or ±2 cents.
- If the browser is set to always allow the microphone, the tuner starts as soon as you open it, without pressing start.

### Long Tones

Finger the note shown on the staff and bow it. Hold it in tune and steady for 3 seconds to pass and move on to the next note.

- The same note can be played in several places, so the app also tells you which string and position to use.
- If the pitch leaves the in-tune range, the count restarts from 0.
- If you play a different note, it shows the note it hears and which way to correct ("A half step too high").
- If you are stuck, you can show the fingering or skip the note.
- After a round you see how many notes you passed, how long they took, and which took longest.

### Metronome

Set a tempo and time signature, and the beat is shown with sound and with cells on the screen.

- Tempo ranges from 40 to 208 BPM. Tap the number to type a value, or use tap tempo.
- Time signatures: 1/4, 2/4, 3/4, 4/4 and 6/8. The first beat can be accented with a higher sound.
- It keeps playing when you move to another screen, so you can use it with the quizzes or Long Tones.

### Ear Training

Hear the sound of a fingered note and name it. For example, you hear the note played with the 1st finger in 3rd position on the A string, and you pick D.

- As in the quizzes, you choose strings and a position range. Only notes in that range appear as questions and answer buttons.
- You can replay the note as many times as you like and compare it with that string's open-string sound (the reference tone).
- After you answer, the note is shown on the staff with its fingering (string · position · finger). If you were wrong, you can listen to the correct note and your choice in turn.

### Settings

- **Reference pitch:** change the frequency of A4. Setting it to 442 Hz, for example, to match an ensemble or accompaniment applies to the tuner, Long Tones, and the sounds of the Fingerboard Map and Ear Training.
- **In-tune range:** how close counts as in tune for the tuner and Long Tones (±10, ±5 or ±2 cents).
- **Language:** Korean and English. The app follows the device language at first, and you can choose one in Settings.

## License notices

All third-party works included in the app are under the SIL Open Font License 1.1.

- **Interface typeface, Vivi Sans:** a subset of [Pretendard](https://github.com/orioncactus/pretendard) (© Kil Hyung-jin) containing only the characters the app needs. It was renamed so that it does not use the original's reserved font name. Full license: [`docs/licenses/Pretendard-OFL.txt`](docs/licenses/Pretendard-OFL.txt)
- **Staff symbols (treble clef, notes, accidentals):** glyph outlines from [Bravura](https://github.com/steinbergmedia/bravura) (© Steinberg Media Technologies GmbH), converted to SVG paths. Full license: [`docs/licenses/Bravura-OFL.txt`](docs/licenses/Bravura-OFL.txt)
