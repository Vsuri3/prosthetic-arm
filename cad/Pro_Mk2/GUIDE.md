# ProArmMk2 guide

251 unique parts, 520 pieces, 22 hinges, 59 wires and hoses. Open `ProArmMk2.SLDASM`.

A concept design at student-engineer level. It has **not** been strength-tested, electrically tested, medically reviewed or made safe to wear.

## What changed from the first Pro arm

- **Finger motors moved into the palm.** The first version ran tendons through a wrist that spins forever and a hand that detaches, which could not work. Now each finger has a screw actuator in the palm, and only a cable crosses the wrist.
- **New thumb** with human-like proportions: a fingertip pinch (tip to tip) and a side (key) grip.
- **Hollow joints.** Cables run through the centre of the elbow axle, upper-arm hub and wrist hinge, so they twist gently instead of being pulled.
- **Full wiring**, listed below, with connectors on the boards and a slip ring at the spinning wrist.
- **True gear teeth** (involute, 20 degrees), real threads on the actuator screws, detailed motors and populated circuit boards.
- **Lighter:** hollow spars, magnesium frame plates, no forearm winches.

## How one finger works

Motor turns the lead screw, the nut slides down the screw and pulls the tendon, the tendon pulls 6.5 mm in front of the big knuckle and 4.5 mm in front of the others, the finger curls. The screw locks itself, so the hand keeps its grip with the motor off. Spiral springs open it again. In the saved poses the nuts sit where that geometry says they should.

## Simplifications

Tendons and sensor wires are drawn as one straight piece per bone, meeting at each joint. The palm cable for the thumb and the thumb spool do not move with the thumb. Motors are hollow outside shells. Bought screws have no modelled thread. The return springs do not wind up on screen.


## Poses (ConfigurationManager tab in SolidWorks)

- **Grip_Relaxed**: Natural resting hand.
- **Grip_Power**: Wraps around a bottle or handle.
- **Grip_Pinch**: Thumb and index meet tip to tip, for small objects.
- **Grip_Key**: Thumb clamps against the side of the index finger, for keys and cards.
- **Grip_Point**: One finger out for buttons and phones.
- **Grip_Carry**: Hooked fingers for bags, wrist bent back.
- **Wrist_Reach**: Wrist and elbow bent, open hand.
- **Service_CoversOff**: Covers removed to show the wiring and everything inside.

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
| Thumb opposition | 0 to 106 degrees |
| Thumb joint 1 | 0 to 89 degrees |
| Thumb joint 2 | 0 to 89 degrees |

## Wiring

Gauges are starting assumptions for a prototype, not the result of a current calculation. Check them against real motor data.

