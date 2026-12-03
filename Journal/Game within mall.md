
# Day 1 
## Game 
My game is inspired by Exit 8 in the game Exit 8 you are trying to find the exit on the 8th floor of the metro system however each floor from there has a difference that you must spot and if you do find something that isn't like the original floor you must go the other way, my game will take a little bit of a twist and instead of finding the odd one out, the player in my game will be cleaning the proper messes 

## Game Story?? 
my game will be set in a mall afterhours, the player is a janitor working the night shift at said mall, just like the main protagonist in exit just trying to get home, you are just trying to clean any mess that happens to be in the mall so you can go home, however certain messes look odd than the usual mess you see at the mall, after a while said strange mess disappears and you continue cleaning what you can clean 

## Game Mechanics? 
- regular messes that are safe to clean 
- messes that are questionable at best and probably shouldn't touch 
- and messes that you should DEFINETELY NOT TOUCH 
- an exit that brings you back to the other side 
- a mop that cleans the floor 
- a cleaning cloth that wipes the glass 
- a gun just in case 

# Day 2 

## Mall 
I am making the mall inside of blender, for simplicity and just to make it easier for myself I am making one of those small malls with few stores which will allow me to focus more on the game than the detail of the mall 

there will be various stores in the mall obviously however since were working the night shift only the bathroom is accessible and all the stores are closed 

## Stores 
- Bathroom near the exit 
- GoGames inspired by game stop: its a gaming/collectable store 
- Clothing: A clothing brand store that sells Clothes 
- Doohickeys and Doodads: originally supposed to be a gadget and what not store but decided to make it into a drawer/closet store 
- The Ridiculous Store: originally supposed to be a bathroom store now its a couch store 
- Teddy's knots, clots, and pots: basically the name 
- Bish Bash Bosh:  a bed store 
- RedNeglect: inspired by bluenotes, a clothing store 
- the goblin shack: NERD STORE 
- Fake Real Doors?: Inspired by that one rick and morty interdimensional cable episode: https://www.youtube.com/watch?v=6h58uT_BGV4
# Day 3 

adding model to unity 

adding various assets and textures that were either used in the walking sim or new to this game in particular.
speech bubbles if possible 

added appliances and what not inside the stores to give them more personality, rather than leaving them empty 

as a new story line this can be a failing mall and its your last night shift in this mall, but the mall doesn't want you to leave or whatever 


# Day 4 

- added materials to each store and mall itself completing the customization of the mall 
- on the next day I will be coding in everything that I can code in.  
- as well as adding sounds so the atmosphere isnt a quite game 

## things that will be in the game 

- looping mechanic (Duh)
- cleaning 
- main menu 
- objective and if objective not met you LOOP right back to where you're started 
- "weapon wheel" if possible 
- "dialogue"
- a loop mechanic where the mall Wont let you out until you finish cleaning it 
- different messes where they can send you back if you "clean" them 
- something happens?!? 
 
# day 5 

I have finished the malls interior finally ending that section of the game

currently adding the mechanics that I said so far everything is working properly however I will have to add more to the game as to make it stand out but the way it is right now is fine with me 

## things added

- looping mechanic (Duh)
- cleaning 
- objective and if objective not met you LOOP right back to where you're started 
- a loop mechanic where the mall Wont let you out until you finish cleaning it 
- different messes where they can send you back if you "clean" them 
- something happens?!? 

## things to add 

- main menu 
- Mop 
- bathroom section so you can also clean in the bathroom instead of just the mall 
- anything else I can think of 


# Day 6 

## Nov. 29 — stain gameplay, spawning, counter, exit, and clock

- Added stain tracking: active stains, when they appeared, whether they had been interacted with, and when their first interaction happened. Added events and count/state accessors in `Stain_system.cs`.
- Implemented the initial stain interactions and attached scripts to their prefabs:
    - Regular stains could be cleaned and counted.
    - Bad stains sent the player to `Entrance`.
    - Evil stains reset progress and restarted the scene.
    - The stain interaction key was initially **E** and later changed to **F**.
