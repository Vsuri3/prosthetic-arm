# ProArmMk2: wiring and electrical check

Part 1 is measured from the CAD. Part 2 is calculated from published specs of comparable parts. **No real hardware was tested**, so this shows whether the design should work, not that it does.

## 1. Is everything physically connected?

| Result | Check |
|---|---|
| PASS | 14 of 14 finger joint sensors reach both their sensor and the finger cable |
| PASS | 146 of 146 wire ends meet the part they should (measured to the edge of each cable) |
| PASS | 34 of 34 kinds of electrical device trace back to a battery |

## 2. Do the numbers work?

Motor figures are 12 V stall values, the worst case.

| Result | Check |
|---|---|
| PASS | Finger motors get 11.5 V during a full-force grip with a nearly flat battery (12.0 V) |
| PASS | Elbow motors get 12.0 V during a full-force lift with a nearly flat battery |
| PASS | Slip ring carries 3.5 A in a full-force grip; two 2 A tracks each way allow 4.0 A |
| **ATTENTION** | Slip ring would carry 5.1 A if every hand and wrist-bend motor stalled together; limit 4.0 A. The controller must cap hand current at about 3.5 A |
| PASS | Battery supplies 10.7 A if every motor in the arm stalls at once; good 18650 cells manage well over 20 A |
| PASS | Wires are thick enough for worst-case current |
| **ATTENTION** | From flat open, a finger closes to a power grip in about 2.3 s (15 mm of screw travel); commercial hands take roughly 1 s. The 50:1 motor of the same size would take about 1.6 s with two-thirds of the force |
| PASS | Each fingertip presses with about 10.0 N at half stall (it was 2.7 N), 40 N across four fingers |
| PASS | The actuator screw locks itself, so grip is held with the motors off (steel screw, bronze nut, lightly greased) |
| PASS | Each tendon carries about 123 N at half stall and 247 N at worst: use 1 mm Dyneema-type cord rated above 600 N, not nylon |
| PASS | Elbow holds the forearm level: needs 4.2 N.m for its own 1.91 kg, and has 7.9 N.m at half stall |
| PASS | Elbow can lift about 1.1 kg in the hand at half stall, not counting the lift spring |
| PASS | Elbow bends at up to about 41 degrees per second |
| PASS | The six cells (four upper arm, two forearm) hold 58 Wh; a 16-hour day with 1000 grips and 500 elbow moves uses about 43 Wh |

## 3. What the electronics design still has to get right

- **Sensor addresses.** Three joint sensors and a force sensor share each finger's 4-core cable. They must be digital sensors with different addresses, or chainable; many common magnetic sensors all use one fixed address and would clash.
- **Current limit** on the hand, as above, in firmware and in the driver hardware.
- **Thumb strength.** The four fingers are now stronger than the thumb's small flat motors are known to be. A hard pinch is limited by the thumb until a real motor is chosen for it.
- **Do not hold a stall.** The maker warns that stalling damages these motors. Squeeze briefly, then switch off and let the screw hold.
- **Safe failure.** The elbow brake clamps when power is lost. The wrist and hand must also do something safe when a cable breaks.
- **Battery safety.** Series lithium cells need a tested protection board, matched cells and fuses. Do not build this pack without supervision.
- **Skin contact.** Muscle electrodes must be electrically isolated from the charger. Never charge while wearing it.
- Flat thumb and wrist-bend motors are drawn to the space available; no matching stock part was identified. Their currents (0.5 A and 0.8 A) are assumptions.

**15 checks passed, 2 need attention.**
