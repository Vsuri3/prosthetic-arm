# Prosthetic arm: part guide

Above-elbow, tendon-driven arm. 71 unique parts, 143 pieces.
Open `ProstheticArm.SLDASM`. Open any part and read its FeatureManager tree top to bottom: that is the order it was built in.

## What this model is not

A learning design, not a wearable or manufacturing-ready one. It has not been strength, motion or medically checked. `ProstheticArm.SLDASM` is fixed in place (use `ProstheticArm_Movable.SLDASM` to move the joints; it leaves out the return straps, and the pinions and spools do not spin), sketches are not fully dimensioned, motors, battery and electronics are envelope shapes, screw threads are left out, and tendon routing through the wrist and palm to the fingertips is not complete.

## Hand

| Part | Qty | Material | What it does |
|---|---|---|---|
| Screw_M3x10 | 10 | Alloy Steel | Socket head cap screw, M3 x 10. Modelled without thread detail. |
| Screw_M3x6 | 4 | Alloy Steel | Socket head cap screw, M3 x 6. Modelled without thread detail. |
| Palm_Chassis | 1 | 6061 Alloy | The backbone of the hand: carries all five digits, routes the tendons and bolts to the wrist. |
| Palm_BackCover | 1 | ABS | Snap-flat lid on the back of the hand. Remove four screws to reach the tendon anchors. |
| Palm_GripPad | 1 | Silicon Rubber | Soft silicone pad so objects do not slip out of the palm. |
| Thumb_Mount | 1 | 7075-T6 (SN) | Seats in the palm notch and sets the thumb at 40 degrees so it opposes the fingers. |
| Finger_JointPin | 14 | AISI 304 | 3 mm stainless pin, the axle of every finger joint. |
| Finger_GripPad | 14 | Silicon Rubber | Grip pad on the palm side of each finger bone. |
| Index_1_Proximal | 1 | Nylon 101 | Index finger, first bone (nearest the palm). |
| Index_2_Middle | 1 | Nylon 101 | Index finger, middle bone. |
| Index_3_Distal | 1 | Nylon 101 | Index fingertip. The tendon is tied off inside it. |
| Index_ReturnStrap | 1 | Natural Rubber | Elastic band on the back of the index finger: it straightens the finger when the tendon relaxes. |
| Middle_1_Proximal | 1 | Nylon 101 | Middle finger, first bone (nearest the palm). |
| Middle_2_Middle | 1 | Nylon 101 | Middle finger, middle bone. |
| Middle_3_Distal | 1 | Nylon 101 | Middle fingertip. The tendon is tied off inside it. |
| Middle_ReturnStrap | 1 | Natural Rubber | Elastic band on the back of the middle finger: it straightens the finger when the tendon relaxes. |
| Ring_1_Proximal | 1 | Nylon 101 | Ring finger, first bone (nearest the palm). |
| Ring_2_Middle | 1 | Nylon 101 | Ring finger, middle bone. |
| Ring_3_Distal | 1 | Nylon 101 | Ring fingertip. The tendon is tied off inside it. |
| Ring_ReturnStrap | 1 | Natural Rubber | Elastic band on the back of the ring finger: it straightens the finger when the tendon relaxes. |
| Little_1_Proximal | 1 | Nylon 101 | Little finger, first bone (nearest the palm). |
| Little_2_Middle | 1 | Nylon 101 | Little finger, middle bone. |
| Little_3_Distal | 1 | Nylon 101 | Little fingertip. The tendon is tied off inside it. |
| Little_ReturnStrap | 1 | Natural Rubber | Elastic band on the back of the little finger: it straightens the finger when the tendon relaxes. |
| Thumb_1_Proximal | 1 | Nylon 101 | Thumb, first bone. |
| Thumb_2_Distal | 1 | Nylon 101 | Thumb tip. |
| Thumb_ReturnStrap | 1 | Natural Rubber | Elastic return band for the thumb. |

## Wrist

| Part | Qty | Material | What it does |
|---|---|---|---|
| Wrist_HandFlange | 1 | 6061 Alloy | Disc the hand bolts onto. It turns with the wrist shaft. |
| Wrist_Shaft | 1 | 7075-T6 (SN) | Rotation axle of the wrist; its shoulder presses on the bearing. |
| Wrist_Bearing_InnerRace | 1 | Alloy Steel | Inner ring of the wrist ball bearing, with its ball groove. |
| Wrist_Bearing_OuterRace | 1 | Alloy Steel | Outer ring of the wrist ball bearing. |
| Wrist_Bearing_Ball | 10 | Alloy Steel | 3 mm bearing ball. |
| Wrist_Gear_32T | 1 | POM Acetal Copolymer | 32-tooth gear keyed to the wrist shaft. With the 12-tooth pinion it gives 2.67:1 reduction. |
| Wrist_RetainingRing | 1 | Alloy Steel | Stops the gear sliding off the shaft. |
| Wrist_Pinion_12T | 1 | Brass | Small driving gear on the wrist motor. |
| Wrist_Motor | 1 | Plain Carbon Steel | 16 mm gearmotor that rotates the hand (envelope model). |
| Wrist_MotorBracket | 1 | 6061 Alloy | L bracket holding the wrist motor under the forearm bulkhead. |

