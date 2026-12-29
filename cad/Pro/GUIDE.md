# ProArm guide

142 unique parts, 403 pieces, 23 joints. Open `ProArm.SLDASM`.

A concept design at student-engineer level. It has **not** been strength-tested, electrically designed, medically reviewed or made safe to wear.

## Systems

| System | What is modelled |
|---|---|
| Fingers | 4 fingers x 3 joints: bushed pins, spiral return springs, joint-angle sensors, armour, fingertip force sensors, nails |
| Thumb | Powered opposition (swings across the palm) plus two bending joints |
| Palm | Hand circuit board, vibration motor, distance sensor, work light |
| Tool change | Bayonet quick-release wrist, with hook, handlebar clamp, camera mount and utensil holder |
| Wrist | Powered bend and powered spin, slip ring for the wiring |
| Forearm | 6 tendon winches with clamps, position magnets and tension sensors; stacked electronics; hatch held by magnets |
| Elbow | Two motors on one pinion, ball bearings, disc brake, lift-assist spiral spring, angle sensor |
| Upper arm | Powered rotation on a ball bearing, four-cell battery, vacuum pump |
| Socket | 8 muscle sensors, 2 touch-feedback buzzers, tightening dial, valve, strap |

## Simplifications

Motors, pump, batteries and electronics are envelope shapes. Wiring, threads and the tendon path through the wrist are not modelled. Gear teeth have straight flanks. The return springs do not wind up when a joint moves. The thumb reaches a side (key) grip, not a true pad-to-pad pinch: that needs a redesigned thumb base.


## Poses (ConfigurationManager tab in SolidWorks)

- **Grip_Relaxed**: Natural resting hand.
- **Grip_Power**: Wraps around a bottle or handle.
- **Grip_Key**: Thumb pad against the side of the index finger, for keys, cards and zips.
- **Grip_Point**: One finger out for buttons and phones.
- **Grip_Carry**: Hooked fingers for bags, wrist bent back.
- **Wrist_Reach**: Wrist and elbow bent, open hand.
- **Service_CoversOff**: Covers removed to show and reach everything inside.

## Joints

| Joint | Range |
|---|---|
| Upper arm rotation | turns freely |
| Humeral pinion | turns freely |
| Elbow | 0 to 85 degrees |
| Elbow pinion | turns freely |
| Wrist bend | -50 to 50 degrees |
| Wrist spin | turns freely |
| Wrist pinion | turns freely |
| Index joint 1 | 0 to 85 degrees |
| Index joint 2 | 0 to 85 degrees |
| Index joint 3 | 0 to 85 degrees |
| Middle joint 1 | 0 to 85 degrees |
| Middle joint 2 | 0 to 85 degrees |
| Middle joint 3 | 0 to 85 degrees |
| Ring joint 1 | 0 to 85 degrees |
| Ring joint 2 | 0 to 85 degrees |
| Ring joint 3 | 0 to 85 degrees |
| Little joint 1 | 0 to 85 degrees |
| Little joint 2 | 0 to 85 degrees |
| Little joint 3 | 0 to 85 degrees |
| Thumb opposition | 0 to 90 degrees |
| Thumb joint 1 | 0 to 70 degrees |
| Thumb joint 2 | 0 to 70 degrees |
| Thumb pinion | turns freely |

## Fingers

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_JointPin | 14 | AISI 304 | 3 mm axle of each finger joint. |
| P_JointBushing | 14 | Tin Bearing Bronze | Bronze sleeve so joints wear a cheap part, not the bone. |
| P_ReturnSpring | 14 | Alloy Steel | Spiral spring that opens the joint when the tendon relaxes. |
| P_JointAngleSensor | 14 | ABS | Magnetic sensor cap that measures the joint angle. |
| P_FingerArmor | 9 | ABS | Replaceable guard on the back of each bone. |
| P_Fingernail | 5 | AISI 304 | Thin steel nail for coins, paper and packets. |
| P_FingerPad | 9 | Silicon Rubber | Silicone grip pad. |
| P_FingertipPad | 5 | Silicon Rubber | Fingertip skin; hollowed so it presses on the force sensor. |
| P_ForceSensor | 5 | Epoxy, Unfilled | Measures grip force at the fingertip so the hand does not crush things. |
| P_TendonAnchor | 5 | Brass | Barrel the tendon is tied to. Pull it out sideways to re-string a finger. |
| P_Index_1_Proximal | 1 | 7075-T6 (SN) | Index, proximal bone, machined aluminium. |
| P_Index_2_Middle | 1 | 7075-T6 (SN) | Index, middle bone, machined aluminium. |
| P_Index_3_Distal | 1 | 7075-T6 (SN) | Index, distal bone, machined aluminium. |
| P_Middle_1_Proximal | 1 | 7075-T6 (SN) | Middle, proximal bone, machined aluminium. |
| P_Middle_2_Middle | 1 | 7075-T6 (SN) | Middle, middle bone, machined aluminium. |
| P_Middle_3_Distal | 1 | 7075-T6 (SN) | Middle, distal bone, machined aluminium. |
| P_Ring_1_Proximal | 1 | 7075-T6 (SN) | Ring, proximal bone, machined aluminium. |
| P_Ring_2_Middle | 1 | 7075-T6 (SN) | Ring, middle bone, machined aluminium. |
| P_Ring_3_Distal | 1 | 7075-T6 (SN) | Ring, distal bone, machined aluminium. |
| P_Little_1_Proximal | 1 | 7075-T6 (SN) | Little, proximal bone, machined aluminium. |
| P_Little_2_Middle | 1 | 7075-T6 (SN) | Little, middle bone, machined aluminium. |
| P_Little_3_Distal | 1 | 7075-T6 (SN) | Little, distal bone, machined aluminium. |
| P_Thumb_1_Proximal | 1 | 7075-T6 (SN) | Thumb, proximal bone, machined aluminium. |
| P_Thumb_2_Distal | 1 | 7075-T6 (SN) | Thumb, distal bone, machined aluminium. |

