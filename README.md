# Sweet Tooth 🦷🍭

A candy-themed 3D survival arcade game made in Unity (C#) where you play a living tooth armed with a toothbrush. Fight off waves of unhealthy food, eat healthy food to restore your health, and defeat the Candy King.

> **Status:** Final version of our group project, made by a team of 3 in 2025 for the Digital Game Development and Application Fundamentals class at Üsküdar University. Any updates after this version are made by me individually.

## Features

- Third-person movement, jumping and melee combat in a 3D arena
- Two timed enemy waves, followed by a boss stage
- Three enemy types: cheesecake, hotdog and strawberry cake
- Enemies that find and chase the player using NavMesh
- Healthy food pickups that restore health
- Candy King boss with an intro dialogue and a minion wave; he can only be damaged once the minion wave ends
- Main menu, health display, wave timer, and win and lose screens

## My contributions

This was a group project, so not everything here is my work. I mainly worked on:

- Turning the original single-enemy game into a multi-wave survival game
- Wave spawning system with timed waves and configurable enemies
- Candy King boss sequence: dialogue, minion wave and vulnerability phase
- Enemy AI for enemies spawned during play, including automatic player tracking
- Mouse-controlled melee combat with hitbox damage
- Wave timer, wave name, and win and lose UI
- Integrating my teammates' scripts and assets, and debugging

The health system, health pickups and health display were originally developed by my teammate. I integrated and extended them to work with the waves, combat and boss.

## Known issues

- Enemies start spawning while the main menu is still open
- The replay button is not reachable after winning or losing
- The wave timer can be off-screen at some window sizes

## Built with

- Unity 2022.3 LTS (3D), C#
- NavMesh, Input System, TextMeshPro, Cinemachine and Post Processing packages
- Target platform: Windows PC
- Controls: WASD or arrow keys to move, Space to jump, left mouse button to attack

## Assets and credits

The 3D models and most of the art are third-party assets, not made by us:

- [Mr. Tooth](https://assetstore.unity.com/packages/3d/characters/mr-tooth-253767) by Southport Art Studio: player character and toothbrush
- [Little Friends - Cartoon Animals - Lite](https://assetstore.unity.com/packages/3d/characters/animals/little-friends-cartoon-animals-lite-262505) by Southport Art Studio: Candy King's cat and the strawberry cake
- [Food Pack | Free Demo](https://assetstore.unity.com/packages/3d/props/food/food-pack-free-demo-225294) by Mumifier Studio: sweets, food pickups and enemies
- [Hats Pack | URP](https://assetstore.unity.com/packages/3d/hats-pack-urp-163011) by Unity Technologies: crown and magician hat
- [Handpainted Grass & Ground Textures](https://assetstore.unity.com/packages/2d/textures-materials/nature/handpainted-grass-ground-textures-187634) by Chromisu: ground texture
- [Low Poly Wind](https://assetstore.unity.com/packages/vfx/shaders/low-poly-wind-182586) by Nicrom: grass
- [Simple FX - Cartoon Particles](https://assetstore.unity.com/packages/vfx/particles/simple-fx-cartoon-particles-67834) by Synty Studios: particle effects
- ["Chewing, Carrot, A.wav"](https://freesound.org/s/412068/) by InspectorJ on Freesound, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- ["arrow_damage.wav"](https://freesound.org/s/161098/) by braqoon on Freesound, CC0

The class version used "NOT CUTE ANYMORE" by ILLIT as background music. The song belongs to its owners and is not included in this repository.

## Opening the project

The Asset Store packs are not included because their licence does not allow sharing them publicly. To open the full project, use Unity 2022.3 and import the packs listed above. Without them, the player, enemies and most models will be missing from the scene.

© 2026 Zeynep Rana YILDIRIM and the Sweet Tooth team. All rights reserved. This repository is shared for portfolio purposes only. The code and other original work may not be copied, modified, reused or redistributed without written permission. Third-party assets belong to their creators and are covered by their own licences.
