// The heavy-duty arm: five powered digits, powered thumb opposition, powered wrist (bend + spin),
// dual-motor elbow with brake, powered upper-arm rotation, sensor-filled socket and swappable tools.
using System;
using System.Collections.Generic;

static class Pro
{
    const double OF = -42;     // forearm parts are modelled in their own height scale and placed 42 mm lower
    static Part m2, m3, m3L, plug;
    static double c40 = Math.Cos(40 * Math.PI / 180), s40 = Math.Sin(40 * Math.PI / 180);
    static double[] ThumbRot = { c40, -s40, 0, s40, c40, 0, 0, 0, 1 };
    static double[] P(double x, double y, double z) { return new double[] { x, y, z }; }

    public const string Notes =
@"A concept design at student-engineer level. It has **not** been strength-tested, electrically designed, medically reviewed or made safe to wear.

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

";

    public static void Define()
    {
        m2 = Core.Screw("08_Hardware", "P_Screw_M2x4", 1, 1.8, 1.6, 4);
        m3 = Core.Screw("08_Hardware", "P_Screw_M3x10", 1.5, 2.75, 3, 10);
        m3L = Core.Screw("08_Hardware", "P_Screw_M3x14", 1.5, 2.75, 3, 14);
        UpperArm(); Elbow(); Forearm(); Wrist(); Hand(); Tools(); PosesList();
    }

    // ================= HAND =================
    static void Bone(double L, bool tip)
    {
        Kit.Boss("Side profile - rounded knuckles", Pl.Right, -8, 8, delegate
        { Kit.Line(-7, 0, -7, L); Kit.Arc(-7, L, 0, L + 7, 7, L); Kit.Line(7, L, 7, 0); Kit.Arc(7, 0, 0, -7, -7, 0); });
        Kit.Thru("Fork slot", Pl.Front, delegate { Kit.Rect(-3.6, -9, 3.6, 8); });
        if (!tip) Kit.Thru("Tongue", Pl.Front, delegate { Kit.Rect(3.4, L - 8, 10, L + 9); Kit.Rect(-10, L - 8, -3.4, L + 9); });
        Kit.Thru("Pin hole", Pl.Right, delegate { Kit.Circ(0, 0, 1.55); });
        if (!tip) Kit.Thru("Bushing seat", Pl.Right, delegate { Kit.Circ(0, L, 2.5); });
        Kit.Cut("Spring pocket", Pl.Right, 6.5, 9, delegate { Kit.Circ(0, 0, 5); });
        Kit.Cut("Angle sensor pocket", Pl.Right, -9, -6.5, delegate { Kit.Circ(0, 0, 5); });
        Kit.Cut("Tendon channel", Pl.Top, -10, tip ? L * 0.5 : L + 10, delegate { Kit.Circ(0, 4.5, 0.8); });
        double ys = tip ? L * 0.6 - 1 : L / 2;
        Kit.Cut("Armour screw hole", Pl.Front, -8, -3.9, delegate { Kit.Circ(0, ys, 1.05); });
        if (tip) Kit.Cut("Tendon anchor hole", Pl.Right, -9, 0, delegate { Kit.Circ(4.5, L * 0.5, 1.5); });
        if (L > 30)
        {
            Kit.Cut("Weight relief, thumb side", Pl.Right, 6.8, 9, delegate { Kit.Rect(-3.5, 11, 3.5, L - 11); });
            Kit.Cut("Weight relief, far side", Pl.Right, -9, -6.8, delegate { Kit.Rect(-3.5, 11, 3.5, L - 11); });
        }
    }

    static Part pin, bush, spring, sensorCap, armor, nail, pad, tipPad, force, anchor;
    static void Digit(string name, Func<double, double, double[]> T, double z, double[] rot, double[] len, string parent)
    {
        double y = 0;
        for (int i = 0; i < len.Length; i++)
        {
            bool tip = i == len.Length - 1;
            double L = len[i]; string link = name + (i + 1);
            string bn = tip ? "Distal" : i == 0 ? "Proximal" : "Middle";
            Part b = Core.Def("01_Fingers", "P_" + name + "_" + (i + 1) + "_" + bn, Core.Al7, Core.Frame, name + ", " + bn.ToLower() + " bone, machined aluminium.", delegate { Bone(L, tip); });
            double[] j = T(0, y), m = T(0, y + L / 2), t = T(0, y + L * 0.6), n = T(0, y + L * 0.6 + 2), ns = T(0, y + L * 0.6 - 1), an = T(0, y + L * 0.5);
            Core.Put(parent, pin, j[0], j[1], z, rot); Core.Put(parent, bush, j[0], j[1], z, rot);
            Core.Put(link, b, j[0], j[1], z, rot);
            Core.Put(link, spring, j[0], j[1], z, rot); Core.Put(link, sensorCap, j[0], j[1], z, rot);
            double[] back = { rot[0], rot[1], 0, 0, 0, -1, -rot[1] * -1 * -1, rot[0], 0 };   // screw axis pointing out of the back of the hand
            back[6] = -rot[1]; back[7] = rot[0];
            if (!tip)
            {
                Core.Put(link, armor, m[0], m[1], z - 7, rot); Core.Put(link, m2, m[0], m[1], z - 8.6, back);
                Core.Put(link, pad, m[0], m[1], z + 7, rot);
            }
            else
            {
                Core.Put(link, nail, n[0], n[1], z - 7, rot); Core.Put(link, m2, ns[0], ns[1], z - 8, back);
                Core.Put(link, force, t[0], t[1], z + 7, rot); Core.Put(link, tipPad, t[0], t[1], z + 7, rot);
                Core.Put(link, anchor, an[0], an[1], z + 4.5, rot);
            }
            Core.Joint(name + " joint " + (i + 1), parent, pin, link, b, j[0], j[1], z, false, name == "Thumb" ? 70 : 85);
            parent = link; y += L;
        }
    }