| Wire | From | To | Carries | Size | Colour |
|---|---|---|---|---|---|
| P2_Wire_Main_Trunk | Power board | Upper-arm hub | Battery +/- and data (trunk) | 16 AWG | black |
| P2_Wire_Humeral_Motor | Power board | Upper-arm rotation motor | Motor power (2-core) | 20 AWG | orange |
| P2_Wire_Vacuum_Pump | Power board | Vacuum pump | Motor power (2-core) | 24 AWG | orange |
| P2_Wire_Main_Cells_Positive | Main cells + | Battery manager | Battery + | 16 AWG | red |
| P2_Wire_Main_Cells_Negative | Main cells - | Battery manager | Battery - | 16 AWG | black |
| P2_Wire_Balance_1 | Joint between two cells | Battery manager | Cell balancing | 28 AWG | green |
| P2_Wire_Balance_3 | Joint between two cells | Battery manager | Cell balancing | 28 AWG | green |
| P2_Wire_Balance_2 | Joint between two cells | Battery manager | Cell balancing | 28 AWG | green |
| P2_Wire_Battery_To_Board | Battery manager | Power board | Protected battery power | 16 AWG | red |
| P2_Wire_Muscle_Thumb_Side | Power board | Side sensors and touch buzzer | Muscle signals (shielded) | 32 AWG | blue |
| P2_Wire_Muscle_Thumb_Side_Branch1 | Sensor cable | Muscle sensor | Muscle signal | 32 AWG | blue |
| P2_Wire_Muscle_Thumb_Side_Branch2 | Sensor cable | Muscle sensor | Muscle signal | 32 AWG | blue |
| P2_Wire_Muscle_Front | Power board | Front/back sensors | Muscle signals (shielded) | 32 AWG | blue |
| P2_Wire_Muscle_Front_Branch1 | Sensor cable | Muscle sensor | Muscle signal | 32 AWG | blue |
| P2_Wire_Muscle_Far_Side | Power board | Side sensors and touch buzzer | Muscle signals (shielded) | 32 AWG | blue |
| P2_Wire_Muscle_Far_Side_Branch1 | Sensor cable | Muscle sensor | Muscle signal | 32 AWG | blue |
| P2_Wire_Muscle_Far_Side_Branch2 | Sensor cable | Muscle sensor | Muscle signal | 32 AWG | blue |
| P2_Wire_Muscle_Back | Power board | Front/back sensors | Muscle signals (shielded) | 32 AWG | blue |
| P2_Wire_Muscle_Back_Branch1 | Sensor cable | Muscle sensor | Muscle signal | 32 AWG | blue |
| P2_Hose_Vacuum | Vacuum pump | Inside of the socket | Air | 2.8 mm hose | white |
| P2_Wire_Humerus_Trunk | Upper-arm hub | Elbow axle | Battery +/- and data (trunk) | 16 AWG | black |
| P2_Wire_Elbow_Driver | Trunk at the cross bar | Elbow driver | Battery +/- and data | 18 AWG | red |
| P2_Wire_Elbow_Motor_A | Elbow driver | Elbow motor A | Motor power (2-core) | 18 AWG | orange |
| P2_Wire_Elbow_Motor_B | Elbow driver | Elbow motor B | Motor power (2-core) | 18 AWG | orange |
| P2_Wire_Elbow_Brake | Elbow driver | Brake coil | Brake power (2-core) | 22 AWG | orange |
| P2_Wire_Elbow_AngleSensor | Elbow driver | Elbow angle sensor | Data and power (4-core) | 28 AWG | yellow |
| P2_Wire_Elbow_Trunk | Elbow axle | Main controller | Battery +/- and data (trunk) | 18 AWG | black |
| P2_Wire_SlipRing | Main controller | Slip ring | Battery +/- and data (trunk) | 20 AWG | black |
| P2_Wire_Wrist_SpinMotor | Motor driver | Wrist spin motor | Motor power (2-core) | 22 AWG | orange |
| P2_Wire_LightRing | Main controller | Status light ring | LED data and power (3-core) | 28 AWG | white |
| P2_Wire_USB | USB port | Charger board | USB charging power and data | 22 AWG | grey |
| P2_Wire_Display | Main controller | Display and buttons | Screen and button lines (8-core) | 30 AWG | violet |
| P2_Wire_Fan | Main controller | Cooling fan | Fan power (2-core) | 28 AWG | orange |
| P2_Wire_Pack_Positive | Forearm cells + | Charger board | Battery + | 18 AWG | red |
| P2_Wire_Pack_Negative | Forearm cells - | Charger board | Battery - | 18 AWG | black |
| P2_Wire_Charger_Power | Charger board | Main controller | Regulated power | 18 AWG | red |
| P2_Wire_ChargeCoil | Charger board | Wireless charging coil | Charging current | 20 AWG | orange |
| P2_Wire_Radio | Charger board | Radio and motion board | Data and power (4-core) | 30 AWG | blue |
| P2_Wire_Speaker | Charger board | Speaker | Audio (2-core) | 30 AWG | violet |
| P2_Wire_Buttons | Display board | Buttons | Button lines (4-core) | 30 AWG | violet |
| P2_Wire_Wrist_Trunk | Slip ring | Wrist hinge centre | Battery +/- and data (trunk) | 20 AWG | black |
| P2_Wire_Wrist_ToChanger | Wrist hinge centre | Tool-changer contacts | Battery +/- and data (trunk) | 20 AWG | black |
| P2_Wire_Wrist_BendMotor | Trunk at the wrist | Wrist bend motor | Motor power (2-core) | 24 AWG | orange |
| P2_Wire_Wrist_Brake | Trunk at the wrist | Wrist brake | Brake power (2-core) | 26 AWG | orange |
| P2_Wire_Index_Motor | Hand board | Index actuator motor | Motor power (2-core) | 26 AWG | orange |
| P2_Wire_Index_Sensor_Palm | Hand board | Index finger: 3 angle sensors and 1 force sensor | Sensor bus (4-core) | 30 AWG | yellow |
| P2_Wire_Middle_Motor | Hand board | Middle actuator motor | Motor power (2-core) | 26 AWG | orange |
| P2_Wire_Middle_Sensor_Palm | Hand board | Middle finger: 3 angle sensors and 1 force sensor | Sensor bus (4-core) | 30 AWG | yellow |
| P2_Wire_Ring_Motor | Hand board | Ring actuator motor | Motor power (2-core) | 26 AWG | orange |
| P2_Wire_Ring_Sensor_Palm | Hand board | Ring finger: 3 angle sensors and 1 force sensor | Sensor bus (4-core) | 30 AWG | yellow |
| P2_Wire_Little_Motor | Hand board | Little actuator motor | Motor power (2-core) | 26 AWG | orange |
| P2_Wire_Little_Sensor_Palm | Hand board | Little finger: 3 angle sensors and 1 force sensor | Sensor bus (4-core) | 30 AWG | yellow |
| P2_Wire_Thumb_Sensor_Base | Thumb hinge | Thumb sensors | Sensor bus and motor power (6-core) | 28 AWG | yellow |
| P2_Wire_Thumb_BendMotor | Thumb cable | Thumb bend motor | Motor power (2-core) | 28 AWG | orange |
| P2_Wire_Thumb_Palm | Hand board | Thumb hinge | Sensor bus and motor power (6-core) | 28 AWG | yellow |
| P2_Wire_Thumb_SwingMotor | Hand board | Thumb swing motor | Motor power (2-core) | 26 AWG | orange |
| P2_Wire_Hand_Trunk | Tool-changer contacts | Hand board | Battery +/- and data (4-core trunk) | 20 AWG | black |
| P2_Wire_Palm_DistanceSensor | Hand board | Palm distance sensor | Data and power (4-core) | 30 AWG | violet |
| P2_Wire_Hand_Vibrator | Hand board | Vibration motor | Motor power (2-core) | 30 AWG | orange |