## Palm

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_Thumb_Gear_20T | 1 | 7075-T6 (SN) | Swings the thumb across the palm. |
| P_Thumb_Pinion_10T | 1 | Brass | Driven by the motor inside the palm. |
| P_Thumb_Motor | 1 | Plain Carbon Steel | Micro gearmotor hidden in the palm for thumb opposition (envelope model) |
| P_Palm_Chassis | 1 | 7075-T6 (SN) | One-piece machined hand frame. |
| P_Palm_BackCover | 1 | ABS | Lid over the hand electronics. |
| P_Knuckle_Guard | 4 | 6061 Alloy | Knuckle armour. |
| P_Palm_GripPad | 1 | Silicon Rubber | Palm skin with windows for the distance sensor and light. |
| P_Palm_DistanceSensor | 1 | Epoxy, Unfilled | Sees an object before contact so the hand can pre-shape its grip. |
| P_Palm_WorkLight | 1 | PC High Viscosity | LED for seeing what the hand is about to pick up. |
| P_Hand_CircuitBoard | 1 | Epoxy, Unfilled | Collects every finger sensor and talks to the forearm. |
| P_Hand_Vibrator | 1 | AISI 304 | Buzzes to confirm a grip. |
| P_Thumb_HingeBushing | 2 | Tin Bearing Bronze | Bronze bush in each thumb hinge arm. |
| P_Thumb_Turret | 1 | 7075-T6 (SN) | Rotating base of the thumb. |
| P_Thumb_Axle | 1 | Alloy Steel | Axle joining the thumb gear and turret. |
| P_Thumb_Mount | 1 | 7075-T6 (SN) | Sets the thumb at 40 degrees. |

## Wrist

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_QuickRelease_Plug | 5 | 7075-T6 (SN) | Bayonet plug. The hand and every tool have one: push in, twist, locked. |
| P_QuickRelease_Socket | 1 | 7075-T6 (SN) | Wrist side of the tool changer, also the moving half of the wrist hinge. |
| P_QuickRelease_Collar | 1 | ABS | Bright ring you grip to release a tool. |
| P_ToolContact | 4 | Brass | Spring contact carrying power and data across the tool changer. |
| P_Wrist_Fork | 1 | 7075-T6 (SN) | Carries the wrist hinge; spins on the forearm bearing. |
| P_Wrist_HingeAxle | 1 | Alloy Steel | Axle for wrist bending. |
| P_Wrist_BendMotor | 1 | Plain Carbon Steel | Flat motor that bends the wrist (envelope model). |
| P_Wrist_BendBrake | 1 | Alloy Steel | Holds the wrist angle with the motor off, saving battery. |
| P_Wrist_Shaft | 1 | 7075-T6 (SN) | Spin axle of the wrist. |
| P_Wrist_Bearing_InnerRace | 1 | Alloy Steel | Inner ring of the bearing; turns with the moving side. |
| P_Wrist_Bearing_OuterRace | 1 | Alloy Steel | Outer ring of the bearing; stays with the housing. |
| P_Wrist_Gear_32T | 1 | 7075-T6 (SN) | Turns the hand palm-up or palm-down. |
| P_Wrist_Pinion_12T | 1 | Brass | Driven by the wrist spin motor. |
| P_Wrist_SpinMotor | 1 | Plain Carbon Steel | 16 mm gearmotor for wrist spin (envelope model) |
| P_Wrist_RetainingRing | 1 | Alloy Steel | Keeps the gear on the shaft. |
| P_Wrist_SlipRing | 1 | ABS | Lets the wrist spin forever without twisting wires. |
| P_Wrist_MotorBracket | 1 | 6061 Alloy | Holds the spin motor. |

