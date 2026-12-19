# Music Generation in ComfyUI: Which Models and Nodes Exist, and Which Run on One 16 GB Card

*Research date: 2026-12-19. Scope: which music generation models ComfyUI runs today, natively and through custom nodes, and which of them fit a single GPU with 16 GB of VRAM. §1 is the summary and the recommendation. §2 is the comparison table of all candidates. §3 has one section per serious candidate. §4 covers the rest briefly: the older and the ruled-out models, the custom nodes, ambience and MIDI. §5 says how audio comes out of ComfyUI through its HTTP API. §6 lists what could not be verified and the open questions, and §7 the sources.*

**The question.** Which music generation models and nodes exist for ComfyUI today (core support and custom nodes), and which of them run comfortably on a single GPU with 16 GB VRAM?

**The constraints it is asked under.**

- One ComfyUI machine on the local network with a 16 GB card. It already serves an image model (Flux Klein, text-to-image and image edit) and a small text model (Qwen3 VL), through workflows exported in the API format and called over HTTP from .NET.
- The use: instrumental background music for a place of a generated fantasy game (a biome, a village, a city, a wonder), medieval, folk, ambient or orchestral, made on demand from a text written from game data, stored and reused.
- Wanted: pieces of one to several minutes, loopable if possible, a seed so that a lost piece can be made again, a headless run through an API-format workflow, and a licence that allows the output in a released game. Songs with vocals are secondary.

**How to read the citations**

- Each claim cites the source that owns it by a key in square brackets. §7 lists every key with its URL.
- Every page was read through a fetch tool that summarises a page and relays short quotes. Wording in quotation marks was relayed by that tool: check a quote against the page before relying on it, above all a licence clause.
- **(secondary)** means the claim rests on a search result or a listing, because the primary page could not be read. **[not verified]** means it was not checked against any source in this pass.
- Nothing was listened to and nothing was run. Every statement about musical quality is the maker's own claim unless it says otherwise. The recommendation in §1 and every sentence about this project are my own judgement, not a sourced claim.
- No licence summary here is legal advice.

---

## 1. Summary

**What changed in 2026.** ComfyUI core now runs five families of open-weights music models without any custom node. Its README names "ACE-Step 1.5, Stable Audio 3, MiniMax Music 3 and Yue 2" [COMFY-README], and the changelog adds ACE Music V1 Flash in v0.49.0 of 2026-12-15 [COMFY-CHANGELOG]. The latest ComfyUI is v0.49.3 of 2026-12-18 [COMFY-CHANGELOG]. The older candidates (MusicGen, DiffRhythm, SongGeneration, HeartMuLa, SongBloom and the rest) exist only as community nodes, most with a non-commercial or unclear licence, and none of them is needed any more.

**Recommendation for this use on 16 GB.** Try these, in this order, with the same set of prompts written from game data, and keep the one that sounds right:

1. **ACE-Step 1.5 (turbo, 2B DiT) — native, MIT.** The best fit on paper. Code and weights are MIT, and the model card says the output may be used commercially and that the training data is licensed, royalty-free or synthetic [ACE15-HF] [ACE15-GH]. The maker's table puts a 16 GB card in the tier "2B turbo/sft" with the 1.7B planner [ACE15-GH], and the DiT alone runs in under 4 GB [ACE15-DOC]. Length 10 seconds to 10 minutes [ACE15-DOC], in seconds rather than minutes of compute [ACE15-BLOG]. The native node takes tags, lyrics, a seed, bpm, duration, key and time signature as plain inputs [COMFY-ACE-SRC], which suits a text written from data. Instrumental pieces are shown in Comfy's own examples [ACE15-BLOG]. It has been in core since February 2026 and is still being optimised there [COMFY-CHANGELOG].
2. **Stable Audio 3 Medium (and Small-Music for short loops) — native, Stability AI Community License.** The only candidate built for text-to-audio without lyrics, and the one with the most exact statement of its training data: 806,284 licensed AudioSparx recordings and 472,618 Creative Commons recordings from Freesound [SA3-HF-M]. Medium makes up to 6:20 of stereo audio, Small-Music up to 2:00 [SA3-DOC]. Peak VRAM as measured by Stability is 5 to 6.5 GB for Medium and 1.7 to 2.4 GB for Small [SA3-GH], so it can plausibly stay loaded beside other models. Commercial use is free below USD 1M of annual revenue, and above that an Enterprise licence is needed [STAB-LICENSE]. Workflow inputs are a prompt, a duration and a seed [SA3-DOC].
3. **ACE Music V1 Flash — native, a community licence of its own. A candidate to watch, not to build on yet.** It is one week old in ComfyUI. It gives 48 kHz stereo, up to 10 minutes, and an instrumental piece when the lyrics are left empty [FLASH-DOC]. Its licence allows commercial use, claims no rights in outputs, and names "a game" as an example of a product that may generate music without the separate licence a music service needs [FLASH-LICENSE]. Against it: no statement about its training data was found [FLASH-HF] [FLASH-GH], a notification duty above USD 500,000 of revenue [FLASH-LICENSE], and too little time for bugs to show.

**Ruled out.**

- **YuE2** (native): weights are CC BY-NC 4.0, non-commercial [YUE2-HF]. It is also a song model, vocals with accompaniment, with no instrumental mode described [YUE2-DOC].
- **MiniMax Music 3** (native): a song model built around lyrics. Full precision "fits under 24GB of VRAM", about 22 GB with CPU offload [MM3-HF], so on 16 GB it needs the INT8 build and will push everything else out. Its licence makes a commercial product "prominently display" the name MiniMax-Music3 [MM3-LICENSE], and its training data is not stated. Possible for songs later, wrong for background music now.
- **Stable Audio Open 1.0 / Small**: 47 s and 11 s at most, and by their own cards better at sound effects than at music [SAO-HF] [SAOS-HF]. Superseded by Stable Audio 3.
- **MusicGen, MAGNeT, JASCO, AudioLDM 2, MMAudio**: non-commercial weights [AUDIOCRAFT] [ALDM2-HF] [MMAUDIO].
- **SongGeneration (LeVo), SongBloom, DiffRhythm 2, HeartMuLa, InspireMusic, YuE (v1), Riffusion**: community nodes only, song models that need lyrics or reference audio, or too heavy, or with an unclear licence (§4).
- **The partner (API) nodes** in ComfyUI (Stable Audio 2.5, ElevenLabs, Lyria, Pika, Sonilo, Seed Audio) run in somebody's cloud and are paid [COMFY-CHANGELOG] [COMFY-TEMPLATES]: not local, so out of scope.