## Fingers

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_JointPin | 14 | AISI 304 | 3 mm axle of each finger joint. |
| P2_JointBushing | 14 | Tin Bearing Bronze | Bronze sleeve so joints wear a cheap part, not the bone. |
| P2_ReturnSpring | 14 | Alloy Steel | Spiral spring that opens the joint when the tendon relaxes. |
| P2_JointAngleSensor | 14 | ABS | Magnetic sensor cap that measures the joint angle. |
| P2_FingerArmor | 9 | ABS | Replaceable guard on the back of each bone. |
| P2_Fingernail | 5 | AISI 304 | Thin steel nail for coins, paper and packets. |
| P2_FingerPad | 9 | Silicon Rubber | Ribbed silicone grip pad. |
| P2_FingertipPad | 5 | Silicon Rubber | Fingertip skin; hollowed so it presses on the force sensor. |
| P2_ForceSensor | 5 | Epoxy, Unfilled | Measures grip force at the fingertip so the hand does not crush things. |
| P2_TendonAnchor | 5 | Brass | Barrel the tendon is tied to. Pull it out sideways to re-string a finger. |
| P2_Index_1_Proximal | 1 | 7075-T6 (SN) | Index, proximal bone, machined aluminium. |
| P2_Tendon_Index_1 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Index_Sensor_1 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Index_2_Middle | 1 | 7075-T6 (SN) | Index, middle bone, machined aluminium. |
| P2_Tendon_Index_2 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Index_Sensor_2 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Index_3_Distal | 1 | 7075-T6 (SN) | Index, distal bone, machined aluminium. |
| P2_Tendon_Index_3 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Index_Sensor_3 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Middle_1_Proximal | 1 | 7075-T6 (SN) | Middle, proximal bone, machined aluminium. |
| P2_Tendon_Middle_1 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Middle_Sensor_1 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Middle_2_Middle | 1 | 7075-T6 (SN) | Middle, middle bone, machined aluminium. |
| P2_Tendon_Middle_2 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Middle_Sensor_2 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Middle_3_Distal | 1 | 7075-T6 (SN) | Middle, distal bone, machined aluminium. |
| P2_Tendon_Middle_3 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Middle_Sensor_3 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Ring_1_Proximal | 1 | 7075-T6 (SN) | Ring, proximal bone, machined aluminium. |
| P2_Tendon_Ring_1 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Ring_Sensor_1 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Ring_2_Middle | 1 | 7075-T6 (SN) | Ring, middle bone, machined aluminium. |
| P2_Tendon_Ring_2 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Ring_Sensor_2 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Ring_3_Distal | 1 | 7075-T6 (SN) | Ring, distal bone, machined aluminium. |
| P2_Tendon_Ring_3 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Ring_Sensor_3 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Little_1_Proximal | 1 | 7075-T6 (SN) | Little, proximal bone, machined aluminium. |
| P2_Tendon_Little_1 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Little_Sensor_1 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Little_2_Middle | 1 | 7075-T6 (SN) | Little, middle bone, machined aluminium. |
| P2_Tendon_Little_2 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Little_Sensor_2 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Little_3_Distal | 1 | 7075-T6 (SN) | Little, distal bone, machined aluminium. |
| P2_Tendon_Little_3 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Little_Sensor_3 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Thumb_1_Proximal | 1 | 7075-T6 (SN) | Thumb, proximal bone, machined aluminium. |
| P2_Tendon_Thumb_1 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Thumb_Sensor_1 | 1 | PVC Rigid | Sensor cable section inside this bone. |
| P2_Thumb_2_Distal | 1 | 7075-T6 (SN) | Thumb, distal bone, machined aluminium. |
| P2_Tendon_Thumb_2 | 1 | PE High Density | Tendon section inside this bone. |
| P2_Wire_Thumb_Sensor_2 | 1 | PVC Rigid | Sensor cable section inside this bone. |

