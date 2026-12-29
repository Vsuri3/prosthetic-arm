# LiteArmMk2 guide

59 unique parts, 119 pieces, 3 hinges, 8 wires and hoses. Open `LiteArmMk2.SLDASM`.

A concept design at student-engineer level. It has **not** been strength-tested, electrically tested, medically reviewed or made safe to wear.

## What changed from the first Lite arm

- **Fully wired**, listed below. The cable crosses the elbow exactly on its pivot, so bending the arm only twists it.
- **The hand closes.** The Hand_Closed pose swaps in the same finger drawn bent at its two living hinges, with the balancing bars pulled down.
- Power switch and charging port, detailed motor and boards, rounded edges.

## Why it is cheap and easy to fix

- **One motor** closes all four fingers. A balancing bar shares the pull, so fingers wrap around odd shapes without computer control.
- **One finger design, used five times** (thumb included). Push out one pin to swap it.
- **One screw size** (M3 x 10) in the whole arm.
- **No tools to open it:** two rubber bands hold the forearm lid.
- **Mostly 3D-printed**, with an off-the-shelf pipe for the upper arm.
- Wrist, thumb and elbow are positioned with the other hand. The elbow locks every 30 degrees.

## Simplifications

The flexible finger is shown only straight or fully closed. The thumb is set by hand and has no tendon. Screws have no modelled thread.


## Poses (ConfigurationManager tab in SolidWorks)

- **Hand_Closed**: Motor pulls the cord, bars drop, all four fingers curl.
- **Elbow_30**: Elbow locked in its second hole.
- **Elbow_90_Open**: Elbow at its last lock hole, hand open.
- **Service_LidOff**: Bands and lids off: motor, battery and wiring in view.

## Joints

| Joint | Range |
|---|---|
| Elbow | 0 to 90 degrees |
| Thumb swing | 0 to 85 degrees |
| Wrist turn | turns freely |

## Wiring

Gauges are starting assumptions for a prototype, not the result of a current calculation. Check them against real motor data.

| Wire | From | To | Carries | Size | Colour |
|---|---|---|---|---|---|
| L2_Wire_Reference | Outer-arm cable | Reference electrode | Muscle signal reference | 28 AWG | white |
| L2_Wire_Muscle_Left | Muscle sensor, outer arm | Elbow pivot | Muscle signal (joined by the inner-arm cable) | 28 AWG | blue |
| L2_Wire_Muscle_Right | Muscle sensor, inner arm | Joins the outer-arm cable | Muscle signal | 28 AWG | violet |
| L2_Wire_Battery | Battery | Controller | Battery +/- (2-core) | 20 AWG | red |
| L2_Wire_Motor | Controller | Grip motor | Motor power (2-core) | 20 AWG | orange |
| L2_Wire_Switch | Power switch | Controller | Switched battery (2-core) | 20 AWG | black |
| L2_Wire_Charge | Charge port | Battery input | 5 V charging (2-core) | 22 AWG | grey |
| L2_Wire_Muscle_Forearm | Elbow pivot | Controller | Two muscle signals (shielded, 4-core) | 28 AWG | blue |

## Hand

| Part | Qty | Material | What it does |
|---|---|---|---|
| L2_Palm | 1 | ABS | One-piece printed palm. |
| L2_Palm_Lid | 1 | ABS | Friction-fit lid over the balancing bars, with a finger pull. |
| L2_Flex_Finger | 5 | Nylon 101 | One-piece finger with two living hinges. Same part for every finger and the thumb. |
| L2_Flex_Finger_Curled | 4 | Nylon 101 | The same printed finger, drawn bent at its hinges. Not an extra part to make. |
| L2_Finger_Grip | 27 | Silicon Rubber | Stick-on rubber grip. |
| L2_Finger_Pin | 5 | AISI 304 | Push out to change a finger. |
| L2_Balance_Bar_Main | 2 | 6061 Alloy | Splits the motor's pull evenly between two finger pairs. |
| L2_Balance_Bar_Pair | 4 | 6061 Alloy | Shares the pull between two fingers. |
| L2_Balance_Cord | 4 | Nylon 6/10 | Joins the bars. |
| L2_Main_Cord_Hand_Open | 1 | Nylon 6/10 | Main cord inside the hand, hand open. |
| L2_Finger_Cord_Open | 4 | Nylon 6/10 | Fishing line from the bar to a finger, hand open. |
| L2_Main_Cord_Hand_Closed | 1 | Nylon 6/10 | Main cord inside the hand, hand closed. |
| L2_Finger_Cord_Closed | 4 | Nylon 6/10 | Fishing line from the bar to a finger, hand closed. |
| L2_Palm_Grip | 1 | Silicon Rubber | Stick-on palm rubber. |
| L2_Thumb_Bolt | 1 | AISI 304 | Hinge bolt; its tightness sets the thumb's friction. |
| L2_Thumb_Base | 1 | ABS | Swings by hand: side grip or across the palm. |
| L2_Thumb_Nut | 1 | AISI 304 | Locking nut. |

## Wrist

