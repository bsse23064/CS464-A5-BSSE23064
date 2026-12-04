# CS464 Assignment 05 · Hafiz Azfar Umar Sheikh · BSSE23064

**Video (90–180 s):** [YouTube (unlisted) or Google Drive link]

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level    | Mood                      | Sun · intensity | Ambient | Fog · density   | Lamps · range | Lamp mode | Why                                                                                                                                                                                                                                                                    |
| -------- | ------------------------- | --------------- | ------- | --------------- | ------------- | --------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Menu (0) | a room with the lights on | #FFFFFF · 0.60  | #4A5568 | none            | —             | —         | Flat and bright so the menu reads clearly; no fog, no lamps, nothing to distract from the buttons.                                                                                                                                                                     |
| 1        | morning                   | #FFE9C8 · 1.10  | #6E86A8 | #9AA9BE · 0.000 | 1 · 6 m       | baked     | The tutorial level and the brightest of the five, so the player learns the controls with no fog. A warm low sun with cool blue ambient fills the shadows. The one lamp sits over the cyan goal pad and never moves, so Baked is free at runtime.                       |
| 2        | late afternoon            | #FFC178 · 0.95  | #5A6B8C | #C0B49E · 0.004 | 2 · 5 m, 4 m  | mixed     | Orange sun and a dusty haze (90% fogged at about 379 m, so only distant walls soften). The two lamps sit over the doorway and the far pad; Mixed lets them light the moving player through probes while the walls keep a baked bounce.                                 |
| 3        | night, by the fire        | #4A5A78 · 0.28  | #232C44 | #0E131C · 0.010 | 1 · 9 m       | realtime  | The darkest level (0.28), lit by one warm fire lamp with a wide 9 m range that flickers with Perlin noise. It is Realtime because the flicker changes every frame and the lamp must light the moving player and the pickups. Dark corners are deliberately left empty. |
| 4        | ice cavern                | #BFE6FF · 0.55  | #3E5C78 | #16324A · 0.020 | 1 · 7 m       | baked     | Cold blue-white sun and a dense blue fog (90% fogged at about 76 m) make the cavern feel enclosed. The cool tint contrasts with the warm levels. The lamp lights the central crossing and the door, and it is static, so Baked is cheap.                               |
| 5        | the storm                 | #C8CFDC · 0.50  | #55606E | #3A4048 · 0.030 | 1 · 12 m      | realtime  | Grey overcast sun and the heaviest fog (90% fogged at about 51 m) hide the far end of the long corridor and push the player toward what is lit. One wide 12 m lamp covers the doors and spinning hazards and stays Realtime so shadows move with the moving obstacles. |

## The door

|                     | Value                                                                                                  | Why                                                                                                                                                                                               |
| ------------------- | ------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Clips · swing       | Door_Open, Door_Close (keys reversed) · 0.6 s (36 frames) · 92°                                        | Close is Open's keys in reverse, so the motion is symmetric. 0.6 s is slow enough to read and fast enough that the player never waits. 92° clears the doorway without the leaf clipping the wall. |
| The curve           | An ease with a small overshoot: 68.7° at 0.15 s, 94.3° at 0.30 s, peak 96.9° at 0.38 s, settles at 92° | Most of the swing happens in the first quarter, so the door feels heavy. It passes its frame by 4.9° and settles back, instead of stopping dead like a linear clip.                               |
| Close delay · range | 1.5 s · 3 m                                                                                            | 3 m is about a door-width plus a step, close enough to use it. 1.5 s after the player leaves that range is long enough to walk through before it shuts.                                           |
| Blend · exit time   | 0.08 s · Has Exit Time at a clip's end only                                                            | A short blend removes the snap between states. Only Opening and Closing wait for their clip to finish. The other transitions react at once to the Open bool.                                      |
| Animation Events    | Door_Open 0.02 s `door-open` · Door_Close 0.58 s `door-shut`                                           | The latch lets go on frame 1 of Open, and the thud lands on frame 35 of Close as the door meets its frame. The events live in the clips, so the sound stays in sync at any frame rate.            |

## The pickup

| Spin · bob                                 | Phase across a row               | Pooled                 | Why                                                                                                                                                                                                           |
| ------------------------------------------ | -------------------------------- | ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians) | [pooled, 12 prewarmed] | 90° a second is one turn every 4 s at any frame rate, because it uses Time.deltaTime. 0.12 m reads as a bob without leaving the pickup's trigger. 1.1 rad between neighbours keeps a row visibly out of step. |

## The frame, in a development build

| Reading               | Before | After | Cause                        |
| --------------------- | ------ | ----- | ---------------------------- |
| Average frame         | 4.6 ms | [ms]  |                              |
| Worst frame           | 6.9 ms | [ms]  | [what made it]               |
| Batches               | 28     | [n]   | [batching, shared materials] |
| GC Allocated In Frame | 9277 B | [0 B] | [the pool]                   |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My sun is a Directional light in Realtime mode, because LevelLighting changes its colour and intensity at runtime. It has No Shadows, so it costs one per-pixel light and no shadow maps. My Level 3 lamp is Mixed: it adds baked bounce, which costs lightmap memory and a re-bake after any geometry change, and moving objects need Light Probes to receive it.
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The Open bool is the controller's only input: true plays Door_Open, false plays Door_Close. The script decides when, through one SetOpen method, and the Animator decides how. The ease and overshoot live in the clips on the Hinge, so I tuned them in the Animation window without recompiling. Animation Events fire the latch and thud on exact frames.
3. **What allocated in my Update, and what the fix was:** The Profiler's GC Alloc column showed [script name] allocating about [n] B per frame. It was [building a string every frame / calling Find or GetComponent]. I changed it to update only when the value changes, used SetText with placeholders, and cached references in Awake. FrameStats then read [n] B in a gameplay frame.
4. **My worst frame before the fix: what it was, what caused it, what it became:** Before the fix my worst frame was 6.9 ms against a 4.6 ms average, in a development build on Level 4. The Profiler spike was [GC.Collect / script name / physics]. After [your fix], the worst frame became [x] ms, and Batches fell from 28 to [n].
5. **What I cut, and why (Part D):** I left out a door-side lamp that fades up when the door opens. Part A already covers the level's light, and a lamp that changes with the door would fight the per-level look. The time went into measuring and fixing the frame instead.

## Credits

- [Sound or track] · [who made it] · [link] · [licence]