## Palm

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Palm_Chassis | 1 | 7075-T6 (SN) | One-piece machined hand frame with a bay for the four finger actuators. |
| P2_Palm_BackCover | 1 | ABS | Lid over the actuators: four screws and the whole drive is in reach. |
| P2_Knuckle_Guard | 4 | 6061 Alloy | Knuckle armour. |
| P2_Palm_GripPad | 1 | Silicon Rubber | Palm skin with windows for the distance sensor and light. |
| P2_Palm_DistanceSensor | 1 | Epoxy, Unfilled | Sees an object before contact so the hand can pre-shape its grip. |
| P2_Palm_WorkLight | 1 | PC High Viscosity | LED for seeing what the hand is about to pick up; sits directly on the hand board. |
| P2_Hand_CircuitBoard | 1 | Epoxy, Unfilled | Drives the six hand motors, reads every finger sensor and talks to the forearm. |
| P2_Hand_Vibrator | 1 | AISI 304 | Buzzes to confirm a grip. |
| P2_Thumb_HingeBushing | 2 | Tin Bearing Bronze | Bronze bush in each thumb hinge arm. |
| P2_Thumb_Metacarpal | 1 | 7075-T6 (SN) | Base bone of the thumb: turns on the palm hinge and holds the thumb's bending motor. |
| P2_Thumb_BackPlate | 1 | ABS | Covers the thumb wiring. |
| P2_Thumb_HollowAxle | 1 | Alloy Steel | Hinge axle, hollow so the thumb's cable runs down its centre. |
| P2_Thumb_SwingMotor | 1 | Plain Carbon Steel | Gearmotor that swings the thumb across the palm; its shaft end drives the hinge axle. Outside is detailed; the windings inside are left as a hollow. |
| P2_Thumb_BendMotor | 1 | Plain Carbon Steel | Flat motor that reels in the thumb tendon. |
| P2_Thumb_Spool | 1 | Brass | Drum for the thumb tendon. |
| P2_Tendon_Thumb_Base | 1 | PE High Density | Thumb tendon from the spool around the first joint. |

## Actuators

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Actuator_Motor | 4 | Plain Carbon Steel | Micro metal gearmotor, 10 x 12 x 24 mm (75:1, 12 V class). A 50:1 version of the same size closes faster with less force. The windings are left as a hollow. |
| P2_Actuator_Coupling | 4 | Brass | Joins the motor shaft to the lead screw. |
| P2_Actuator_LeadScrew | 4 | AISI 304 | M3 lead screw with a real helical thread, 1 mm per turn (fast two-start type; one start drawn). |
| P2_Actuator_Frame | 4 | 6061 Alloy | Bracket for one motor, screw and guide rod. Its foot rests on the palm wall, so squeezing force goes straight into the palm instead of bending the bracket. |
| P2_Actuator_GuideRod | 4 | AISI 304 | Stops the nut spinning with the screw. |
| P2_Actuator_Nut | 4 | Tin Bearing Bronze | Slides along the screw and pulls the tendon. |
| P2_Tendon_Index_Palm | 1 | PE High Density | Dyneema-type tendon from the actuator nut to the knuckle; slides with the nut. |
| P2_Tendon_Middle_Palm | 1 | PE High Density | Dyneema-type tendon from the actuator nut to the knuckle; slides with the nut. |
| P2_Tendon_Ring_Palm | 1 | PE High Density | Dyneema-type tendon from the actuator nut to the knuckle; slides with the nut. |
| P2_Tendon_Little_Palm | 1 | PE High Density | Dyneema-type tendon from the actuator nut to the knuckle; slides with the nut. |

## Wrist

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_QuickRelease_Plug | 5 | 7075-T6 (SN) | Bayonet plug. The hand and every tool have one: push in, twist, locked. |
| P2_Contact_Board_Tool | 5 | Epoxy, Unfilled | Gold pads on the tool side of the changer. |
| P2_QuickRelease_Socket | 1 | 7075-T6 (SN) | Wrist side of the tool changer and moving half of the wrist hinge. |
| P2_Contact_Board_Wrist | 1 | Epoxy, Unfilled | Spring-contact board on the wrist side. |
| P2_ToolContact | 8 | Brass | Spring contact carrying power and data across the tool changer. |
| P2_QuickRelease_Collar | 1 | ABS | Bright ring you grip to release a tool. |
| P2_Wrist_Fork | 1 | 7075-T6 (SN) | Carries the wrist hinge; spins on the forearm bearing. |
| P2_Wrist_HollowAxle | 1 | Alloy Steel | Wrist hinge axle. The trunk cable enters its end and leaves through its middle. |
| P2_Wrist_BendMotor | 1 | Plain Carbon Steel | Flat geared motor that bends the wrist. |
| P2_Wrist_BendBrake | 1 | Alloy Steel | Holds the wrist angle with the motor off, saving battery. |
| P2_Wrist_HollowShaft | 1 | 7075-T6 (SN) | Spin axle of the wrist, hollow for the trunk cable. |
| P2_Wrist_Bearing_InnerRace | 1 | Alloy Steel | Inner ring of the bearing; turns with the moving side. |
| P2_Wrist_Bearing_OuterRace | 1 | Alloy Steel | Outer ring of the bearing; stays with the housing. |
| P2_Wrist_Gear_32T | 1 | 7075-T6 (SN) | Turns the hand palm-up or palm-down. |
| P2_Wrist_Pinion_12T | 1 | Alloy Steel | Driven by the wrist spin motor. |
| P2_Wrist_SpinMotor | 1 | Plain Carbon Steel | 16 mm planetary gearmotor for wrist spin, 45 mm long. Outside is detailed; the windings inside are left as a hollow. |
| P2_Wrist_RetainingRing | 1 | Alloy Steel | Keeps the gear on the shaft. |
| P2_SlipRing_Rotor | 1 | Brass | Turning half of the slip ring: gold tracks carry power and data while the hand spins. |
| P2_SlipRing_Stator | 1 | ABS | Fixed half of the slip ring, holding the brushes. |
| P2_Wrist_MotorBracket | 1 | 6061 Alloy | Holds the spin motor and the slip ring. |