- The stain lifetime behavior changed over time. The initial request included a 15-second bad-stain lifetime and a 10-second Evil-stain delay. The Evil-stain delay was later removed in favor of an immediate restart. The bad/other lifetime behavior was also revised later into stain-stage progression.
- Added a spawner using the mall BoxCollider, with stains placed at Y = `0.5000035`. It started with 5 regular, 2 bad, and 1 Evil stain, then changed to ongoing random spawning every 5–10 seconds, capped at 8 active stains. Updated `StainSpawner.cs` and the `Controller Playground scene`.
- Fixed scene references that had pointed at prefab assets instead of the prefab root GameObjects.
- Added the top-right cleaned-stain counter and the 20-stain requirement. Bad/Evil stains and blocked-exit attempts reset progress according to the behavior requested at the time. Updated `stain_counter.cs`, `mall_exit.cs`, and the stain system.
- Increased Bad/Evil spawn weights for every 5 regular stains cleaned.
- Added the in-game 12:00 AM–6:00 AM clock, taking six minutes of gameplay to reach 6:00 AM. A failed timeout resets the clock and progress and returns the player to their starting position. Bad/Evil resets and blocked exits were also wired to reset the clock.
- Added the initial victory overlay. At that stage, reaching 20 cleaned stains triggered it immediately; this was changed in the latest work so victory happens at the exit instead.
- Located and summarized the earlier exit-related requests when asked.

## Dec. 1, afternoon — `other_stain`, mop attempt, bathroom spawning

- Added `other_stain` to the scene and spawner. It was first configured to spawn at the same weight as regular stains, and its interaction behavior was later refined.
- Tried implementing a Russian mop pickup: pick it up with **F**, display it as held, and require it to clean stains. Fixed the prefab reference twice while investigating it. You then asked to undo the mop work; the pickup, held-item, and cleaning-gate changes were removed. The existing mop placeholder was left in place.
- Added bathroom spawning: initially, 25% of stains were selected for the bathroom, with the remaining spawns still using the mall area. The first implementation sampled the bathroom’s renderer bounds, which are rectangular and do not match irregular corners.

## Dec. 1, evening — menus, pause screen, controls, and screen overlays

- Added a main menu with the `Midnight_Clean` title and a Play button. The game stays frozen until Play is pressed; mouse capture was adjusted so it would not interfere with the button. See `MainMenu.cs` and `FPInputManager.cs`.
- Added Escape-to-pause/resume behavior, a PAUSED heading, Play and HowToPlay buttons, a separate instructions screen, and a Back button in `PauseMenu.cs`. The “Click to explore” text was removed. A pause-layout centering change was made and then undone; later, button/title placement was adjusted to match the main-menu layout.
- Made the main menu fully black instead of transparent so the game is hidden before Play.
- Fixed a missing jump-audio reference fallback in `FPJumping.cs`.
- Changed interacting with Evil stains to show the main menu and reload the scene.
- Added broom and iPod hand overlays during active gameplay, hid them on menus/pause, and lowered them so they would not look cut off. Implemented in `MOP.cs` and `Ipod.cs`.
- Changed stain interaction from **E** to **F**, updated the instructions, and added a “Press F to clean stain” prompt when aiming at a stain. **E** remains used for music track control.
- The attempt to remove the entire PlaygroundInstructions overlay was later undone. You also asked where HowToPlay text is edited; it is in the instruction string in `PauseMenu.cs`. The latest recorded instructions-screen update added spacing and a scrollable area.

## Dec. 1, evening/night — music, sound assignments, and stain tuning