**Three things that hold for every candidate.**

- **Nothing loops by itself.** No source claims a seamless loop for any model, and ComfyUI core has no loop or crossfade node [COMFY-AUDIO-SRC]. A loop has to be made after the fact (§6).
- **A seed is an input, not a guarantee.** Every native workflow takes a seed, but no source promises the same audio across a ComfyUI update, a quantised build or another GPU (§6). The stored file is the truth, as it is for the pictures.
- **Audio comes out as pictures do.** A save node writes a FLAC, MP3 or Opus file into `output/audio/`, the history of the prompt names it, and `GET /view` returns it (§5).

---

## 2. Comparison table

VRAM figures are the makers' own unless marked. "Native" means ComfyUI core, no custom node. Commercial use means: of the output, in a released game, by a small developer.

| Candidate | In ComfyUI | Model size | VRAM | Longest piece | Output | Licence, weights / code | Commercial use | Prompted by | Maintained | Verdict for 16 GB |
|---|---|---|---|---|---|---|---|---|---|---|
| **ACE-Step 1.5** (turbo/base/sft 2B; XL 4B) | Native since 2026-02-03 [ACE15-BLOG] | DiT 4.79 GB, XL 9.97 GB [ACE15-FILES]; planner 0.6B, 1.7B or 4B [ACE15-GH] | < 4 GB DiT alone; 16 GB tier: 2B + 1.7B planner [ACE15-GH] | 10 min [ACE15-DOC] | sample rate [not verified] | MIT / MIT [ACE15-HF] [ACE15-GH] | Yes, card says so [ACE15-HF] | Tags, lyrics, bpm, key, duration, seed; timbre reference [COMFY-ACE-SRC] | Yes: 16.3k stars, XL in April 2026 [ACE15-GH] | **First choice** |
| **Stable Audio 3 Medium** | Native since v0.22.0, 2026-05-21 [SA3-BLOG] | 1.4B [SA3-GH]; file 9.22 GB [SA3-FILES] | Peak 5.07–6.52 GB on an H200 [SA3-GH] | 6:20 [SA3-DOC] | 44.1 kHz stereo (the autoencoder) [SA3-GH] | Stability AI Community / same, README [SA3-GH] | Yes under USD 1M revenue [STAB-LICENSE] | Text, duration, seed [SA3-DOC] | Yes: Stability, 948 stars [SA3-GH] | **Second choice** |
| **Stable Audio 3 Small-Music** | Native [SA3-DOC] | 433M [SA3-GH]; file 2.27 GB [SA3-FILES] | Peak 1.69–2.40 GB; runs on CPU [SA3-GH] | 2:00 [SA3-DOC] | as above | as above | as above | as above | as above | Good for short loops; can stay loaded |
| **ACE Music V1 Flash** | Native since v0.49.0, 2026-12-15 [COMFY-CHANGELOG] | Qwen3.5 2B looped + a 2B DiT [FLASH-HF]; INT8 file 6.92 GB [FLASH-DOC] | "from 8 GB"; INT8 for 10–20 GB cards [FLASH-HF] | 10 min [FLASH-DOC] | 48 kHz stereo [FLASH-DOC] | Own community licence / Apache 2.0 [FLASH-GH] | Yes, with duties (§3.3) [FLASH-LICENSE] | Caption, lyrics (empty = instrumental), an ABC score, seed [FLASH-DOC] | New: 5.3k stars [FLASH-GH] | Watch; try after it settles |
| **MiniMax Music 3** | Native since v0.33.1, 2026-08-13 [COMFY-CHANGELOG] | 8B + 0.6B LLMs, 2.4B flow, 123M VAE [MM3-HF] | < 24 GB full; ~22 GB with offload; 8 GB by layer streaming [MM3-HF]; INT8 build in ComfyUI [MM3-DOC] | ~5 min [MM3-DOC] | 32 kHz 16-bit stereo [MM3-DOC] | MiniMax-Music3 Community [MM3-LICENSE] | Yes under USD 20M, name must be shown [MM3-LICENSE] | Structured caption + lyrics with section tags [MM3-DOC] | Yes | Heavy, song-centric: not for this use |
| **YuE2 3B** | Native since v0.36.0, 2026-09-15 [COMFY-CHANGELOG] | 3B [YUE2-DOC] (4B on the card [YUE2-HF]) | 11.18 GiB peak on an RTX 4090; quick start asks 24 GB [YUE2-HF] | 900 s [YUE2-DOC] | 48 kHz stereo [YUE2-HF] | CC BY-NC 4.0 [YUE2-HF] | **No** | Style + lyrics, optional ABC plan, cover [YUE2-DOC] | Yes | Ruled out by licence |
| ACE-Step 1.0 (3.5B) | Native [ACE1-DOC] | 3.5B [ACE1-DOC] | not stated [ACE1-DOC] | node allows 1000 s [COMFY-ACE-SRC] | — | Apache 2.0 [ACE1-DOC] | Yes | Tags + lyrics; audio-to-audio by denoise [ACE1-DOC] | Superseded by 1.5 | Fallback only |
| Stable Audio Open 1.0 | Native (older template) [COMFY-TEMPLATES] | 1B [SAO-HF] | not stated | 47 s [SAO-HF] | 44.1 kHz stereo | Stability AI Community [SAO-HF] | Under USD 1M | Text | Superseded | Too short |
| Stable Audio Open Small | [not verified] in core | 0.5B [SAOS-HF] | not stated | 11 s [SAOS-HF] | 44.1 kHz stereo | Stability AI Community | Under USD 1M | Text | Superseded | Too short |
| MusicGen / MAGNeT / JASCO (AudioCraft) | Custom nodes only, stale (§4.2) | 300M to 3.3B [MUSICGEN-HF] | not stated | not stated; examples 8 s | 32 kHz, stereo variants [MUSICGEN-HF] | CC BY-NC 4.0 / MIT [AUDIOCRAFT] | **No** | Text, melody; chords and drums for JASCO | Nodes abandoned [NODE-EIGENPUNK] | Ruled out by licence |
| HeartMuLa 3B | Custom node [NODE-HEART] | 3B; 7B not released [HEART-GH] | node: loads with 12 GB, "Optimized for 16GB" [NODE-HEART] | 4 min default [HEART-GH] | 48 kHz stereo [HEART-GH] | Apache 2.0 / Apache 2.0 [HEART-GH] | Yes by licence; data not stated | Tags + lyrics | Node last noted 2026-02 | Song model; no gain over native |
| SongGeneration (LeVo), Tencent | Custom node [NODE-SONGGEN] | several | base-full 12G/18G, v2-large 22G/28G (secondary) | 4:30 (secondary) | — | unclear (§4.2) | Unclear | Lyrics, description, prompt audio | Node 164 stars | Too heavy, licence unclear |
| SongBloom | Custom node (secondary) | 2B (secondary) | not verified | 2:30 (secondary) | — | disputed; repo gone (§4.2) | Unclear | Lyrics + 10 s reference audio | Upstream removed (secondary) | Ruled out |
| DiffRhythm 2 | Custom node [NODE-DR2] | — | not stated [DR2-GH] | node allows 500 s [NODE-DR2] | not stated | Apache 2.0 / Apache 2.0 [DR2-GH] | By licence yes; data not stated | Lyrics + style text or reference audio | 187 stars; node 9 stars | No instrumental mode yet [DR2-GH] |
| InspireMusic | none found | 1.5B | not stated | 30 s; "several minutes" for Long [INSPIRE-GH] | 24 kHz mono or 48 kHz stereo | weights not stated / Apache 2.0 [INSPIRE-GH] | Unclear | Text, continuation | 25 stars | Not worth it |
| AudioLDM 2 music | none checked | 1.1B [ALDM2-HF] | not stated | examples 10 s | 16 kHz in the examples | CC BY-NC-SA 4.0 [ALDM2-HF] | **No** | Text | 2023 | Ruled out |
| Riffusion v1 (open) | none checked | SD 1.5 fine-tune [RIFF-HF] | — | short clips | spectrogram pictures | CreativeML OpenRAIL-M [RIFF-HF] | — | Text | 2022 | Obsolete |
| MMAudio (ambience, side note) | custom nodes [not verified] | — | ~6 GB in 16-bit [MMAUDIO] | trained at 8 s [MMAUDIO] | 44 kHz by its model name | CC BY-NC 4.0 / MIT [MMAUDIO] | **No** | Video and/or text | 2025 | Use SA3 Small-SFX instead |