## Forearm

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Forearm_WristBulkhead | 1 | Magnesium Alloy | Top frame plate and wrist bearing housing. |
| P2_Forearm_UpperPlate | 1 | Magnesium Alloy | Stiffens the frame and organises the cables passing up to the wrist. |
| P2_Forearm_MidRing | 1 | Magnesium Alloy | Stops the spars bowing under load. |
| P2_Forearm_ElbowBulkhead | 1 | Magnesium Alloy | Bottom frame plate. |
| P2_Forearm_Spar | 4 | 7075-T6 (SN) | Hollow structural rod, tapped at both ends; four of them form the frame. |
| P2_StatusLightRing | 1 | PC High Viscosity | Glowing ring: battery level and active grip at a glance. |
| P2_Forearm_Deck | 1 | 6061 Alloy | Spine plate for electronics and battery; also spreads heat. |
| P2_Battery_Cell_18650 | 6 | Plain Carbon Steel | Standard 18650 rechargeable cell, sold everywhere. |
| P2_Battery_Clip | 2 | ABS | Open clip: lift the hatch, press in fresh cells. |
| P2_Battery_Contact | 2 | Copper | Spring contact plate under a cell. |
| P2_Battery_Bridge | 1 | Copper | Joins the far ends of the two cells, putting them in series. |
| P2_Standoff_Short | 8 | Brass | Lifts a board off the deck. |
| P2_Standoff_Tall | 4 | Brass | Stacks the motor driver above the main board. |
| P2_Main_Controller | 1 | Epoxy, Unfilled | Reads muscle signals, picks the grip and commands every motor. |
| P2_Motor_Driver | 1 | Epoxy, Unfilled | Power stage for the wrist motors, plugged into the main board. |
| P2_Driver_Heatsink | 1 | 6061 Alloy | Finned cooler for the motor driver. |
| P2_Charger_Board | 1 | Epoxy, Unfilled | Charges and protects the cells, by cable or wireless. |
| P2_Fan_Frame | 1 | ABS | Draws air through the shell slots. |
| P2_Fan_Rotor | 1 | ABS | Seven-blade fan. |
| P2_Radio_Motion_Board | 1 | Epoxy, Unfilled | Bluetooth for the phone app, and a motion sensor that knows how the arm is held. |
| P2_Speaker | 1 | ABS | Beeps for low battery and mode changes. |
| P2_Forearm_Shell_ThumbSide | 1 | ABS | Outer cover, thumb side, with cooling slots. |
| P2_Forearm_Shell_FarSide | 1 | ABS | Outer cover, little-finger side, with charging port. |
| P2_Service_Hatch | 1 | ABS | Pulls off by hand: swap the battery in seconds. |
| P2_Status_Display | 1 | Epoxy, Unfilled | Small screen: battery, grip mode, faults. |
| P2_Mode_Button | 3 | Silicon Rubber | Power, grip mode and lock buttons. |
| P2_Hatch_Magnet | 2 | Alloy Steel | Holds the hatch shut without tools. |
| P2_Hatch_Post | 2 | Alloy Steel | Steel post the hatch magnets grab. |
| P2_Wireless_ChargeCoil | 1 | Copper | Charge by resting the arm on a pad. |
| P2_USB_Port | 1 | Alloy Steel | Wired charging and settings. |
| P2_Bumper_Wrist | 1 | Rubber | Rubber ring that takes the knocks. |
| P2_Bumper_Elbow | 1 | Rubber | Rubber ring that takes the knocks. |