- Added five-track music controls in `Music.cs`:
    - Left-click plays; right-click stops.
    - **E** advances and **Q** goes back.
    - Only the five requested song-folder tracks were assigned; an older elevator-music source was disabled.
    - Other sounds are muffled during music and restored afterward.
    - Music does not start or respond to controls while paused or at a zero-timescale menu, and stops on reset.
    - **Z/C** lower/raise volume in 10% steps, bounded between mute and full.
    - Assigned looping game audio plays when music is not playing; one-shot effects are left alone.
- Assigned left/right footsteps and jump/landing sounds in `FPFootsteps.cs`, `FPJumping.cs`, and the `player prefab`. Footsteps were made slightly louder; jump playback got a subtle boost; landing volume was unchanged.
- Assigned the `splash-wet.mp3` sound to regular-stain cleaning in `regular_stain.cs` and the `regular stain prefab`.
- Changed stain degradation from 15 seconds to 30 seconds. Regular → Other → Bad → Evil remains the progression.
- Increased regular-stain spawn weight from 5 to 10. The other-stain weight was not increased with it, so they are not currently equal-weight.
- Bad-stain interaction removes other non-regular stains while leaving regular stains.
- Other-stain interaction was refined to reset the timer and remove other non-regular stains; the interacted stain disappears and regular stains remain.
- Added a guaranteed-regular fallback so the spawner can replace an older Evil or other non-regular stain when needed.
- Evil stains got a 5% chance to revert to regular every 30 seconds and a 60-second expiration while in the Evil stage.
- Confirmed the maximum is 8 active stains and discussed how the regular-stain fallback prevents a soft lock.

## Dec. 1, late night into Dec. 2 — instruction cleanup, victory flow, sound reversals, bathroom shape

- PlaygroundInstructions removal was undone, restoring the overlay and generator hook. HowToPlay text was located in `PauseMenu.cs` and later spaced out for readability.
- Initially changed Evil-stain respawn audio from Re:Zero to `ahhyooaaawhoaaa.mp3`, then restored it to `rezero-respawn-sound-effect-(clean-perfect)-(320-kbps)-made-with-Voicemod.mp3` at your request.
- Changed the failed-reset assignment to Re:Zero too. **Current scene assignments for both `_failedResetSound` and `_respawnSound` point to Re:Zero.**
- Changed the win flow so cleaning 20 stains unlocks the exit but does not win by itself. Entering the exit at 20 triggers victory; an early exit still returns the player to Entrance and resets progress.
- Assigned **Chimes_2**, changed the win overlay to solid black, and set it to wait 20 real-time seconds before resetting progress, returning to the main menu, and reloading the scene. Updated `Win_screen.cs`, `Stain_system.cs`, and `mall_exit.cs`.
- For the irregular bathroom corners, kept the **25% bathroom / 75% mall** distribution. After you confirmed the bathroom has both colliders, updated `Bathroom.cs` and `StainSpawner.cs` to test bathroom candidates against its non-convex MeshCollider and retry points outside the mesh. The box collider remains the broad mall spawn area.

## Current validation and notes

- The latest C# build, after the bathroom MeshCollider change, succeeded with **0 warnings and 0 errors**. Earlier sessions also reported successful builds after their changes.
- I did not run the game in Unity Play Mode during the latest changes.
- No Git commits were made.
- A temporary mop asset-ID diagnostic script/log was used while fixing the mop prefab reference; the mop feature itself was later undone.
- One detail: a blocked exit resets progress and clock; the current code path does not itself play a sound on that exit attempt. The failed-reset sound is assigned to the 6:00 AM timeout path, while the respawn sound is used for other reset requests.


# Updated Lore 

You are a janitor working a night shift at a failing mall, on this particular night though, it seems like some force won't let you out of the mall unless you finish cleaning the mall 
any time you clean the wrong stain, try to leave the mall, or unable to finish the task, you get looped right back to the entrance of the mall and everything feels as if the night just restarted 
your goal clean the required stains and exit this mall so you can go home and be done with this looping nonsense 
clean the stains before 6:00 AM and you are out of there (From What I Heard)
