# LiteArm guide

45 unique parts, 82 pieces, 3 joints. Open `LiteArm.SLDASM`.

A concept design at student-engineer level. It has **not** been strength-tested, electrically designed, medically reviewed or made safe to wear.

## Why it is cheap and easy to fix

- **One motor** closes all four fingers. A balancing bar shares the pull, so fingers wrap around odd shapes without any computer control.
- **One finger design, used five times** (thumb included), so a single spare fits everywhere. Push out one pin to swap it.
- **One screw size** (M3 x 10) in the whole arm.
- **No tools to open it:** two rubber bands hold the forearm lid.
- **Mostly 3D-printed**, with an off-the-shelf pipe for the upper arm.
- Wrist, thumb and elbow are positioned with the other hand. The elbow locks every 30 degrees.

## Simplifications

The flexible fingers are drawn straight. In real use they curl by bending at the thin hinges, which SolidWorks cannot show with rigid parts. The thumb is set by hand and has no tendon. Motor, battery and electronics are envelope shapes; wiring and threads are not modelled.


## Poses (ConfigurationManager tab in SolidWorks)

- **Elbow_30**: Elbow locked in its second hole.
- **Elbow_60_ThumbAcross**: Ready to grip a cup.
- **Service_LidOff**: Bands and lids off.

## Joints

| Joint | Range |
|---|---|
| Elbow | 0 to 90 degrees |
| Thumb swing | 0 to 85 degrees |
| Wrist turn | turns freely |

## Hand

| Part | Qty | Material | What it does |
|---|---|---|---|
| L_Palm | 1 | ABS | One-piece printed palm. |
| L_Palm_Lid | 1 | ABS | Friction-fit lid over the balancing bars. |
| L_Flex_Finger | 5 | Nylon 101 | One-piece finger with two living hinges. Same part for every finger and the thumb. |
| L_Finger_Grip | 15 | Silicon Rubber | Stick-on rubber grip. |
| L_Finger_Pin | 5 | AISI 304 | Push out to change a finger. |
| L_Finger_Cord | 4 | Nylon 6/10 | Fishing line from the bar to a finger. |
| L_Balance_Bar_Main | 1 | 6061 Alloy | Splits the motor's pull evenly between two finger pairs. |
| L_Balance_Bar_Pair | 2 | 6061 Alloy | Shares the pull between two fingers. |
| L_Balance_Cord | 2 | Nylon 6/10 | Joins the bars. |
| L_Main_Cord_Hand | 1 | Nylon 6/10 | Main cord inside the hand. |
| L_Palm_Grip | 1 | Silicon Rubber | Stick-on palm rubber. |
| L_Thumb_Bolt | 1 | AISI 304 | Hinge bolt; its tightness sets the thumb's friction. |
| L_Thumb_Base | 1 | ABS | Swings by hand: side grip or across the palm. |
| L_Thumb_Nut | 1 | AISI 304 | Locking nut. |

## Wrist

| Part | Qty | Material | What it does |
|---|---|---|---|
| L_Wrist_FrictionKnob | 1 | POM Acetal Copolymer | Finger-tight knob: sets how stiffly the wrist turns. |
| L_Wrist_Spigot | 1 | POM Acetal Copolymer | Turns in the forearm by hand. |
| L_Wrist_Clip | 1 | Alloy Steel | Keeps the hand on; prise off to remove it. |

## Forearm

| Part | Qty | Material | What it does |
|---|---|---|---|
| L_Forearm_TopCap | 1 | ABS | Holds the wrist and the frame. |
| L_Frame_Tray | 1 | 6061 Alloy | Flat aluminium strip everything is fixed to. |
| L_Grip_Motor | 1 | Plain Carbon Steel | The only motor: a hobby servo-size gearmotor (envelope model). |
| L_Motor_Strap | 1 | 6061 Alloy | Bent strip over the motor. |
| L_Grip_Spool | 1 | POM Acetal Copolymer | Winds the main cord. |
| L_Main_Cord_Forearm | 1 | Nylon 6/10 | Main cord from the spool to the wrist. |
| L_Battery | 1 | ABS | Phone-style power bank (envelope model). |
| L_Battery_Strap | 1 | Rubber | Stretchy strap over the battery. |
| L_Controller | 1 | Epoxy, Unfilled | Small hobby controller board: squeeze muscle to close, relax to open. |
| L_Standoff | 4 | Nylon 101 | Lifts the board off the battery. |
| L_Forearm_BackShell | 1 | ABS | Back half of the cover. |
| L_Forearm_Lid | 1 | ABS | Front lid: slide off the bands and lift. |
| L_Rubber_Band | 2 | Natural Rubber | Holds the lid on. No tools needed. |

## Elbow

| Part | Qty | Material | What it does |
|---|---|---|---|
| L_Elbow_UpperPiece | 1 | Nylon 101 | Elbow fork with a sleeve for the pipe. |
| L_Elbow_LockPin | 1 | AISI 304 | Pull, bend the elbow, push back in. |
| L_Elbow_Wingnut | 1 | AISI 304 | Tighten by hand. |
| L_Elbow_ForearmPiece | 1 | Nylon 101 | Forearm end cap and elbow tongue, with a lock hole every 30 degrees. |
| L_Elbow_Bolt | 1 | AISI 304 | Hardware-store M8 bolt as the elbow axle. |

## UpperArm Socket

| Part | Qty | Material | What it does |
|---|---|---|---|
| L_Upper_Pipe | 1 | 6061 Alloy | 32 mm pipe: cut to fit the wearer's arm length. |
| L_Socket_Adapter | 1 | Nylon 101 | Joins the pipe to the socket. |
| L_Socket_Cup | 1 | Nylon 101 | Printed cup with open windows to save plastic and stay cool. |
| L_Foam_Liner | 1 | Rubber | Washable foam padding. |
| L_EMG_Sensor | 2 | AISI 304 | Two muscle sensors: one opens, one closes. |
| L_Strap_Upper | 1 | Nylon 101 | Hook-and-loop strap. |
| L_Buckle_Upper | 1 | ABS | Plastic buckle. |
| L_Strap_Lower | 1 | Nylon 101 | Hook-and-loop strap. |
| L_Buckle_Lower | 1 | ABS | Plastic buckle. |

## Hardware

| Part | Qty | Material | What it does |
|---|---|---|---|
| L_Screw_M3x10 | 6 | Alloy Steel | Socket head screw M3x10. Threads not modelled. |