## Elbow

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Elbow_ForearmYoke | 1 | 7075-T6 (SN) | Fork bolted under the forearm; one ear is drilled for the trunk cable. |
| P2_Elbow_Clevis | 1 | 7075-T6 (SN) | Upper fork; both ears reach back to hold a motor, and the cross bar carries the cable. |
| P2_Elbow_Bearing_InnerRace | 2 | Alloy Steel | Inner ring of the bearing; turns with the moving side. |
| P2_Elbow_Bearing_OuterRace | 2 | Alloy Steel | Outer ring of the bearing; stays with the housing. |
| P2_Elbow_HollowAxle | 1 | Alloy Steel | 10 mm main axle; the trunk cable enters its end so it only twists when the elbow bends. |
| P2_Elbow_Gear_51T | 1 | Alloy Steel | Hardened main elbow gear: 4.25 to 1, chosen so the elbow can lift a useful load. |
| P2_Elbow_Pinion_12T | 1 | Alloy Steel | Shared by both elbow motors. |
| P2_Elbow_Motor | 2 | Plain Carbon Steel | 20 x 46 mm metal gearmotor (391:1, 12 V class); two of them double the lifting torque. Outside is detailed; the windings inside are left as a hollow. |
| P2_Elbow_Spacer | 2 | 6061 Alloy | Centres the gear. |
| P2_Elbow_ThrustWasher | 2 | PTFE (general) | Low-friction washer between forks. |
| P2_Elbow_AxleClip | 2 | Alloy Steel | Snap ring that keeps the axle in place. |
| P2_Elbow_LiftSpring | 1 | Alloy Steel | Spiral spring that carries some of the forearm's weight. |
| P2_Elbow_BrakeDisc | 1 | AISI 304 | Brake disc on the axle. |
| P2_Elbow_BrakeCaliper | 1 | 7075-T6 (SN) | Clamps on power loss, so a heavy bag never drops. |
| P2_Elbow_BrakeCoil | 1 | Copper | Electromagnet that releases the brake. |
| P2_Elbow_AngleSensor | 1 | Epoxy, Unfilled | Reads the exact elbow angle. |
| P2_Elbow_BumpStop | 2 | Rubber | Rubber stop. |
| P2_Elbow_Driver | 1 | Epoxy, Unfilled | Drives both elbow motors and the brake, right beside them. |

## UpperArm Socket

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Humeral_Housing | 1 | Magnesium Alloy | Holds the upper-arm rotation bearing. |
| P2_Humeral_Rotor | 1 | 7075-T6 (SN) | Turntable under the elbow with a hollow hub for the trunk cable. |
| P2_Humeral_Bearing_InnerRace | 1 | Alloy Steel | Inner ring of the bearing; turns with the moving side. |
| P2_Humeral_Bearing_OuterRace | 1 | Alloy Steel | Outer ring of the bearing; stays with the housing. |
| P2_Bearing_Ball_3mm | 40 | Alloy Steel | 3 mm steel ball used in every large bearing. |
| P2_Humeral_Gear_40T | 1 | 7075-T6 (SN) | Turns the whole forearm. |
| P2_Humeral_Pinion_12T | 1 | Alloy Steel | Driven by the rotation motor. |
| P2_Humeral_Motor | 1 | Plain Carbon Steel | 16 mm planetary gearmotor for upper-arm rotation, 45 mm long. Outside is detailed; the windings inside are left as a hollow. |
| P2_Humeral_RetainingRing | 1 | Alloy Steel | Keeps the gear on the hub. |
| P2_UpperArm_MidPlate | 1 | Magnesium Alloy | Shelf for the motor, pump and power board. |
| P2_UpperArm_SocketPlate | 1 | 7075-T6 (SN) | Strong plate joining the frame to the socket. |
| P2_UpperArm_Spar | 4 | 7075-T6 (SN) | Hollow structural rod, tapped at both ends; four of them form the frame. |
| P2_Battery_Holder | 2 | ABS | Spaces the four main cells. |
| P2_Battery_BusBar | 3 | Nickel | Nickel strip joining two cells. |
| P2_Battery_EndTab | 2 | Nickel | Output tab at the end of the series string. |
| P2_Battery_Insulator | 1 | PTFE (general) | Keeps the cell ends from shorting on the metal plate. |
| P2_Battery_Manager | 1 | Epoxy, Unfilled | Protects and balances the main cells. |
| P2_Power_And_Muscle_Board | 1 | Epoxy, Unfilled | Master power switch, muscle-signal amplifiers and pump control. |
| P2_Vacuum_Pump | 1 | Plain Carbon Steel | Pulls a light vacuum so the socket never slips. |
| P2_UpperArm_Shell_ThumbSide | 1 | ABS | Outer cover of the upper arm. |
| P2_UpperArm_Shell_FarSide | 1 | ABS | Outer cover of the upper arm. |
| P2_Socket_Shell | 1 | PA Type 6 | Rigid cup with cable grooves. A real one is shaped from a scan of the wearer. |
| P2_Socket_Liner | 1 | Silicon Rubber | Soft sleeve against the skin. |
| P2_EMG_Sensor | 7 | AISI 304 | Muscle-signal electrode (ring and centre pair); seven of them recognise different grips. |
| P2_EMG_Reference | 1 | AISI 304 | Reference electrode: muscle signals are measured against it. |
| P2_Touch_Buzzer | 2 | Brass | Plays fingertip force back onto the skin, so you feel your grip. |
| P2_Cable_Cover_Long | 2 | ABS | Protects the sensor cable on the outside of the socket. |
| P2_Cable_Cover_Short | 2 | ABS | Protects the front and back sensor cables. |
| P2_Fit_Dial | 1 | ABS | Twist to tighten the socket with one hand. |
| P2_Vacuum_Valve | 1 | Brass | Press to let air in and take the arm off. |
| P2_Socket_Strap | 1 | Nylon 101 | Safety strap. |
| P2_Strap_Buckle | 1 | 6061 Alloy | Strap buckle. |

