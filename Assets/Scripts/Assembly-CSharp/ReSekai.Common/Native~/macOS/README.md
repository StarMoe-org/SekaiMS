# macOS build tools (ReSekai's own)

Two things the macOS build needs that the other platforms get elsewhere, both run by `ReSekaiMacBuild`:
the game shaders converted for Metal (`glsl2hlsl.py`, [Shaders](#shaders-glsl2hlslpy)) and the sound library
(`cri_ware_unity`, everything else in this file).

## cri_ware_unity

CRI ships no macOS library that plays the game's sound: ADX LE (the only macOS build there is) turns the game's HCA data into
noise. So on macOS the players load this library instead. It exports every name the game's CRI scripts import from
`cri_ware_unity` and does the CRI Atom calls the players make itself:

- **ACB/AWB** cue sheets read directly (`rs_utf.c`, `rs_acb.c`; table layout as documented by vgmstream).
- **HCA** decoded with vgmstream's clHCA (`third_party/vgmstream`, ISC licence, see `COPYING`; commit in `COMMIT`).
- **Mixer** (`rs_audio.c`): players, playbacks, start offset, pause/resume, Prepare, stop, fader cross-fades, loops
  (`LimitLoopCount`), volume, output analyzers (PCM capture for the recorder, RMS for lip sync, spectrum for the UI),
  `MasterOut` bus volume, the whole-mix pause, and the time stretch voice pool (0.5×/0.75×/2× with the pitch kept).
- **Output**: CoreAudio at 48 kHz; with `RESEKAI_CRI_SILENT=1` no audio device at all, the mixer runs on a timer instead
  (tests, recording without sound).
- Every other imported name is a stub that returns 0 and logs its name once.

No CRI code is used and nothing from CRI's SDK is needed to build or run it. The CueInfo default values were taken from
what CRI's plugin reports for a cue (measured).

### Build

`build.sh <output>`; `ReSekaiMacBuild` runs it after every macOS build and puts the result into
`<app>/Contents/PlugIns/cri_ware_unity.bundle`. Needs the Xcode command line tools (clang, python3).
`gen_native.py` writes the exported entry points from `imports.tsv` and the `RS_API rs_…` functions in `rs_audio.c`.
When the game's CRI scripts change, compare the built assemblies' imports with `imports.tsv`: `check_imports.py`
(usage in the file) lists new and dropped names.

### Environment

| variable | effect |
| --- | --- |
| `RESEKAI_CRI_SILENT=1` | no audio device; the mixer runs in real time on a timer |
| `RESEKAI_CRI_DEVICE_MUTE=1` | the audio device drives the mixer but receives silence (device path tested without sound) |
| `RESEKAI_CRI_SHIM_LOG=<file>` | log file (default stderr): cue sheets, starts and stops, stubs reached, output latency, slow device callbacks |
| `RESEKAI_CRI_TRACE=<file>` | every entry point counts its calls (order of first call, count, native or stub) |
| `RESEKAI_CRI_DUMP=<file>` | writes the mix as float32 stereo at 48 kHz (for checking against a reference decode) |

### Behaviour and limits

- The audio-synced time (the one the players' clock reads) is the mixed position. The output device's latency is only
  logged: on Bluetooth outputs (100-250 ms) the sound is heard that much after the picture. Taking it off the clock would
  push the players' song restart (at 0.25 s off) and shift recordings by the same amount.
- Times and states follow what CRI's own plugin reports (measured with it): times include the start offset; a started
  playback is Prep until the mixer takes it; Removed playbacks report −1; a player whose playback ended by itself is
  PlayEnd and keeps its last time; `SetStartTime` only affects the next start; parameters are taken at `Start`
  (`Update`/`UpdateAll` re-apply the volume).
- Starting in the middle decodes from one block before the start. HCA's noise filling then uses a different random
  sequence than a decode from the very beginning: the noise-filled bands differ, the rest is identical.
- The time stretch joins sequences where they match best (the method of SoundTouch's TDStretch, written here). The heard
  position stays within about ±10 ms of the reported time on average, ±30 ms within a sequence.
- Not done: ACF buses other than `MasterOut`, categories, AISAC, 3D positioning, cue/track volumes from the ACB, HCA-MX,
  ADX and other encodings, ciphered HCA. The handles for 3D objects exist but do nothing.

## Shaders (`glsl2hlsl.py`)

The project's game shaders exist only as GLSL (HLSLcc's GLES3 output, the files that start with 「从 GLES3 程序重建」);
Metal cannot use them. Before a macOS build `ReSekaiMacBuild` converts every `.shader` under `Assets` that has a
`GLSLPROGRAM` block to HLSL in place, Unity compiles that for Metal itself, and the originals are put back when the
build ends. Nothing is taken from another build of the game.

- The originals wait in `Library/ReSekaiGlslShaders` while a build runs. A build that was killed leaves the shaders
  converted; the next build of any platform through these build scripts puts them back first. Opening the editor or
  building from its menu does not: restore them with git in that case.
- Only `GLSLPROGRAM … ENDGLSL` changes; the ShaderLab around it stays byte-identical.
- No rule names a shader. A construct the converter does not know stops the build with the file and the line, so a
  shader that changed upstream is either converted correctly or reported, never silently wrong.
  `python3 glsl2hlsl.py --check <files>` does the same without writing anything.

What the conversion has to know beyond syntax (GL and Metal disagree on these, and HLSLcc resolved them for GL):

- A vertex stage that uses no matrix writes clip space by hand (full-screen passes). Its depth goes from GL's −w…w to
  Metal's reversed 0…w, and with `Cull Off` the y axis is turned over, which keeps texture coordinates and picture
  in step the way Unity's own Metal shaders do. Stages that use matrices get the right clip space from Unity's matrices.
- `_BlitTexture` in such a pass (the source of a blit, URP's name) is read through an inline linear clamp sampler, as
  URP's own shaders do. The GLSL carries no sampler states; with the texture's own state the game's post-processing
  wrapped at the picture's borders and fringed along edges (blur and aberration taps).
- `gl_FragCoord.w` is 1/w.

Limits:

- Inline sampler states (`sampler_LinearClamp`, `sampler_PointClamp`, …) are not in the GLSL. Apart from the rule
  above every texture is sampled with its own state, as in the Windows and Android builds; where the game asked for
  another filter, or for the blit source's own state (its plain copy shader does), the result differs slightly.
- Everything is computed in `float`; the game's iOS build uses `half` for `mediump`. Screenshots of the same frame differ
  from the iOS shaders' by about one level of 255 on average, with no visible structure; precision is the likely
  cause, it was not separated from the sampler difference above.
- Seven shaders in the project have an empty `SubShader` and print 「Parse error … unexpected '}'」 in every build
  log; they are not GLSL and are not touched.

After the game or the upstream project updates: run `--check` on the shaders, `check_imports.py` on the built
assemblies, build, and play a new MV. Shaders that arrive in the game's own asset bundles are the iOS ones and need
no conversion.
