# Defense Script — Assignment 13

Speak slowly. This is about two to three minutes. Bracketed directions are actions, not spoken words.

[Open SampleScene and press Play. Show the main menu.]

Hello. This is my game, Pirate Bombs. For Assignment 13, I improved the game feel. I kept the original gameplay, mobile controls, sounds and save system. My game has three rounds. They use the same scene with different settings. Round three is called Captain Challenge.

[Start the game. Run, jump and land.]

The game already had dust for running, jumping and landing. It also had an explosion effect and screen shake. I kept these effects. I added a small particle effect when an enemy dies. There are now effects for five different gameplay events. I did not add pickup particles, victory particles or extra hit particles.

[Throw a bomb at an enemy.]

When the player or an enemy takes damage, the character flashes white for a short time. This uses my Hit Flash Shader Graph. The graph keeps the sprite texture and its transparent background. After the flash, the normal appearance returns.

A successful bomb hit also stops the action for about 0.05 seconds. This makes the hit feel stronger. The effect uses real time. It cannot keep adding more time. Pause, restart, the menu and the result screen cancel it safely.

[Pause and show the Juice Effects toggle. Turn it OFF, resume and repeat an action. Then turn it ON and repeat.]

This switch is called Juice Effects. It controls particles, screen shake, hit flash, post-processing and hit stop. When it is off, movement, damage, sounds and level progress still work. The setting is saved, so it stays the same after a restart. This gives a clear Before and After comparison.

[Show JuiceEffects and its Volume in the Inspector after leaving Play mode.]

The Global Volume has Bloom, Color Adjustments and Vignette. I used small values to keep the game clear. Bloom adds a little light around bright areas. The colors are slightly warmer, and the edges are only a little darker.

[Show the FPS counter in Play mode, then pause and resume.]

The FPS counter shows real measured frame rate. It uses unscaled time, so it still updates while the game is paused. It is inside the safe area and below the menu button. The target is at least thirty frames per second on a real phone.

[Show the actual test report. Only show iPhone or Profiler evidence if you have captured it.]

The project includes automatic checks for the three rounds, settings and time restoration. Physical iPhone performance must be tested separately. I will use real phone and Profiler results for that evidence. Thank you.