## Wiring

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Wire_Main_Trunk | 1 | PVC Rigid | Battery +/- and data (trunk): Power board to Upper-arm hub. |
| P2_Wire_Humeral_Motor | 1 | PVC Rigid | Motor power (2-core): Power board to Upper-arm rotation motor. |
| P2_Wire_Vacuum_Pump | 1 | PVC Rigid | Motor power (2-core): Power board to Vacuum pump. |
| P2_Wire_Main_Cells_Positive | 1 | PVC Rigid | Battery +: Main cells + to Battery manager. |
| P2_Wire_Main_Cells_Negative | 1 | PVC Rigid | Battery -: Main cells - to Battery manager. |
| P2_Wire_Balance_1 | 1 | PVC Rigid | Cell balancing: Joint between two cells to Battery manager. |
| P2_Wire_Balance_3 | 1 | PVC Rigid | Cell balancing: Joint between two cells to Battery manager. |
| P2_Wire_Balance_2 | 1 | PVC Rigid | Cell balancing: Joint between two cells to Battery manager. |
| P2_Wire_Battery_To_Board | 1 | PVC Rigid | Protected battery power: Battery manager to Power board. |
| P2_Wire_Muscle_Thumb_Side | 1 | PVC Rigid | Muscle signals (shielded): Power board to Side sensors and touch buzzer. |
| P2_Wire_Muscle_Thumb_Side_Branch1 | 1 | PVC Rigid | Muscle signal: Sensor cable to Muscle sensor. |
| P2_Wire_Muscle_Thumb_Side_Branch2 | 1 | PVC Rigid | Muscle signal: Sensor cable to Muscle sensor. |
| P2_Wire_Muscle_Front | 1 | PVC Rigid | Muscle signals (shielded): Power board to Front/back sensors. |
| P2_Wire_Muscle_Front_Branch1 | 1 | PVC Rigid | Muscle signal: Sensor cable to Muscle sensor. |
| P2_Wire_Muscle_Far_Side | 1 | PVC Rigid | Muscle signals (shielded): Power board to Side sensors and touch buzzer. |
| P2_Wire_Muscle_Far_Side_Branch1 | 1 | PVC Rigid | Muscle signal: Sensor cable to Muscle sensor. |
| P2_Wire_Muscle_Far_Side_Branch2 | 1 | PVC Rigid | Muscle signal: Sensor cable to Muscle sensor. |
| P2_Wire_Muscle_Back | 1 | PVC Rigid | Muscle signals (shielded): Power board to Front/back sensors. |
| P2_Wire_Muscle_Back_Branch1 | 1 | PVC Rigid | Muscle signal: Sensor cable to Muscle sensor. |
| P2_Hose_Vacuum | 1 | Silicon Rubber | Air: Vacuum pump to Inside of the socket. |
| P2_Wire_Humerus_Trunk | 1 | PVC Rigid | Battery +/- and data (trunk): Upper-arm hub to Elbow axle. |
| P2_Wire_Elbow_Driver | 1 | PVC Rigid | Battery +/- and data: Trunk at the cross bar to Elbow driver. |
| P2_Wire_Elbow_Motor_A | 1 | PVC Rigid | Motor power (2-core): Elbow driver to Elbow motor A. |
| P2_Wire_Elbow_Motor_B | 1 | PVC Rigid | Motor power (2-core): Elbow driver to Elbow motor B. |
| P2_Wire_Elbow_Brake | 1 | PVC Rigid | Brake power (2-core): Elbow driver to Brake coil. |
| P2_Wire_Elbow_AngleSensor | 1 | PVC Rigid | Data and power (4-core): Elbow driver to Elbow angle sensor. |
| P2_Wire_Elbow_Trunk | 1 | PVC Rigid | Battery +/- and data (trunk): Elbow axle to Main controller. |
| P2_Wire_SlipRing | 1 | PVC Rigid | Battery +/- and data (trunk): Main controller to Slip ring. |
| P2_Wire_Wrist_SpinMotor | 1 | PVC Rigid | Motor power (2-core): Motor driver to Wrist spin motor. |
| P2_Wire_LightRing | 1 | PVC Rigid | LED data and power (3-core): Main controller to Status light ring. |
| P2_Wire_USB | 1 | PVC Rigid | USB charging power and data: USB port to Charger board. |
| P2_Wire_Display | 1 | PVC Rigid | Screen and button lines (8-core): Main controller to Display and buttons. |
| P2_Wire_Fan | 1 | PVC Rigid | Fan power (2-core): Main controller to Cooling fan. |
| P2_Wire_Pack_Positive | 1 | PVC Rigid | Battery +: Forearm cells + to Charger board. |
| P2_Wire_Pack_Negative | 1 | PVC Rigid | Battery -: Forearm cells - to Charger board. |
| P2_Wire_Charger_Power | 1 | PVC Rigid | Regulated power: Charger board to Main controller. |
| P2_Wire_ChargeCoil | 1 | PVC Rigid | Charging current: Charger board to Wireless charging coil. |
| P2_Wire_Radio | 1 | PVC Rigid | Data and power (4-core): Charger board to Radio and motion board. |
| P2_Wire_Speaker | 1 | PVC Rigid | Audio (2-core): Charger board to Speaker. |
| P2_Wire_Buttons | 1 | PVC Rigid | Button lines (4-core): Display board to Buttons. |
| P2_Wire_Wrist_Trunk | 1 | PVC Rigid | Battery +/- and data (trunk): Slip ring to Wrist hinge centre. |
| P2_Wire_Wrist_ToChanger | 1 | PVC Rigid | Battery +/- and data (trunk): Wrist hinge centre to Tool-changer contacts. |
| P2_Wire_Wrist_BendMotor | 1 | PVC Rigid | Motor power (2-core): Trunk at the wrist to Wrist bend motor. |
| P2_Wire_Wrist_Brake | 1 | PVC Rigid | Brake power (2-core): Trunk at the wrist to Wrist brake. |
| P2_Wire_JointSensor_Lead | 14 | PVC Rigid | Short lead joining each joint angle sensor to the sensor cable in the bone. |
| P2_Wire_Index_Motor | 1 | PVC Rigid | Motor power (2-core): Hand board to Index actuator motor. |
| P2_Wire_Index_Sensor_Palm | 1 | PVC Rigid | Sensor bus (4-core): Hand board to Index finger: 3 angle sensors and 1 force sensor. |
| P2_Wire_Middle_Motor | 1 | PVC Rigid | Motor power (2-core): Hand board to Middle actuator motor. |
| P2_Wire_Middle_Sensor_Palm | 1 | PVC Rigid | Sensor bus (4-core): Hand board to Middle finger: 3 angle sensors and 1 force sensor. |
| P2_Wire_Ring_Motor | 1 | PVC Rigid | Motor power (2-core): Hand board to Ring actuator motor. |
| P2_Wire_Ring_Sensor_Palm | 1 | PVC Rigid | Sensor bus (4-core): Hand board to Ring finger: 3 angle sensors and 1 force sensor. |
| P2_Wire_Little_Motor | 1 | PVC Rigid | Motor power (2-core): Hand board to Little actuator motor. |
| P2_Wire_Little_Sensor_Palm | 1 | PVC Rigid | Sensor bus (4-core): Hand board to Little finger: 3 angle sensors and 1 force sensor. |
| P2_Wire_Thumb_Sensor_Base | 1 | PVC Rigid | Sensor bus and motor power (6-core): Thumb hinge to Thumb sensors. |
| P2_Wire_Thumb_BendMotor | 1 | PVC Rigid | Motor power (2-core): Thumb cable to Thumb bend motor. |
| P2_Wire_Thumb_Palm | 1 | PVC Rigid | Sensor bus and motor power (6-core): Hand board to Thumb hinge. |
| P2_Wire_Thumb_SwingMotor | 1 | PVC Rigid | Motor power (2-core): Hand board to Thumb swing motor. |
| P2_Wire_Hand_Trunk | 1 | PVC Rigid | Battery +/- and data (4-core trunk): Tool-changer contacts to Hand board. |
| P2_Wire_Palm_DistanceSensor | 1 | PVC Rigid | Data and power (4-core): Hand board to Palm distance sensor. |
| P2_Wire_Hand_Vibrator | 1 | PVC Rigid | Motor power (2-core): Hand board to Vibration motor. |