    static void Hand()
    {
        const string F = "01_Fingers", H = "02_Palm";
        string[] names = { "Index", "Middle", "Ring", "Little" };
        double[] cx = { 27, 9, -9, -27 }, mcp = { 90, 95, 91, 82 }, top = { 82, 87, 83, 74 };
        double[][] len = { new double[] { 40, 25, 22 }, new double[] { 44, 28, 23 }, new double[] { 41, 26, 22 }, new double[] { 32, 21, 20 } };

        pin = Core.Def(F, "P_JointPin", Core.SS, Core.Steel, "3 mm axle of each finger joint.", delegate { Core.DiscX("Pin", -6.5, 6.5, 1.5); });
        bush = Core.Def(F, "P_JointBushing", Core.Bz, Core.Gold, "Bronze sleeve so joints wear a cheap part, not the bone.", delegate { Core.DiscX("Sleeve", -3.4, 3.4, 2.5, 1.5); });
        spring = Core.Def(F, "P_ReturnSpring", Core.St, Core.Steel, "Spiral spring that opens the joint when the tendon relaxes.", delegate { Core.Spiral("Spiral strip", 6.6, 7.8, 1.9, 4.6, 3, 0.4); });
        sensorCap = Core.Def(F, "P_JointAngleSensor", Core.Abs, Core.Orange, "Magnetic sensor cap that measures the joint angle.", delegate { Core.DiscX("Cap", -7.9, -6.5, 4.8); });
        armor = Core.Def(F, "P_FingerArmor", Core.Abs, Core.Teal, "Replaceable guard on the back of each bone.", delegate
        { Core.Box("Plate", -6, 6, -5, 5, -1.6, 0); Kit.Thru("Screw hole", Pl.Front, delegate { Kit.Circ(0, 0, 1.1); }); });
        nail = Core.Def(F, "P_Fingernail", Core.SS, Core.Steel, "Thin steel nail for coins, paper and packets.", delegate
        {
            Kit.Boss("Nail", Pl.Front, -1, 0, delegate { Kit.Line(-5, -6, -5, 5); Kit.Arc(-5, 5, 0, 9, 5, 5); Kit.Line(5, 5, 5, -6); Kit.Line(5, -6, -5, -6); });
            Kit.Thru("Screw hole", Pl.Front, delegate { Kit.Circ(0, -3, 1.1); });
        });
        pad = Core.Def(F, "P_FingerPad", Core.Sil, Core.Soft, "Silicone grip pad.", delegate { Core.Box("Pad", -5.5, 5.5, -5, 5, 0, 1.5); });
        tipPad = Core.Def(F, "P_FingertipPad", Core.Sil, Core.Soft, "Fingertip skin; hollowed so it presses on the force sensor.", delegate
        { Core.Box("Pad", -5.5, 5.5, -6, 6, 0, 2.2); Kit.Cut("Sensor hollow", Pl.Front, 0, 0.7, delegate { Kit.Circ(0, 0, 4.1); }); });
        force = Core.Def(F, "P_ForceSensor", Core.Ep, Core.Orange, "Measures grip force at the fingertip so the hand does not crush things.", delegate { Kit.Boss("Disc", Pl.Front, 0, 0.6, delegate { Kit.Circ(0, 0, 4); }); });
        anchor = Core.Def(F, "P_TendonAnchor", Core.Br, Core.Gold, "Barrel the tendon is tied to. Pull it out sideways to re-string a finger.", delegate { Core.DiscX("Barrel", -7.9, -0.1, 1.45); });

        Part gearT = Core.Gear(H, "P_Thumb_Gear_20T", Core.Al7, "Swings the thumb across the palm.", 20, 1, 0, 2, 2.5, true);
        Part pinT = Core.Gear(H, "P_Thumb_Pinion_10T", Core.Br, "Driven by the motor inside the palm.", 10, 1, 18, 2, 1, true);
        Part motT = Core.Motor(H, "P_Thumb_Motor", "Micro gearmotor hidden in the palm for thumb opposition", 5, 21, 3, 1, 2);

        Part palm = Core.Def(H, "P_Palm_Chassis", Core.Al7, Core.Frame, "One-piece machined hand frame.", delegate
        {
            Kit.Boss("Palm outline", Pl.Front, -12, 7, delegate { Kit.Poly(-30, 0, 33, 0, 33, 44, 36, 52, 36, 82, 18, 82, 18, 87, 0, 87, 0, 83, -18, 83, -18, 74, -36, 74, -36, 10); });
            for (int i = 0; i < 4; i++)
            {
                double x = cx[i], h = mcp[i];
                Core.Ear(names[i] + " knuckle", x - 3.4, x + 3.4, h, 7, h - 10);
                Kit.Cut(names[i] + " bushing seat", Pl.Right, x - 4, x + 4, delegate { Kit.Circ(0, h, 2.5); });
            }
            foreach (double y in new double[] { 4, 26 })
                Kit.Boss("Thumb hinge arm at " + y, Pl.Top, y, y + 4, delegate
                { Kit.Line(30, -12, 42, -12); Kit.Arc(42, -12, 49, -5, 42, 2); Kit.Line(42, 2, 30, 2); Kit.Line(30, 2, 30, -12); });
            Kit.Cut("Thumb bushing seats", Pl.Top, 3, 31, delegate { Kit.Circ(42, -5, 3.5); });
            Kit.Cut("Thumb gear slot", Pl.Front, -13, 2, delegate { Kit.Rect(20, 30.6, 40, 35.4); });
            Kit.Cut("Thumb motor pocket", Pl.Top, 9, 31, delegate { Kit.Circ(27, -5, 5.1); });
            Kit.Cut("Cover recess", Pl.Front, -13, -10, delegate { Kit.Rect(-32, 8, 19, 68); });
            Kit.Cut("Electronics bay", Pl.Front, -13, -2, delegate { Kit.Rect(-28, 12, 15, 64); });
            Kit.Cut("Cover screw holes", Pl.Front, -11, -7.5, delegate { foreach (double x in new double[] { -30, 17 }) foreach (double y in new double[] { 10, 66 }) Kit.Circ(x, y, 1.05); });
            Kit.Thru("Tendon channels", Pl.Top, delegate { foreach (double x in cx) Kit.Circ(x, 4.5, 0.8); });
            Kit.Cut("Wrist screw holes", Pl.Top, -1, 7.5, delegate { Kit.Circ(17, -2, 1.55); Kit.Circ(-17, -2, 1.55); });
        });
        Core.Put("Hand", palm, 0, 0, 0);
        Part cover = Core.Def(H, "P_Palm_BackCover", Core.Abs, Core.Teal, "Lid over the hand electronics.", delegate
        {
            Core.Box("Plate", -31.8, 18.8, 8.2, 67.8, -12, -10);
            Kit.Thru("Screw holes", Pl.Front, delegate { foreach (double x in new double[] { -30, 17 }) foreach (double y in new double[] { 10, 66 }) Kit.Circ(x, y, 1.1); });
        });
        Core.Put("HandCovers", cover, 0, 0, 0);
        foreach (double x in new double[] { -30, 17 }) foreach (double y in new double[] { 10, 66 }) Core.Put("HandCovers", m2, x, y, -12, Core.YtoNegZ);
        Core.Locked["HandCovers"] = "Hand";
        Part guard = Core.Def(H, "P_Knuckle_Guard", Core.Al, Core.Teal, "Knuckle armour.", delegate { Core.Box("Guard", -7.5, 7.5, -2.5, 2.5, -2, 0); });
        for (int i = 0; i < 4; i++) Core.Put("Hand", guard, cx[i], top[i] - 3, -12);
        Part ppad = Core.Def(H, "P_Palm_GripPad", Core.Sil, Core.Soft, "Palm skin with windows for the distance sensor and light.", delegate
        {
            Kit.Boss("Pad", Pl.Front, 7, 9, delegate { Kit.Poly(-26, 8, 24, 8, 24, 52, 28, 68, -28, 66, -32, 50, -32, 14); });
            Kit.Thru("Windows", Pl.Front, delegate { Kit.Circ(0, 40, 5); Kit.Circ(0, 26, 2.6); });
        });
        Core.Put("Hand", ppad, 0, 0, 0);
        Core.Put("Hand", Core.Def(H, "P_Palm_DistanceSensor", Core.Ep, Core.Dark, "Sees an object before contact so the hand can pre-shape its grip.", delegate { Kit.Boss("Puck", Pl.Front, 7, 9.2, delegate { Kit.Circ(0, 40, 4.8); }); }), 0, 0, 0);
        Core.Put("Hand", Core.Def(H, "P_Palm_WorkLight", "PC High Viscosity", Core.White, "LED for seeing what the hand is about to pick up.", delegate { Kit.Boss("Lens", Pl.Front, 7, 9.2, delegate { Kit.Circ(0, 26, 2.4); }); }), 0, 0, 0);
        Core.Put("Hand", Core.Def(H, "P_Hand_CircuitBoard", Core.Ep, Core.Green, "Collects every finger sensor and talks to the forearm.", delegate
        {
            Core.Box("Board", -26, 13, 14, 62, -4, -2);
            Kit.Boss("Chips", Pl.Front, -6.5, -4, delegate { Kit.Rect(-6, 18, 8, 32); Kit.Rect(-22, 20, -12, 28); Kit.Rect(-2, 44, 6, 54); });
        }), 0, 0, 0);
        Core.Put("Hand", Core.Def(H, "P_Hand_Vibrator", Core.SS, Core.Steel, "Buzzes to confirm a grip.", delegate { Kit.Boss("Coin", Pl.Front, -6.7, -4, delegate { Kit.Circ(-15, 50, 5); }); }), 0, 0, 0);

        for (int i = 0; i < 4; i++)
        {
            double x0 = cx[i], y0 = mcp[i];
            Digit(names[i], delegate(double x, double y) { return new double[] { x0 + x, y0 + y }; }, 0, Core.I, len[i], "Hand");
        }

        // Thumb: swings about a vertical hinge, then bends at two joints.
        const double ax = 42, ay = 6, az = -5, jx = 66, jy = 32;
        Part tb = Core.Def(H, "P_Thumb_HingeBushing", Core.Bz, Core.Gold, "Bronze bush in each thumb hinge arm.", delegate { Core.Disc("Sleeve", -2, 2, 3.5, 2.5); });
        Core.Put("Hand", tb, ax, 6, az); Core.Put("Hand", tb, ax, 28, az);
        Part turret = Core.Def(H, "P_Thumb_Turret", Core.Al7, Core.Frame, "Rotating base of the thumb.", delegate
        {
            Core.Disc("Barrel", 2.2, 19.8, 7);
            Kit.Boss("Arm", Pl.Front, -7, 7, delegate { Kit.Poly(0, 2.5, 13, 2.5, 16.5, 6.17, 5.77, 15.17, 3, 19.5, 0, 19.5); });
            Kit.Thru("Seat for the thumb mount", Pl.Front, delegate
            {
                double[] q = new double[8], lx = { -7, 7, 7, -7 }, ly = { -20, -20, -8, -8 };
                for (int k = 0; k < 4; k++) { q[2 * k] = jx - ax + lx[k] * c40 + ly[k] * s40; q[2 * k + 1] = jy - ay - lx[k] * s40 + ly[k] * c40; }
                Kit.Poly(q);
            });
            Kit.Thru("Axle bore", Pl.Top, delegate { Kit.Circ(0, 0, 2.5); });
        });
        Core.Put("ThumbBase", turret, ax, ay, az);
        Core.Put("ThumbBase", Core.Def(H, "P_Thumb_Axle", Core.St, Core.Steel, "Axle joining the thumb gear and turret.", delegate { Core.Disc("Axle", -2, 29, 2.5); }), ax, ay, az);
        Core.Put("ThumbBase", gearT, ax, 33, az);
        Core.Put("ThumbBase", Core.Def(H, "P_Thumb_Mount", Core.Al7, Core.Frame, "Sets the thumb at 40 degrees.", delegate
        { Core.Box("Block", -7, 7, -20, -8, -7, 7); Core.Ear("Knuckle", -3.4, 3.4, 0, 7, -9); Kit.Thru("Bushing seat", Pl.Right, delegate { Kit.Circ(0, 0, 2.5); }); }), jx, jy, az, ThumbRot);
        Core.Joint("Thumb opposition", "Hand", tb, "ThumbBase", turret, ax, ay, az, true, 90);
        Digit("Thumb", delegate(double x, double y) { return new double[] { jx + x * c40 + y * s40, jy - x * s40 + y * c40 }; }, az, ThumbRot, new double[] { 34, 24 }, "ThumbBase");
        Core.Put("Hand", motT, 27, 33, az);
        Core.Put("ThumbPinion", pinT, 27, 33, az);
        Core.Joint("Thumb pinion", "Hand", motT, "ThumbPinion", pinT, 27, 33, az, true, 0);
        Core.Mesh("Thumb", "ThumbBase", gearT, P(ax, 33, az), true, 20, "ThumbPinion", pinT, P(27, 33, az), true, 10);
    }

