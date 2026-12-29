# Prosthetic arm

Two concept designs for an above-elbow prosthetic arm, modelled in SOLIDWORKS 2026. The **ProArm** is powered from the fingertips to the upper arm. The **LiteArm** asks how cheap and easy to fix an arm can be.

**[Turn, bend and open the first versions in your browser](https://vanshsuri.tech/proarm.html)**

![The ProArm Mk2 in its pinch grip](cad/Pro_Mk2/Pictures/Grip_Pinch.png)

> This is a CAD study. No arm has been built. It has not been strength-tested, electrically tested or medically reviewed, and it is not safe to wear.

## The versions

| | First arm | ProArm | ProArm Mk2 | LiteArm | LiteArm Mk2 |
|---|---|---|---|---|---|
| Different parts | 71 | 142 | 251 | 45 | 59 |
| Pieces | 143 | 403 | 520 | 82 | 119 |
| Finger motors | In the forearm | In the forearm | In the palm | One, in the forearm | One, in the forearm |
| Wiring modelled | No | No | 59 wires and hoses | No | 8 wires |
| Open this file | `cad/ProstheticArm.SLDASM` | `cad/Pro/ProArm.SLDASM` | `cad/Pro_Mk2/ProArmMk2.SLDASM` | `cad/Lite/LiteArm.SLDASM` | `cad/Lite_Mk2/LiteArmMk2.SLDASM` |

## Why there is a Mk2

The first ProArm pulled its fingers with cords from motors in the forearm. Those cords had to cross a wrist that spins without a stop and a hand that comes off, which could not work.

In the Mk2, each finger has its own small motor and lead screw inside the palm. A nut slides along the screw and pulls the cord. Only a cable crosses the wrist, through a slip ring. The screw also locks itself, so the hand keeps its grip with the motors off.

![Mk2 with its covers off](cad/Pro_Mk2/Pictures/Service_CoversOff.png)

## The LiteArm

One motor closes all four fingers through a set of balancing bars, so they wrap around odd shapes without computer control. Every finger and the thumb use the same printed part, there is one screw size, and two rubber bands hold the lid on.

![The LiteArm Mk2 with its hand closed](cad/Lite_Mk2/Pictures/Hand_Closed.png)

## Do the numbers work?

These are calculated from published specs of similar parts, not measured on hardware. The full lists are in the electrical checks for the [ProArm Mk2](cad/Pro_Mk2/ELECTRICAL_CHECK.md) and [LiteArm Mk2](cad/Lite_Mk2/ELECTRICAL_CHECK.md).

| ProArm Mk2 | Estimate |
|---|---|
| Force at each fingertip | about 10 N at half stall |
| Time to close from flat open | about 2.3 s, slower than the roughly 1 s of commercial hands |
| Lift at the hand | about 1.1 kg, not counting the lift spring |
| Battery | 58 Wh, against about 43 Wh for a 16-hour day |
| Checks | 15 pass, 2 need attention |

The two open problems are the slow finger close and the slip ring, which would be overloaded if every hand and wrist-bend motor stalled together.

## How the models are built

C# drives SOLIDWORKS through its API. It makes each part, places the parts, adds the joints, sets the grip poses, looks for overlapping parts and writes the part guides.

| Folder | What it holds |
|---|---|
| `cad/` | Parts, assemblies, pictures and part guides. Keep the folder structure so the assemblies find their parts. |
| `source/first-arm/` | Code for the first arm |
| `source/mk1/` | Code for the first ProArm and LiteArm. It also needs `SwKit.cs` from `first-arm/`. |
| `source/mk2/` | Code for both Mk2 arms |

The output folder is set in the code (`Root` in `Core.cs`), so change it before running. You need SOLIDWORKS open and its two interop libraries, `SolidWorks.Interop.sldworks.dll` and `SolidWorks.Interop.swconst.dll`, which come with SOLIDWORKS.

## Limits

Motors are outside shells. Cords and sensor wires are drawn as one straight piece per bone, and return springs don't wind up on screen. The thumb motors are drawn to the space available, with no matching stock part found yet. Each guide lists the rest.
