# Text-to-Speech in ComfyUI: Which Nodes and Models Exist, and Which Fit a 16 GB Card

*Research date: 2026-12-19. Question: which text-to-speech (TTS) custom nodes and models exist for ComfyUI today, and which of them run comfortably on a single GPU with 16 GB VRAM? Constraints: one ComfyUI machine on the local network with a 16 GB card, which already serves an image model (Flux Klein distilled, text-to-image and image edit) and a small text model (Qwen3 VL) through workflows exported in the API format and called over HTTP from .NET. The candidate use is a voice for each generated person of a fantasy game: many distinct voices (sex, age from child to very old, some non-human races), short English lines of one to three sentences, made on demand and stored. What counts: quality, how a voice is chosen or designed, emotion and style control, speed for a short line, VRAM, headless use through the API, the licence of weights and code for a released game, and maintenance. §1 is the summary. §2 is the comparison table. §3 has a section per serious candidate. §4 says how audio comes out of ComfyUI through the API. §5 lists what could not be verified and the open questions. §6 lists the sources.*

**How to read the citations**

- Each claim cites the source that owns it by a key in square brackets. The key is a link, and §6 lists every key with what was read.
- Web pages were read through a fetch tool that summarises a page and relays short quotes. Numbers and licence names were relayed by that tool; check a figure against its page before relying on it. Three kinds of source were read raw and are exact: the ComfyUI source files, the Hugging Face model metadata (licence tag, parameter count, dates) and the GitHub repository metadata (stars, last push, licence), all as of 2026-12-19.
- **(secondary)** means the claim rests on the documentation of a node pack, not on the model's own card or repository. **[not verified]** means no primary source states it.
- "Stars" and "last push" are rough signals of use and upkeep, nothing more.
- A licence reading here is not legal advice. "NC" means the weights are licensed for non-commercial use only; shipping audio made with them in a sold game is commercial use on any plain reading.
- The recommendation in §1, the verdict column of §2 and everything about how this would fit the repo are my own engineering judgement and not sourced claims.

---

## 1. Summary

**The field in one paragraph.** ComfyUI core has no local TTS model: its audio nodes load, edit and save audio, and its speech nodes are paid partner API nodes (Fish Audio, ElevenLabs, HeyGen) that need a ComfyUI account and are billed per use [CU-AUDIO] [CU-FISH]. Local TTS comes from custom nodes. One pack dominates by scope and upkeep: **TTS Audio Suite** (24 engines, MIT code, pushed on the research date) [SUITE] [GH-META]. Beside it there are single-model packs for nearly every model. The models that matter changed a lot in 2026: Qwen3-TTS (January), MOSS-TTS (February), Fish Audio S2 Pro, OmniVoice and VoxCPM2 (March and April), ZONOS3-Mini (November) and Higgs Audio v3 (2026, month not found) [HF-META] are all newer than most lists of "ComfyUI TTS" found by search.

**Recommendation for this use on 16 GB**

1. **TTS Audio Suite with VoxCPM2 as the engine** (first choice). VoxCPM2 is Apache-2.0 and its card says "free for commercial use"; it states about 8 GB VRAM and a real-time factor of about 0.30 on an RTX 4090; it makes a voice from a text description with no reference clip ("Voice Design"), clones from a clip, and takes a style instruction on top of a cloned voice; output is 48 kHz [VOX]. The suite adds what the use needs around it: a **Voice Designer** node that turns a description into a reusable voice, a **Save Character Voice** node that stores it as a clip with its transcript, per-line instructions, and a node that releases the TTS models, which its README documents as a body for `POST /prompt` [SUITE]. So a person gets a voice once (designed from sex, age and race in words, saved under the identity of the person) and every later line is cloned from that saved voice, which is what keeps a voice the same across lines.
2. **Qwen3-TTS 1.7B (VoiceDesign + Base) as the alternative engine**, in the same suite or in the dedicated pack `flybirdxx/ComfyUI-Qwen-TTS`. Apache-2.0, ten languages including English, a VoiceDesign model that makes a voice from a description and a Base model that clones from about 3 seconds [QWEN] [HF-META]. It is smaller than VoxCPM2 (1.9 B parameters per model, [HF-META]) but the official sources give no VRAM figure; unofficial figures put the 1.7B model at 4 to 8 GB in bf16 [QWEN-VRAM] (secondary). Design and clone are two models of about 1.9 B each, so designing a voice and then speaking with it loads both in turn.
3. **Kokoro-82M as the cheap fallback.** Apache-2.0 weights, 82 million parameters, 54 preset voices of which 28 are English (20 American, 8 British), no cloning, voices can be blended by weight in the node [KOKORO] [KOKORO-V] [N-KOKORO]. It is small enough to stay loaded beside anything, but it cannot design a child, a very old or a non-human voice; it would only give each person one of 28 voices or a blend of two.

**Worth a test, not yet a recommendation:** ZONOS3-Mini (Zyphra, November 2026): Apache-2.0 weights, 800 M parameters with about 100 M active per token, 27 shipped voices, cloning from a clip of up to 60 s, 44.1 kHz [ZONOS3]. It is five weeks old, its only ComfyUI homes are the suite and a 6-star pack [GH-META], and the suite lists a download of about 10.3 GB for it [SUITE-ENG] (secondary).

**Ruled out, and why**