## Forearm

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_Forearm_WristBulkhead | 1 | 6061 Alloy | Top frame plate and wrist bearing housing. |
| P_Forearm_MidRing | 1 | 6061 Alloy | Stops the spars bowing under load. |
| P_Forearm_ElbowBulkhead | 1 | 6061 Alloy | Bottom frame plate. |
| P_Forearm_Spar | 4 | 7075-T6 (SN) | Structural rod, tapped at both ends; four of them form the frame. |
| P_StatusLightRing | 1 | PC High Viscosity | Glowing ring: battery level and active grip at a glance. |
| P_Tendon_GuidePlate | 1 | POM Acetal Copolymer | Keeps the six tendons apart. |
| P_Forearm_MotorDeck | 1 | 6061 Alloy | Spine plate for winches, electronics and battery; also spreads motor heat. |
| P_Winch_Motor | 6 | Plain Carbon Steel | Gearmotor that reels in one tendon (envelope model). |
| P_Winch_Clamp | 6 | 6061 Alloy | Two screws free a motor for replacement. |
| P_Winch_Spool | 6 | Brass | Drum the tendon winds onto. |
| P_Winch_PositionMagnet | 6 | Alloy Steel | Shows the controller how far each tendon is pulled. |
| P_Tendon_TensionSensor | 6 | 6061 Alloy | Feels tendon pull and warns if one snaps or slips. |
| P_Tendon_Ferrule | 6 | PTFE (general) | Slippery liner where the tendon passes the guide. |
| P_Tendon_Short | 2 | Nylon 6/10 | Braided cord, drawn from its winch to the guide plate. |
| P_Tendon_Medium | 2 | Nylon 6/10 | Braided cord, drawn from its winch to the guide plate. |
| P_Tendon_Long | 2 | Nylon 6/10 | Braided cord, drawn from its winch to the guide plate. |
| P_Standoff_Low | 4 | Brass | Lifts the main board off the deck. |
| P_Standoff_High | 4 | Brass | Stacks the motor driver above the main board. |
| P_Main_Controller | 1 | Epoxy, Unfilled | Reads muscle signals, picks the grip and runs every motor. |
| P_Motor_Driver | 1 | Epoxy, Unfilled | Power stage for all motors. |
| P_Driver_Heatsink | 1 | 6061 Alloy | Finned cooler for the motor driver. |
| P_Reserve_Battery | 1 | ABS | Backup pack: keeps the hand alive while the main battery is swapped. |
| P_Wireless_ChargeCoil | 1 | Brass | Charge by resting the arm on a pad. |
| P_Hatch_Post | 2 | Alloy Steel | Steel post the hatch magnets grab. |
| P_Forearm_Shell_ThumbSide | 1 | ABS | Outer cover, thumb side, with cooling slots. |
| P_Forearm_Shell_FarSide | 1 | ABS | Outer cover, little-finger side, with charging port. |
| P_Service_Hatch | 1 | ABS | Pulls off by hand: reach winches and electronics in seconds. |
| P_Status_Display | 1 | Epoxy, Unfilled | Small screen: battery, grip mode, faults. |
| P_Mode_Button | 3 | Silicon Rubber | Power, grip mode and lock buttons. |
| P_Hatch_Magnet | 2 | Alloy Steel | Holds the hatch shut without tools. |
| P_USB_Port | 1 | Alloy Steel | Wired charging and settings. |
| P_Bumper_Wrist | 1 | Rubber | Rubber ring that takes the knocks. |
| P_Bumper_Elbow | 1 | Rubber | Rubber ring that takes the knocks. |

## Elbow

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_Elbow_ForearmYoke | 1 | 7075-T6 (SN) | Fork bolted under the forearm. |
| P_Elbow_Clevis | 1 | 7075-T6 (SN) | Upper fork; both ears reach back to hold a motor. |
| P_Elbow_Bearing_InnerRace | 2 | Alloy Steel | Inner ring of the bearing; turns with the moving side. |
| P_Elbow_Bearing_OuterRace | 2 | Alloy Steel | Outer ring of the bearing; stays with the housing. |
| P_Elbow_Axle | 1 | Alloy Steel | 10 mm main axle; turns with the forearm. |
| P_Elbow_Gear_30T | 1 | Alloy Steel | Hardened main elbow gear. |
| P_Elbow_Pinion_12T | 1 | Alloy Steel | Shared by both elbow motors. |
| P_Elbow_Motor | 2 | Plain Carbon Steel | 18 mm gearmotor; two of them double the lifting torque (envelope model) |
| P_Elbow_Spacer | 2 | 6061 Alloy | Centres the gear. |
| P_Elbow_ThrustWasher | 2 | PTFE (general) | Low-friction washer between forks. |
| P_Elbow_AxleClip | 2 | Alloy Steel | Keeps the axle in place. |
| P_Elbow_LiftSpring | 1 | Alloy Steel | Spiral spring that carries some of the forearm's weight. |
| P_Elbow_BrakeDisc | 1 | AISI 304 | Brake disc on the axle. |
| P_Elbow_BrakeCaliper | 1 | 7075-T6 (SN) | Clamps on power loss, so a heavy bag never drops. |
| P_Elbow_BrakeCoil | 1 | Brass | Electromagnet that releases the brake. |
| P_Elbow_AngleSensor | 1 | Epoxy, Unfilled | Reads the exact elbow angle. |
| P_Elbow_BumpStop | 2 | Rubber | Rubber stop. |

