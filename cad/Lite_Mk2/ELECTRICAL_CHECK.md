# LiteArmMk2: wiring and electrical check

Part 1 is measured from the CAD. Part 2 is calculated from published specs of comparable parts. **No real hardware was tested**, so this shows whether the design should work, not that it does.

## 1. Is everything physically connected?

| Result | Check |
|---|---|
| PASS | 16 of 16 wire ends meet the part they should (measured to the edge of each cable) |
| PASS | 7 of 7 kinds of electrical device trace back to a battery |

## 2. Do the numbers work?

| Result | Check |
|---|---|
| PASS | Motor gets 4.99 V from the 5 V power bank at a 2.0 A stall |
| PASS | Power bank supplies 2.1 A at worst; pick one rated 5 V, 3 A |
| PASS | Wires are thick enough for the motor stall current |
| PASS | Motor needs 0.34 N.m (3.5 kg.cm) to pull each finger cord with 10 N. Buy a 5-6 V gearmotor rated above that |
| **ATTENTION** | Many power banks switch themselves off below roughly 50-100 mA. Choose an always-on model, or the arm will go to sleep |
| PASS | A small 5000 mAh bank holds about 18 Wh; a 16-hour day with 1000 grips uses about 9 Wh |

The wearer lifts the forearm by hand: it weighs 0.69 kg and needs 1.1 N.m at the elbow when level, held by the lock pin.

**7 checks passed, 1 need attention.**