## Forearm

| Part | Qty | Material | What it does |
|---|---|---|---|
| Forearm_DistalBulkhead | 1 | 6061 Alloy | Wrist-end frame plate and housing for the wrist bearing. |
| Forearm_ProximalBulkhead | 1 | 6061 Alloy | Elbow-end frame plate. |
| Forearm_Spar | 4 | 7075-T6 (SN) | One of four rods that form the forearm skeleton; tapped at both ends. |
| Tendon_GuidePlate | 1 | POM Acetal Copolymer | Keeps the six tendons spaced apart so they cannot tangle. |
| Forearm_MotorDeck | 1 | 6061 Alloy | Central plate carrying the six finger motors, three per side. |
| Finger_Motor | 6 | Plain Carbon Steel | Micro gearmotor, one per tendon (envelope model). |
| Tendon_Spool | 6 | Brass | Winds the tendon: the motor turns it and the finger curls. |
| Tendon_Short | 2 | Nylon 6/10 | Braided nylon cord from a spool toward the wrist. The routing through the wrist itself is not modelled. |
| Tendon_Medium | 2 | Nylon 6/10 | Braided nylon cord from a spool toward the wrist. The routing through the wrist itself is not modelled. |
| Tendon_Long | 2 | Nylon 6/10 | Braided nylon cord from a spool toward the wrist. The routing through the wrist itself is not modelled. |
| Controller_Board | 1 | Epoxy, Unfilled | Microcontroller and motor drivers. Reads the muscle sensors and drives the motors. |
| Battery_Pack | 1 | ABS | Rechargeable lithium pack on the back of the deck (envelope model). |
| Forearm_Shell_Lateral | 1 | ABS | Thumb-side half of the outer forearm cover. |
| Forearm_Shell_Medial | 1 | ABS | Little-finger-side half of the outer forearm cover. |

## Elbow

| Part | Qty | Material | What it does |
|---|---|---|---|
| Elbow_ForearmYoke | 1 | 7075-T6 (SN) | Fork on the forearm side of the elbow. |
| Elbow_UpperClevis | 1 | 7075-T6 (SN) | Fork on the upper-arm side; one ear extends back to carry the elbow motor. |
| Elbow_Axle | 1 | Alloy Steel | 10 mm axle the elbow swings on. |
| Elbow_Bushing | 2 | Tin Bearing Bronze | Bronze plain bearing pressed into each clevis ear. |
| Elbow_ThrustWasher | 2 | PTFE (general) | Low friction spacer between the two forks. |
| Elbow_GearSpacer | 2 | 6061 Alloy | Centres the elbow gear between the yoke ears. |
| Elbow_AxleRetainer | 2 | Alloy Steel | Clip that keeps the axle in. |
| Elbow_Gear_30T | 1 | 7075-T6 (SN) | Large elbow gear, fixed to the forearm side. 2.5:1 reduction from the pinion. |
| Elbow_Pinion_12T | 1 | Brass | Elbow motor's driving gear. |
| Elbow_Motor | 1 | Plain Carbon Steel | 18 mm gearmotor that bends the elbow (envelope model). |

## UpperArm Socket

| Part | Qty | Material | What it does |
|---|---|---|---|
| Screw_M3x16 | 4 | Alloy Steel | Socket head cap screw, M3 x 16. Modelled without thread detail. |
| UpperArm_RotatorDisc | 1 | POM Acetal Copolymer | Friction turntable so the forearm can be rotated inward or outward. |
| UpperArm_Tube | 1 | 6061 Alloy | Structural pylon of the upper arm. |
| UpperArm_ClampCollar | 2 | 6061 Alloy | Split collar that clamps the tube; used at both ends. |
| Socket_AdapterPlate | 1 | 7075-T6 (SN) | Joins the socket to the tube. |
| Socket_Shell | 1 | PA Type 6 | Rigid cup that fits over the residual limb. A real one is moulded from a cast of the wearer. |
| Socket_Liner | 1 | Silicon Rubber | Soft sleeve against the skin, with windows for the two muscle sensors. |
| EMG_Sensor | 2 | AISI 304 | Electrode that picks up muscle signals; one over biceps, one over triceps. |
| Socket_Strap | 1 | Nylon 101 | Band that tightens the socket on the arm. |
| Strap_Buckle | 1 | 6061 Alloy | Buckle for the socket strap. |