## UpperArm

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_Humeral_Housing | 1 | 6061 Alloy | Holds the upper-arm rotation bearing. |
| P_Humeral_Rotor | 1 | 7075-T6 (SN) | Turntable under the elbow: swings the forearm across the body. |
| P_Humeral_Bearing_InnerRace | 1 | Alloy Steel | Inner ring of the bearing; turns with the moving side. |
| P_Humeral_Bearing_OuterRace | 1 | Alloy Steel | Outer ring of the bearing; stays with the housing. |
| P_Bearing_Ball_3mm | 40 | Alloy Steel | 3 mm steel ball used in every large bearing. |
| P_Humeral_Gear_40T | 1 | 7075-T6 (SN) | Turns the whole forearm. |
| P_Humeral_Pinion_12T | 1 | Brass | Driven by the rotation motor. |
| P_Humeral_Motor | 1 | Plain Carbon Steel | 16 mm gearmotor for upper-arm rotation (envelope model) |
| P_Humeral_RetainingRing | 1 | Alloy Steel | Keeps the gear on the hub. |
| P_UpperArm_MidPlate | 1 | 6061 Alloy | Shelf for the motor and pump. |
| P_UpperArm_SocketPlate | 1 | 7075-T6 (SN) | Strong plate joining the frame to the socket. |
| P_UpperArm_Spar | 4 | 7075-T6 (SN) | Structural rod, tapped at both ends; four of them form the frame. |
| P_Battery_Cell_18650 | 4 | Plain Carbon Steel | Standard rechargeable cell, sold everywhere. |
| P_Battery_Holder | 2 | ABS | Spaces the four cells. |
| P_Vacuum_Pump | 1 | Plain Carbon Steel | Pulls a light vacuum so the socket never slips (envelope model). |
| P_UpperArm_Shell_ThumbSide | 1 | ABS | Outer cover of the upper arm. |
| P_UpperArm_Shell_FarSide | 1 | ABS | Outer cover of the upper arm. |

## Socket

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_Socket_Shell | 1 | PA Type 6 | Rigid cup. A real one is shaped from a scan of the wearer. |
| P_Socket_Liner | 1 | Silicon Rubber | Soft sleeve against the skin. |
| P_EMG_Sensor | 8 | AISI 304 | Muscle-signal electrode; eight of them recognise different grips. |
| P_Touch_Buzzer | 2 | Brass | Presses fingertip force back onto the skin, so you feel your grip. |
| P_Fit_Dial | 1 | ABS | Twist to tighten the socket with one hand. |
| P_Vacuum_Valve | 1 | Brass | Press to let air in and take the arm off. |
| P_Socket_Strap | 1 | Nylon 101 | Safety strap. |
| P_Strap_Buckle | 1 | 6061 Alloy | Strap buckle. |

## Hardware

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_Screw_M2x4 | 30 | Alloy Steel | Socket head screw M2x4. Threads not modelled. |
| P_Screw_M3x10 | 26 | Alloy Steel | Socket head screw M3x10. Threads not modelled. |
| P_Screw_M3x14 | 6 | Alloy Steel | Socket head screw M3x14. Threads not modelled. |

## Tools

| Part | Qty | Material | What it does |
|---|---|---|---|
| P_Tool_Hook | 1 | 7075-T6 (SN) | Carry hook for bags and buckets. |
| P_Tool_Clamp_Body | 1 | 6061 Alloy | Fixed half of the bike handlebar clamp (22 mm bar). |
| P_Tool_Clamp_Cap | 1 | 6061 Alloy | Removable half. It releases with two bolts. |
| P_Tool_Camera_Base | 1 | 6061 Alloy | Post for the camera platform. |
| P_Tool_Camera_Plate | 1 | 6061 Alloy | Camera platform. |
| P_Tool_Camera_Stud | 1 | AISI 304 | Standard 1/4 inch camera stud. |
| P_Tool_Utensil_Sleeve | 1 | ABS | Takes cutlery, a brush or a pen. |
| P_Tool_Thumbscrew | 1 | Brass | Finger-tight clamp screw. |