| Part | Qty | Material | What it does |
|---|---|---|---|
| L2_Wrist_FrictionKnob | 1 | POM Acetal Copolymer | Finger-tight knob: sets how stiffly the wrist turns. |
| L2_Wrist_Spigot | 1 | POM Acetal Copolymer | Turns in the forearm by hand. |
| L2_Wrist_Clip | 1 | Alloy Steel | Keeps the hand on; prise off to remove it. |

## Forearm

| Part | Qty | Material | What it does |
|---|---|---|---|
| L2_Forearm_TopCap | 1 | ABS | Holds the wrist and the frame. |
| L2_Frame_Tray | 1 | 6061 Alloy | Flat aluminium strip everything is fixed to. |
| L2_Grip_Motor | 1 | Plain Carbon Steel | The only motor: a common hobby gearmotor. Outside is detailed; the windings are left as a hollow. |
| L2_Motor_Strap | 1 | 6061 Alloy | Bent strip over the motor. |
| L2_Grip_Spool | 1 | POM Acetal Copolymer | Winds the main cord. |
| L2_Main_Cord_Forearm | 1 | Nylon 6/10 | Main cord from the spool to the wrist. |
| L2_Battery | 1 | ABS | Phone-style power bank: replace it anywhere. |
| L2_Battery_Strap | 1 | Rubber | Stretchy strap over the battery. |
| L2_Controller | 1 | Epoxy, Unfilled | Small hobby controller board: squeeze a muscle to close, relax to open. |
| L2_Standoff | 4 | Nylon 101 | Lifts the board off the battery. |
| L2_Power_Switch | 1 | ABS | Rocker switch under the forearm. |
| L2_Charge_Port | 1 | Alloy Steel | USB charging port under the forearm. |
| L2_Forearm_BackShell | 1 | ABS | Back half of the cover. |
| L2_Forearm_Lid | 1 | ABS | Front lid: slide off the bands and lift. |
| L2_Rubber_Band | 2 | Natural Rubber | Holds the lid on. No tools needed. |

## Elbow

| Part | Qty | Material | What it does |
|---|---|---|---|
| L2_Elbow_UpperPiece | 1 | Nylon 101 | Elbow fork with a sleeve for the pipe. |
| L2_Elbow_LockPin | 1 | AISI 304 | Pull, bend the elbow, push back in. |
| L2_Elbow_Wingnut | 1 | AISI 304 | Tighten by hand. |
| L2_Elbow_ForearmPiece | 1 | Nylon 101 | Forearm end cap and elbow tongue, with a lock hole every 30 degrees. |
| L2_Elbow_Bolt | 1 | AISI 304 | Hardware-store M8 bolt as the elbow axle. |

## UpperArm Socket

| Part | Qty | Material | What it does |
|---|---|---|---|
| L2_Upper_Pipe | 1 | 6061 Alloy | 32 mm pipe: cut to fit the wearer's arm length. |
| L2_Socket_Adapter | 1 | Nylon 101 | Joins the pipe to the socket. |
| L2_Socket_Cup | 1 | Nylon 101 | Printed cup with open windows to save plastic and stay cool. |
| L2_Foam_Liner | 1 | Rubber | Washable foam padding. |
| L2_EMG_Reference | 1 | AISI 304 | Reference electrode: both muscle signals are measured against it. |
| L2_EMG_Sensor | 2 | AISI 304 | Two muscle sensors: one opens, one closes. |
| L2_Strap_Upper | 1 | Nylon 101 | Hook-and-loop strap. |
| L2_Buckle_Upper | 1 | ABS | Plastic buckle. |
| L2_Strap_Lower | 1 | Nylon 101 | Hook-and-loop strap. |
| L2_Buckle_Lower | 1 | ABS | Plastic buckle. |

## Hardware

| Part | Qty | Material | What it does |
|---|---|---|---|
| L2_Screw_M3x10 | 6 | Alloy Steel | Socket head screw M3x10. Thread left plain, as is normal for bought fasteners in CAD. |

## Wiring

| Part | Qty | Material | What it does |
|---|---|---|---|
| L2_Wire_Reference | 1 | PVC Rigid | Muscle signal reference: Outer-arm cable to Reference electrode. |
| L2_Wire_Muscle_Left | 1 | PVC Rigid | Muscle signal (joined by the inner-arm cable): Muscle sensor, outer arm to Elbow pivot. |
| L2_Wire_Muscle_Right | 1 | PVC Rigid | Muscle signal: Muscle sensor, inner arm to Joins the outer-arm cable. |
| L2_Wire_Battery | 1 | PVC Rigid | Battery +/- (2-core): Battery to Controller. |
| L2_Wire_Motor | 1 | PVC Rigid | Motor power (2-core): Controller to Grip motor. |
| L2_Wire_Switch | 1 | PVC Rigid | Switched battery (2-core): Power switch to Controller. |
| L2_Wire_Charge | 1 | PVC Rigid | 5 V charging (2-core): Charge port to Battery input. |
| L2_Wire_Muscle_Forearm | 1 | PVC Rigid | Two muscle signals (shielded, 4-core): Elbow pivot to Controller. |