---

## 3. The serious candidates

### 3.1 ACE-Step 1.5

**What it is.** An open music model from ACE Studio and StepFun: a language model that plans the song (structure, metadata, lyrics, caption) and a diffusion transformer that makes the audio [ACE15-DOC]. The planner is optional: "The under 4 GB VRAM configuration runs the DiT alone with the LM planner disabled" [ACE15-DOC].

**In ComfyUI.** Native since 2026-02-03 [ACE15-BLOG]. Two templates: `audio_ace_step_1_5_checkpoint` with the all-in-one file `ace_step_1.5_turbo_aio.safetensors`, and `audio_ace_step_1_5_split` with separate files: `acestep_v1.5_turbo.safetensors`, the planners `qwen_0.6b_ace15.safetensors` and `qwen_1.7b_ace15.safetensors`, and `ace_1.5_vae.safetensors` [ACE15-DOC]. Comfy's repackaged repository also holds base and three XL files (xl_base, xl_sft, xl_turbo, 9.97 GB each, against 4.79 GB for the 2B files) [ACE15-FILES], and the template library has an "ACE-Step 1.5 Music Generation (4B LLM)" workflow [COMFY-TEMPLATES].

**The node inputs** (from the source, so these are what an API-format workflow can set) [COMFY-ACE-SRC]:

- `TextEncodeAceStepAudio1.5`: `tags`, `lyrics`, `seed`, `bpm` (10–300, default 120), `duration` (default 120 s), `timesignature` (2, 3, 4, 6), `language`, `keyscale` (17 roots, major and minor), and under advanced `generate_audio_codes` (the planner; on by default), `cfg_scale`, `temperature`, `top_p`, `top_k`, `min_p`.
- `EmptyAceStep1.5LatentAudio`: `seconds` (1–1000, default 120), `batch_size`.
- `ReferenceTimbreAudio` ("Set Reference Audio (experimental)"): a timbre reference from a latent.
- So a piece has **two seeds**: that of the text encoder, which drives the planner, and that of the KSampler. Both must be stored to make a piece again.

**VRAM.** The maker's table [ACE15-GH]:

| VRAM | DiT | Planner |
|---|---|---|
| ≤ 6 GB | 2B turbo | none |
| 6–8 GB | 2B turbo | 0.6B |
| 8–16 GB | 2B turbo/sft | 0.6B (8–12 GB) or 1.7B (12–16 GB) |
| 16–20 GB | 2B sft or XL turbo | 1.7B; "XL needs CPU offload below 20GB" |
| 20–24 GB | XL turbo/sft | 1.7B, 4B possible |

XL weights are about 9 GB against 4.7 GB for 2B, and XL needs at least 12 GB with offload and quantisation or 20 GB without [ACE15-GH]. These figures are for the maker's own runtime, not for ComfyUI; ComfyUI gives none [ACE15-DOC] [ACE15-BLOG]. On 16 GB the 2B turbo with the 1.7B planner is the comfortable setting, and XL is possible but will not share the card.

**Length and speed.** "Durations from 10 seconds up to 10 minutes" [ACE15-DOC]. Under 10 seconds for a full song on an RTX 3090 [ACE15-DOC]. Comfy's advice: "Start with 90–120 seconds for more consistent results" and "Longer durations (180+ seconds) may require generating multiple batches" [ACE15-BLOG]. Turbo runs 8 steps, base and sft 50 [ACE15-GH].

**Prompting.** Style tags, plus lyrics with section tags such as [verse] and [chorus] [ACE15-BLOG]. For the 1.0 model the docs say that for instrumental music the lyrics field can name instruments instead [ACE1-DOC]; the 1.5 blog shows three instrumental examples (synth-wave, "Meditative Roller", progressive house) without saying how they were prompted [ACE15-BLOG]. How an instrumental piece is best asked for in 1.5 is therefore something to find out in the template (§6).

**Editing.** The model has cover, repaint and vocal-to-BGM [ACE15-PAPER], but in ComfyUI cover and repaint are listed as not yet supported [ACE15-DOC]. Community packs claim to add them (§4.3). LoRA training is supported: "8 songs, 1 hour on 3090 (12GB VRAM)" [ACE15-GH], which is a way to pull the model toward a medieval or folk register with music one has the rights to.

**Licence and data.** Code MIT [ACE15-GH]; the model card says "License: MIT" and "You can strictly use the generated music for commercial purposes" [ACE15-HF]. Training data, by the card: "a massive, legally compliant dataset" of professionally licensed tracks, public-domain and royalty-free music, and synthetic audio made from MIDI [ACE15-HF]. No dataset is named, so this is a statement, not a proof. A community discussion on the weights repository says it holds no licence file **(secondary, from a search result; the discussion itself was not read)** [ACE15-HF-DISC].