- **By the licence of the weights (non-commercial):** F5-TTS and E2-TTS (CC-BY-NC, because of the Emilia training data) [F5]; XTTS v2 (Coqui Public Model License; the card names the licence and does not spell out its terms, and that it bars commercial use is **[not verified]** against the licence text) [XTTS] [HF-META]; Fish Speech / OpenAudio S1-mini (CC-BY-NC-SA) and Fish Audio S2 Pro (Fish Audio Research License, commercial use needs a separate licence) [HF-META] [FISH-S2]; Spark-TTS weights (CC-BY-NC-SA) [HF-META]; **OmniVoice** weights (CC-BY-NC, although the code is Apache-2.0 and the suite's table says Apache-2.0) [OMNI-HF]; Higgs Audio v3 (research and non-commercial licence) [HIGGS3]; Echo-TTS (CC-BY-NC-SA) [SUITE-ENG] (secondary).
- **By conditions on the licence:** Higgs Audio v2 (own community licence, an expanded licence is required above 100,000 annual active users) [HIGGS2-LIC]; IndexTTS-2 / 2.5 (bilibili Model Use License: commercial use is allowed below very high thresholds, with duties to keep notices and under PRC law) [INDEX-LIC]; VibeVoice (MIT, but its card limits it to research and says it embeds an audible disclaimer and a watermark) [VIBE]; StyleTTS 2 (pre-trained models oblige the user to tell listeners the speech is synthetic) [STYLE].
- **By fit:** Chatterbox (MIT, good cloning with an exaggeration control, but its repository says it was retired in August 2026 and is no longer maintained, and every output carries a watermark) [CHATTER]; Orpheus (eight fixed English voices, a 3.8 B model, nodes last pushed in 2025) [ORPHEUS] [HF-META] [GH-META]; Dia (dialogue model, a different voice on every run unless prompted or seeded) [DIA]; Sesame CSM (a base model with a random speaker without context, gated behind Llama 3.2) [CSM]; MegaTTS 3 (the encoder that would clone a new voice was not released) [MEGA]; Bark (2023, about 12 GB for the full models, no cloning, 13 seconds a clip) [BARK]; Parler-TTS (voice by description, but from 2024, and a described voice is not held across generations except for 34 named speakers) [PARLER]; Piper (its current engine repository is GPL-3.0, and its ComfyUI node was last pushed in May 2024) [PIPER] [GH-META]; CosyVoice 3 (Apache-2.0 and usable, but no voice design: it needs a reference clip per voice) [COSY]; MOSS-TTS (Apache-2.0 with a voice designer, but the suite lists an 8.5 GB tokenizer beside a 6 to 18 GB model) [MOSS] [SUITE-ENG].

**The three things to know before building**

1. A TTS model loaded by a custom node sits in VRAM beside the image model unless it is released. Every serious pack has a switch or a node for that (§3, §4.4); whether one of these models can stay loaded beside Flux Klein on 16 GB depends on which Klein and was not measured.
2. No model card verifies how well a described voice comes out as a child, as very old or as non-human. That needs a listening test (§5).
3. Audio comes out of the API exactly as pictures do, under the key `audio` instead of `images` (§4).

---

## 2. Comparison of all candidates

VRAM is the figure a primary source states; where none does, the cell says so and gives the parameter count or the download size. "Suite" is TTS Audio Suite. Stars and last push are from GitHub on 2026-12-19 [GH-META]. The licence of the weights is from the Hugging Face licence tag or the model card [HF-META].

| Model | ComfyUI node (stars, last push) | Size | VRAM | Licence: weights / node code | How the voice is set | Languages | Verdict for this use on 16 GB |
|---|---|---|---|---|---|---|---|
| **VoxCPM2** (OpenBMB) | Suite; `wildminder/ComfyUI-VoxCPM` (523, 2026-10-14) | 2.3 B params | ~8 GB stated [VOX] | Apache-2.0 / MIT (Suite), Apache-2.0 (wildminder) | Description, clone, clone + instruction | 30 | **First choice** |
| **Qwen3-TTS** 0.6B / 1.7B (Alibaba) | Suite; `flybirdxx/ComfyUI-Qwen-TTS` (2011, 2026-12-09) | 0.9 B / 1.9 B params | Not stated officially; 4-8 GB for 1.7B (secondary) [QWEN-VRAM] | Apache-2.0 / MIT (Suite); flybirdxx: Apache-2.0 per README, no licence file detected | 9 presets, description (1.7B VoiceDesign), clone from ~3 s (Base) | 10 | **Second choice** |
| **Kokoro-82M** | `stavsap/comfyui-kokoro` (68, 2026-02-23); `benjiyaya/ComfyUI-KokoroTTS` (71, 2025-03-18) | 82 M params | Not stated; tiny | Apache-2.0 / Apache-2.0 (stavsap) | 54 presets (28 English), blend of two | 8 | **Fallback**: fits anywhere, little variety |
| **ZONOS3-Mini** (Zyphra) | Suite; `claudianeodev/ComfyUI-ZONOS3` (6, 2026-11-17) | 800 M params, ~100 M active | Not stated; ~10.3 GB download (secondary) | Apache-2.0 / MIT (Suite) | 27 presets, clone (clip up to 60 s), rate, loudness | 43 | Test it: young, promising |
| Chatterbox (Resemble) incl. Turbo, Multilingual | Suite; `filliptm/ComfyUI_Fill-ChatterBox` (247, 2026-08-24); `wildminder/ComfyUI-Chatterbox` (108, 2026-10-31) | 350 M (Turbo), 500 M | Not stated | MIT / MIT (Suite) | Clone from a clip (~10 s), exaggeration slider, tags in Turbo | English; 23 (Multilingual) | Works and is free to use, but retired upstream and watermarked |
| CosyVoice 2 / 3 (Alibaba) | Suite; `filliptm/ComfyUI_FL-CosyVoice3` (154, 2026-08-23) | 0.5 B | Not stated; ~5.4 GB download (secondary) | Apache-2.0 / MIT (Suite) | Clone, instruct mode | 9 | Usable, no voice design |
| MOSS-TTS / MOSS-VoiceGenerator (OpenMOSS) | Suite; `Saganaki22/Moss_TTS-ComfyUI` (31, 2026-06-28) | 1.7 B to 8.5 B params | Not stated; 8.5 GB tokenizer + 6-18 GB model (secondary) | Apache-2.0 / MIT (Suite) | Description (VoiceGenerator), clone | Chinese and English (VoiceGenerator) | Heavy for 16 GB beside an image model |
| IndexTTS-2 / 2.5 (bilibili) | Suite; `chenpipi0807/ComfyUI-Index-TTS` (782, 2026-09-02) | ~4.7-5.5 GB download | Not stated officially; 9-12 GB (secondary) | bilibili Model Use License / MIT (Suite) | Clone; emotion by clip, by 8-value vector or by text | 5 | Best emotion control; bespoke licence |
| Higgs Audio v2 (Boson) | Suite | 5.8 B params | Not stated; ~9 GB (secondary) | Boson Higgs Audio 2 Community License / MIT | Clone, scene description | 4 | Licence threshold at 100k users |
| Higgs Audio v3 (Boson) | Suite | ~4-5 B params | Not stated; ~8-10 GB (secondary) | Research and non-commercial / MIT | Clone, inline emotion tags | 100+ | Out: NC |
| OmniVoice (k2-fsa) | Suite; `Saganaki22/ComfyUI-OmniVoice-TTS` (573, 2026-06-11) | 0.6 B params | 4-6 GB in fp16 (node README) | **CC-BY-NC** / Apache-2.0 | Attributes (sex, age incl. child and elderly, pitch, accent, whisper), clone | 600+ | Out: NC. Otherwise the best fit |
| F5-TTS / E2-TTS | Suite; `niknah/ComfyUI-F5-TTS` (279, 2026-11-16) | ~1.2 GB each (secondary) | Not stated | CC-BY-NC-4.0 / MIT | Clone (clip + transcript) | Chinese, English + community | Out: NC |
| XTTS v2 (Coqui) | `AIFSH/ComfyUI-XTTS` (72, 2024-06-24) | not stated | Not stated | Coqui Public Model License / MPL-2.0 | Clone from 6 s | 17 | Out: licence (NC, not verified against its text), node stale |
| Fish Speech / OpenAudio S1-mini, S2 Pro | Suite (S2 Pro); `Saganaki22/ComfyUI-FishAudioS2` (321, 2026-04-27) | S2 Pro 4.6 B params | Not stated officially; 8.9-15.2 GB by precision (secondary) | CC-BY-NC-SA (S1-mini), Fish Audio Research License (S2 Pro) | Clone, free-form inline tags | 80+ | Out: NC |
| Spark-TTS | `1038lab/ComfyUI-SparkTTS` (125, 2025-04-15) | 0.5 B | Not stated | CC-BY-NC-SA / GPL-3.0 | Sex, pitch, rate; clone | Chinese, English | Out: NC, node stale |
| VibeVoice (Microsoft) 1.5B, Large, Realtime 0.5B | `Enemyx-net/VibeVoice-ComfyUI` (1595, 2026-02-18); Suite; `wildminder/ComfyUI-VibeVoice` (615, 2026-10-26) | 2.7 B params (1.5B) | ~6 GB (1.5B), ~20 GB (Large), ~8 GB (Large 4-bit) (node README) | MIT, card says research only / MIT | Clone | English, Chinese | Out: research only, audible disclaimer; built for long dialogue |
| Orpheus (Canopy) | `ShmuelRonen/ComfyUI-Orpheus-TTS` (12, 2025-05-03) | 3.8 B params | Not stated | Apache-2.0 / MIT | 8 presets, emotion tags | English | Too few voices, node stale |
| Dia 1.6B (Nari Labs), Dia2 | `BobRandomNumber/ComfyUI-DiaTTS` (8, 2026-02-16) | 1.6 B / 1.9 B params | ~4.4 GB bf16, ~7.9 GB fp32 stated [DIA] | Apache-2.0 / Apache-2.0 | Speaker tags; clip or seed to hold a voice | English | Dialogue model; voice not stable |
| Sesame CSM-1B | `thezveroboy/ComfyUI-CSM-Nodes` (35, 2026-01-22) | 1.6 B params | Not stated | Apache-2.0 (gated) / Apache-2.0 | Speaker number + context audio | English | Base model, random voice |
| Zonos v0.1 (Zyphra) | `BuffMcBigHuge/ComfyUI-Zonos` (74, 2025-04-29) | 1.6 B params | "6GB+" stated [ZONOS1] | Apache-2.0 / MIT | Clone (10-30 s), emotion, pitch, rate | 5 | Superseded by ZONOS3-Mini |
| MegaTTS 3 (ByteDance) | `billwuhao/ComfyUI_MegaTTS3` (211, 2025-06-11) | 0.45 B backbone | Not stated | Apache-2.0 / Apache-2.0 | Pre-extracted latents only | Chinese, English | Cannot clone a new voice |
| Parler-TTS mini / large | `smthemex/ComfyUI_ParlerTTS` (52, 2026-11-10) | 880 M / 2.3 B params | Not stated | Apache-2.0 / Apache-2.0 | Description; 34 named speakers | English | Old; voice not held |
| Bark (Suno) | None found by search | not stated | ~12 GB full, 8 GB small stated [BARK] | MIT / - | 100+ presets, no cloning | 13 | Old |
| Piper | `yuvraj108c/ComfyUI-PiperTTS` (31, 2024-05-22) | not stated | Not stated | MIT tag on the voices repo; engine now GPL-3.0 / MIT | Preset voice models [not verified] | not read | Node stale; GPL engine |
| StyleTTS 2 | None found by search | not stated | Not stated | MIT code; models with a disclosure duty | Clone / style | English | No node |
| Pocket TTS (Kyutai) | `ai-joe-git/ComfyUI-Pocket-TTS` (14, 2026-01-25) | ~100 M params | CPU | CC-BY-4.0 tag (gated) / MIT | 26 presets, clone from a WAV | 7 | CPU fallback; small node |
| Also in the Suite: Echo-TTS, Dots TTS, Audio8 TTS, TADA, DramaBox, Step Audio EditX | Suite | 2.4 to 16.4 GB downloads (secondary) | DramaBox ~24 GB fast mode; others not stated | Echo: CC-BY-NC-SA. DramaBox: LTX-2 Community License. TADA: MIT code, Llama 3.2 weights. Others Apache-2.0 (secondary) | Mostly clone | 1 to 19 | Not looked at beyond the suite's table |

---

## 3. The serious candidates

### 3.1 TTS Audio Suite (the node pack)

- **What it is.** One pack with a unified set of nodes over 24 engines: an engine node per model feeds a common **TTS Text** node (and TTS SRT, Voice Changer, ASR). README heading: "TTS Audio Suite v6.3.1" [SUITE]. Repository `diodiogod/TTS-Audio-Suite`: 1,307 stars, created 2025-08-06, last push 2026-12-19, latest GitHub release v6.0.0 on 2026-12-07 [GH-META]. The ComfyUI registry lists it as `tts_audio_suite` with 191,613 downloads; its latest registry version (2026-12-08) carried the status `NodeVersionStatusFlagged` on the research date [REG]. What that flag means for installing through ComfyUI-Manager was not looked into.
- **Licence.** The README says the project code is MIT and that engine and model licences are "not unified": each engine keeps its own terms [SUITE]. GitHub does not recognise the licence file (`NOASSERTION`); the file read raw opens "MIT License, Copyright (c) 2025 Shmuel Ronen" [GH-META].
- **Engines.** F5-TTS, ChatterBox (classic and the official 23-language models), VibeVoice, Higgs Audio 2 and v3, IndexTTS 2 / 2.5, CosyVoice3, Qwen3-TTS, Step Audio EditX, Echo-TTS, Fish Audio S2 Pro, Dots TTS, Audio8 TTS, TADA, DramaBox, OmniVoice, VoxCPM (2, 1.5, 0.5B), ZONOS3-Mini, MOSS-TTS, MOSS-SoundEffect v2, RVC, and two ASR engines; an optional audio.cpp backend adds more [SUITE-ENG]. The table gives a licence per engine. **One of its entries is wrong against the model's own card**: it lists OmniVoice as Apache-2.0, and the model card says the weights are CC-BY-NC [OMNI-HF]. So check every engine against its card before use.
- **Voices.** A **Voice Designer** node "accepts Qwen3-TTS, MOSS-TTS, OmniVoice, or VoxCPM2 engine configurations" and outputs a narrator voice; **Save Character Voice** writes a voice as three files (`name.wav`, `name.reference.txt` and metadata in `name.txt`); a **Character Voices** node loads a saved voice with its transcript; text may switch voice inline with `[CharacterName]` tags [SUITE]. The node class names are in the source, among them `VoxCPMEngineNode`, `Qwen3TTSEngineNode`, `UnifiedVoiceDesignerNode`, `SaveCharacterVoiceNode`, `CharacterVoicesNode`, `UnifiedTTSTextNode` and `ReleaseTTSModelsNode` [SUITE-SRC].
- **Memory.** "Release TTS Models from RAM" clears the pack's model cache "to free RAM and VRAM"; the next generation reloads. The README gives the API body: `{"prompt": {"1": {"class_type": "ReleaseTTSModelsNode", "inputs": {}}}}` for `POST /prompt` [SUITE]. The node also passes a value through, so it can sit between TTS Text and the save node and release after every line.
- **Requirements.** "Python 3.12 or higher" [SUITE]. Models download on first use. Some engines run in a second, shared Python runtime that the pack installs ("Shared" in its table: Higgs Audio 2, Qwen3-TTS, Step Audio EditX, Audio8, TADA) [SUITE-ENG]. That is more moving parts on the ComfyUI machine than a single-model pack.
- **Headless use.** The README states API use only for the release node. Nothing in it says the other nodes need the browser, and their inputs are ordinary widgets, but a full API run of Voice Designer → Save Character Voice → TTS Text was **not tested** here.

### 3.2 VoxCPM2 (OpenBMB)

- **Model.** "totally 2B parameters" on a MiniCPM-4 backbone; Hugging Face counts 2.29 B [VOX] [HF-META]. Created 2026-04-03, card last changed 2026-11-09 [HF-META].
- **Licence.** Apache-2.0, "free for commercial use" in the card's own words [VOX].
- **VRAM and speed.** "VRAM ~8 GB"; real-time factor "~0.30 (standard) / ~0.13 (Nano-vLLM)" on an RTX 4090 [VOX]. A 5-second line would then take about 1.5 seconds on that card once the model is loaded; no figure exists for a 16 GB card, and loading time is not stated.
- **Voice.** Three modes [VOX]:
  - *Voice Design*: a description in parentheses before the text, no clip. The card's example: `(A young woman, gentle and sweet voice)Hello, welcome to VoxCPM2!`
  - *Controllable Cloning*: a short clip gives the timbre, and a parenthetical instruction such as `(slightly faster, cheerful tone)` steers emotion and pace.
  - *Ultimate Cloning*: the clip with its exact transcript, for the highest similarity.
- **Limits the card names.** Voice design and style control vary between runs ("generate 1-3 times"); quality varies by language; long or very expressive input can be unstable [VOX].
- **Languages.** 30, English among them; output 48 kHz [VOX].
- **Nodes.** The suite [SUITE-ENG]; `wildminder/ComfyUI-VoxCPM` (Apache-2.0, 523 stars, pushed 2026-10-14) with one TTS node that covers design, cloning and LoRA [N-VOX] [GH-META]. The wildminder README names no unload option.

### 3.3 Qwen3-TTS (Alibaba)

- **Models.** Released 2026-01-22: 1.7B-VoiceDesign (voice from a description), 1.7B-CustomVoice (nine preset voices, steerable by instruction), 1.7B-Base and 0.6B-Base (cloning, fine-tunable), 0.6B-CustomVoice (presets, no instruction) [QWEN]. Parameter counts 1.92 B and 0.91 B [HF-META].
- **Licence.** Apache-2.0 on the repository and on every model card [QWEN] [HF-META]. The `flybirdxx` node README says the weights are "subject to the Qwen3-TTS License Agreement"; the model cards carry the tag `apache-2.0`, and I found no other agreement.
- **Voice.** Presets: of the nine, two are English (Ryan, Aiden, both male), the rest Chinese, Japanese and Korean, though any may speak any language. Design: a free-form `instruct` text. Clone: "3-second rapid voice clone", with the transcript of the clip unless a weaker embedding-only mode is used; a clone prompt can be built once and reused [QWEN].
- **Emotion.** CustomVoice and VoiceDesign take instructions ("speak in a very angry tone" is the card's example). **The Base (cloning) model takes none** [QWEN]. So a cloned voice cannot be told how to say a line; the emotion would have to be designed into the reference or left to the text. VoxCPM2 differs here (§3.2).
- **VRAM and speed.** No official figure. The README claims "latency as low as 97ms" for streaming, without hardware [QWEN]. Unofficial sources give 4 to 8 GB for the 1.7B model and 2 to 6 GB for the 0.6B model in bf16 [QWEN-VRAM] (secondary). The suite's own measurement is 5.0 it/s without and 8.5 it/s with `torch.compile` on unnamed hardware [SUITE-QWEN]; if one iteration is one 12.5 Hz frame, that is slower than real time, but the document does not say what an iteration is.
- **Languages.** Chinese, English, Japanese, Korean, German, French, Russian, Portuguese, Spanish, Italian [QWEN].
- **Nodes.** `flybirdxx/ComfyUI-Qwen-TTS`: 2,011 stars, pushed 2026-12-09, the most used single-model TTS pack found. Nodes for design, clone, custom voice, a role bank, dialogue, and **Save Voice / Load Speaker** to persist a voice; every node has `unload_model_after_generate` (off by default) [N-QWEN] [GH-META]. Its README says Apache-2.0; GitHub detects no licence file [GH-META]. Also the suite, and `DarioFT/ComfyUI-Qwen3-TTS` (322), `1038lab/ComfyUI-QwenTTS` (263, GPL-3.0) [GH-META].

### 3.4 Kokoro-82M

- **Model.** 82 M parameters, Apache-2.0, v1.0 of 2025-01-27 with 54 voices in 8 languages, trained on "a few hundred hours" of permissive audio; 24 kHz [KOKORO]. English: 11 female and 9 male American, 4 female and 4 male British, each with a quality grade in the voice list [KOKORO-V].
- **Voice.** Presets only; the card mentions no cloning. `stavsap/comfyui-kokoro` wraps the ONNX runtime and has a **Speaker Combiner** node that blends two voices by a weight [N-KOKORO].
- **VRAM.** Not stated; at 82 M parameters it is negligible beside the other models here.
- **Nodes.** `stavsap/comfyui-kokoro` (Apache-2.0, 68 stars, pushed 2026-02-23), `benjiyaya/ComfyUI-KokoroTTS` (MIT, 71, 2025-03-18), `GeekyGhost/ComfyUI-Geeky-Kokoro-TTS` (MIT, 58, 2026-03-22) [GH-META]. Small packs, lightly maintained. It is not an engine of the suite [SUITE-ENG].
- **Fit.** Good as a voice for everybody at no cost in memory; poor for the range the use asks for. The model has had no new version since January 2025 [HF-META].

### 3.5 ZONOS3-Mini (Zyphra)

- **Model.** 800 M parameters in all, "about 100M active per token"; Apache 2.0 weights; technical report of November 2026; 43 languages; 44.1 kHz; "The checkpoint ships 27 voices"; cloning from a clip of up to 60 s or from a speaker embedding; controls for speaking rate, loudness and bandwidth; emotion and delivery steerable "down to individual words" [ZONOS3].
- **Disagreement.** The suite says 30 built-in voices and 44 languages [SUITE-ENG]; the model card says 27 and 43 [ZONOS3].
- **VRAM.** Not stated. The suite lists a download of about 10.3 GB, of which a shared 8 GB autoencoder checkpoint is loaded for decoding, and says its fast path needs CUDA with Triton, about 30 times real time on an RTX 4090 [SUITE-ENG] (secondary). Triton on Windows was not checked.
- **Fit.** Preset voices plus cloning, no voice from a description. A candidate to replace Kokoro as the fast engine once it has been out longer.

### 3.6 Chatterbox (Resemble AI)

- **Status.** "As of August 2026, Chatterbox is retired research and is no longer maintained." MIT, weights still public [CHATTER] [HF-META].
- **Models.** Turbo 350 M (English, tags like `[laugh]`), Nano 110 M, Multilingual V3 500 M (23 languages), the original 500 M (English) [CHATTER].
- **Voice.** Cloning from a reference clip; `exaggeration` and `cfg_weight` (both 0.5 by default) set expressiveness and pace [CHATTER].
- **Watermark.** "Every audio file generated by Chatterbox includes" Resemble's Perth watermark, inaudible by its description [CHATTER].
- **VRAM.** Not stated.
- **Fit.** The free-to-use cloning model with the simplest controls, and well covered by nodes. But it designs no voice, so every person would still need a reference clip from somewhere, and upstream has stopped.

### 3.7 IndexTTS-2 / 2.5 (bilibili)

- **Why it is here.** The most explicit emotion control found: emotion from a second reference clip with a strength, from a vector of eight values, or derived from a text; 2.5 adds a duration factor of 0.5 to 2.0 and five languages (Chinese, English, Japanese, Spanish, Arabic); RTF 0.2065 in bf16 on an RTX 4090 [INDEX].
- **Licence.** The bilibili Model Use License Agreement: a royalty-free licence that covers use and distribution; a separate licence is required above 100 million monthly active users or RMB 1 billion yearly revenue; notices and a copy of the agreement must be kept; PRC law and Shanghai arbitration; the Chinese text prevails [INDEX-LIC]. The README adds "For commercial usage and cooperation, please contact indexspeech@bilibili.com" [INDEX]. Usable for a small game on the letter of the licence as relayed, but it is not a standard licence and the README's sentence reads more narrowly than the licence.
- **VRAM.** Not stated officially; the suite says 9 to 12 GB [SUITE-FEAT] (secondary), which leaves no room beside an image model on 16 GB.
- **Voice.** Cloning only; no design.

### 3.8 OmniVoice (k2-fsa): the best fit that the licence rules out

- 0.6 B parameters, RTF "as low as 0.025", 24 kHz, 600+ languages [OMNI-HF] [HF-META]. Voice design by comma-separated attributes: male or female; age from child to elderly; pitch from very low to very high; whisper; English accents [OMNI-GH]. The node `Saganaki22/ComfyUI-OmniVoice-TTS` (573 stars) lists the ages as child, teenager, young adult, middle-aged, elderly, states 4-6 GB VRAM in fp16, and has a keep-loaded switch [N-OMNI].
- **Licence.** "Our code is released under the Apache 2.0 License. The pre-trained model is licensed under the CC-BY-NC due to constraints from its training data (e.g., Emilia)" [OMNI-HF]. Read raw from the model card. So it is out for a sold game, and it remains the natural choice for a prototype that never ships its audio.

### 3.9 The rest, briefly

- **CosyVoice 3** (Apache-2.0): zero-shot cloning in 9 languages, instructions for emotion, speed and dialect; no VRAM figure [COSY]. A sound, permissively licensed cloning engine without voice design.
- **MOSS-TTS family** (Apache-2.0): MOSS-VoiceGenerator makes a voice from free text, in Chinese and English, 1.7 B by its table and 2.1 B by the file; VRAM not stated; sensitive to decoding settings [MOSS] [HF-META]. The suite lists an 8.5 GB tokenizer on top [SUITE-ENG] (secondary).
- **Higgs Audio v2** (5.8 B parameters): cloning and a scene description; community licence based on Meta's Llama 3 licence with a 100,000 annual-active-user threshold [HIGGS2] [HIGGS2-LIC]. **v3**: research and non-commercial, with a "Creator Use Grant" for content makers [HIGGS3].
- **VibeVoice**: built for long multi-speaker dialogue (up to 90 minutes, 4 speakers); the card says it is "limited to research purpose use", and that an audible disclaimer and a watermark are embedded [VIBE]. The largest single-model node pack by stars (1,595), last pushed in February 2026; its README gives ~6 GB for 1.5B and ~20 GB for Large [N-VIBE] [GH-META].
- **Dia**: the only model besides VoxCPM2 and Zonos with a VRAM table from its authors: ~4.4 GB in bf16 at 2.1 times real time with compile on an RTX 4090; English only; "was not fine-tuned on a specific voice" [DIA].

---

## 4. How audio comes out of ComfyUI through the API

All of this is from the ComfyUI source and docs; the custom nodes above output the standard `AUDIO` type, a dictionary of a waveform tensor and a sample rate, which is what the core nodes take [CU-AUDIO].

### 4.1 The save and preview nodes

- **`SaveAudioAdvanced`** ("Save Audio (Advanced)") is the current node. Inputs: `audio`, `filename_prefix` (default `audio/ComfyUI`, so files land in a subfolder `audio` of the output folder) and `format`, a dynamic combo of `flac`, `mp3` (quality `V0`, `128k`, `320k`) or `opus` (quality `64k` to `320k`). In the API format the format is a dictionary, since `execute` reads `format.get("format")` and `format.get("quality")` [CU-AUDIO]. How the exported API JSON spells a dynamic combo is best taken from an export, not written by hand.
- **`SaveAudio`** (FLAC), **`SaveAudioMP3`** and **`SaveAudioOpus`** still exist and are marked "(DEPRECATED)" in their display names; their inputs are plain (`audio`, `filename_prefix`, and `quality` for the two lossy ones) [CU-AUDIO].
- **`PreviewAudio`** writes a FLAC to the temp folder instead of the output folder [CU-AUDIO] [CU-UI].
- **Formats.** Only `flac`, `mp3` and `opus` (`_FORMATS = {"flac", "mp3", "opus"}`); **no WAV** from the core save nodes. Opus is resampled to a rate Opus supports, at most 48 kHz. The workflow is written into the file's metadata, as with pictures [CU-UI].
- **`LoadAudio`** reads a file from the input folder, which is how a reference clip for cloning gets in [CU-AUDIO].

### 4.2 Fetching the file

1. `POST /prompt` with the API-format workflow; the answer holds a `prompt_id` [CU-ROUTES].
2. Wait: over the WebSocket `/ws`, until a message of type `executing` has `node` null for that prompt [CU-API]; or poll `GET /history/{prompt_id}`.
3. Read `outputs` in the history entry. For a save or preview audio node the entry is under the key **`audio`** (not `images`): a list of items with `filename`, `subfolder` and `type` (`output` for a save node, `temp` for a preview) [CU-UI]. The docs' example only shows `images` [CU-API]; the key `audio` is from the source (`SavedAudios.as_dict` returns `{"audio": ...}`).
4. `GET /view?filename=...&subfolder=...&type=...` returns the bytes [CU-API] [CU-SERVER].

This is the same path the pictures take, so the existing client should need only the other key.

### 4.3 Putting a reference clip in

`POST /upload/image` stores an uploaded file in the input folder (fields `image`, `type`, `subfolder`, `overwrite`) and answers with its name [CU-SERVER]. The route is named for images; I did not confirm in the source that it accepts an audio file unchanged **[not verified]**. With the suite's saved character voices, or the Save Voice node of the Qwen pack, a reference need not be uploaded at all: the voice lives on the ComfyUI machine under a name.

### 4.4 Memory between an image and a line

- `POST /free` with `{"unload_models": true, "free_memory": true}` sets flags that make ComfyUI unload its models and free memory [CU-SERVER] [CU-ROUTES]. Whether that reaches a model a custom node loaded on its own is up to the node **[not verified]** for any pack here.
- The packs have their own means: the suite's `ReleaseTTSModelsNode` (§3.1), `unload_model_after_generate` on every Qwen node [N-QWEN], `keep_model_loaded` on the OmniVoice nodes [N-OMNI], a Free Memory node in the VibeVoice pack [N-VIBE].
- Engineering judgement: with an 8 GB TTS model and an image model on one 16 GB card, plan for the TTS model to be released after a batch of lines, and make lines in batches (all the lines of one visit) to pay the load once. With Kokoro the question does not arise.

---

## 5. What could not be verified, and open questions

**Not verified**

1. **VRAM for most models.** Only VoxCPM2 (~8 GB), Dia (4.4 / 7.9 GB), Zonos v0.1 (6 GB+) and Bark (12 GB / 8 GB) have a figure from their authors. Qwen3-TTS, Kokoro, Chatterbox, CosyVoice, IndexTTS, Higgs, MOSS, ZONOS3-Mini and Fish have none; the figures in §2 for them are from node READMEs or secondary pages and are marked.
2. **Speed on a 16 GB card.** Every figure found is for an RTX 4090, an H100 / H200 or an L20. None includes the time to load a model, which will dominate a single short line after an image was made.
3. **Whether a TTS model can stay loaded beside Flux Klein** on 16 GB. Not measured; it depends on which Klein variant and precision is in use.
4. **Quality.** No listening was done. "Quality and naturalness" in this note rest on nothing but the makers' own claims, so the note makes no ranking by quality.
5. **Child, very old and non-human voices.** No card documents them for VoxCPM2 or Qwen3-TTS; only OmniVoice (NC) lists "child" and "elderly" as attributes [OMNI-GH]. Whether a description like "an old dwarf with a gravelly voice" gives a distinct, stable voice is the main thing to test.
6. **Headless runs of the voice-design flow.** The suite documents an API body only for its release node. That Voice Designer, Save Character Voice and TTS Text run from an API-format export without the browser is likely and untested.
7. **The registry flag** `NodeVersionStatusFlagged` on the suite's latest registry version [REG]: its meaning and whether it blocks an install by ComfyUI-Manager.
8. **Engines read only from the suite's table**: Echo-TTS, Dots TTS, Audio8 TTS, TADA, DramaBox, Step Audio EditX, and Dia2. Their licences and sizes in §2 are the suite's statements, and the suite's table was wrong once (OmniVoice).
9. **The "Qwen3-TTS License Agreement"** that the flybirdxx README mentions. The model cards say Apache-2.0; no other agreement was found.
10. **`/upload/image` with an audio file** (§4.3), and **`/free` against custom-node models** (§4.4).
11. **ComfyUI-Manager's own listing** was not read; the registry and GitHub were.
12. **Training data.** F5-TTS and OmniVoice are NC because of the Emilia dataset [F5] [OMNI-HF]. Whether VoxCPM2 or Qwen3-TTS trained on data with similar terms is not stated in what was read; their Apache-2.0 licences are their makers' statements.

**Open questions for the user**

1. Is the audio made at the player's machine, or made once and shipped? The note assumes the developer's ComfyUI machine makes it. If players are to generate it, every figure about a 16 GB card matters to them too, and only Kokoro-class models are realistic.
2. Should a voice be designed from a description (one model, any person, less control over consistency until saved) or cloned from a small library of recorded or licensed reference clips per race, sex and age (more control, needs the clips)? VoxCPM2 and Qwen3-TTS do both.
3. Does a line need an emotion? The needs and the topic "How you fare" would give one. If yes, VoxCPM2 (instruction on a cloned voice) fits and Qwen3-TTS Base does not.
4. Non-human races: by description alone, or by an effect after the model (pitch, formant, RVC voice conversion in the suite)? Not researched here.
5. Where does a voice live: on the ComfyUI machine as a saved character voice (simple, but not in the repo and not derived from the seed), or as a clip stored beside the pictures and uploaded for each line (reproducible storage, one more step)? A designed voice is not a pure function of the seed unless the model, its version and the generation seed are all pinned, and even then the cards warn of variance between runs [VOX].

---

## 6. Sources

All read on 2026-12-19.

**ComfyUI (primary)**

- [CU-AUDIO] [ComfyUI source, `comfy_extras/nodes_audio.py`](https://github.com/comfyanonymous/ComfyUI/blob/master/comfy_extras/nodes_audio.py), read raw: `SaveAudio`, `SaveAudioMP3`, `SaveAudioOpus` (deprecated), `SaveAudioAdvanced`, `PreviewAudio`, `LoadAudio`. The listing of [`comfy_extras`](https://github.com/comfyanonymous/ComfyUI/tree/master/comfy_extras) was read for any local TTS node: none.
- [CU-UI] [ComfyUI source, `comfy_api/latest/_ui.py`](https://github.com/comfyanonymous/ComfyUI/blob/master/comfy_api/latest/_ui.py), read raw: `AudioSaveHelper`, `SavedAudios`, `PreviewAudio`, `SavedResult`.
- [CU-SERVER] [ComfyUI source, `server.py`](https://github.com/comfyanonymous/ComfyUI/blob/master/server.py), read raw: `/view`, `/free`, `/upload/image`, `/history`, `/prompt`.
- [CU-ROUTES] [ComfyUI docs, Routes](https://docs.comfy.org/development/comfyui-server/comms_routes).
- [CU-API] [ComfyUI docs, API examples](https://docs.comfy.org/development/comfyui-server/api-examples).
- [CU-FISH] [ComfyUI docs, Fish Audio partner nodes](https://docs.comfy.org/tutorials/partner-nodes/fishaudio/fish-audio). The ElevenLabs and HeyGen partner nodes were seen only as search results ([ElevenLabs announcement](https://blog.comfy.org/p/elevenlabs-is-now-available-in-comfyui), [HeyGen node page](https://docs.comfy.org/built-in-nodes/HeyGenTextToSpeechNode.md)) and not read.
- [REG] [ComfyUI registry API, node `tts_audio_suite`](https://api.comfy.org/nodes/tts_audio_suite), read raw.

**Node packs**

- [SUITE] [TTS Audio Suite, README](https://github.com/diodiogod/TTS-Audio-Suite).
- [SUITE-ENG] [TTS Audio Suite, `docs/ENGINE_COMPARISON.md`](https://github.com/diodiogod/TTS-Audio-Suite/blob/main/docs/ENGINE_COMPARISON.md), read raw.
- [SUITE-FEAT] [TTS Audio Suite, `docs/FEATURE_COMPARISON.md`](https://github.com/diodiogod/TTS-Audio-Suite/blob/main/docs/FEATURE_COMPARISON.md), read raw.
- [SUITE-QWEN] [TTS Audio Suite, `docs/qwen3_tts_optimizations.md`](https://github.com/diodiogod/TTS-Audio-Suite/blob/main/docs/qwen3_tts_optimizations.md), read raw.
- [SUITE-SRC] [TTS Audio Suite, `nodes.py`](https://github.com/diodiogod/TTS-Audio-Suite/blob/main/nodes.py), read raw for the node class names.
- [N-QWEN] [flybirdxx/ComfyUI-Qwen-TTS](https://github.com/flybirdxx/ComfyUI-Qwen-TTS).
- [N-VOX] [wildminder/ComfyUI-VoxCPM](https://github.com/wildminder/ComfyUI-VoxCPM).
- [N-OMNI] [Saganaki22/ComfyUI-OmniVoice-TTS](https://github.com/Saganaki22/ComfyUI-OmniVoice-TTS).
- [N-KOKORO] [stavsap/comfyui-kokoro](https://github.com/stavsap/comfyui-kokoro).
- [N-VIBE] [Enemyx-net/VibeVoice-ComfyUI](https://github.com/Enemyx-net/VibeVoice-ComfyUI).
- [GH-META] GitHub repository metadata (stars, last push, detected licence, releases) through the GitHub API and its repository search, one search per model name with "comfyui". The other packs named in §2 were seen only there and their READMEs were not read: [niknah/ComfyUI-F5-TTS](https://github.com/niknah/ComfyUI-F5-TTS), [filliptm/ComfyUI_Fill-ChatterBox](https://github.com/filliptm/ComfyUI_Fill-ChatterBox), [wildminder/ComfyUI-Chatterbox](https://github.com/wildminder/ComfyUI-Chatterbox), [filliptm/ComfyUI_FL-CosyVoice3](https://github.com/filliptm/ComfyUI_FL-CosyVoice3), [chenpipi0807/ComfyUI-Index-TTS](https://github.com/chenpipi0807/ComfyUI-Index-TTS), [wildminder/ComfyUI-VibeVoice](https://github.com/wildminder/ComfyUI-VibeVoice), [Saganaki22/ComfyUI-FishAudioS2](https://github.com/Saganaki22/ComfyUI-FishAudioS2), [Saganaki22/Moss_TTS-ComfyUI](https://github.com/Saganaki22/Moss_TTS-ComfyUI), [claudianeodev/ComfyUI-ZONOS3](https://github.com/claudianeodev/ComfyUI-ZONOS3), [BuffMcBigHuge/ComfyUI-Zonos](https://github.com/BuffMcBigHuge/ComfyUI-Zonos), [AIFSH/ComfyUI-XTTS](https://github.com/AIFSH/ComfyUI-XTTS), [1038lab/ComfyUI-SparkTTS](https://github.com/1038lab/ComfyUI-SparkTTS), [billwuhao/ComfyUI_MegaTTS3](https://github.com/billwuhao/ComfyUI_MegaTTS3), [smthemex/ComfyUI_ParlerTTS](https://github.com/smthemex/ComfyUI_ParlerTTS), [ShmuelRonen/ComfyUI-Orpheus-TTS](https://github.com/ShmuelRonen/ComfyUI-Orpheus-TTS), [BobRandomNumber/ComfyUI-DiaTTS](https://github.com/BobRandomNumber/ComfyUI-DiaTTS), [thezveroboy/ComfyUI-CSM-Nodes](https://github.com/thezveroboy/ComfyUI-CSM-Nodes), [yuvraj108c/ComfyUI-PiperTTS](https://github.com/yuvraj108c/ComfyUI-PiperTTS), [ai-joe-git/ComfyUI-Pocket-TTS](https://github.com/ai-joe-git/ComfyUI-Pocket-TTS), [benjiyaya/ComfyUI-KokoroTTS](https://github.com/benjiyaya/ComfyUI-KokoroTTS), [GeekyGhost/ComfyUI-Geeky-Kokoro-TTS](https://github.com/GeekyGhost/ComfyUI-Geeky-Kokoro-TTS), [DarioFT/ComfyUI-Qwen3-TTS](https://github.com/DarioFT/ComfyUI-Qwen3-TTS), [1038lab/ComfyUI-QwenTTS](https://github.com/1038lab/ComfyUI-QwenTTS).

**Models (primary)**

- [HF-META] Hugging Face model metadata (`https://huggingface.co/api/models/<id>`: licence tag, parameter count of the safetensors files, created and last-modified dates), read raw for: `hexgrad/Kokoro-82M`, `SWivid/F5-TTS`, `SWivid/E2-TTS`, `coqui/XTTS-v2`, `ResembleAI/chatterbox`, `ResembleAI/chatterbox-turbo`, `canopylabs/orpheus-3b-0.1-ft`, `nari-labs/Dia-1.6B`, `nari-labs/Dia2-2B`, `sesame/csm-1b`, `Zyphra/Zonos-v0.1-transformer`, `fishaudio/openaudio-s1-mini`, `fishaudio/s2-pro`, `FunAudioLLM/CosyVoice2-0.5B`, `FunAudioLLM/Fun-CosyVoice3-0.5B-2512`, `IndexTeam/IndexTTS-2`, `bosonai/higgs-audio-v2-generation-3B-base`, `microsoft/VibeVoice-1.5B`, `microsoft/VibeVoice-Realtime-0.5B`, `SparkAudio/Spark-TTS-0.5B`, `ByteDance/MegaTTS3`, `parler-tts/parler-tts-mini-v1`, `parler-tts/parler-tts-large-v1`, `suno/bark`, `rhasspy/piper-voices`, `yl4579/StyleTTS2-LibriTTS`, the five `Qwen/Qwen3-TTS-12Hz-*` models, `openbmb/VoxCPM2`, `k2-fsa/OmniVoice`, `OpenMOSS-Team/MOSS-TTS`, `OpenMOSS-Team/MOSS-VoiceGenerator`, `neuphonic/neutts-air`, `kyutai/pocket-tts`, `KittenML/kitten-tts-nano-0.2`.
- [VOX] [openbmb/VoxCPM2, model card](https://huggingface.co/openbmb/VoxCPM2); licence, VRAM and RTF lines also read raw.
- [QWEN] [QwenLM/Qwen3-TTS, README](https://github.com/QwenLM/Qwen3-TTS); licence tag of [Qwen3-TTS-12Hz-1.7B-VoiceDesign](https://huggingface.co/Qwen/Qwen3-TTS-12Hz-1.7B-VoiceDesign) read raw.
- [KOKORO] [hexgrad/Kokoro-82M, model card](https://huggingface.co/hexgrad/Kokoro-82M).
- [KOKORO-V] [hexgrad/Kokoro-82M, `VOICES.md`](https://huggingface.co/hexgrad/Kokoro-82M/blob/main/VOICES.md), read raw.
- [ZONOS3] [Zyphra/ZONOS3-Mini, model card](https://huggingface.co/Zyphra/ZONOS3-Mini).
- [ZONOS1] [Zyphra/Zonos, README](https://github.com/Zyphra/Zonos).
- [CHATTER] [resemble-ai/chatterbox, README](https://github.com/resemble-ai/chatterbox).
- [OMNI-HF] [k2-fsa/OmniVoice, model card](https://huggingface.co/k2-fsa/OmniVoice); the licence sentence read raw.
- [OMNI-GH] [k2-fsa/OmniVoice, README](https://github.com/k2-fsa/OmniVoice).
- [INDEX] [index-tts/index-tts, README](https://github.com/index-tts/index-tts).
- [INDEX-LIC] [index-tts/index-tts, LICENSE](https://raw.githubusercontent.com/index-tts/index-tts/main/LICENSE).
- [HIGGS2] [bosonai/higgs-audio-v2-generation-3B-base, model card](https://huggingface.co/bosonai/higgs-audio-v2-generation-3B-base).
- [HIGGS2-LIC] [its LICENSE](https://huggingface.co/bosonai/higgs-audio-v2-generation-3B-base/blob/main/LICENSE).
- [HIGGS3] [bosonai/higgs-audio-v3-tts-4b, model card](https://huggingface.co/bosonai/higgs-audio-v3-tts-4b).
- [VIBE] [microsoft/VibeVoice-1.5B, model card](https://huggingface.co/microsoft/VibeVoice-1.5B).
- [MOSS] [OpenMOSS-Team/MOSS-VoiceGenerator, model card](https://huggingface.co/OpenMOSS-Team/MOSS-VoiceGenerator).
- [COSY] [FunAudioLLM/CosyVoice, README](https://github.com/FunAudioLLM/CosyVoice).
- [F5] [SWivid/F5-TTS, README](https://github.com/SWivid/F5-TTS).
- [XTTS] [coqui/XTTS-v2, model card](https://huggingface.co/coqui/XTTS-v2).
- [FISH-S2] [fishaudio/s2-pro, model card](https://huggingface.co/fishaudio/s2-pro).
- [DIA] [nari-labs/dia, README](https://github.com/nari-labs/dia).
- [ORPHEUS] [canopyai/Orpheus-TTS, README](https://github.com/canopyai/Orpheus-TTS).
- [CSM] [SesameAILabs/csm, README](https://github.com/SesameAILabs/csm).
- [MEGA] [bytedance/MegaTTS3, README](https://github.com/bytedance/MegaTTS3).
- [PARLER] [huggingface/parler-tts, README](https://github.com/huggingface/parler-tts).
- [BARK] [suno-ai/bark, README](https://github.com/suno-ai/bark).
- [PIPER] [OHF-Voice/piper1-gpl](https://github.com/OHF-Voice/piper1-gpl).
- [STYLE] [yl4579/StyleTTS2, README](https://github.com/yl4579/StyleTTS2).
- [SPARK] [SparkAudio/Spark-TTS, README](https://github.com/SparkAudio/Spark-TTS) (code Apache-2.0; the weights' licence is from [HF-META]).
- [POCKET] [kyutai-labs/pocket-tts, README](https://github.com/kyutai-labs/pocket-tts) (the Pocket TTS row of §2).

**Secondary (used for one figure, marked in the text)**

- [QWEN-VRAM] Unofficial VRAM estimates for Qwen3-TTS, seen as search summaries and not read in full: [a documentation mirror's performance page](https://www.mintlify.com/QwenLM/Qwen3-TTS/advanced/performance), [its models page](https://www.mintlify.com/QwenLM/Qwen3-TTS/concepts/models), [a DeepWiki page on memory requirements](https://deepwiki.com/mu-zi-lee/qwen3-tts-skill/8.2-memory-and-hardware-requirements), [a Medium benchmark post](https://medium.com/data-science-collective/high-quality-long-form-tts-with-qwen3-open-weight-models-cdd6e3d00df0). They disagree between 4 and 8 GB for the 1.7B model.
- Used only to discover candidates, not as the basis of a claim: [a news item on TTS Audio Suite v6](https://comfyui-wiki.com/en/news/2026-12-08-tts-audio-suite-v6).