## Hardware

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Screw_M2x4 | 20 | Alloy Steel | Socket head screw M2x4. Thread left plain, as is normal for bought fasteners in CAD. |
| P2_Screw_M3x10 | 26 | Alloy Steel | Socket head screw M3x10. Thread left plain, as is normal for bought fasteners in CAD. |
| P2_Screw_M3x14 | 6 | Alloy Steel | Socket head screw M3x14. Thread left plain, as is normal for bought fasteners in CAD. |

## Tools

| Part | Qty | Material | What it does |
|---|---|---|---|
| P2_Tool_Hook | 1 | 7075-T6 (SN) | Carry hook for bags and buckets. |
| P2_Tool_Clamp_Body | 1 | 6061 Alloy | Fixed half of the bike handlebar clamp (22 mm bar). |
| P2_Tool_Clamp_Cap | 1 | 6061 Alloy | Removable half, two bolts. |
| P2_Tool_Camera_Base | 1 | 6061 Alloy | Post for the camera platform. |
| P2_Tool_Camera_Plate | 1 | 6061 Alloy | Camera platform. |
| P2_Tool_Camera_Stud | 1 | AISI 304 | Standard 1/4 inch camera stud, real 20 per inch thread. |
| P2_Tool_Utensil_Sleeve | 1 | ABS | Takes cutlery, a brush or a pen. |
| P2_Tool_Thumbscrew | 1 | Brass | Finger-tight clamp screw. |