**Maintained.** 16.3k stars, 1,411 commits, XL released 2026-04-02 [ACE15-GH]. ComfyUI v0.38.0 (2026-09-29) added "CUDA graphs and the memory compiler on the autoregressive model" for it [COMFY-CHANGELOG].

**Limits.** Sample rate and channels were not found in any primary source read. Quality for orchestral and folk instrumentals is not verified. The paper's claim of "quality beyond most commercial music models" is the authors' own [ACE15-PAPER].

### 3.2 Stable Audio 3 (Small-Music, Small-SFX, Medium)

**What it is.** Stability AI's audio family of May 2026: a latent diffusion transformer over a "semantic-acoustic autoencoder", conditioned on text through T5Gemma, post-trained adversarially to run in 8 steps [SA3-HF-M] [SA3-PAPER]. Four models; Small-SFX, Small(-Music) and Medium have open weights, Large (2.7B) is API and enterprise only [SA3-NEWS] [SA3-GH].

| Model | Parameters | Longest | Hardware | Peak VRAM (H200) | Time (H200) |
|---|---|---|---|---|---|
| Small-Music / Small-SFX | 433M | 120 s | CPU | 1.69–2.40 GB | 0.45 s for 120 s |
| Medium | 1.4B | 380 s | GPU (CUDA) | 5.07–6.52 GB | 1.31 s for 380 s |

All from [SA3-GH]. The Hugging Face card of Medium shows "2B params" [SA3-HF-M] and that of Small-Music 0.6B [SA3-HF-S]; the difference to 1.4B and 433M is probably the autoencoder and text encoder counted in, but no source says so. The autoencoder is "stereo, 44.1 kHz" [SA3-GH].

**In ComfyUI.** Native from v0.22.0, announced 2026-05-21 [SA3-BLOG]. Files: `stable_audio_3_medium.safetensors` and `stable_audio_3_medium_base.safetensors` (9.22 GB each), `stable_audio_3_small_music*.safetensors` and `stable_audio_3_small_sfx*.safetensors` (2.27 GB each) in `models/checkpoints/` [SA3-FILES], with `t5gemma_b_b_ul2.safetensors` as the text encoder and `qwen3.5_2b_bf16.safetensors` for the prompt expansion of the Medium workflow [SA3-DOC].

- The **Medium** workflow takes a short idea, a duration, a seed, a category (Music, Instrument, SFX, One-shot) and a `use_reprompt` toggle: a Qwen model expands the idea into a full prompt [SA3-DOC].
- The **Medium Base** workflow takes a complete prompt, a duration and a seed, with no expansion [SA3-DOC]. For a text written from game data this is the one to use: the prompt is already complete, an extra language model is one more thing in VRAM, and its rewrite is one more source of drift between two runs.
- The generation sits in "a dedicated subgraph node" [SA3-DOC]. Whether a subgraph exports cleanly to the API format with its inputs reachable was not verified (§6).

**Prompting.** Descriptive text; the maker's examples include a tempo in BPM [SA3-HF-M]. No lyrics, no vocals as a goal: this is the only family here that is a text-to-audio model first, which fits instrumental background music and ambience.

**Editing.** The model supports inpainting, "enabling targeted audio editing and the continuation of short recordings" [SA3-HF-S], and Stability names single-segment and multi-segment editing and "causal continuation" [SA3-NEWS]. ComfyUI's own docs describe text-to-audio only [SA3-DOC] [SA3-BLOG]. A community pack adds audio-to-audio, inpaint regions and continuation on top of the core nodes, with no new dependencies, MIT, 4 stars [NODE-SA3EDIT]. Continuation is the obvious route to pieces longer than 6:20 and inpainting a possible route to a loop seam (§6).

**Licence and data.** The Stability AI Community License: free for "researchers, developers, small businesses, and creators with less than $1M in annual revenue", commercial use included, and "as between you and Stability, you own outputs" [STAB-LICENSE]. Above USD 1M an Enterprise licence is needed [STAB-LICENSE]. The licence page also speaks of registering commercial use with Stability [STAB-LICENSE]: read that clause in the original before release. The T5Gemma text encoder is redistributed under the Gemma Terms of Use [SA3-HF-M]. Training data: "All Stable Audio 3.0 models are trained on fully licensed data" [SA3-NEWS]; the card counts 1,278,902 recordings, 806,284 from AudioSparx and 472,618 from Freesound (266,324 CC0, 194,840 CC BY, 11,454 CC Sampling+), with music filtered by tagging and a copyright review [SA3-HF-M].

**Limits.** No VRAM figure for ComfyUI itself; the H200 figures come from Stability's own tools [SA3-GH]. Stability says only that the open weights "can run on consumer-grade hardware" [SA3-HF-M]. The predecessor's card admits it was "better at sound effects and field recordings than at music" [SAO-HF]; whether Medium has closed that gap for orchestral and folk music must be heard.

### 3.3 ACE Music V1 Flash

**What it is.** A new open-weights music model from ACE (the makers of ACE-Step), built on Qwen3.5 2B "modified into a looped transformer", which writes a score in ABC notation first and the audio after [FLASH-DOC] [FLASH-HF]. It lists ACE-Step 1.5 among the works it builds on [FLASH-GH].

**In ComfyUI.** Native from v0.49.0, 2026-12-15 [COMFY-CHANGELOG]. One file, `ace_music_v1_flash_int8_convrot.safetensors`, 6.92 GB, in `models/checkpoints/` [FLASH-DOC]. Nodes [COMFY-ACE-SRC] [FLASH-DOC]:

- `AceMusicFlashGenerateABC`: caption, lyrics, duration (up to 600 s), seed → an ABC score and a YAML plan (bpm, key, metre, language).
- `TextEncodeAceMusicFlash` ("Generate Music"): caption, lyrics, duration, seed, the score and the plan, either supplied or generated → conditioning and the real length in seconds.
- `EmptyAceMusicFlashLatentAudio`, then a KSampler, which "has its own waveform seed" [FLASH-DOC].

So the score and the plan are plain text between two nodes. That is interesting for this project beyond the audio: a tune can be stored as text, edited, and rendered again, and bpm and key can be set from game data. Not supported in the ComfyUI graph: reference audio, voice clone, section repaint, streaming, stems [FLASH-DOC].