    // ================= WRIST =================
    static void Wrist()
    {
        const string F = "03_Wrist";
        const double ax = -32;    // height of the wrist bending axis
        plug = Core.Def(F, "P_QuickRelease_Plug", Core.Al7, Core.Steel, "Bayonet plug. The hand and every tool have one: push in, twist, locked.", delegate
        {
            Core.Disc("Flange", -6, 0, 24); Core.Disc("Spigot", -16, -6, 12);
            Kit.Boss("Three locking lugs", Pl.Top, -14, -11, delegate { for (int k = 0; k < 3; k++) Kit.Circ(12 * Math.Cos(k * 2.0944), 12 * Math.Sin(k * 2.0944), 2.2); });
            Kit.Thru("Screw holes", Pl.Top, delegate { Kit.Circ(17, -2, 1.55); Kit.Circ(-17, -2, 1.55); });
            Kit.Cut("Sunk screw heads", Pl.Top, -7, -3, delegate { Kit.Circ(17, -2, 2.9); Kit.Circ(-17, -2, 2.9); });
        });
        Core.Put("Hand", plug, 0, 0, 0);
        Core.Put("Hand", m3, 17, -3, -2, Core.FlipZ); Core.Put("Hand", m3, -17, -3, -2, Core.FlipZ);
        Part head = Core.Def(F, "P_QuickRelease_Socket", Core.Al7, Core.Frame, "Wrist side of the tool changer, also the moving half of the wrist hinge.", delegate
        {
            Core.Disc("Cup", 12, 25.8, 20);
            Core.Ear("Hinge tongue", -8, 8, 0, 9, 13);
            Kit.Cut("Spigot bore", Pl.Top, 15, 27, delegate { Kit.Circ(0, 0, 12.1); });
            Kit.Cut("Locking groove", Pl.Top, 17.7, 21.3, delegate { Kit.Circ(0, 0, 14.6); });
            Kit.Cut("Lug entry slots", Pl.Top, 17.7, 27, delegate { for (int k = 0; k < 3; k++) Kit.Circ(12 * Math.Cos(k * 2.0944 + 1.0472), 12 * Math.Sin(k * 2.0944 + 1.0472), 2.4); });
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, 0, 4); });
        });
        Core.Put("Hand", head, 0, ax, 0);
        Core.Put("Hand", Core.Def(F, "P_QuickRelease_Collar", Core.Abs, Core.Orange, "Bright ring you grip to release a tool.", delegate
        { Core.Disc("Ring", -17, -7, 23, 20); Kit.Cut("Finger grips", Pl.Top, -18, -6, delegate { for (int k = 0; k < 12; k++) Kit.Circ(24 * Math.Cos(k * Math.PI / 6), 24 * Math.Sin(k * Math.PI / 6), 2); }); }), 0, 0, 0);
        Part pogo = Core.Def(F, "P_ToolContact", Core.Br, Core.Gold, "Spring contact carrying power and data across the tool changer.", delegate { Core.Disc("Contact", -17, -16, 1); });
        foreach (double x in new double[] { -6, -2, 2, 6 }) Core.Put("Hand", pogo, x, 0, 0);

        Part fork = Core.Def(F, "P_Wrist_Fork", Core.Al7, Core.Frame, "Carries the wrist hinge; spins on the forearm bearing.", delegate
        {
            Core.Disc("Base", -48, -44, 20);
            Core.Ear("Ear, thumb side", 8.3, 14, ax, 9, -46); Core.Ear("Ear, far side", -14, -8.3, ax, 9, -46);
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, ax, 4); });
        });
        Core.Put("WristRotor", fork, 0, 0, 0);
        Part axle = Core.Def(F, "P_Wrist_HingeAxle", Core.St, Core.Steel, "Axle for wrist bending.", delegate { Core.DiscX("Axle", -20, 14, 4); });
        Core.Put("WristRotor", axle, 0, ax, 0);
        Core.Put("WristRotor", Core.Def(F, "P_Wrist_BendMotor", Core.Mot, Core.Dark, "Flat motor that bends the wrist (envelope model).", delegate { Core.DiscX("Motor", 14, 22, 9); Core.DiscX("Rear cap", 22, 24, 6); }), 0, ax, 0);
        Core.Put("WristRotor", Core.Def(F, "P_Wrist_BendBrake", Core.St, Core.Orange, "Holds the wrist angle with the motor off, saving battery.", delegate { Core.DiscX("Brake", -20, -14, 8, 4); }), 0, ax, 0);
        Core.Joint("Wrist bend", "WristRotor", axle, "Hand", head, 0, ax, 0, false, 50, 50);

        Core.Put("WristRotor", Core.Def(F, "P_Wrist_Shaft", Core.Al7, Core.Steel, "Spin axle of the wrist.", delegate { Core.Turned("Stepped shaft", 360, 0, -32, 7.5, -32, 7.5, -11, 9, -11, 9, -6, 0, -6); }), 0, OF, 0);
        Part wi, wo;
        Core.Bearing(F, "P_Wrist_Bearing", true, 7.5, 16, 11, 3.5, 10, "WristRotor", "Forearm", new double[][] { P(0, -14.5 + OF, 0) }, out wi, out wo);
        Core.Joint("Wrist spin", "Forearm", wo, "WristRotor", wi, 0, -14.5 + OF, 0, true, 0);
        Part g = Core.Gear(F, "P_Wrist_Gear_32T", Core.Al7, "Turns the hand palm-up or palm-down.", 32, 1, 0, 3, 7.5, true);
        Part p = Core.Gear(F, "P_Wrist_Pinion_12T", Core.Br, "Driven by the wrist spin motor.", 12, 1, 15, 3, 1.5, true);
        Part m = Core.Motor(F, "P_Wrist_SpinMotor", "16 mm gearmotor for wrist spin", 8, 26, 7, 1.5, 3);
        Core.Put("WristRotor", g, 0, -25 + OF, 0); Core.Put("Forearm", m, 0, -25 + OF, -22); Core.Put("WristPinion", p, 0, -25 + OF, -22);
        Core.Joint("Wrist pinion", "Forearm", m, "WristPinion", p, 0, -25 + OF, -22, true, 0);
        Core.Mesh("Wrist spin", "WristRotor", g, P(0, -25 + OF, 0), true, 32, "WristPinion", p, P(0, -25 + OF, -22), true, 12);
        Core.Put("WristRotor", Core.Def(F, "P_Wrist_RetainingRing", Core.St, Core.Dark, "Keeps the gear on the shaft.", delegate { Core.Disc("Ring", -29.2, -28, 10, 7.5); }), 0, OF, 0);
        Core.Put("WristRotor", Core.Def(F, "P_Wrist_SlipRing", Core.Abs, Core.Gold, "Lets the wrist spin forever without twisting wires.", delegate { Core.Disc("Body", -50, -32, 10); }), 0, OF, 0);
        Core.Put("Forearm", Core.Def(F, "P_Wrist_MotorBracket", Core.Al, Core.Frame, "Holds the spin motor.", delegate
        {
            Kit.Boss("Motor plate", Pl.Top, -32, -30, delegate { Kit.Rect(-10, -32, 10, -12); });
            Core.Box("Wall", -10, 10, -30, -20, -32, -29.2);
            Kit.Thru("Shaft hole", Pl.Top, delegate { Kit.Circ(0, -22, 2.5); });
        }), 0, OF, 0);
    }

    // ================= FOREARM =================
    static double Ri(double y) { return 34.2 + 6 * (-9 - y) / 233.0; }
    static void Rods(double y0, double y1, double r, double at)
    { Kit.Cut("Spar holes " + r, Pl.Top, y0, y1, delegate { foreach (double x in new double[] { -at, at }) foreach (double z in new double[] { -at, at }) Kit.Circ(x, z, r); }); }
    static Part Spar(string f, string name, double y0, double y1)
    {
        return Core.Def(f, name, Core.Al7, Core.Steel, "Structural rod, tapped at both ends; four of them form the frame.", delegate
        {
            Core.Disc("Rod", y0, y1, 3);
            Kit.Cut("Tapped hole, top", Pl.Top, y1 - 10, y1, delegate { Kit.Circ(0, 0, 1.55); });
            Kit.Cut("Tapped hole, bottom", Pl.Top, y0, y0 + 10, delegate { Kit.Circ(0, 0, 1.55); });
        });
    }
    static void PutSpars(string link, Part spar, double at, double y0, double y1)
    {
        foreach (double x in new double[] { -at, at }) foreach (double z in new double[] { -at, at })
        { Core.Put(link, spar, x, OF, z); Core.Put(link, m3, x, y1 + OF, z); Core.Put(link, m3, x, y0 + OF, z, Core.FlipZ); }
    }

    static void Forearm()
    {
        const string F = "04_Forearm", L = "Forearm";
        const double A = 21.2;
        double[][] mot = { new double[] { -13, -110 }, new double[] { -0.5, -140 }, new double[] { 12, -170 } };
        Core.Put(L, Core.Def(F, "P_Forearm_WristBulkhead", Core.Al, Core.Frame, "Top frame plate and wrist bearing housing.", delegate
        {
            Core.Disc("Plate", -20, -9, 34);
            Kit.Cut("Bearing seat", Pl.Top, -18, -8, delegate { Kit.Circ(0, 0, 16); });
            Kit.Cut("Retaining lip", Pl.Top, -21, -18, delegate { Kit.Circ(0, 0, 13); });
            Rods(-21, -14, 3.05, A); Rods(-14, -8, 3.2, A);
            Kit.Thru("Lightening holes", Pl.Top, delegate { Kit.Circ(25, 0, 4); Kit.Circ(-25, 0, 4); Kit.Circ(0, 25, 4); });
        }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Forearm_MidRing", Core.Al, Core.Frame, "Stops the spars bowing under load.", delegate { Core.Disc("Ring", -194, -190, 38.3, 25); Rods(-195, -189, 3.05, A); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Forearm_ElbowBulkhead", Core.Al, Core.Frame, "Bottom frame plate.", delegate { Core.Disc("Plate", -242, -236, 39.8); Rods(-239, -235, 3.05, A); Rods(-243, -239, 3.2, A); }), 0, OF, 0);
        PutSpars(L, Spar(F, "P_Forearm_Spar", -239, -14), A, -239, -14);
        Core.Put(L, Core.Def(F, "P_StatusLightRing", "PC High Viscosity", Core.White, "Glowing ring: battery level and active grip at a glance.", delegate { Core.Disc("Ring", -9, -7, 33, 26); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Tendon_GuidePlate", Core.Pom, Core.White, "Keeps the six tendons apart.", delegate
        {
            Core.Disc("Plate", -70, -66, 35.3, 8); Rods(-71, -65, 3.05, A);
            Kit.Thru("Eyelets", Pl.Top, delegate { foreach (double[] q in mot) { Kit.Circ(q[0] + 4.5, 21.5, 1.2); Kit.Circ(q[0] + 4.5, -21.5, 1.2); } });
        }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Forearm_MotorDeck", Core.Al, Core.Frame, "Spine plate for winches, electronics and battery; also spreads motor heat.", delegate
        {
            Core.Box("Plate", -20, 20, -236, -70, -2.5, 2.5);
            Kit.Cut("Clamp screw holes, palm side", Pl.Front, 0.4, 3, delegate { foreach (double[] q in mot) { Kit.Circ(q[0], q[1] + 13.6, 1.05); Kit.Circ(q[0], q[1] - 13.6, 1.05); } });
            Kit.Cut("Clamp screw holes, back side", Pl.Front, -3, -0.4, delegate { foreach (double[] q in mot) { Kit.Circ(q[0], q[1] + 13.6, 1.05); Kit.Circ(q[0], q[1] - 13.6, 1.05); } });
            Kit.Thru("Lightening holes", Pl.Front, delegate { Kit.Circ(-1, -80, 5); Kit.Circ(12, -92, 5); });
        }), 0, OF, 0);
        Part wm = Core.Def(F, "P_Winch_Motor", Core.Mot, Core.Dark, "Gearmotor that reels in one tendon (envelope model).", delegate { Core.Box("Gearbox", -6, 6, -10, 10, 0, 14); Kit.Boss("Shaft", Pl.Front, 14, 21.5, delegate { Kit.Circ(0, 0, 1.5); }); });
        Part wc = Core.Def(F, "P_Winch_Clamp", Core.Al, Core.Frame, "Two screws free a motor for replacement.", delegate
        {
            Kit.Boss("Bent strap", Pl.Right, -5, 5, delegate { Kit.Poly(0, -16, 2, -16, 2, -11.2, 15.3, -11.2, 15.3, 11.2, 2, 11.2, 2, 16, 0, 16, 0, 10, 14, 10, 14, -10, 0, -10); });
            Kit.Cut("Shaft hole", Pl.Front, 13, 17, delegate { Kit.Circ(0, 0, 2.2); });
            Kit.Cut("Screw holes", Pl.Front, -1, 3, delegate { Kit.Circ(0, 13.6, 1.1); Kit.Circ(0, -13.6, 1.1); });
        });
        Part sp = Core.Def(F, "P_Winch_Spool", Core.Br, Core.Gold, "Drum the tendon winds onto.", delegate { Core.Turned("Drum", 360, 1.5, -2.5, 5, -2.5, 5, -1.5, 4, -1.5, 4, 1.5, 5, 1.5, 5, 2.5, 1.5, 2.5); });
        Part mg = Core.Def(F, "P_Winch_PositionMagnet", Core.St, Core.Orange, "Shows the controller how far each tendon is pulled.", delegate { Core.Disc("Magnet", 2.5, 4, 3); });
        Part ts = Core.Def(F, "P_Tendon_TensionSensor", Core.Al, Core.Orange, "Feels tendon pull and warns if one snaps or slips.", delegate { Core.Box("Body", -2.2, 1.6, -4, 4, -2.5, 2.5); Kit.Thru("Tendon hole", Pl.Top, delegate { Kit.Circ(0, 0, 0.6); }); });
        Part fe = Core.Def(F, "P_Tendon_Ferrule", Core.Ptfe, Core.White, "Slippery liner where the tendon passes the guide.", delegate { Core.Disc("Tube", -73, -63, 1.2, 0.6); });
        string[] size = { "Short", "Medium", "Long" };
        for (int i = 0; i < 3; i++)
        {
            double x = mot[i][0], y = mot[i][1], len = -62 - y;
            Part td = Core.Def(F, "P_Tendon_" + size[i], "Nylon 6/10", Core.Red, "Braided cord, drawn from its winch to the guide plate.", delegate { Core.Disc("Cord", 0, len, 0.5); });
            foreach (int s in new int[] { 1, -1 })
            {
                double[] r = s > 0 ? Core.I : Core.FlipY, yr = s > 0 ? Core.YtoZ : Core.YtoNegZ;
                Core.Put(L, wm, x, y + OF, 2.5 * s, r); Core.Put(L, wc, x, y + OF, 2.5 * s, r);
                Core.Put(L, m2, x, y + 13.6 + OF, 4.5 * s, yr); Core.Put(L, m2, x, y - 13.6 + OF, 4.5 * s, yr);
                Core.Put(L, sp, x, y + OF, 21.5 * s, yr); Core.Put(L, mg, x, y + OF, 21.5 * s, yr);
                Core.Put(L, td, x + 4.5, y + OF, 21.5 * s); Core.Put(L, ts, x + 4.5, -82 + OF, 21.5 * s, s > 0 ? Core.I : Core.FlipX);
                Core.Put(L, fe, x + 4.5, OF, 21.5 * s);
            }
        }
        Part so = Core.Def(F, "P_Standoff_Low", Core.Br, Core.Gold, "Lifts the main board off the deck.", delegate { Kit.Boss("Post", Pl.Front, 2.5, 5, delegate { Kit.Circ(0, 0, 2); }); });
        Part so2 = Core.Def(F, "P_Standoff_High", Core.Br, Core.Gold, "Stacks the motor driver above the main board.", delegate { Kit.Boss("Post", Pl.Front, 6.6, 12, delegate { Kit.Circ(0, 0, 2); }); });
        foreach (double x in new double[] { -14, 14 }) foreach (double y in new double[] { -202, -228 }) { Core.Put(L, so, x, y + OF, 0); Core.Put(L, so2, x, y + OF, 0); }
        Core.Put(L, Core.Def(F, "P_Main_Controller", Core.Ep, Core.Green, "Reads muscle signals, picks the grip and runs every motor.", delegate
        { Core.Box("Board", -17, 17, -232, -198, 5, 6.6); Kit.Boss("Chips", Pl.Front, 6.6, 8.5, delegate { Kit.Rect(-8, -222, 4, -210); Kit.Rect(-3, -206, 9, -201); Kit.Rect(6, -220, 10, -212); }); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Motor_Driver", Core.Ep, Core.Green, "Power stage for all motors.", delegate { Core.Box("Board", -17, 17, -232, -198, 12, 13.6); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Driver_Heatsink", Core.Al, Core.Steel, "Finned cooler for the motor driver.", delegate
        { Core.Box("Block", -12, 12, -228, -202, 13.6, 22); Kit.Cut("Gaps between fins", Pl.Front, 15.6, 23, delegate { for (int k = 0; k < 6; k++) Kit.Rect(-10.5 + 4 * k - 1, -229, -10.5 + 4 * k + 1, -201); }); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Reserve_Battery", Core.Abs, Core.Soft, "Backup pack: keeps the hand alive while the main battery is swapped.", delegate { Core.Box("Pack", -17, 17, -234, -198, -16.5, -2.5); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P_Wireless_ChargeCoil", Core.Br, Core.Orange, "Charge by resting the arm on a pad.", delegate { Kit.Boss("Coil", Pl.Front, -18.5, -16.5, delegate { Kit.Circ(0, -216, 13); Kit.Circ(0, -216, 7); }); }), 0, OF, 0);
        Part post = Core.Def(F, "P_Hatch_Post", Core.St, Core.Steel, "Steel post the hatch magnets grab.", delegate { Core.Box("Post", -3, 3, -236, -221, 31, 35.9); });
        Core.Put(L, post, 8, OF, 0); Core.Put(L, post, -8, OF, 0);

        // Covers form their own link so the Service configuration can take them off.
        const string C = "ForearmCovers";
        Action<double> shell = delegate(double s)
        {
            Core.Turned("Tapered half shell", 180, s * Ri(-9), -9, s * (Ri(-9) + 2), -9, s * (Ri(-242) + 2), -242, s * Ri(-242), -242);
            Kit.Revolve("Hatch opening", Pl.Right, 46, true, delegate { Kit.Poly(30, -231.5, 50, -231.5, 50, -146.5, 30, -146.5); Kit.Axis(0, -240, 0, -140); });
            Kit.Cut("Cooling slots", Pl.Right, s > 0 ? 26 : -52, s > 0 ? 52 : -26, delegate { for (int k = 0; k < 6; k++) Kit.Rect(-11, -100 - 9 * k, 11, -96 - 9 * k); });
        };
        Core.Put(C, Core.Def(F, "P_Forearm_Shell_ThumbSide", Core.Abs, Core.White, "Outer cover, thumb side, with cooling slots.", delegate { shell(1); }), 0, OF, 0);
        Core.Put(C, Core.Def(F, "P_Forearm_Shell_FarSide", Core.Abs, Core.White, "Outer cover, little-finger side, with charging port.", delegate
        { shell(-1); Kit.Cut("USB port opening", Pl.Right, -52, -30, delegate { Kit.Rect(-5.2, -227.2, 5.2, -222.8); }); }), 0, OF, 0);
        Core.Put(C, Core.Def(F, "P_Service_Hatch", Core.Abs, Core.Teal, "Pulls off by hand: reach winches and electronics in seconds.", delegate
        {
            Kit.Revolve("Curved panel", Pl.Right, 45, false, delegate { Kit.Poly(Ri(-231), -231, Ri(-231) + 2, -231, Ri(-147) + 2, -147, Ri(-147), -147); Kit.Axis(0, -240, 0, -140); });
            Kit.Cut("Display and button holes", Pl.Front, 20, 60, delegate { Kit.Rect(-9.1, -171.1, 9.1, -158.9); for (int k = -1; k < 2; k++) Kit.Circ(8 * k, -183, 3.1); });
        }), 0, OF, 0);
        Core.Put(C, Core.Def(F, "P_Status_Display", Core.Ep, Core.Dark, "Small screen: battery, grip mode, faults.", delegate { Core.Box("Screen", -9, 9, -171, -159, 34, 41.5); }), 0, OF, 0);
        Part btn = Core.Def(F, "P_Mode_Button", Core.Sil, Core.Orange, "Power, grip mode and lock buttons.", delegate { Kit.Boss("Button", Pl.Front, 36, 42.5, delegate { Kit.Circ(0, -183, 3); }); });
        for (int k = -1; k < 2; k++) Core.Put(C, btn, 8 * k, OF, 0);
        Part hm = Core.Def(F, "P_Hatch_Magnet", Core.St, Core.Steel, "Holds the hatch shut without tools.", delegate { Kit.Boss("Magnet", Pl.Front, 35.9, 37.9, delegate { Kit.Circ(0, -226, 3); }); });
        Core.Put(C, hm, 8, OF, 0); Core.Put(C, hm, -8, OF, 0);
        Core.Put(C, Core.Def(F, "P_USB_Port", Core.St, Core.Steel, "Wired charging and settings.", delegate { Core.Box("Port", -42.6, -33, -227, -223, -5, 5); }), 0, OF, 0);
        foreach (double[] b in new double[][] { new double[] { -20, -11 }, new double[] { -241, -233 } })
        {
            double lo = b[0], hi = b[1];
            Core.Put(C, Core.Def(F, lo > -100 ? "P_Bumper_Wrist" : "P_Bumper_Elbow", "Rubber", Core.Dark, "Rubber ring that takes the knocks.", delegate
            { Core.Turned("Ring", 360, Ri(hi) + 2, hi, Ri(hi) + 4, hi, Ri(lo) + 4, lo, Ri(lo) + 2, lo); }), 0, OF, 0);
        }
        Core.Locked[C] = L;
    }

    // ================= ELBOW =================
    static void Elbow()
    {
        const string F = "05_Elbow", U = "Humerus", L = "Forearm";
        const double ey = -280;
        double EY = ey + OF;
        Core.Put(L, Core.Def(F, "P_Elbow_ForearmYoke", Core.Al7, Core.Frame, "Fork bolted under the forearm.", delegate
        {
            Core.Disc("Plate", -252, -242, 30);
            Core.Ear("Ear, thumb side", 18, 24, ey, 14, -250); Core.Ear("Ear, far side", -24, -18, ey, 14, -250);
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, ey, 5); });
        }), 0, OF, 0);
        Core.Put(U, Core.Def(F, "P_Elbow_Clevis", Core.Al7, Core.Frame, "Upper fork; both ears reach back to hold a motor.", delegate
        {
            Core.Box("Cross bar", -32, 32, -318, -308, -16, 16);
            foreach (double x in new double[] { 26, -32 })
                Kit.Boss("Motor ear at " + x, Pl.Right, x, x + 6, delegate
                { Kit.Line(14, -309, 14, ey); Kit.Arc(14, ey, 0, ey + 14, -14, ey); Kit.Poly2(-14, ey, -20, -269, -42, -269, -42, -291, -14, -309, 14, -309); });
            Kit.Thru("Bearing seats", Pl.Right, delegate { Kit.Circ(0, ey, 11); });
        }), 0, OF, 0);
        Part bi, bo;
        Core.Bearing(F, "P_Elbow_Bearing", false, 5, 11, 8, 3, 8, L, U, new double[][] { P(29, EY, 0), P(-29, EY, 0) }, out bi, out bo);
        Core.Joint("Elbow", U, bo, L, bi, 29, EY, 0, false, 85);
        Core.Put(L, Core.Def(F, "P_Elbow_Axle", Core.St, Core.Steel, "10 mm main axle; turns with the forearm.", delegate { Core.DiscX("Axle", -40, 40, 5); }), 0, EY, 0);
        Part g = Core.Gear(F, "P_Elbow_Gear_30T", Core.St, "Hardened main elbow gear.", 30, 1.5, 0, 4, 5, false);
        Part p = Core.Gear(F, "P_Elbow_Pinion_12T", Core.St, "Shared by both elbow motors.", 12, 1.5, 15, 4, 2, true);
        Part m = Core.Motor(F, "P_Elbow_Motor", "18 mm gearmotor; two of them double the lifting torque", 9, 20, 6, 2, -0.1);
        Core.Put(L, g, 0, EY, 0);
        Core.Put(U, m, 0, EY, -31.5, Core.YtoNegX); Core.Put(U, m, 0, EY, -31.5, Core.YtoX);
        Core.Put("ElbowPinion", p, 0, EY, -31.5, Core.YtoNegX);
        Core.Joint("Elbow pinion", U, m, "ElbowPinion", p, 0, EY, -31.5, true, 0);
        Core.Mesh("Elbow", L, g, P(0, EY, 0), false, 30, "ElbowPinion", p, P(0, EY, -31.5), true, 12);
        Part spc = Core.Def(F, "P_Elbow_Spacer", Core.Al, Core.Steel, "Centres the gear.", delegate { Core.DiscX("Tube", -7, 7, 8, 5); });
        Part th = Core.Def(F, "P_Elbow_ThrustWasher", Core.Ptfe, Core.White, "Low-friction washer between forks.", delegate { Core.DiscX("Washer", -1, 1, 6.8, 5); });
        Part cl = Core.Def(F, "P_Elbow_AxleClip", Core.St, Core.Dark, "Keeps the axle in place.", delegate { Core.DiscX("Clip", -0.75, 0.75, 6.8, 5); });
        foreach (int s in new int[] { 1, -1 }) { Core.Put(L, spc, 11 * s, EY, 0); Core.Put(L, th, 25 * s, EY, 0); Core.Put(L, cl, 32.75 * s, EY, 0); }
        Core.Put(L, Core.Def(F, "P_Elbow_LiftSpring", Core.St, Core.Steel, "Spiral spring that carries some of the forearm's weight.", delegate { Core.Spiral("Spring strip", -16, -6, 8.6, 13, 3, 0.8); }), 0, EY, 0);
        Core.Put(L, Core.Def(F, "P_Elbow_BrakeDisc", Core.SS, Core.Steel, "Brake disc on the axle.", delegate
        { Core.DiscX("Disc", -38, -35, 15, 5); Kit.Thru("Cooling holes", Pl.Right, delegate { for (int k = 0; k < 8; k++) Kit.Circ(10 * Math.Cos(k * Math.PI / 4), 10 * Math.Sin(k * Math.PI / 4), 1.6); }); }), 0, EY, 0);
        Core.Put(U, Core.Def(F, "P_Elbow_BrakeCaliper", Core.Al7, Core.Red, "Clamps on power loss, so a heavy bag never drops.", delegate
        { Core.Box("Block", -41, -32, -19, -9, -7, 7); Kit.Thru("Disc slot", Pl.Front, delegate { Kit.Rect(-38.4, -15.6, -34.6, -8); }); }), 0, EY, 0);
        Core.Put(U, Core.Def(F, "P_Elbow_BrakeCoil", Core.Br, Core.Orange, "Electromagnet that releases the brake.", delegate { Kit.Boss("Coil", Pl.Right, -48, -41, delegate { Kit.Circ(0, -14, 4.8); }); }), 0, EY, 0);
        Core.Put(U, Core.Def(F, "P_Elbow_AngleSensor", Core.Ep, Core.Orange, "Reads the exact elbow angle.", delegate { Core.DiscX("Ring", 33.5, 38, 12, 5.05); }), 0, EY, 0);
        Part st = Core.Def(F, "P_Elbow_BumpStop", "Rubber", Core.Dark, "Rubber stop.", delegate { Core.Box("Block", -4.5, 4.5, -308, -304, 6, 16); });
        Core.Put(U, st, 13, OF, 0); Core.Put(U, st, -13, OF, 0);
    }

    // ================= UPPER ARM AND SOCKET =================
    static double So(double y) { return 49 + 13 * (-458 - y) / 138.0; }
    static double Lo(double y) { return 45 + 13 * (-464 - y) / 132.0; }

    static void UpperArm()
    {
        const string F = "06_UpperArm", S = "07_Socket", B = "UpperArm", U = "Humerus";
        const double A = 22;
        Core.Put(B, Core.Def(F, "P_Humeral_Housing", Core.Al, Core.Frame, "Holds the upper-arm rotation bearing.", delegate
        {
            Core.Disc("Plate", -338, -327, 36);
            Kit.Cut("Bearing seat", Pl.Top, -336.5, -326, delegate { Kit.Circ(0, 0, 20); });
            Kit.Cut("Retaining lip", Pl.Top, -339, -336.5, delegate { Kit.Circ(0, 0, 17.5); });
            Rods(-339, -330, 3.05, A); Rods(-330, -326, 3.2, A);
        }), 0, OF, 0);
        Core.Put(U, Core.Def(F, "P_Humeral_Rotor", Core.Al7, Core.Frame, "Turntable under the elbow: swings the forearm across the body.", delegate
        { Core.Turned("Disc and hub", 360, 0, -348, 12, -348, 12, -329.5, 14, -329.5, 14, -324, 32, -324, 32, -318, 0, -318); }), 0, OF, 0);
        Part hi, ho;
        Core.Bearing(F, "P_Humeral_Bearing", true, 12, 20, 15.5, 3.5, 14, U, B, new double[][] { P(0, -333 + OF, 0) }, out hi, out ho);
        Core.Joint("Upper arm rotation", B, ho, U, hi, 0, -333 + OF, 0, true, 0);
        Part g = Core.Gear(F, "P_Humeral_Gear_40T", Core.Al7, "Turns the whole forearm.", 40, 1, 0, 3, 12, true);
        Part p = Core.Gear(F, "P_Humeral_Pinion_12T", Core.Br, "Driven by the rotation motor.", 12, 1, 15, 3, 1.5, true);
        Part m = Core.Motor(F, "P_Humeral_Motor", "16 mm gearmotor for upper-arm rotation", 8, 26, 7, 1.5, 3);
        Core.Put(U, g, 0, -343 + OF, 0); Core.Put(B, m, 0, -343 + OF, -26); Core.Put("HumeralPinion", p, 0, -343 + OF, -26);
        Core.Joint("Humeral pinion", B, m, "HumeralPinion", p, 0, -343 + OF, -26, true, 0);
        Core.Mesh("Upper arm rotation", U, g, P(0, -343 + OF, 0), true, 40, "HumeralPinion", p, P(0, -343 + OF, -26), true, 12);
        Core.Put(U, Core.Def(F, "P_Humeral_RetainingRing", Core.St, Core.Dark, "Keeps the gear on the hub.", delegate { Core.Disc("Ring", -347.4, -346.1, 14.5, 12); }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P_UpperArm_MidPlate", Core.Al, Core.Frame, "Shelf for the motor and pump.", delegate { Core.Disc("Plate", -380, -376, 36); Rods(-381, -375, 3.05, A); Kit.Thru("Cable hole", Pl.Top, delegate { Kit.Circ(-20, 0, 6); }); }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P_UpperArm_SocketPlate", Core.Al7, Core.Frame, "Strong plate joining the frame to the socket.", delegate
        { Core.Disc("Plate", -458, -450, 36); Rods(-455, -449, 3.05, A); Rods(-459, -455, 3.2, A); FloorHoles(); }), 0, OF, 0);
        PutSpars(B, Spar(F, "P_UpperArm_Spar", -455, -330), A, -455, -330);
        Part cell = Core.Def(F, "P_Battery_Cell_18650", Core.Mot, Core.Soft, "Standard rechargeable cell, sold everywhere.", delegate { Core.Disc("Can", -450, -386, 9.1); Core.Disc("Button", -386, -385, 3); });
        Part hold = Core.Def(F, "P_Battery_Holder", Core.Abs, Core.Dark, "Spaces the four cells.", delegate
        { Kit.Boss("Block", Pl.Top, -2, 2, delegate { Kit.Rect(-19.5, -19.5, 19.5, 19.5); }); Kit.Thru("Cell holes", Pl.Top, delegate { foreach (double x in new double[] { -9.5, 9.5 }) foreach (double z in new double[] { -9.5, 9.5 }) Kit.Circ(x, z, 9.2); }); });
        foreach (double x in new double[] { -9.5, 9.5 }) foreach (double z in new double[] { -9.5, 9.5 }) Core.Put(B, cell, x, OF, z);
        Core.Put(B, hold, 0, -390 + OF, 0); Core.Put(B, hold, 0, -446 + OF, 0);
        Core.Put(B, Core.Def(F, "P_Vacuum_Pump", Core.Mot, Core.Red, "Pulls a light vacuum so the socket never slips (envelope model).", delegate { Core.Box("Body", -10, 10, -376, -354, 5, 25); Kit.Boss("Nozzle", Pl.Top, -354, -350, delegate { Kit.Circ(0, 20, 2); }); }), 0, OF, 0);
        foreach (int s in new int[] { 1, -1 })
        {
            int q = s;
            Core.Put("UpperCovers", Core.Def(F, s > 0 ? "P_UpperArm_Shell_ThumbSide" : "P_UpperArm_Shell_FarSide", Core.Abs, Core.White, "Outer cover of the upper arm.", delegate
            {
                Core.Turned("Half shell", 180, q * 36.2, -458, q * 38.2, -458, q * 38.2, -327, q * 36.2, -327);
                Kit.Cut("Vents", Pl.Right, q > 0 ? 26 : -46, q > 0 ? 46 : -26, delegate { for (int k = 0; k < 4; k++) Kit.Rect(-12, -412 - 9 * k, 12, -408 - 9 * k); });
            }), 0, OF, 0);
        }
        Core.Locked["UpperCovers"] = B;

        Core.Put(B, m3L, 28, -450 + OF, 0); Core.Put(B, m3L, -28, -450 + OF, 0); Core.Put(B, m3L, 0, -450 + OF, 28); Core.Put(B, m3L, 0, -450 + OF, -28);
        Core.Put(B, Core.Def(S, "P_Socket_Shell", "PA Type 6", Core.Teal, "Rigid cup. A real one is shaped from a scan of the wearer.", delegate
        {
            Core.Turned("Cup", 360, 0, -458, 49, -458, 62, -596, 58, -596, 45, -464, 0, -464);
            FloorHoles();
            Kit.Thru("Comfort windows", Pl.Front, delegate { Kit.Rect(20, -540, 32, -480); Kit.Rect(-32, -540, -20, -480); });
        }), 0, OF, 0);
        Core.Put(B, Core.Def(S, "P_Socket_Liner", Core.Sil, Core.Soft, "Soft sleeve against the skin.", delegate
        {
            Core.Turned("Liner", 360, 0, -464, 45, -464, 58, -596, 55, -596, 42, -467, 0, -467);
            Kit.Thru("Sensor windows, sides", Pl.Right, delegate { Kit.Circ(0, -490, 7); Kit.Circ(0, -525, 7); Kit.Circ(0, -580, 7); });
            Kit.Thru("Sensor windows, front and back", Pl.Front, delegate { Kit.Circ(0, -490, 7); Kit.Circ(0, -525, 7); });
        }), 0, OF, 0);
        Part emg = Core.Def(S, "P_EMG_Sensor", Core.SS, Core.Gold, "Muscle-signal electrode; eight of them recognise different grips.", delegate { Core.DiscX("Electrode", -1.4, 1.4, 6); });
        Part tac = Core.Def(S, "P_Touch_Buzzer", Core.Br, Core.Orange, "Presses fingertip force back onto the skin, so you feel your grip.", delegate { Core.DiscX("Buzzer", -1.4, 1.4, 6); });
        foreach (double y in new double[] { -490, -525 }) foreach (int s in new int[] { 1, -1 })
        { Core.Put(B, emg, s * (Lo(y) - 2.5), y + OF, 0); Core.Put(B, emg, 0, y + OF, s * (Lo(y) - 2.5), Core.XtoZ); }
        foreach (int s in new int[] { 1, -1 }) Core.Put(B, tac, s * (Lo(-580) - 2.5), -580 + OF, 0);
        Core.Put(B, Core.Def(S, "P_Fit_Dial", Core.Abs, Core.Orange, "Twist to tighten the socket with one hand.", delegate { Kit.Boss("Knurled dial", Pl.Right, 0, 8, delegate { Kit.Poly(Core.ToothPts(24, 0.7, 0)); }); }), So(-530) + 0.1, -520 + OF, 0);
        Core.Put(B, Core.Def(S, "P_Vacuum_Valve", Core.Br, Core.Red, "Press to let air in and take the arm off.", delegate { Core.DiscX("Valve", -7, 0, 5); }), -So(-526) - 0.1, -520 + OF, 0);
        Core.Put(B, Core.Def(S, "P_Socket_Strap", Core.Ny, Core.Dark, "Safety strap.", delegate { Core.Turned("Band", 360, So(-550), -550, So(-550) + 2, -550, So(-568) + 2, -568, So(-568), -568); }), 0, OF, 0);
        Core.Put(B, Core.Def(S, "P_Strap_Buckle", Core.Al, Core.Steel, "Strap buckle.", delegate { double z = So(-568) + 2; Kit.Boss("Frame", Pl.Front, z, z + 3, delegate { Kit.Rect(-12, -569, 12, -549); Kit.Rect(-8, -565, 8, -553); }); }), 0, OF, 0);
    }
    static void FloorHoles() { Kit.Cut("Socket screw holes", Pl.Top, -465, -449, delegate { Kit.Circ(28, 0, 1.55); Kit.Circ(-28, 0, 1.55); Kit.Circ(0, 28, 1.55); Kit.Circ(0, -28, 1.55); }); }

    // ================= TOOLS (each its own assembly, sharing the bayonet plug) =================
    static void Tools()
    {
        const string F = "09_Tools";
        Action<string> start = delegate(string t)
        { Core.Put(t, plug, 0, 0, 0); Core.Put(t, m3, 17, -3, -2, Core.FlipZ); Core.Put(t, m3, -17, -3, -2, Core.FlipZ); };
        Action seat = delegate { Kit.Cut("Plug screw holes", Pl.Top, -1, 7.5, delegate { Kit.Circ(17, -2, 1.55); Kit.Circ(-17, -2, 1.55); }); };

        start("Tool_CarryHook");
        Core.Put("Tool_CarryHook", Core.Def(F, "P_Tool_Hook", Core.Al7, Core.Orange, "Carry hook for bags and buckets.", delegate
        {
            Core.Disc("Base", 0, 10, 23);
            Kit.Boss("Hook", Pl.Right, -5, 5, delegate
            { Kit.Line(-6, 9, -6, 60); Kit.Arc(-6, 60, 17, 83, 40, 60); Kit.Line(40, 60, 30, 60); Kit.Arc(30, 60, 17, 73, 4, 60); Kit.Line(4, 60, 4, 9); Kit.Line(4, 9, -6, 9); });
            seat();
        }), 0, 0, 0);

        start("Tool_HandlebarClamp");
        Core.Put("Tool_HandlebarClamp", Core.Def(F, "P_Tool_Clamp_Body", Core.Al, Core.Orange, "Fixed half of the bike handlebar clamp (22 mm bar).", delegate
        {
            Core.Disc("Base", 0, 10, 23); Core.Box("Saddle", -24, 24, 9, 34, -12, 12);
            Kit.Cut("Bar groove", Pl.Front, -13, 13, delegate { Kit.Circ(0, 34.5, 11.2); });
            Kit.Cut("Bolt holes", Pl.Top, 18, 35, delegate { Kit.Circ(18, 0, 1.55); Kit.Circ(-18, 0, 1.55); }); seat();
        }), 0, 0, 0);
        Core.Put("Tool_HandlebarClamp", Core.Def(F, "P_Tool_Clamp_Cap", Core.Al, Core.Frame, "Removable half. It releases with two bolts.", delegate
        {
            Core.Box("Cap", -24, 24, 35, 50, -12, 12);
            Kit.Cut("Bar groove", Pl.Front, -13, 13, delegate { Kit.Circ(0, 34.5, 11.2); });
            Kit.Thru("Bolt holes", Pl.Top, delegate { Kit.Circ(18, 0, 1.6); Kit.Circ(-18, 0, 1.6); });
            Kit.Cut("Bolt head recess", Pl.Top, 41, 51, delegate { Kit.Circ(18, 0, 3); Kit.Circ(-18, 0, 3); });
        }), 0, 0, 0);
        Core.Put("Tool_HandlebarClamp", m3L, 18, 41, 0); Core.Put("Tool_HandlebarClamp", m3L, -18, 41, 0);

        start("Tool_CameraMount");
        Core.Put("Tool_CameraMount", Core.Def(F, "P_Tool_Camera_Base", Core.Al, Core.Orange, "Post for the camera platform.", delegate { Core.Disc("Base", 0, 10, 23); Core.Disc("Post", 9, 40, 7); seat(); }), 0, 0, 0);
        Core.Put("Tool_CameraMount", Core.Def(F, "P_Tool_Camera_Plate", Core.Al, Core.Frame, "Camera platform.", delegate { Kit.Boss("Plate", Pl.Top, 40, 45, delegate { Kit.Rect(-20, -16, 20, 16); }); Kit.Thru("Stud hole", Pl.Top, delegate { Kit.Circ(0, 0, 3.2); }); }), 0, 0, 0);
        Core.Put("Tool_CameraMount", Core.Def(F, "P_Tool_Camera_Stud", Core.SS, Core.Steel, "Standard 1/4 inch camera stud.", delegate { Core.Disc("Stud", 40, 51, 3.175); }), 0, 0, 0);

        start("Tool_UtensilHolder");
        Core.Put("Tool_UtensilHolder", Core.Def(F, "P_Tool_Utensil_Sleeve", Core.Abs, Core.Orange, "Takes cutlery, a brush or a pen.", delegate
        {
            Core.Disc("Base", 0, 10, 23); Core.Disc("Sleeve", 9, 50, 13);
            Kit.Cut("Handle slot", Pl.Top, 12, 51, delegate { Kit.Rect(-8, -3.5, 8, 3.5); });
            Kit.Cut("Thumbscrew hole", Pl.Front, 0, 20, delegate { Kit.Circ(0, 38, 2); }); seat();
        }), 0, 0, 0);
        Core.Put("Tool_UtensilHolder", Core.Def(F, "P_Tool_Thumbscrew", Core.Br, Core.Gold, "Finger-tight clamp screw.", delegate { Core.Disc("Shank", 3.6, 15, 2); Core.Disc("Knob", 15, 21, 7); }), 0, 38, 0, Core.YtoZ);
    }

    // ================= GRIPS =================
    static Pose Grip(string n, string about, double f1, double f2, double f3, double opp, double t1, double t2)
    {
        Pose p = Core.AddPose(n, about);
        foreach (string f in new string[] { "Index", "Middle", "Ring", "Little" }) { p.Bend[f + " joint 1"] = f1; p.Bend[f + " joint 2"] = f2; p.Bend[f + " joint 3"] = f3; }
        p.Bend["Thumb opposition"] = opp; p.Bend["Thumb joint 1"] = t1; p.Bend["Thumb joint 2"] = t2;
        return p;
    }
    static void PosesList()
    {
        Grip("Grip_Relaxed", "Natural resting hand.", 20, 25, 15, 35, 10, 10).Bend["Elbow"] = 20;
        Grip("Grip_Power", "Wraps around a bottle or handle.", 55, 60, 40, 85, 15, 20).Bend["Elbow"] = 80;
        // Angles solved so the thumb pad lands flat and centred on the side of the index fingertip.
        Grip("Grip_Key", "Thumb pad against the side of the index finger, for keys, cards and zips.", 72.8, 72.8, 43.7, 87, 0, 1.3).Bend["Elbow"] = 70;
        Pose po = Grip("Grip_Point", "One finger out for buttons and phones.", 75, 75, 50, 60, 10, 10);
        po.Bend["Index joint 1"] = 0; po.Bend["Index joint 2"] = 0; po.Bend["Index joint 3"] = 0; po.Bend["Elbow"] = 60;
        Pose ca = Grip("Grip_Carry", "Hooked fingers for bags, wrist bent back.", 30, 80, 50, 0, 10, 10); ca.Bend["Wrist bend"] = -20;
        Pose fl = Grip("Wrist_Reach", "Wrist and elbow bent, open hand.", 5, 10, 5, 30, 5, 5); fl.Bend["Wrist bend"] = 45; fl.Bend["Elbow"] = 85;
        Pose sv = Core.AddPose("Service_CoversOff", "Covers removed to show and reach everything inside.");
        sv.Hide.AddRange(new string[] { "ForearmCovers", "UpperCovers", "HandCovers" });
    }
}
