# CharKole Characters

## Overview
The CharKole Characters Unity package simplifies the workflow for creating player and enemy characters.
By using the base classes provided, you can simplify FPS game code significantly.

## Package Contents
- FPSCharacterMovement.cs
  - Base class for First Person player movement

## Usage
- PlayerMovement
```cs
// PlayerMovement.cs
using System;
using UnityEngine;
using CharKole.Characters.FPS;

// Create your own class that extends FPSCharacterMovement
public class PlayerMovement : FPSCharacterMovement<CharType, CharData>
{
    // Extend movement functionality here
}

// PlayerInputController.cs
using System;
using UnityEngine;
using CharKole.Characters.FPS;

// Create your own class that extends from FPSInputController and your own Movement class
public class PlayerInputController : FPSInputController<PlayerMovement>
{
    // ... Implement your own functionality here
}
```