**Capabilities.** Up to 10 minutes, 48 kHz stereo, vocals in 30 languages, and "Empty lyrics produce an instrumental track" [FLASH-DOC]. A 3 min 40 s song in 55 s; from 8 times faster than playback on an RTX 5090 to 1.2 times on a 16 GB Radeon [FLASH-GH].

**VRAM.** "about 13 GB of disk, from 8 GB of GPU memory"; the INT8 build is meant for cards of 10 to 20 GB, INT4 for 8 GB or less [FLASH-HF]. ComfyUI ships the INT8 build [FLASH-DOC]. No figure for ComfyUI itself.

**Licence** (the ACE Music v1 Flash Community License, as relayed) [FLASH-LICENSE]:

- Commercial use is allowed. "We claim no rights in Outputs."
- Above USD 500,000 of annual revenue: tell the licensor in writing within 30 days; existing uses may go on for 90 days, then a separate licence is needed.
- Offering the model as a service whose main purpose is generating music needs a separate licence at any revenue. Excepted is music generated as part of a product whose main purpose is something else, "such as a game".
- A product offered to others that uses the model must show "ACE Music" with a link where users create or play music. "You do not have to add the link to individual Outputs such as audio files."
- The model and its outputs must not be used to train another AI model.
- For this project the reading matters: if the pieces are generated on the developer's machine and the game ships audio files, only the output clauses apply; if a released game generated music itself, the attribution clause would apply. Have the text read properly before release.

**Data.** No training-data statement on the model card or the repository [FLASH-HF] [FLASH-GH]. That is the weak point beside the age.

### 3.4 MiniMax Music 3

**What it is.** A hierarchical autoregressive song model: an 8B global LLM (from Qwen3-8B), a 0.6B local LLM, a 2.4B flow-matching model and a 123M VAE decoder [MM3-HF]. Output 32 kHz, 16-bit stereo, up to about five minutes [MM3-DOC].

**In ComfyUI.** Native from v0.33.1, 2026-08-13 [COMFY-CHANGELOG]. Files: a diffusion model in FP16 or in INT8 "for low VRAM", an INT8 text encoder and a VAE; inputs `max_duration` (template default 60, about 300 supported), `seed` ("fixed seed reproduces a song") and `tiled_decode` to cut VRAM [MM3-DOC].

**VRAM.** "The full precision fits under 24GB of VRAM"; about 22 GB with CPU offloading; layer-by-layer streaming allows 8 GB cards [MM3-HF]. ComfyUI gives no figure: "Longer songs take more time and VRAM" [MM3-DOC]. On 16 GB this means the INT8 files, offload, and no room for anything else while it runs.

**Prompting.** A structured caption (global metadata, vocal details, arrangement) and lyrics with section tags, among them [Instrumental] and [Solo] [MM3-DOC]. An instrumental rock example exists [MM3-BLOG], but no instrumental-only mode is described: it is a model for songs.

**Licence.** MiniMax-Music3 Community License: commercial use allowed; above USD 20M of yearly revenue a written authorisation is needed; commercial products must "prominently display" the name "MiniMax-Music3" on their user interface; an acceptable use policy; no clause on who owns outputs [MM3-LICENSE]. Training data: not stated [MM3-HF] [MM3-DOC].

**Verdict.** The strongest claim to vocal quality among the native models (Comfy's own headline calls it state of the art [MM3-BLOG]), and the worst fit here: heavy, lyric-driven, 32 kHz, with a display duty.

### 3.5 YuE2

A 3B lyrics-to-song model from Multimodal Art Projection: style and lyrics in, a full song with vocals out, with an optional ABC plan and a cover workflow; native from ComfyUI v0.36.0, up to 900 s, not on Comfy Cloud [YUE2-DOC]. 48 kHz stereo, a 3.6-minute song in 71 s on an RTX 4090 with a peak of 11.18 GiB [YUE2-HF]. The weights are "CC BY-NC 4.0" [YUE2-HF]: non-commercial, so it is out for a released game, whatever its quality.

---

## 4. The rest, briefly

### 4.1 Older native models

- **ACE-Step 1.0 (3.5B)**: native, Apache 2.0, tags and lyrics, audio-to-audio editing through the denoise of a KSampler [ACE1-DOC]. Kept in the templates, including an "ACE-Step v1 Text to Instrumentals Music" workflow [COMFY-TEMPLATES]. Use 1.5 instead.
- **Stable Audio Open 1.0**: 1B, up to 47 s, 44.1 kHz stereo, trained on 486,492 CC recordings from Freesound and the Free Music Archive, "cannot generate realistic vocals", better at sound effects than music [SAO-HF]. ComfyUI's `EmptyLatentAudio` still defaults to 47.6 s for it [COMFY-AUDIO-SRC]. **Stable Audio Open Small**: 0.5B, 11 s [SAOS-HF]. Both superseded by Stable Audio 3, whose Small alone reaches two minutes [SA3-BLOG].

### 4.2 Models with community nodes only

- **MusicGen, MAGNeT, JASCO (Meta AudioCraft)**: code MIT, weights CC BY-NC 4.0 [AUDIOCRAFT]. MusicGen: 300M to 3.3B, 32 kHz, stereo variants, trained on 20K hours of licensed music, no realistic vocals [MUSICGEN-HF]. Nodes: `eigenpunk/ComfyUI-audio` (GPL-3.0, 107 stars, the author says they cannot continue it) [NODE-EIGENPUNK]; `ComfyUI-MusicGen-HF` and `comfyui-sound-lab` **(secondary)** [SEARCH-MUSICGEN]. Non-commercial weights rule it out.
- **HeartMuLa**: code and weights Apache 2.0 since 2026-01-20; 3B released, 7B not; 48 kHz stereo codec; default length 4 minutes; no VRAM figure and no training-data statement [HEART-GH]. Node `benjiyaya/HeartMuLa_ComfyUI`: Apache 2.0, 437 stars, "now able to load with 12GB VRAM", BF16 "Optimized for 16GB" [NODE-HEART]. A song model; nothing it does for instrumental music that a native model does not.
- **SongGeneration / LeVo (Tencent)**: the GitHub page returned 404 and the Hugging Face page 401, so everything is **(secondary)**: base-full 12G/18G and v2-large 22G/28G of GPU memory, 4 m 30 s, licence "in the LICENSE file" without a name [SEARCH-SONGGEN]. Node `smthemex/ComfyUI_SongGeneration`: "you can try VRAM>12G", the large model may run out of memory on 12 GB, 24.4 GB on disk [NODE-SONGGEN]. Too heavy and unclear.
- **SongBloom**: the GitHub page returned 404. **(secondary)**: 2B, 2 m 30 s, needs lyrics and a 10-second reference clip; a mirror says the authors deleted the official repositories; licence reported as Apache 2.0 by one mirror and non-commercial by others [SEARCH-SONGBLOOM]. Ruled out.
- **DiffRhythm 2**: code and weights Apache 2.0; lyrics plus reference audio; "Instrumental music generation" is an open TODO; no VRAM figure; 187 stars [DR2-GH]. Node `billwuhao/ComfyUI_DiffRhythm2`: Apache 2.0, 9 stars, length 10–500 s, a seed [NODE-DR2]. For DiffRhythm 1, a search result reports a VAE under the Stability licence and a non-commercial style encoder **(secondary)** [SEARCH-DR].
- **InspireMusic** (Alibaba): code Apache 2.0, licence of the weights not stated; 30 s, or "several minutes" for the Long variant; 25 stars [INSPIRE-GH]. No ComfyUI node was found.
- **AudioLDM 2 music**: CC BY-NC-SA 4.0, 2023 [ALDM2-HF]. **Riffusion v1**: a Stable Diffusion 1.5 fine-tune that paints spectrograms, 2022 [RIFF-HF]. Both obsolete here.
- **YuE (v1)**: superseded by YuE2 [YUE2-HF]; not looked at further.

### 4.3 Community nodes around the native models

- **Stable Audio 3 editing**: `pavel-zinchenko/comfyui-stable-audio-3-edit`, MIT, 4 stars: audio-to-audio, inpaint regions and continuation using the core loader, sampler and decoder [NODE-SA3EDIT]. Small and young; read its code before relying on it.
- **ACE-Step 1.5 cover, repaint, extend**: `ace-step/ACE-Step-ComfyUI` (MIT, 91 stars) does not run in ComfyUI's process: its node calls the ACE-Step API, either the maker's cloud with a key or a separately started local server [NODE-ACE-OFFICIAL]. Other packs (`ComfyUI-AceMusic`, `starsFriday/ComfyUI-ACEStep`) claim the full feature set **(secondary)** [SEARCH-ACE-NODES].

### 4.4 Ambience and sound effects (side note)

- **Stable Audio 3 Small-SFX**: native, "sound effects and short ambiance, up to 2:00", "Small enough to run on CPU" [SA3-DOC], same licence and data as §3.2. The natural choice for wind, a market, a forest, beside the music.
- **MMAudio**: video and/or text to audio, about 6 GB, trained at 8 s; weights CC BY-NC 4.0, and "We do not guarantee that the pre-trained models are suitable for commercial use" [MMAUDIO]. Not for a released game.

### 4.5 Symbolic (MIDI) approaches

Not researched. **[not verified]**: a symbolic route (generate notes, render with a soundfont or sampled instruments) would give exact loops, exact reproducibility and no licence question about the audio model, at the cost of a second toolchain outside ComfyUI. The nearest thing inside ComfyUI is the ABC score of ACE Music V1 Flash (§3.3) and of YuE2 (§3.5), which is symbolic planning for an audio model, not a MIDI renderer.

---

## 5. How audio comes out of ComfyUI through the API

All of this is from the ComfyUI source and server docs, as of master on the research date.

**The save nodes** [COMFY-AUDIO-SRC]:

| Node | Format | Options | Note |
|---|---|---|---|
| `SaveAudioAdvanced` | flac, mp3 or opus | mp3: V0, 128k, 320k; opus: 64k to 320k | the current one |
| `SaveAudio` | FLAC | — | marked deprecated in master |
| `SaveAudioMP3` | MP3 | V0, 128k, 320k | marked deprecated |
| `SaveAudioOpus` | Opus | 64k, 96k, 128k, 192k, 320k | marked deprecated |
| `PreviewAudio` | FLAC | — | writes to the temp folder, not to output |

- Every save node takes `audio` and `filename_prefix`, default `"audio/ComfyUI"`, so files land in `ComfyUI/output/audio/` [COMFY-AUDIO-SRC] [ACE1-DOC]. The file name is `<prefix>_<counter:05>.<format>` [COMFY-UI-SRC].
- FLAC and MP3 keep the sample rate of the model; Opus is resampled to one of 8, 12, 16, 24 or 48 kHz [COMFY-UI-SRC]. FLAC is lossless: store that and convert later if a smaller file is wanted.
- The workflow is embedded in the file as metadata (the `prompt` and the `extra_pnginfo`), unless ComfyUI runs with metadata disabled [COMFY-UI-SRC]. A stored piece therefore carries what it was made from, which is a second copy of what the project's text file beside a picture holds.
- The templates differ: the MiniMax template saves MP3 through `SaveAudioAdvanced` [MM3-DOC]. An exported workflow may hold a deprecated node; it still works, but a new export is the place to switch to `SaveAudioAdvanced` with `flac`.

**The round trip** [COMFY-ROUTES] [COMFY-SERVER-SRC] [COMFY-UI-SRC]:

1. `POST /prompt` with the API-format workflow under `prompt` (and optionally a `prompt_id` and a `client_id` in `extra_data`) → a `prompt_id`.
2. Wait: poll `GET /history/{prompt_id}`, or listen on `/ws`.
3. In the history, the output of the save node is `{"audio": [{"filename": ..., "subfolder": ..., "type": ...}]}`: the same shape as `images`, under the key `audio`.
4. `GET /view?filename=...&subfolder=...&type=output` returns the file; the content type is guessed from the file name.

- `POST /free` with `unload_models` and `free_memory` empties the VRAM, for the moment before or after a piece when the image model must come back [COMFY-SERVER-SRC].
- A reference audio file goes in through `POST /upload/image`: the route checks neither extension nor type, only that the form field is named `image` [COMFY-SERVER-SRC]. `LoadAudio` then reads it from the input folder [COMFY-AUDIO-SRC].
- Core audio nodes that help without a custom node: `TrimAudioDuration`, `AudioConcat`, `AudioMerge`, `AudioAdjustVolume`, `SplitAudioChannels`, `JoinAudioChannels`, `EmptyAudio`, `AudioEqualizer3Band`, `VAEDecodeAudioTiled`. There is no resample, loop or crossfade node [COMFY-AUDIO-SRC].

This is the same mechanism the existing picture and text workflows use, so the existing client needs one more output key (`audio`) and nothing else. That last sentence is my reading of the source, not a tested fact.

---

## 6. Not verified, and open questions

**Not verified in this pass**

1. **Quality for this register.** Nothing was heard. Whether ACE-Step 1.5, Stable Audio 3 Medium or ACE Music V1 Flash makes a convincing lute, hurdy-gurdy, choir pad or small orchestra is unknown. No independent listening test was found or looked for.
2. **VRAM inside ComfyUI.** Every VRAM figure is the maker's, from the maker's runtime. ComfyUI's docs give none for any music model, apart from "under 4 GB" for the ACE-Step DiT alone [ACE15-DOC].
3. **Staying loaded beside the image model.** That ComfyUI swaps models by itself when VRAM runs short is general knowledge about ComfyUI and was **[not verified]** here; the changelog only shows that "dynamic VRAM" exists and is maintained [COMFY-CHANGELOG]. By the numbers, Stable Audio 3 Small (about 2 GB) and Medium (about 6 GB) could share a 16 GB card with a small image model, and ACE-Step with its planner or MiniMax could not. Measure it.
4. **Reproducibility.** Every workflow has a seed, and MiniMax's doc says a fixed seed reproduces a song [MM3-DOC]. No source promises the same samples after a ComfyUI update, on another GPU, or with another quantisation. ComfyUI changed the ACE-Step and YuE2 runtimes during 2026 [COMFY-CHANGELOG], which is exactly the kind of change that can move an output.
5. **Sample rate and channels of ACE-Step 1.5**: not in any source read.
6. **Looping.** Comfy's docs call Stable Audio 3 Small-Music a model for "short music loops" [SA3-DOC], and the ACE-Step paper speaks of "short loops" [ACE15-PAPER], but no source says the end of a piece meets its start.
7. **API-format export of the newest templates.** The Stable Audio 3 template wraps generation in a subgraph [SA3-DOC]; whether the exported API JSON exposes prompt, duration and seed as settable inputs was not tested.
8. **Licence details.** The clauses in §3 were relayed by a summarising tool. The registration wording on Stability's licence page, the "no licence file" remark on the ACE-Step weights, and the licences of SongGeneration and SongBloom are all unresolved.
9. **Last commit dates** of most repositories: the fetched pages did not show them. Stars and release notes are given instead.
10. **Parameter counts disagree** between sources for Stable Audio 3 (1.4B against "2B"), YuE2 (3B against 4B) and MiniMax (the card's "2B" against the listed parts) [SA3-GH] [SA3-HF-M] [YUE2-DOC] [YUE2-HF] [MM3-HF].

**Open questions for the project** (my judgement)

1. **Which model sounds right?** A listening test settles it: ten prompts from real game data (a forest hamlet, a harbour city, a mountain wonder), each on ACE-Step 1.5 turbo, Stable Audio 3 Medium Base and, later, ACE Music V1 Flash, at 90 to 120 seconds.
2. **How is a loop made?** Options, none tested: crossfade the tail into the head outside ComfyUI (a few lines of code on a FLAC); generate with an intro and an ending and play pieces in rotation with silence between, which needs no loop at all and may suit a place better; or close the seam with Stable Audio 3 inpainting through the community pack [NODE-SA3EDIT].
3. **What makes a piece "the same again"?** As with the pictures: store the file, and beside it the text, the workflow, the seeds (two for ACE-Step and for Flash), the checkpoint file name and the ComfyUI version. Treat a regenerated piece as a new piece unless a test shows otherwise.
4. **How long should a piece be?** ACE-Step's own advice is 90 to 120 seconds for consistency [ACE15-BLOG]. Several two-minute pieces per kind of place may serve better than one of six minutes.
5. **One model or two?** Stable Audio 3 Small-SFX for ambience plus one music model is a natural pair, with one licence to read for the first.
6. **Is the training-data statement good enough for a release?** Stable Audio 3 names its sources and counts [SA3-HF-M]; ACE-Step 1.5 describes categories [ACE15-HF]; Flash and MiniMax say nothing. If this matters for a storefront's AI disclosure, it favours Stable Audio 3.

---

## 7. Sources

All read on 2026-12-19 unless noted.

**ComfyUI**

- [COMFY-README] ComfyUI README, the list of supported audio models: <https://github.com/comfyanonymous/ComfyUI> (raw: <https://raw.githubusercontent.com/comfyanonymous/ComfyUI/master/README.md>)
- [COMFY-CHANGELOG] ComfyUI changelog (first 100,000 characters read, back to about v0.27): <https://docs.comfy.org/changelog>
- [COMFY-TEMPLATES] Comfy workflow library, tag text-to-audio: <https://comfy.org/workflows/tag/text-to-audio/>
- [COMFY-ACE-SRC] `comfy_extras/nodes_ace.py`: <https://raw.githubusercontent.com/comfyanonymous/ComfyUI/master/comfy_extras/nodes_ace.py>
- [COMFY-AUDIO-SRC] `comfy_extras/nodes_audio.py`: <https://raw.githubusercontent.com/comfyanonymous/ComfyUI/master/comfy_extras/nodes_audio.py>
- [COMFY-UI-SRC] `comfy_api/latest/_ui.py` (AudioSaveHelper, PreviewAudio): <https://raw.githubusercontent.com/comfyanonymous/ComfyUI/master/comfy_api/latest/_ui.py>
- [COMFY-SERVER-SRC] `server.py` (the routes): <https://raw.githubusercontent.com/comfyanonymous/ComfyUI/master/server.py>
- [COMFY-ROUTES] Server routes in the docs: <https://docs.comfy.org/development/comfyui-server/comms_routes>
- Docs index, used to find pages: <https://docs.comfy.org/llms.txt>

**ACE-Step and ACE Music**

- [ACE1-DOC] ComfyUI tutorial, ACE-Step 1.0: <https://docs.comfy.org/tutorials/audio/ace-step/ace-step-v1>
- [ACE15-DOC] ComfyUI tutorial, ACE-Step 1.5: <https://docs.comfy.org/tutorials/audio/ace-step/ace-step-v1-5.md>
- [ACE15-BLOG] Comfy blog, ACE-Step 1.5 (2026-02-03): <https://blog.comfy.org/p/ace-step-15-is-now-available-in-comfyui>
- [ACE15-GH] ACE-Step 1.5 repository: <https://github.com/ace-step/ACE-Step-1.5>
- [ACE15-HF] ACE-Step 1.5 model card: <https://huggingface.co/ACE-Step/Ace-Step1.5>
- [ACE15-HF-DISC] Discussion on the weights repository, seen in a search result only: <https://huggingface.co/ACE-Step/Ace-Step1.5/discussions/27>
- [ACE15-FILES] Comfy's repackaged files: <https://huggingface.co/Comfy-Org/ace_step_1.5_ComfyUI_files/tree/main/split_files/diffusion_models>
- [ACE15-PAPER] ACE-Step 1.5, arXiv 2602.00744 (abstract): <https://arxiv.org/abs/2602.00744>
- [FLASH-DOC] ComfyUI tutorial, ACE Music V1 Flash: <https://docs.comfy.org/tutorials/audio/ace-music/ace-music-v1-flash>
- [FLASH-HF] ACE Music V1 Flash model card: <https://huggingface.co/ACE-Music/ACE-Music-V1-Flash>
- [FLASH-GH] ACE Music V1 Flash repository: <https://github.com/ACE-Music/ACE-Music-V1-Flash>
- [FLASH-LICENSE] ACE Music v1 Flash Community License: <https://huggingface.co/ACE-Music/ACE-Music-V1-Flash/blob/main/LICENSE>

**Stable Audio**

- [SA3-DOC] ComfyUI tutorial, Stable Audio 3: <https://docs.comfy.org/tutorials/audio/stable-audio/stable-audio-3.md>
- [SA3-BLOG] Comfy blog, Stable Audio 3 day-0 support (2026-05-21): <https://blog.comfy.org/p/stable-audio-3-day-0-support>
- [SA3-NEWS] Stability AI announcement (2026-05-20): <https://stability.ai/news-updates/meet-stable-audio-3-the-model-family-built-for-artistic-experimentation-with-open-weight-models>
- [SA3-GH] Stable Audio 3 repository (model table, VRAM, timings): <https://github.com/Stability-AI/stable-audio-3>
- [SA3-HF-M] Stable Audio 3 Medium model card: <https://huggingface.co/stabilityai/stable-audio-3-medium>
- [SA3-HF-S] Stable Audio 3 Small Music model card: <https://huggingface.co/stabilityai/stable-audio-3-small-music>
- [SA3-FILES] Comfy's repackaged files: <https://huggingface.co/Comfy-Org/stable-audio-3/tree/main/checkpoints>
- [SA3-PAPER] Stable Audio 3, arXiv 2605.17991 (abstract): <https://arxiv.org/abs/2605.17991>
- [STAB-LICENSE] Stability AI licence page: <https://stability.ai/license>
- [SAO-HF] Stable Audio Open 1.0 model card: <https://huggingface.co/stabilityai/stable-audio-open-1.0>
- [SAOS-HF] Stable Audio Open Small model card: <https://huggingface.co/stabilityai/stable-audio-open-small>
- [NODE-SA3EDIT] Community editing nodes for Stable Audio 3: <https://github.com/pavel-zinchenko/comfyui-stable-audio-3-edit>

**MiniMax Music 3**

- [MM3-DOC] ComfyUI tutorial: <https://docs.comfy.org/tutorials/audio/minimax/minimax-music-3.md>
- [MM3-BLOG] Comfy blog (2026-08-13): <https://blog.comfy.org/p/minimax-music-3-state-of-the-art>
- [MM3-HF] Model card: <https://huggingface.co/MiniMaxAI/MiniMax-Music3>
- [MM3-LICENSE] MiniMax-Music3 Community License: <https://huggingface.co/MiniMaxAI/MiniMax-Music3/blob/main/LICENSE>

**YuE2**

- [YUE2-DOC] ComfyUI tutorial: <https://docs.comfy.org/tutorials/audio/yue2/yue2.md>
- [YUE2-HF] Model card: <https://huggingface.co/m-a-p/YuE2-3B>

**Other models**

- [AUDIOCRAFT] Meta AudioCraft repository: <https://github.com/facebookresearch/audiocraft>
- [MUSICGEN-HF] MusicGen stereo large model card: <https://huggingface.co/facebook/musicgen-stereo-large>
- [HEART-GH] HeartMuLa heartlib: <https://github.com/HeartMuLa/heartlib>
- [DR2-GH] DiffRhythm 2: <https://github.com/ASLP-lab/DiffRhythm2>
- [INSPIRE-GH] InspireMusic: <https://github.com/FunAudioLLM/InspireMusic>
- [ALDM2-HF] AudioLDM 2 music: <https://huggingface.co/cvssp/audioldm2-music>
- [RIFF-HF] Riffusion v1: <https://huggingface.co/riffusion/riffusion-model-v1>
- [MMAUDIO] MMAudio: <https://github.com/hkchengrex/MMAudio>

**Community nodes**

- [NODE-EIGENPUNK] <https://github.com/eigenpunk/ComfyUI-audio>
- [NODE-HEART] <https://github.com/benjiyaya/HeartMuLa_ComfyUI>
- [NODE-SONGGEN] <https://github.com/smthemex/ComfyUI_SongGeneration>
- [NODE-DR2] <https://github.com/billwuhao/ComfyUI_DiffRhythm2>
- [NODE-ACE-OFFICIAL] <https://github.com/ace-step/ACE-Step-ComfyUI>

**Search results used as secondary sources** (the pages behind them were not read, or could not be)

- [SEARCH-SONGGEN] SongGeneration / LeVo. Tried and failed: <https://github.com/tencent-ailab/SongGeneration> (404), <https://huggingface.co/tencent/SongGeneration> (401). Seen in results: <https://huggingface.co/tencent/SongGeneration/blob/main/README.md>, <https://arxiv.org/html/2506.07520v3>
- [SEARCH-SONGBLOOM] SongBloom. Tried and failed: <https://github.com/tencent-ailab/SongBloom> (404). Seen in results: <https://huggingface.co/rtikw/SongBloom>, <https://huggingface.co/CypressYang/SongBloom>, <https://arxiv.org/html/2506.07634v5>, <https://comfy.icu/node/SongBloomGenerator>
- [SEARCH-DR] DiffRhythm 1 and its nodes: <https://github.com/ASLP-Lab/DiffRhythm>, <https://comfy.icu/extension/billwuhao__ComfyUI_DiffRhythm>
- [SEARCH-MUSICGEN] MusicGen nodes: <https://comfy.icu/extension/ebrinz__ComfyUI-MusicGen-HF>, <https://www.runcomfy.com/comfyui-nodes/comfyui-sound-lab/Musicgen_>
- [SEARCH-ACE-NODES] ACE-Step community packs: <https://comfy.icu/extension/starsFriday__ComfyUI-ACEStep>, <https://dev.to/genelab_999/comfyui-acemusic-the-first-full-implementation-of-ace-step-15-features-that-werent-yet-2kje>
