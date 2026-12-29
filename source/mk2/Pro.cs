// Pro arm Mk2. All finger motors live in the hand, so only electricity crosses the wrist.
using System;
using System.Collections.Generic;

static class Pro
{
    const double OF = -42;     // forearm and upper-arm parts are modelled in their own height scale, 42 mm lower
    static Part m2, m3, m3L, plug;
    static double[] P(double x, double y, double z) { return new double[] { x, y, z }; }
    static double[] A(params double[] v) { return v; }

    public const string Notes =
@"A concept design at student-engineer level. It has **not** been strength-tested, electrically tested, medically reviewed or made safe to wear.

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

";

    public static void Define()
    {
        m2 = Core.Screw("09_Hardware", "P2_Screw_M2x4", 1, 1.8, 1.6, 4);
        m3 = Core.Screw("09_Hardware", "P2_Screw_M3x10", 1.5, 2.75, 3, 10);
        m3L = Core.Screw("09_Hardware", "P2_Screw_M3x14", 1.5, 2.75, 3, 14);
        UpperArm(); Elbow(); Forearm(); Wrist(); Hand(); Tools(); PosesList();
    }

    // ================= FINGERS =================
    // Slots in a knuckle tongue so the tendon (front) and sensor wire (back) can swing as the next bone bends.
    // map turns (toward palm, along bone) into sketch coordinates.
    static void Grooves(string what, Pl pl, double c, Func<double, double, double[]> map, double rc = 3.8, double o = 8)
    {
        Action<double[]> L = delegate(double[] p) { for (int i = 0; i + 3 < p.Length; i += 2) { double[] a = map(p[i], p[i + 1]), b = map(p[i + 2], p[i + 3]); Kit.Line(a[0], a[1], b[0], b[1]); } };
        Action<double, double, double, double, double, double> R = delegate(double a, double b, double m, double n, double e, double f) { double[] p = map(a, b), q = map(m, n), r = map(e, f); Kit.Arc(p[0], p[1], q[0], q[1], r[0], r[1]); };
        Kit.Cut(what + " tendon groove", pl, c - 0.9, c + 0.9, delegate { R(rc, 0, rc * 0.70711, -rc * 0.70711, 0, -rc); L(A(0, -rc, -0.7, -rc, -0.7, -rc - 1.8, o, -rc - 1.8, o, o, rc > 5 ? rc - 1.5 : rc, o, rc, 0)); });
        Kit.Cut(what + " wire groove", pl, c - 4, c - 1.4, delegate { R(3.5, 0, 0, 3.5, -3.5, 0); L(A(-3.5, 0, -5, 0, -5, o, o, o, o, 0, 3.5, 0)); });
    }
    static void Bone(double L, bool tip, bool big = false)
    {
        if (big) Kit.Boss("Side profile - large knuckle", Pl.Right, -8, 8, delegate
        { Kit.Line(-9, 0, -7, 10.5); Kit.Line(-7, 10.5, -7, L); Kit.Arc(-7, L, 0, L + 7, 7, L); Kit.Line(7, L, 7, 10.5); Kit.Line(7, 10.5, 9, 0); Kit.Arc(9, 0, 0, -9, -9, 0); });
        else Kit.Boss("Side profile - rounded knuckles", Pl.Right, -8, 8, delegate
        { Kit.Line(-7, 0, -7, L); Kit.Arc(-7, L, 0, L + 7, 7, L); Kit.Line(7, L, 7, 0); Kit.Arc(7, 0, 0, -7, -7, 0); });
        if (tip) Core.Soften("Rounded fingertip", 2, delegate(double[] p, double[] q) { return p[1] > L - 0.1 && q[1] > L - 0.1 && Core.Is(p[0], q[0]); });
        Kit.Thru("Fork slot", Pl.Front, delegate { Kit.Rect(-3.6, -11, 3.6, big ? 10 : 8); });
        if (!tip) Kit.Thru("Tongue", Pl.Front, delegate { Kit.Rect(3.4, L - 8, 10, L + 9); Kit.Rect(-10, L - 8, -3.4, L + 9); });
        Kit.Thru("Pin hole", Pl.Right, delegate { Kit.Circ(0, 0, 1.55); });
        if (!tip) Kit.Thru("Bushing seat", Pl.Right, delegate { Kit.Circ(0, L, 2.5); });
        Kit.Cut("Spring pocket", Pl.Right, 6.5, 9, delegate { Kit.Circ(0, 0, 5); });
        Kit.Cut("Angle sensor pocket", Pl.Right, -9, -6.5, delegate { Kit.Circ(0, 0, 5); });
        Kit.Cut("Angle sensor lead hole", Pl.Right, -7, -3, delegate { Kit.Circ(-4.1, 2, 0.5); });
        if (big) Kit.Cut("Tendon channel, sloping out to the big knuckle", Pl.Right, -0.8, 0.8, delegate { Kit.Poly(5.7, -0.5, 7.3, -0.5, 5.3, 14, 5.3, L + 8, 3.7, L + 8, 3.7, 14); });
        else Kit.Cut("Tendon channel", Pl.Top, -10, tip ? L * 0.5 : L + 10, delegate { Kit.Circ(0, 4.5, 0.8); });
        Kit.Cut("Sensor wire channel", Pl.Top, -10, tip ? L * 0.6 + 0.7 : L + 10, delegate { Kit.Circ(-2.2, -4.2, 0.7); });
        double ys = tip ? L * 0.6 - 1 : L / 2;
        Kit.Cut("Armour screw hole", Pl.Front, -8, -3.9, delegate { Kit.Circ(0, ys, 1.05); });
        if (tip)
        {
            Kit.Cut("Tendon anchor hole", Pl.Right, 0, 9, delegate { Kit.Circ(4.5, L * 0.5, 1.5); });
            Kit.Cut("Wire up to the force sensor", Pl.Front, -4.6, 8, delegate { Kit.Circ(-2.2, L * 0.6, 0.7); });
        }
        else Grooves("Knuckle", Pl.Right, 0, delegate(double z, double y) { return A(z, L + y); });
        if (L > 30)
        {
            Kit.Cut("Weight relief, near side", Pl.Right, 6.8, 9, delegate { Kit.Rect(-3.5, 11, 3.5, L - 11); });
            Kit.Cut("Weight relief, far side", Pl.Right, -9, -6.8, delegate { Kit.Rect(-3.5, 11, 3.5, L - 11); });
        }
    }

    static Part lead, pin, bush, spring, sensorCap, armor, nail, pad, tipPad, force, anchor;
    static void Digit(string name, double[] J, double[] R, double[] len, string parent)
    {
        const string F = "01_Fingers";
        Func<double, double, double, double[]> G = delegate(double x, double y, double z) { return P(J[0] + x * R[0] + y * R[3] + z * R[6], J[1] + x * R[1] + y * R[4] + z * R[7], J[2] + x * R[2] + y * R[5] + z * R[8]); };
        double[] back = { R[0], R[1], R[2], -R[6], -R[7], -R[8], R[3], R[4], R[5] };   // screw axis out of the back of the finger
        Action<string, Part, double[], double[]> At = delegate(string l, Part p, double[] q, double[] r) { Core.Put(l, p, q[0], q[1], q[2], r); };
        double y0 = 0;
        for (int i = 0; i < len.Length; i++)
        {
            bool tip = i == len.Length - 1, big = i == 0 && name != "Thumb"; double L = len[i], y = y0; string link = name + (i + 1), bn = tip ? "Distal" : i == 0 ? "Proximal" : "Middle";
            Part b = Core.Def(F, "P2_" + name + "_" + (i + 1) + "_" + bn, Core.Al7, Core.Frame, name + ", " + bn.ToLower() + " bone, machined aluminium.", delegate { Bone(L, tip, big); });
            double[] j = G(0, y, 0);
            At(parent, pin, j, R); At(parent, bush, j, R); At(link, b, j, R); At(link, spring, j, R); At(link, sensorCap, j, R);
            At(link, lead, j, R);
            double[] w0 = G(-2.2, y, -4.2), w1 = G(-2.2, y + (tip ? L * 0.6 : L), -4.2), w2 = G(-2.2, y + L * 0.6, 6.9);
            if (tip) Core.Trace("P2_Wire_" + name + "_Sensor_" + (i + 1), "P2_Wire_" + name + "_Sensor_" + i, "P2_ForceSensor", "30 AWG", w0, w1, w2); else Core.Trace("P2_Wire_" + name + "_Sensor_" + (i + 1), i == 0 ? (name == "Thumb" ? "P2_Wire_Thumb_Sensor_Base" : "P2_Wire_" + name + "_Sensor_Palm") : "P2_Wire_" + name + "_Sensor_" + i, "P2_JointAngleSensor*", "30 AWG", w0, w1);
            Part cord = Core.Def(F, "P2_Tendon_" + name + "_" + (i + 1), "PE High Density", Core.Red, "Tendon section inside this bone.", delegate { if (big) Core.Tube("Cord", 0.5, 1.5, A(0, 0, 2, 0, 14, 0, 0, L, 0)); else Core.Disc("Cord", 0, tip ? L * 0.5 : L, 0.5); });
            At(link, cord, G(0, y, 4.5), R);
            Part sw = Core.Def(F, "P2_Wire_" + name + "_Sensor_" + (i + 1), "PVC Rigid", Core.Yellow, "Sensor cable section inside this bone.", delegate
            { if (tip) Core.Tube("Wire", 0.4, 0.9, A(0, 0, 0, 0, L * 0.6, 0, 0, L * 0.6, 11.1)); else Core.Disc("Wire", 0, L, 0.4); });
            At(link, sw, G(-2.2, y, -4.2), R);
            if (!tip) { At(link, armor, G(0, y + L / 2, -7), R); At(link, m2, G(0, y + L / 2, -8.6), back); At(link, pad, G(0, y + L / 2, 7), R); }
            else
            {
                At(link, nail, G(0, y + L * 0.6 + 2, -7), R); At(link, m2, G(0, y + L * 0.6 - 1, -8), back);
                At(link, force, G(0, y + L * 0.6, 7), R); At(link, tipPad, G(0, y + L * 0.6, 7), R); At(link, anchor, G(0, y + L * 0.5, 4.5), R);
            }
            Core.Joint(name + " joint " + (i + 1), parent, pin, link, b, j[0], j[1], j[2], false, name == "Thumb" ? 89 : 85);
            parent = link; y0 += L;
        }
    }

    // ================= HAND =================
    static void Hand()
    {
        const string F = "01_Fingers", H = "02_Palm", K = "03_Actuators", W = "08_Wiring", L = "Hand";
        string[] names = { "Index", "Middle", "Ring", "Little" };
        double[] cx = { 27, 9, -9, -27 }, mcp = { 92, 97, 93, 84 }, top = { 82, 87, 83, 74 }, sx = { 20.5, 15.5, -15.5, -20.5 };
        double[][] len = { A(40, 25, 22), A(44, 28, 23), A(41, 26, 22), A(32, 21, 20) };

        lead = Core.Def("08_Wiring", "P2_Wire_JointSensor_Lead", "PVC Rigid", Core.Yellow, "Short lead joining each joint angle sensor to the sensor cable in the bone.", delegate { Kit.Boss("Lead", Pl.Right, -6.5, -2.6, delegate { Kit.Circ(-4.1, 2, 0.35); }); });
        pin = Core.Def(F, "P2_JointPin", Core.SS, Core.Steel, "3 mm axle of each finger joint.", delegate { Core.DiscX("Pin", -6.5, 6.5, 1.5); });
        bush = Core.Def(F, "P2_JointBushing", Core.Bz, Core.Gold, "Bronze sleeve so joints wear a cheap part, not the bone.", delegate { Core.DiscX("Sleeve", -3.4, 3.4, 2.5, 1.5); });
        spring = Core.Def(F, "P2_ReturnSpring", Core.St, Core.Steel, "Spiral spring that opens the joint when the tendon relaxes.", delegate { Core.Spiral("Spiral strip", 6.6, 7.8, 1.9, 4.6, 3, 0.4); });
        sensorCap = Core.Def(F, "P2_JointAngleSensor", Core.Abs, Core.Orange, "Magnetic sensor cap that measures the joint angle.", delegate { Core.DiscX("Cap", -7.9, -6.5, 4.8); });
        armor = Core.Def(F, "P2_FingerArmor", Core.Abs, Core.Teal, "Replaceable guard on the back of each bone.", delegate
        { Core.Box("Plate", -6, 6, -5, 5, -1.6, 0); Core.SoftBox(1.5); Kit.Thru("Screw hole", Pl.Front, delegate { Kit.Circ(0, 0, 1.1); }); });
        nail = Core.Def(F, "P2_Fingernail", Core.SS, Core.Steel, "Thin steel nail for coins, paper and packets.", delegate
        { Kit.Boss("Nail", Pl.Front, -1, 0, delegate { Kit.Line(-5, -6, -5, 5); Kit.Arc(-5, 5, 0, 9, 5, 5); Kit.Line(5, 5, 5, -6); Kit.Line(5, -6, -5, -6); }); Kit.Thru("Screw hole", Pl.Front, delegate { Kit.Circ(0, -3, 1.1); }); });
        pad = Core.Def(F, "P2_FingerPad", Core.Sil, Core.Soft, "Ribbed silicone grip pad.", delegate
        { Core.Box("Pad", -5.5, 5.5, -5, 5, 0, 1.5); Core.SoftBox(1.5); Kit.Cut("Grip grooves", Pl.Front, 1.1, 2, delegate { for (int k = -1; k < 2; k++) Kit.Rect(-6, 2.6 * k - 0.35, 6, 2.6 * k + 0.35); }); });
        tipPad = Core.Def(F, "P2_FingertipPad", Core.Sil, Core.Soft, "Fingertip skin; hollowed so it presses on the force sensor.", delegate
        { Core.Box("Pad", -5.5, 5.5, -6, 6, 0, 2.2); Core.SoftBox(2); Kit.Cut("Sensor hollow", Pl.Front, 0, 0.7, delegate { Kit.Circ(0, 0, 4.1); }); Kit.Cut("Fingerprint grooves", Pl.Front, 1.8, 3, delegate { for (int k = -2; k < 3; k++) Kit.Rect(-6, 2 * k - 0.3, 6, 2 * k + 0.3); }); });
        force = Core.Def(F, "P2_ForceSensor", Core.Ep, Core.Orange, "Measures grip force at the fingertip so the hand does not crush things.", delegate { Kit.Boss("Disc", Pl.Front, 0, 0.6, delegate { Kit.Circ(0, 0, 4); }); });
        anchor = Core.Def(F, "P2_TendonAnchor", Core.Br, Core.Gold, "Barrel the tendon is tied to. Pull it out sideways to re-string a finger.", delegate { Core.DiscX("Barrel", 0.6, 7.9, 1.45); });

        Part palm = Core.Def(H, "P2_Palm_Chassis", Core.Al7, Core.Frame, "One-piece machined hand frame with a bay for the four finger actuators.", delegate
        {
            Kit.Boss("Palm outline", Pl.Front, -14, 9, delegate { Kit.Poly(-30, 0, 30, 0, 36, 8, 36, 82, 18, 82, 18, 87, 0, 87, 0, 83, -18, 83, -18, 74, -36, 74, -36, 8); });
            Core.Soften("Rounded outline", 2, delegate(double[] p, double[] q) { return Core.Is(p[2], 9) && Core.Is(q[2], 9) && (Math.Abs(p[0]) > 29 && Math.Abs(q[0]) > 29); });
            for (int i = 0; i < 4; i++)
            {
                double x = cx[i], h = mcp[i];
                Core.Ear(names[i] + " large knuckle", x - 3.4, x + 3.4, h, 9, h - 12);
                Kit.Cut(names[i] + " bushing seat", Pl.Right, x - 4, x + 4, delegate { Kit.Circ(0, h, 2.5); });
                Kit.Cut(names[i] + " cable channels", Pl.Top, 68, h + 10, delegate { Kit.Circ(x, 6.5, 0.8); Kit.Circ(x - 2.2, -4.2, 0.7); });
                Grooves(names[i], Pl.Right, x, delegate(double z, double y) { return A(z, h + y); }, 5.8, 10.5);
            }
            foreach (double y in A(8, 34)) Kit.Boss("Thumb hinge arm at " + y, Pl.Top, y, y + 4, delegate { Kit.Line(30, -12, 48, -12); Kit.Arc(48, -12, 55, -5, 48, 2); Kit.Line(48, 2, 30, 2); Kit.Line(30, 2, 30, -12); });
            Kit.Cut("Thumb bushing seats", Pl.Top, 7, 39, delegate { Kit.Circ(48, -5, 3.5); });
            Kit.Cut("Cover recess", Pl.Front, -15, -12, delegate { Kit.Rect(-34.5, 2.5, 34.5, 73.5); });
            Kit.Cut("Actuator bay", Pl.Front, -15, 5.6, delegate { Kit.Rect(-33, 9, 33, 69); });
            Kit.Cut("Grooves for the nut arms", Pl.Front, 5, 7.6, delegate { foreach (double x in cx) Kit.Rect(x - 2, 34, x + 2, 69); });
            Kit.Cut("Motor tail pockets", Pl.Front, -15, 3.6, delegate { foreach (double x in cx) Kit.Rect(x - 5.3, 5.8, x + 5.3, 9.5); });
            Kit.Cut("Cover screw holes", Pl.Front, -13, -8.5, delegate { Kit.Circ(18, 5.2, 1.05); Kit.Circ(-18, 5.2, 1.05); Kit.Circ(18, 71.3, 1.05); Kit.Circ(-18, 71.3, 1.05); });
            Kit.Cut("Sensor and light windows", Pl.Front, 5, 10, delegate { Kit.Circ(0, 40, 4.6); Kit.Circ(0, 25, 2.6); });
            Kit.Cut("Wrist screw holes", Pl.Top, -1, 7.5, delegate { Kit.Circ(17, -2, 1.55); Kit.Circ(-17, -2, 1.55); });
            Kit.Cut("Main cable entry", Pl.Top, -1, 10, delegate { Kit.Circ(0, 0, 2.2); }); Kit.Cut("Main cable ramp", Pl.Front, -2.2, 5.6, delegate { Kit.Rect(-2.2, 2, 2.2, 10); });
            Kit.Cut("Thumb motor wire, down", Pl.Top, 4.7, 10, delegate { Kit.Circ(21.5, 2, 0.8); });
            Kit.Cut("Thumb motor wire, across", Pl.Right, 20.7, 37, delegate { Kit.Circ(2, 5.5, 0.8); });
            Kit.Cut("Thumb cable exit", Pl.Right, 32, 37, delegate { Kit.Circ(-5, 42, 0.8); });
        });
        Core.Put(L, palm, 0, 0, 0);
        Part cover = Core.Def(H, "P2_Palm_BackCover", Core.Abs, Core.Teal, "Lid over the actuators: four screws and the whole drive is in reach.", delegate
        {
            Core.Box("Plate", -34.3, 34.3, 2.7, 73.3, -14, -12); Core.SoftBox(1.5);
            Kit.Thru("Screw holes", Pl.Front, delegate { Kit.Circ(18, 5.2, 1.1); Kit.Circ(-18, 5.2, 1.1); Kit.Circ(18, 71.3, 1.1); Kit.Circ(-18, 71.3, 1.1); });
            Kit.Cut("Cooling slots", Pl.Front, -15, -11, delegate { for (int k = 0; k < 4; k++) foreach (double x in cx) Kit.Rect(x - 4, 14 + 4 * k, x + 4, 15.6 + 4 * k); });
        });
        Core.Put("HandCovers", cover, 0, 0, 0);
        foreach (double[] q in new double[][] { A(18, 5.2), A(-18, 5.2), A(18, 71.3), A(-18, 71.3) }) Core.Put("HandCovers", m2, q[0], q[1], -14, Core.YtoNegZ);
        Core.Locked["HandCovers"] = L;
        Part guard = Core.Def(H, "P2_Knuckle_Guard", Core.Al, Core.Teal, "Knuckle armour.", delegate { Core.Box("Guard", -7, 7, -2.5, 2.5, -2, 0); Core.SoftBox(1.5); });
        for (int i = 0; i < 4; i++) Core.Put(L, guard, cx[i], top[i] - (i == 3 ? 2.6 : 3), -14);
        Core.Put(L, Core.Def(H, "P2_Palm_GripPad", Core.Sil, Core.Soft, "Palm skin with windows for the distance sensor and light.", delegate
        {
            Kit.Boss("Pad", Pl.Front, 9, 11, delegate { Kit.Poly(-26, 10, 25, 10, 29, 20, 29, 68, -28, 66, -32, 50, -32, 18); });
            Core.SoftBox(3);
            Kit.Thru("Windows", Pl.Front, delegate { Kit.Circ(0, 40, 4.8); Kit.Circ(0, 25, 2.8); });
            Kit.Cut("Grip grooves", Pl.Front, 10.4, 12, delegate { foreach (double y in A(16, 31.5, 49, 57)) Kit.Rect(-34, y - 0.6, 34, y + 0.6); });
        }), 0, 0, 0);
        Core.Put(L, Core.Def(H, "P2_Palm_DistanceSensor", Core.Ep, Core.Dark, "Sees an object before contact so the hand can pre-shape its grip.", delegate
        { Kit.Boss("Body", Pl.Front, 5.7, 11.2, delegate { Kit.Circ(0, 40, 4.5); }); Kit.Cut("Emitter and receiver windows", Pl.Front, 10.7, 12, delegate { Kit.Circ(-1.8, 40, 1.1); Kit.Circ(1.8, 40, 1.1); }); }), 0, 0, 0);
        Core.Put(L, Core.Def(H, "P2_Palm_WorkLight", "PC High Viscosity", Core.White, "LED for seeing what the hand is about to pick up; sits directly on the hand board.", delegate { Kit.Boss("Lens", Pl.Front, 5.7, 11.2, delegate { Kit.Circ(0, 25, 2.5); }); }), 0, 0, 0);
        Core.Put(L, Core.Def(H, "P2_Hand_CircuitBoard", Core.Ep, Core.Green, "Drives the six hand motors, reads every finger sensor and talks to the forearm.", delegate
        {
            Core.Board(Pl.Front, -32, 12, 32, 31.5, 4, 5.6, -1,
                Core.C(-3, 12, 3, 15, 1.9), Core.C(25, 12, 29, 14, 1.9), Core.C(7, 12, 11, 14, 1.9), Core.C(-11, 12, -7, 14, 1.9), Core.C(-29, 12, -25, 14, 1.9), Core.C(19.6, 12, 23.4, 14, 1.9),
                Core.C(18.8, 29.5, 22.2, 31.5, 1.9), Core.C(13.8, 29.5, 17.2, 31.5, 1.9), Core.C(-17.2, 29.5, -13.8, 31.5, 1.9), Core.C(-22.2, 29.5, -18.8, 31.5, 1.9), Core.C(29.6, 29.5, 32, 31.5, 1.9), Core.C(-1.5, 29.5, 4.2, 31.5, 1.9),
                Core.C(-5, 18, 5, 27, 1.2), Core.C(10, 18, 15, 23, 1.2), Core.C(-15, 18, -10, 23, 1.2), Core.C(20, 18, 25, 23, 1.2), Core.C(-25, 18, -20, 23, 1.2),
                Core.C(16.5, 25, 17.5, 27, 0.8), Core.C(-17.5, 25, -16.5, 27, 0.8), Core.C(27, 25, 28, 27, 0.8), Core.C(-28, 25, -27, 27, 0.8), Core.C(8, 25, 9, 27, 0.8), Core.C(-9, 25, -8, 27, 0.8));
        }), 0, 0, 0);
        Core.Put(L, Core.Def(H, "P2_Hand_Vibrator", Core.SS, Core.Steel, "Buzzes to confirm a grip.", delegate { Kit.Boss("Coin", Pl.Front, 2.9, 5.6, delegate { Kit.Circ(0, 54, 4.4); }); }), 0, 0, 0);

        // Screw actuators, one per finger.
        Part am = Core.Def(K, "P2_Actuator_Motor", Core.Mot, Core.Dark, "Micro metal gearmotor, 10 x 12 x 24 mm (75:1, 12 V class). A 50:1 version of the same size closes faster with less force. The windings are left as a hollow.", delegate
        {
            Kit.Boss("Gearbox", Pl.Top, -11, -2, delegate { Kit.Rect(-5, -6, 5, 6); }); Kit.Boss("Motor can", Pl.Top, -26, -11, delegate { Kit.Line(-5, -4, -5, 4); Kit.Arc(-5, 4, 0, 5.9, 5, 4); Kit.Line(5, 4, 5, -4); Kit.Arc(5, -4, 0, -5.9, -5, -4); });
            Kit.Boss("Shaft", Pl.Top, -2, 0.1, delegate { Kit.Circ(0, 0, 1.5); }); Kit.Boss("Terminals", Pl.Top, -27.6, -26, delegate { Kit.Rect(-3.6, -0.3, -2.4, 0.3); Kit.Rect(2.4, -0.3, 3.6, 0.3); });
            Kit.Cut("Hollow for windings", Pl.Top, -25, -13, delegate { Kit.Circ(0, 0, 3.9); Kit.Circ(0, 0, 1.5); }); Kit.Cut("Gear train space", Pl.Top, -10, -3, delegate { Kit.Rect(-4, -5, 4, -1.8); });
        });
        Part cp = Core.Def(K, "P2_Actuator_Coupling", Core.Br, Core.Gold, "Joins the motor shaft to the lead screw.", delegate
        { Core.Disc("Body", -0.9, 1.2, 3); Kit.Thru("Bore", Pl.Top, delegate { Kit.Circ(0, 0, 1.5); }); });
        Part ls = Core.Def(K, "P2_Actuator_LeadScrew", Core.SS, Core.Steel, "M3 lead screw with a real helical thread, 1 mm per turn (fast two-start type; one start drawn).", delegate { Core.Disc("Rod", 0.1, 31, 1.5); Core.Disc("Thrust collar", 27, 28, 2.6); Core.Thread(4, 26.5, 1.5, 1, 0.45); });
        Part fr = Core.Def(K, "P2_Actuator_Frame", Core.Al, Core.Frame, "Bracket for one motor, screw and guide rod. Its foot rests on the palm wall, so squeezing force goes straight into the palm instead of bending the bracket.", delegate
        {
            Kit.Boss("C-shaped bracket", Pl.Right, -4.2, 4.2, delegate { Kit.Poly(-6.4, -2, -6.4, 35, 0.3, 35, 0.3, 31, 6.5, 31, 6.5, 28, -5.2, 28, -5.2, -1, 6.5, -1, 6.5, -2); });
            Kit.Cut("Motor shaft hole", Pl.Top, -3, 0, delegate { Kit.Circ(0, 0, 1.7); });
            Kit.Cut("Screw end bearing", Pl.Top, 27, 32, delegate { Kit.Circ(0, 0, 1.5); });
            Kit.Cut("Guide rod holes", Pl.Top, -3, 32, delegate { Kit.Circ(0, 4.6, 1); });
        });
        Part gr = Core.Def(K, "P2_Actuator_GuideRod", Core.SS, Core.Steel, "Stops the nut spinning with the screw.", delegate { Core.Disc("Rod", -2, 31, 1); });
        Part nut = Core.Def(K, "P2_Actuator_Nut", Core.Bz, Core.Gold, "Slides along the screw and pulls the tendon.", delegate
        {
            Kit.Boss("Carriage", Pl.Top, -4, 4, delegate { Kit.Rect(-4, -4.4, 4, 10.9); }); Kit.Boss("Tendon arm", Pl.Top, -4, 4, delegate { Kit.Rect(-1.7, 10.8, 1.7, 12.9); });
            Kit.Thru("Screw thread bore", Pl.Top, delegate { Kit.Circ(0, 0, 1.6); }); Kit.Thru("Guide bore", Pl.Top, delegate { Kit.Circ(0, 4.6, 1.1); });
        });
        for (int i = 0; i < 4; i++)
        {
            double x = cx[i], h = mcp[i]; string n = names[i];
            foreach (Part p in new Part[] { am, cp, ls, fr, gr }) Core.Put(L, p, x, 34, p == gr ? -0.9 : -5.5);
            string nl = "Nut" + n;
            Core.Put(nl, nut, x, 57, -5.5);
            Core.Put(nl, Core.Def(K, "P2_Tendon_" + n + "_Palm", "PE High Density", Core.Red, "Dyneema-type tendon from the actuator nut to the knuckle; slides with the nut.", delegate { Core.Disc("Cord", 4, h - 57, 0.5); }), x, 57, 6.5);
            Slide s = new Slide(); s.Label = n + " actuator"; s.PLink = L; s.PPart = ls.Name; s.CLink = nl; s.CPart = nut.Name; s.Finger = n; s.AtP = P(x, 34, -5.5); s.AtC = P(x, 57, -5.5); s.Rest = 23; s.Min = 5.3; Core.Slides.Add(s);
            Digit(n, P(x, h, 0), Core.I, len[i], L);
            double q = sx[i];
            Core.Wire(W, L, "P2_Wire_" + n + "_Motor", "Hand board", n + " actuator motor", "Motor power (2-core)", "26 AWG", 0.5, Core.Orange, 0, x + 3, 7.1, -4.6, x + 3, 7.1, 1.6, x + 1, 9.6, 2.9, x + 1, 11.9, 2.9);
            Core.Wire(W, L, "P2_Wire_" + n + "_Sensor_Palm", "Hand board", n + " finger: 3 angle sensors and 1 force sensor", "Sensor bus (4-core)", "30 AWG", 0.4, Core.Yellow, 0, q, 31.7, 3, q, 60, 3, q, 67, -4.2, x - 2.2, 67, -4.2, x - 2.2, h, -4.2);
        }

        // Thumb: swings about a vertical hinge, then bends at two joints. Its hinge pins lie across the palm, like a human thumb's.
        const double ax = 48, ay = 10, az = -5, jx = 72, jy = 58; double st = Math.Sin(64 * Math.PI / 180), ct = Math.Cos(64 * Math.PI / 180);
        double[] TR = { 0, 0, 1, st, ct, 0, -ct, st, 0 };
        Part tb = Core.Def(H, "P2_Thumb_HingeBushing", Core.Bz, Core.Gold, "Bronze bush in each thumb hinge arm.", delegate { Core.Disc("Sleeve", -2, 2, 3.5, 2.5); });
        double c30 = Math.Cos(Math.PI / 6), s30 = 0.5;
        Core.Put(L, tb, ax, 10, az, A(c30, 0, s30, 0, 1, 0, -s30, 0, c30)); Core.Put(L, tb, ax, 36, az, A(c30, 0, s30, 0, 1, 0, -s30, 0, c30));
        double[] outline = { 0, 3, 11, 3, 25.5, 18, 28.1, 37.8, 14.7, 42, 8.8, 30, 8.8, 23, 0, 23 };
        Part turret = Core.Def(H, "P2_Thumb_Metacarpal", Core.Al7, Core.Frame, "Base bone of the thumb: turns on the palm hinge and holds the thumb's bending motor.", delegate
        {
            Core.Disc("Hinge barrel", 2.2, 23.8, 8);
            Kit.Boss("Arm", Pl.Front, -7, 7, delegate { Kit.Poly(outline); });
            Core.Soften("Rounded arm", 1.5, delegate(double[] p, double[] q) { return Core.Is(p[2], q[2]) && Core.Is(Math.Abs(p[2]), 7) && p[0] > 10 && q[0] > 10 && p[1] < 38 && q[1] < 38; });
            Kit.Boss("Knuckle", Pl.Front, -3.4, 3.4, delegate { Kit.Circ(24, 48, 7); });
            Kit.Boss("Knuckle neck", Pl.Front, -3.4, 3.4, delegate { Kit.Poly(27, 34, 15, 38, 17.33, 50.12, 30.67, 45.88); });
            Kit.Thru("Bushing seat", Pl.Front, delegate { Kit.Circ(24, 48, 2.5); });
            Grooves("Knuckle", Pl.Front, 0, delegate(double z, double y) { return A(24 + y * st - z * ct, 48 + y * ct + z * st); });
            Kit.Thru("Axle bore", Pl.Top, delegate { Kit.Circ(0, 0, 2.5); });
            Kit.Cut("Motor pocket", Pl.Front, 2, 8, delegate { Kit.Circ(17, 26, 6.2); });
            Kit.Cut("Spool pocket", Pl.Front, -2.2, 2, delegate { Kit.Circ(17, 26, 5); });
            Kit.Cut("Tendon slot", Pl.Front, -0.9, 0.9, delegate { Kit.Poly(12.44, 27.45, 14.16, 26.95, 20.56, 49.15, 18.84, 49.65); });
            Kit.Cut("Wire trough from hinge", Pl.Front, -7.2, 0.8, delegate { Kit.Rect(2.4, 13.2, 6, 14.8); });
            Kit.Cut("Wire trough", Pl.Front, -7.2, -1.4, delegate { Kit.Poly(5, 13.2, 19.4, 13.2, 25.3, 19.6, 26.5, 40, 26.6, 44.4, 25, 44.4, 24.9, 40, 23.7, 20.4, 18.6, 14.8, 5, 14.8); });
            Kit.Cut("Wire hole to motor", Pl.Front, -7.2, 7.2, delegate { Kit.Circ(17, 19, 0.9); });
            Kit.Cut("Branch trough", Pl.Front, -7.2, -1.4, delegate { Kit.Rect(16.2, 14.5, 17.8, 19); });
            Kit.Cut("Cover screw holes", Pl.Front, -8, -3.4, delegate { Kit.Circ(12.5, 8, 1.05); Kit.Circ(20, 36, 1.05); });
        });
        Core.Put("ThumbBase", turret, ax, ay, az);
        Core.Put("ThumbBase", Core.Def(H, "P2_Thumb_BackPlate", Core.Abs, Core.Teal, "Covers the thumb wiring.", delegate
        {
            Kit.Boss("Plate", Pl.Front, -8.4, -7, delegate { Kit.Poly(9.6, 4.2, 11, 4.2, 24.6, 18.4, 27, 37.2, 15.2, 40.8, 9.6, 29.6); });
            Core.SoftBox(1); Kit.Thru("Screw holes", Pl.Front, delegate { Kit.Circ(12.5, 8, 1.1); Kit.Circ(20, 36, 1.1); });
        }), ax, ay, az);
        Core.Put("ThumbBase", m2, ax + 12.5, ay + 8, az - 8.4, Core.YtoNegZ); Core.Put("ThumbBase", m2, ax + 20, ay + 36, az - 8.4, Core.YtoNegZ);
        Core.Put("ThumbBase", Core.Def(H, "P2_Thumb_HollowAxle", Core.St, Core.Steel, "Hinge axle, hollow so the thumb's cable runs down its centre.", delegate
        { Core.Disc("Axle", -2, 28.5, 2.5); Kit.Cut("Cable bore", Pl.Top, 13, 30, delegate { Kit.Circ(0, 0, 0.9); }); Kit.Cut("Cable exit", Pl.Right, -0.5, 3, delegate { Kit.Circ(0, 14, 0.9); }); }), ax, ay, az);
        Core.Put(L, Core.GearMotor(H, "P2_Thumb_SwingMotor", "Gearmotor that swings the thumb across the palm; its shaft end drives the hinge axle.", 6.5, 24, 0, 1, 0), ax, 8, az);
        Core.Put("ThumbBase", Core.Def(H, "P2_Thumb_BendMotor", Core.Mot, Core.Dark, "Flat motor that reels in the thumb tendon.", delegate
        { Kit.Boss("Flat can", Pl.Front, 2.1, 6.9, delegate { Kit.Circ(17, 26, 6); }); Kit.Boss("Shaft", Pl.Front, -1.9, 2.1, delegate { Kit.Circ(17, 26, 1); }); Kit.Cut("Rear cap ring", Pl.Front, 6.4, 8, delegate { Kit.Circ(17, 26, 5); Kit.Circ(17, 26, 4.2); }); }), ax, ay, az);
        Core.Put("ThumbBase", Core.Def(H, "P2_Thumb_Spool", Core.Br, Core.Gold, "Drum for the thumb tendon.", delegate
        { Kit.Boss("Flanges", Pl.Front, -1.9, 1.9, delegate { Kit.Circ(17, 26, 4.6); Kit.Circ(17, 26, 1); }); Kit.Cut("Groove", Pl.Front, -0.8, 0.8, delegate { Kit.Circ(17, 26, 6); Kit.Circ(17, 26, 3.4); }); }), ax, ay, az);
        Core.Put("ThumbBase", Core.Def(H, "P2_Tendon_Thumb_Base", "PE High Density", Core.Red, "Thumb tendon from the spool around the first joint.", delegate
        { Core.Tube("Cord", 0.5, 1.2, A(13.28, 27.18, 0, 19.71, 49.36, 0, 20.6, 50.96, 0, 22.03, 52.05, 0)); }), ax, ay, az);
        Core.Joint("Thumb opposition", L, tb, "ThumbBase", turret, ax, ay, az, true, 106, 0, 30);
        Digit("Thumb", P(jx, jy, az), TR, A(44, 30), "ThumbBase");
        Core.Wire(W, "ThumbBase", "P2_Wire_Thumb_Sensor_Base", "Thumb hinge", "Thumb sensors", "Sensor bus and motor power (6-core)", "28 AWG", 0.4, Core.Yellow, 0,
            ax, 37, az, ax, 24, az, ax + 4, 24, az, ax + 7, 24, az - 2.2, ax + 19, 24, az - 2.2, ax + 24.5, 30, az - 2.2, ax + 25.7, 50, az - 2.2, ax + 25.84, 54.2, az - 2.2);
        Core.Wire(W, "ThumbBase", "P2_Wire_Thumb_BendMotor", "Thumb cable", "Thumb bend motor", "Motor power (2-core)", "28 AWG", 0.4, Core.Orange, 0, ax + 17, 25, az - 2.2, ax + 17, 29, az - 2.2, ax + 17, 29, az + 4, ax + 17, 29.9, az + 4);
        Core.Wire(W, L, "P2_Wire_Thumb_Palm", "Hand board", "Thumb hinge", "Sensor bus and motor power (6-core)", "28 AWG", 0.4, Core.Yellow, 0, 32.2, 31.7, 3, 32.2, 42, 3, 32.2, 42, -5, 48, 42, -5, 48, 37, -5);
        Core.Wire(W, L, "P2_Wire_Thumb_SwingMotor", "Hand board", "Thumb swing motor", "Motor power (2-core)", "26 AWG", 0.5, Core.Orange, 0, 21.5, 11.9, 3, 21.5, 10, 2, 21.5, 5.5, 2, 39.6, 5.5, 2, 39.6, -20, 2, 48, -20, -5, 48, -16.2, -5);
        Core.Wire(W, L, "P2_Wire_Hand_Trunk", "Tool-changer contacts", "Hand board", "Battery +/- and data (4-core trunk)", "20 AWG", 1.6, Core.Black, 0, 0, -14.9, 0, 0, 3, 0, 0, 11.9, 3);
        Core.Wire(W, L, "P2_Wire_Palm_DistanceSensor", "Hand board", "Palm distance sensor", "Data and power (4-core)", "30 AWG", 0.4, Core.Violet, 0, 0, 31.7, 3, 0, 38, 3, 0, 40, 5.6);
        Core.Wire(W, L, "P2_Wire_Hand_Vibrator", "Hand board", "Vibration motor", "Motor power (2-core)", "30 AWG", 0.4, Core.Orange, 0, 3.4, 31.7, 3, 3.4, 47, 4, 1, 49.5, 4.2);
    }

    // ================= WRIST =================
    static void Wrist()
    {
        const string F = "04_Wrist", W = "08_Wiring", R = "WristRotor", L = "Hand"; const double ax = -32;
        plug = Core.Def(F, "P2_QuickRelease_Plug", Core.Al7, Core.Steel, "Bayonet plug. The hand and every tool have one: push in, twist, locked.", delegate
        {
            Core.Disc("Flange", -6, 0, 24); Core.Disc("Spigot", -16, -6, 12);
            Kit.Boss("Three locking lugs", Pl.Top, -14, -11, delegate { for (int k = 0; k < 3; k++) Kit.Circ(12 * Math.Cos(k * 2.0944), 12 * Math.Sin(k * 2.0944), 2.2); });
            Kit.Thru("Screw holes", Pl.Top, delegate { Kit.Circ(17, -2, 1.55); Kit.Circ(-17, -2, 1.55); });
            Kit.Cut("Sunk screw heads", Pl.Top, -7, -3, delegate { Kit.Circ(17, -2, 2.9); Kit.Circ(-17, -2, 2.9); });
            Kit.Cut("Contact board seat", Pl.Top, -17, -15, delegate { Kit.Circ(0, 0, 9.1); });
            Kit.Thru("Cable passage", Pl.Top, delegate { Kit.Circ(0, 0, 2.2); });
        });
        Part cb = Core.Def(F, "P2_Contact_Board_Tool", Core.Ep, Core.Green, "Gold pads on the tool side of the changer.", delegate { Core.Disc("Board", -16, -15, 9); });
        Core.Put(L, plug, 0, 0, 0); Core.Put(L, cb, 0, 0, 0);
        Core.Put(L, m3, 17, -3, -2, Core.FlipZ); Core.Put(L, m3, -17, -3, -2, Core.FlipZ);
        Part head = Core.Def(F, "P2_QuickRelease_Socket", Core.Al7, Core.Frame, "Wrist side of the tool changer and moving half of the wrist hinge.", delegate
        {
            Core.Disc("Cup", 12, 25.8, 20); Core.Ear("Hinge tongue", -8, 8, 0, 9, 13);
            Kit.Cut("Spigot bore", Pl.Top, 14, 27, delegate { Kit.Circ(0, 0, 12.1); });
            Kit.Cut("Locking groove", Pl.Top, 17.7, 21.3, delegate { Kit.Circ(0, 0, 14.6); });
            Kit.Cut("Lug entry slots", Pl.Top, 17.7, 27, delegate { for (int k = 0; k < 3; k++) Kit.Circ(12 * Math.Cos(k * 2.0944 + 1.0472), 12 * Math.Sin(k * 2.0944 + 1.0472), 2.4); });
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, 0, 4); });
            Kit.Cut("Cable passage", Pl.Top, 0, 15, delegate { Kit.Circ(0, 0, 2.1); });
        });
        Core.Put(L, head, 0, ax, 0);
        Core.Put(L, Core.Def(F, "P2_Contact_Board_Wrist", Core.Ep, Core.Green, "Spring-contact board on the wrist side.", delegate { Core.Disc("Board", -18, -17, 11.5); }), 0, 0, 0);
        Part pogo = Core.Def(F, "P2_ToolContact", Core.Br, Core.Gold, "Spring contact carrying power and data across the tool changer.", delegate { Core.Turned("Contact", 360, 0, -17, 1, -17, 1, -16.4, 0.6, -16.4, 0.6, -16, 0, -16); });
        for (int k = 0; k < 8; k++) Core.Put(L, pogo, 6 * Math.Cos(k * Math.PI / 4), 0, 6 * Math.Sin(k * Math.PI / 4));
        Core.Put(L, Core.Def(F, "P2_QuickRelease_Collar", Core.Abs, Core.Orange, "Bright ring you grip to release a tool.", delegate
        { Core.Disc("Ring", -17, -7, 23, 20); Kit.Cut("Finger grips", Pl.Top, -18, -6, delegate { for (int k = 0; k < 12; k++) Kit.Circ(24 * Math.Cos(k * Math.PI / 6), 24 * Math.Sin(k * Math.PI / 6), 2); }); }), 0, 0, 0);

        Part fork = Core.Def(F, "P2_Wrist_Fork", Core.Al7, Core.Frame, "Carries the wrist hinge; spins on the forearm bearing.", delegate
        {
            Core.Disc("Base", -48, -42.2, 20); Core.Ear("Ear, thumb side", 8.3, 14, ax, 9, -45); Core.Ear("Ear, far side", -14, -8.3, ax, 9, -45);
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, ax, 4); });
            Kit.Cut("Cable up from the shaft", Pl.Top, -49, -45, delegate { Kit.Circ(0, 0, 2.1); });
            Kit.Cut("Cable across the base", Pl.Right, -21, 19.5, delegate { Kit.Circ(0, -45.1, 2.1); });
            Kit.Cut("Room for the cable to turn", Pl.Front, -2.1, 2.1, delegate { Kit.Rect(-6, -48.5, 2.1, -43); });
            Kit.Cut("Motor and brake wire holes", Pl.Top, -45.1, -42, delegate { Kit.Circ(17.6, 0, 0.8); Kit.Circ(-17, 0, 0.8); });
        });
        Core.Put(R, fork, 0, 0, 0);
        Part axle = Core.Def(F, "P2_Wrist_HollowAxle", Core.St, Core.Steel, "Wrist hinge axle. The trunk cable enters its end and leaves through its middle.", delegate
        { Core.DiscX("Axle", -20, 14, 4); Kit.Cut("Cable bore", Pl.Right, -21, 2.2, delegate { Kit.Circ(0, 0, 2.1); }); Kit.Cut("Window for the swinging cable", Pl.Front, -5, 5, delegate { Kit.Rect(-2.3, 0, 2.3, 5); }); });
        Core.Put(R, axle, 0, ax, 0);
        Core.Put(R, Core.Def(F, "P2_Wrist_BendMotor", Core.Mot, Core.Dark, "Flat geared motor that bends the wrist.", delegate
        {
            Core.DiscX("Motor", 14, 22, 9); Core.DiscX("Rear cap", 22, 24, 6);
            Kit.Cut("Ring joint", Pl.Right, 17.8, 18.4, delegate { Kit.Circ(0, 0, 10); Kit.Circ(0, 0, 8.5); });
            Kit.Cut("Cap screws", Pl.Right, 21.4, 23, delegate { for (int k = 0; k < 3; k++) Kit.Circ(7.4 * Math.Cos(k * 2.0944), 7.4 * Math.Sin(k * 2.0944), 0.7); });
        }), 0, ax, 0);
        Core.Put(R, Core.Def(F, "P2_Wrist_BendBrake", Core.St, Core.Orange, "Holds the wrist angle with the motor off, saving battery.", delegate { Core.DiscX("Brake", -20, -14, 8, 4); Kit.Cut("Coil groove", Pl.Right, -21, -19.2, delegate { Kit.Circ(0, 0, 7); Kit.Circ(0, 0, 5.4); }); }), 0, ax, 0);
        Core.Joint("Wrist bend", R, axle, L, head, 0, ax, 0, false, 50, 50);

        Core.Put(R, Core.Def(F, "P2_Wrist_HollowShaft", Core.Al7, Core.Steel, "Spin axle of the wrist, hollow for the trunk cable.", delegate
        { Core.Turned("Stepped shaft", 360, 0, -32, 7.5, -32, 7.5, -11, 9, -11, 9, -6, 0, -6); Kit.Thru("Cable bore", Pl.Top, delegate { Kit.Circ(0, 0, 2.1); }); }), 0, OF, 0);
        Part wi, wo;
        Core.Bearing(F, "P2_Wrist_Bearing", true, 7.5, 16, 11, 3.5, 10, R, "Forearm", new double[][] { P(0, -14.5 + OF, 0) }, out wi, out wo);
        Core.Joint("Wrist spin", "Forearm", wo, R, wi, 0, -14.5 + OF, 0, true, 0);
        Part g = Core.Involute(F, "P2_Wrist_Gear_32T", Core.Al7, "Turns the hand palm-up or palm-down.", 32, 1, 0, 3, 7.5, true, 6, 11, 2);
        Part p = Core.Involute(F, "P2_Wrist_Pinion_12T", Core.St, "Driven by the wrist spin motor.", 12, 1, 15, 3, 1.5, true);
        Part m = Core.GearMotor(F, "P2_Wrist_SpinMotor", "16 mm planetary gearmotor for wrist spin, 45 mm long.", 8, 45, 7, 1.5, 3);
        Core.Put(R, g, 0, -25 + OF, 0); Core.Put("Forearm", m, 0, -25 + OF, -22); Core.Put("WristPinion", p, 0, -25 + OF, -22);
        Core.Joint("Wrist pinion", "Forearm", m, "WristPinion", p, 0, -25 + OF, -22, true, 0);
        Core.Mesh("Wrist spin", R, g, P(0, -25 + OF, 0), true, 32, "WristPinion", p, P(0, -25 + OF, -22), true, 12);
        Core.Put(R, Core.Def(F, "P2_Wrist_RetainingRing", Core.St, Core.Dark, "Keeps the gear on the shaft.", delegate { Core.Disc("Ring", -29.2, -28, 10, 7.5); }), 0, OF, 0);
        Core.Put(R, Core.Def(F, "P2_SlipRing_Rotor", Core.Br, Core.Gold, "Turning half of the slip ring: gold tracks carry power and data while the hand spins.", delegate
        { Core.Disc("Core", -48.9, -32, 4); for (int k = 0; k < 6; k++) { int q = k; Kit.Cut("Track groove " + (k + 1), Pl.Top, -46 + 2.3 * q, -45 + 2.3 * q, delegate { Kit.Circ(0, 0, 5); Kit.Circ(0, 0, 3.5); }); } }), 0, OF, 0);
        Core.Put("Forearm", Core.Def(F, "P2_SlipRing_Stator", Core.Abs, Core.Dark, "Fixed half of the slip ring, holding the brushes.", delegate { Core.Turned("Cup", 360, 0, -50, 10, -50, 10, -32, 4.2, -32, 4.2, -49, 0, -49); }), 0, OF, 0);
        Core.Put("Forearm", Core.Def(F, "P2_Wrist_MotorBracket", Core.Al, Core.Frame, "Holds the spin motor and the slip ring.", delegate
        {
            Kit.Boss("Plate", Pl.Top, -32, -30, delegate { Kit.Rect(-10, -32, 10, 11); });
            Core.Box("Wall", -10, 10, -30, -20, -32, -29.2);
            Kit.Thru("Shaft hole", Pl.Top, delegate { Kit.Circ(0, -22, 2.5); }); Kit.Thru("Slip ring hole", Pl.Top, delegate { Kit.Circ(0, 0, 8); });
        }), 0, OF, 0);
        Core.Wire(W, R, "P2_Wire_Wrist_Trunk", "Slip ring", "Wrist hinge centre", "Battery +/- and data (trunk)", "20 AWG", 1.6, Core.Black, 0, 0, -73.9, 0, 0, -45.1, 0, -23.4, -45.1, 0, -23.4, -32, 0, -1.5, -32, 0);
        Core.Wire(W, L, "P2_Wire_Wrist_ToChanger", "Wrist hinge centre", "Tool-changer contacts", "Battery +/- and data (trunk)", "20 AWG", 1.6, Core.Black, 0, 0, -30.5, 0, 0, -18.1, 0);
        Core.Wire(W, R, "P2_Wire_Wrist_BendMotor", "Trunk at the wrist", "Wrist bend motor", "Motor power (2-core)", "24 AWG", 0.5, Core.Orange, 0, 2.1, -46.4, 0, 5, -45.1, 0, 17.6, -45.1, 0, 17.6, -41.05, 0);
        Core.Wire(W, R, "P2_Wire_Wrist_Brake", "Trunk at the wrist", "Wrist brake", "Brake power (2-core)", "26 AWG", 0.4, Core.Orange, 0, -17, -43.4, 0, -17, -40.1, 0);
    }

    // ================= FOREARM =================
    static double Ri(double y) { return 34.2 + 6 * (-9 - y) / 233.0; }
    static void Rods(double y0, double y1, double r, double at)
    { Kit.Cut("Spar holes " + r, Pl.Top, y0, y1, delegate { foreach (double x in A(-at, at)) foreach (double z in A(-at, at)) Kit.Circ(x, z, r); }); }
    static Part Spar(string f, string name, double y0, double y1)
    {
        return Core.Def(f, name, Core.Al7, Core.Steel, "Hollow structural rod, tapped at both ends; four of them form the frame.", delegate
        {
            Core.Disc("Rod", y0, y1, 3);
            Kit.Cut("Tapped hole, top", Pl.Top, y1 - 10, y1, delegate { Kit.Circ(0, 0, 1.55); }); Kit.Cut("Tapped hole, bottom", Pl.Top, y0, y0 + 10, delegate { Kit.Circ(0, 0, 1.55); });
            Kit.Cut("Hollow core", Pl.Top, y0 + 10, y1 - 10, delegate { Kit.Circ(0, 0, 2); });
        });
    }
    static void PutSpars(string link, Part spar, double at, double y0, double y1)
    { foreach (double x in A(-at, at)) foreach (double z in A(-at, at)) { Core.Put(link, spar, x, OF, z); Core.Put(link, m3, x, y1 + OF, z); Core.Put(link, m3, x, y0 + OF, z, Core.FlipZ); } }

    static void Forearm()
    {
        const string F = "05_Forearm", L = "Forearm", W = "08_Wiring", C = "ForearmCovers"; const double S = 21.2;
        Core.Put(L, Core.Def(F, "P2_Forearm_WristBulkhead", Core.Mg, Core.Frame, "Top frame plate and wrist bearing housing.", delegate
        {
            Core.Disc("Plate", -20, -9, 34); Kit.Cut("Bearing seat", Pl.Top, -18, -8, delegate { Kit.Circ(0, 0, 16); }); Kit.Cut("Retaining lip", Pl.Top, -21, -18, delegate { Kit.Circ(0, 0, 13); });
            Rods(-21, -14, 3.05, S); Rods(-14, -8, 3.2, S); Kit.Thru("Lightening and cable holes", Pl.Top, delegate { Kit.Circ(25, 0, 4); Kit.Circ(-25, 0, 4); Kit.Circ(0, 25, 4); });
        }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Forearm_UpperPlate", Core.Mg, Core.Frame, "Stiffens the frame and organises the cables passing up to the wrist.", delegate
        {
            Core.Disc("Plate", -70, -66, 35.3); Rods(-71, -65, 3.05, S);
            Kit.Thru("Cable holes", Pl.Top, delegate { Kit.Circ(-21.3, -4, 1.3); Kit.Circ(-21.3, 4, 1.3); Kit.Circ(22.2, 4, 1.8); });
            Kit.Thru("Lightening holes", Pl.Top, delegate { Kit.Circ(0, 15, 9); Kit.Circ(0, -22, 8.1); Kit.Circ(29, 0, 3.5); Kit.Circ(-29, 0, 3.5); });
        }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Forearm_MidRing", Core.Mg, Core.Frame, "Stops the spars bowing under load.", delegate { Core.Disc("Ring", -194, -190, 38.3, 25); Rods(-195, -189, 3.05, S); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Forearm_ElbowBulkhead", Core.Mg, Core.Frame, "Bottom frame plate.", delegate
        { Core.Disc("Plate", -242, -236, 39.8); Rods(-239, -235, 3.05, S); Rods(-243, -239, 3.2, S); Kit.Thru("Trunk cable hole", Pl.Top, delegate { Kit.Circ(21, 0, 2.2); }); }), 0, OF, 0);
        PutSpars(L, Spar(F, "P2_Forearm_Spar", -239, -14), S, -239, -14);
        Core.Put(L, Core.Def(F, "P2_StatusLightRing", "PC High Viscosity", Core.White, "Glowing ring: battery level and active grip at a glance.", delegate { Core.Disc("Ring", -9, -7, 33, 26); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Forearm_Deck", Core.Al, Core.Frame, "Spine plate for electronics and battery; also spreads heat.", delegate
        {
            Core.Box("Plate", -18, 18, -236, -70, -2.5, 2.5);
            Kit.Thru("Fan opening", Pl.Front, delegate { Kit.Circ(0, -97, 11); }); Kit.Thru("Battery wire slot", Pl.Front, delegate { Kit.Rect(-6, -191, 6, -186); });
            Kit.Thru("Lightening holes", Pl.Front, delegate { foreach (double x in A(-12, 12)) { Kit.Circ(x, -78, 3); Kit.Circ(x, -116, 3); } });
        }), 0, OF, 0);

        // Swappable battery on the palm side.
        Part cell = Core.Def(F, "P2_Battery_Cell_18650", Core.Mot, Core.Soft, "Standard 18650 rechargeable cell, sold everywhere.", delegate
        { Core.Turned("Can with crimped neck", 360, 0, -32.6, 9.3, -32.6, 9.3, 28, 8.8, 28.5, 8.8, 29.5, 9.3, 30, 9.3, 31.6, 3, 31.6, 3, 32.6, 0, 32.6); });
        Part clip = Core.Def(F, "P2_Battery_Clip", Core.Abs, Core.Dark, "Open clip: lift the hatch, press in fresh cells.", delegate
        {
            Kit.Boss("Block", Pl.Top, -2, 2, delegate { Kit.Rect(-20.2, 2.5, 20.2, 17); });
            Kit.Thru("Cell seats", Pl.Top, delegate { Kit.Circ(9.6, 12, 9.4); Kit.Circ(-9.6, 12, 9.4); }); Kit.Thru("Wire notch", Pl.Top, delegate { Kit.Rect(-1.2, 2, 1.2, 5.2); });
        });
        Part contact = Core.Def(F, "P2_Battery_Contact", Core.Cu, Core.Gold, "Spring contact plate under a cell.", delegate { Core.Box("Plate", -5, 5, -0.6, 0, -4, 4); });
        Core.Put(L, cell, 9.6, -151.5 + OF, 12, Core.FlipZ); Core.Put(L, cell, -9.6, -151.5 + OF, 12);   // opposite ways up, so they add to 7.2 V
        foreach (double x in A(-9.6, 9.6)) Core.Put(L, contact, x, -184.1 + OF, 12);
        Core.Put(L, Core.Def(F, "P2_Battery_Bridge", Core.Cu, Core.Gold, "Joins the far ends of the two cells, putting them in series.", delegate { Core.Box("Plate", -13, 13, -118.9, -118.3, 8, 16); }), 0, OF, 0);
        Core.Put(L, clip, 0, -127 + OF, 0); Core.Put(L, clip, 0, -177 + OF, 0);

        // Electronics.
        Part so = Core.Def(F, "P2_Standoff_Short", Core.Br, Core.Gold, "Lifts a board off the deck.", delegate { Kit.Boss("Post", Pl.Front, 2.5, 5, delegate { Kit.Circ(0, 0, 2); }); });
        Part so2 = Core.Def(F, "P2_Standoff_Tall", Core.Br, Core.Gold, "Stacks the motor driver above the main board.", delegate { Kit.Boss("Post", Pl.Front, 6.6, 12, delegate { Kit.Circ(0, 0, 2); }); });
        foreach (double x in A(-14, 14)) foreach (double y in A(-202, -228)) { Core.Put(L, so, x, y + OF, 0); Core.Put(L, so2, x, y + OF, 0); Core.Put(L, so, x, y + OF, 0, Core.FlipY); }
        Core.Put(L, Core.Def(F, "P2_Main_Controller", Core.Ep, Core.Green, "Reads muscle signals, picks the grip and commands every motor.", delegate
        {
            Core.Board(Pl.Front, -17, -232, 17, -198, 5, 6.6, 1, Core.C(-8, -222, 4, -210, 1.6), Core.C(6, -224, 11, -219, 1.6), Core.C(5, -212, 10, -207, 1.6), Core.C(-7, -206, -3, -202.5, 1),
                Core.C(13, -219, 17, -213, 2.4), Core.C(13, -209.5, 17, -204.5, 2.4), Core.C(-17, -215, -13, -209, 2.4), Core.C(-17, -224.5, -13, -220.5, 2.4), Core.C(1, -201, 5, -198, 2.4), Core.C(-6, -201, -2, -198, 2.4),
                Core.C(-6, -231, 6, -228, 5.4), Core.C(-11, -218, -10, -216, 0.8), Core.C(-11, -214, -10, -212, 0.8), Core.C(-11, -210, -10, -208, 0.8), Core.C(6, -216, 8, -215, 0.8));
        }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Motor_Driver", Core.Ep, Core.Green, "Power stage for the wrist motors, plugged into the main board.", delegate
        { Core.Board(Pl.Front, -17, -232, 17, -198, 12, 13.6, 1, Core.C(-12, -201, -8, -198, 2), Core.C(6, -201, 12, -198.2, 1.2), Core.C(13.5, -222, 16, -216, 2), Core.C(-16, -222, -13.5, -216, 2)); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Driver_Heatsink", Core.Al, Core.Steel, "Finned cooler for the motor driver.", delegate
        { Core.Box("Block", -12, 12, -228, -202, 13.6, 22); Kit.Cut("Gaps between fins", Pl.Front, 15.6, 23, delegate { for (int k = 0; k < 6; k++) Kit.Rect(-10.5 + 4 * k - 1, -229, -10.5 + 4 * k + 1, -201); }); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Charger_Board", Core.Ep, Core.Green, "Charges and protects the cells, by cable or wireless.", delegate
        {
            Core.Board(Pl.Front, -17, -232, 17, -198, -6.6, -5, -1, Core.C(-8, -224, 2, -214, 1.6), Core.C(5, -226, 12, -219, 3), Core.C(-3, -208, 3, -204, 2.4), Core.C(-6, -201, -2, -198, 2.4), Core.C(2, -201, 6, -198, 2.4), Core.C(8, -201, 11, -198, 1.8), Core.C(-11, -201, -7.4, -198, 1.8), Core.C(-17, -232, -13, -230.2, 1), Core.C(6, -215, 8, -212, 1));
        }), 0, OF, 0);
        Part fan = Core.Def(F, "P2_Fan_Frame", Core.Abs, Core.Dark, "Draws air through the shell slots.", delegate
        {
            Core.Box("Frame", -12.5, 12.5, -109.5, -84.5, 2.5, 9.5); Core.SoftBox(2); Kit.Thru("Air duct", Pl.Front, delegate { Kit.Circ(0, -97, 11.5); });
            Kit.Boss("Struts", Pl.Front, 2.5, 3.5, delegate { Kit.Rect(-12, -97.8, 12, -96.2); }); Kit.Boss("Motor mount", Pl.Front, 2.5, 3.5, delegate { Kit.Circ(0, -97, 4); });
        });
        Core.Put(L, fan, 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Fan_Rotor", Core.Abs, Core.Steel, "Seven-blade fan.", delegate
        {
            Kit.Boss("Hub", Pl.Front, 3.7, 9, delegate { Kit.Circ(0, 0, 4); });
            Kit.Boss("Blades", Pl.Front, 4.5, 8.5, delegate { for (int k = 0; k < 7; k++) { double a = k * 2 * Math.PI / 7; Func<double, double, double[]> q = delegate(double r, double o) { return A(r * Math.Cos(a + o), r * Math.Sin(a + o)); }; double[] u = q(3.8, -0.12), v = q(10.8, 0.25), w = q(10.8, 0.5), z = q(3.8, 0.2); Kit.Poly(u[0], u[1], v[0], v[1], w[0], w[1], z[0], z[1]); } });
        }), 0, -97 + OF, 0);
        Core.Put(L, Core.Def(F, "P2_Radio_Motion_Board", Core.Ep, Core.Green, "Bluetooth for the phone app, and a motion sensor that knows how the arm is held.", delegate
        { Core.Board(Pl.Front, -14, -140, 14, -112.2, -4.1, -2.5, -1, Core.C(-6, -130, 6, -118, 1.8), Core.C(7, -140, 11, -137, 2), Core.C(-12, -134, -8, -130, 1), Core.C(-11, -116, 11, -115, 0.5)); }), 0, OF, 0);
        Core.Put(L, Core.Def(F, "P2_Speaker", Core.Abs, Core.Dark, "Beeps for low battery and mode changes.", delegate { Kit.Boss("Body", Pl.Front, -7, -2.5, delegate { Kit.Circ(0, -158, 8); }); Kit.Cut("Cone", Pl.Front, -8, -6, delegate { Kit.Circ(0, -158, 6.5); Kit.Circ(0, -158, 2); }); }), 0, OF, 0);

        // Forearm wiring. Two channels run up each side of the deck.
        Core.Wire(W, L, "P2_Wire_Elbow_Trunk", "Elbow axle", "Main controller", "Battery +/- and data (trunk)", "18 AWG", 1.6, Core.Black, OF, 30, -280, 0, 21, -280, 0, 21, -228, 0, 21.4, -217, 7.8, 17.2, -216, 7.8);
        Core.Wire(W, L, "P2_Wire_SlipRing", "Main controller", "Slip ring", "Battery +/- and data (trunk)", "20 AWG", 1.3, Core.Black, OF, 17.2, -206.5, 7.8, 22.2, -204, 7, 22.2, -196, 4, 22.2, -60, 4, 5, -57, 4, 5, -50.1, 4);
        Core.Wire(W, L, "P2_Wire_Wrist_SpinMotor", "Motor driver", "Wrist spin motor", "Motor power (2-core)", "22 AWG", 0.6, Core.Orange, OF, -10, -197.9, 14.8, -10, -195.7, 14.8, -21.3, -195.7, 4, -21.3, -86, 4, -19.5, -80.8, 3, -19.5, -80.8, -10, -6, -80.8, -22, 0, -80.8, -22, 0, -77.2, -22);
        Core.Wire(W, L, "P2_Wire_LightRing", "Main controller", "Status light ring", "LED data and power (3-core)", "28 AWG", 0.5, Core.White, OF, -17.2, -212, 7.8, -21.3, -212, 7.8, -21.3, -200, -4, -21.3, -58, -4, -25, -46, 0, -25, -11.5, 0, -27.5, -9.6, 0);
        Core.Wire(W, L, "P2_Wire_USB", "USB port", "Charger board", "USB charging power and data", "22 AWG", 0.6, Core.Grey, OF, -32.9, -225, 0, -26, -225, 0, -24, -222, -5.8, -17.1, -222, -5.8);
        Core.Wire(W, L, "P2_Wire_Display", "Main controller", "Display and buttons", "Screen and button lines (8-core)", "30 AWG", 0.6, Core.Violet, OF, 3, -197.9, 7.8, 3, -195.7, 7.8, 3, -195.7, 22.6, 3, -174, 22.6, 3, -165, 26, 3, -165, 33.9);
        Core.Wire(W, L, "P2_Wire_Fan", "Main controller", "Cooling fan", "Fan power (2-core)", "28 AWG", 0.4, Core.Orange, OF, -4, -197.9, 7.8, -4, -194.6, 7.8, 0, -192, 3.6, 0, -112, 3.6, 0, -109.6, 5);
        Core.Wire(W, L, "P2_Wire_Pack_Positive", "Forearm cells +", "Charger board", "Battery +", "18 AWG", 0.7, Core.Red, OF, 6, -184.7, 12, 4, -188.5, 12, 4, -188.5, -7.9, 4, -197.9, -7.9);
        Core.Wire(W, L, "P2_Wire_Pack_Negative", "Forearm cells -", "Charger board", "Battery -", "18 AWG", 0.7, Core.Black, OF, -6, -184.7, 12, -4, -188.5, 12, -4, -188.5, -7.9, -4, -197.9, -7.9);
        Core.Wire(W, L, "P2_Wire_Charger_Power", "Charger board", "Main controller", "Regulated power", "18 AWG", 0.7, Core.Red, OF, -17.1, -230.8, -5.8, -20.4, -230.8, -5.8, -20.4, -230.8, 5.8, -17.1, -230.8, 5.8);
        Core.Wire(W, L, "P2_Wire_ChargeCoil", "Charger board", "Wireless charging coil", "Charging current", "20 AWG", 0.6, Core.Orange, OF, 0, -206, -9.1, 0, -206, -34.9);
        Core.Wire(W, L, "P2_Wire_Radio", "Charger board", "Radio and motion board", "Data and power (4-core)", "30 AWG", 0.4, Core.Blue, OF, 9.4, -197.9, -7.5, 9.4, -194, -5.2, 9.4, -140.1, -5.2);
        Core.Wire(W, L, "P2_Wire_Speaker", "Charger board", "Speaker", "Audio (2-core)", "30 AWG", 0.4, Core.Violet, OF, -9, -197.9, -7.5, -9, -178, -5, 0, -170, -5, 0, -166.1, -5);

        // Covers are their own link, so the Service pose can take them off.
        Action<double> shell = delegate(double s)
        {
            Core.Turned("Tapered half shell", 180, s * Ri(-9), -9, s * (Ri(-9) + 2), -9, s * (Ri(-242) + 2), -242, s * Ri(-242), -242);
            Kit.Revolve("Hatch opening", Pl.Right, 46, true, delegate { Kit.Poly(30, -231.5, 50, -231.5, 50, -110.5, 30, -110.5); Kit.Axis(0, -240, 0, -105); });
            Kit.Cut("Cooling slots", Pl.Right, s > 0 ? 26 : -52, s > 0 ? 52 : -26, delegate { for (int k = 0; k < 6; k++) Kit.Rect(-11, -84 - 9 * k, 11, -80 - 9 * k); });
        };
        Core.Put(C, Core.Def(F, "P2_Forearm_Shell_ThumbSide", Core.Abs, Core.White, "Outer cover, thumb side, with cooling slots.", delegate { shell(1); }), 0, OF, 0);
        Core.Put(C, Core.Def(F, "P2_Forearm_Shell_FarSide", Core.Abs, Core.White, "Outer cover, little-finger side, with charging port.", delegate { shell(-1); Kit.Cut("USB port opening", Pl.Right, -52, -30, delegate { Kit.Rect(-5.2, -227.2, 5.2, -222.8); }); }), 0, OF, 0);
        Core.Put(C, Core.Def(F, "P2_Service_Hatch", Core.Abs, Core.Teal, "Pulls off by hand: swap the battery in seconds.", delegate
        {
            Kit.Revolve("Curved panel", Pl.Right, 45, false, delegate { Kit.Poly(Ri(-231), -231, Ri(-231) + 2, -231, Ri(-111) + 2, -111, Ri(-111), -111); Kit.Axis(0, -240, 0, -105); });
            Kit.Cut("Display and button holes", Pl.Front, 20, 60, delegate { Kit.Rect(-9.1, -171.1, 9.1, -158.9); for (int k = -1; k < 2; k++) Kit.Circ(8 * k, -183, 3.1); });
            Kit.Cut("Finger pull", Pl.Front, 36.6, 60, delegate { Kit.Rect(-7, -120, 7, -115); });
        }), 0, OF, 0);
        Core.Put(C, Core.Def(F, "P2_Status_Display", Core.Ep, Core.Dark, "Small screen: battery, grip mode, faults.", delegate { Core.Box("Screen", -9, 9, -171, -159, 34, 41.5); Kit.Cut("Viewing area", Pl.Front, 41.1, 43, delegate { Kit.Rect(-7.8, -169.8, 7.8, -160.2); }); }), 0, OF, 0);
        Part btn = Core.Def(F, "P2_Mode_Button", Core.Sil, Core.Orange, "Power, grip mode and lock buttons.", delegate { Kit.Boss("Button", Pl.Front, 36, 42.5, delegate { Kit.Circ(0, -183, 3); }); });
        for (int k = -1; k < 2; k++) Core.Put(C, btn, 8 * k, OF, 0);
        Core.Wire(W, C, "P2_Wire_Buttons", "Display board", "Buttons", "Button lines (4-core)", "30 AWG", 0.4, Core.Violet, OF, 0, -171.2, 37, 0, -179.9, 37.2);
        Part hm = Core.Def(F, "P2_Hatch_Magnet", Core.St, Core.Steel, "Holds the hatch shut without tools.", delegate { Kit.Boss("Magnet", Pl.Front, 35.9, 37.9, delegate { Kit.Circ(0, -226, 3); }); });
        Core.Put(C, hm, 8, OF, 0); Core.Put(C, hm, -8, OF, 0);
        Part post = Core.Def(F, "P2_Hatch_Post", Core.St, Core.Steel, "Steel post the hatch magnets grab.", delegate { Core.Box("Post", -3, 3, -236, -221, 31, 35.9); });
        Core.Put(L, post, 8, OF, 0); Core.Put(L, post, -8, OF, 0);
        Core.Put(C, Core.Def(F, "P2_Wireless_ChargeCoil", Core.Cu, Core.Orange, "Charge by resting the arm on a pad.", delegate { Kit.Boss("Coil", Pl.Front, -36.5, -35, delegate { Kit.Circ(0, -216, 13); Kit.Circ(0, -216, 7); }); }), 0, OF, 0);
        Core.Put(C, Core.Def(F, "P2_USB_Port", Core.St, Core.Steel, "Wired charging and settings.", delegate { Core.Box("Port", -42.6, -33, -227, -223, -5, 5); Kit.Cut("Plug opening", Pl.Right, -44, -36, delegate { Kit.Rect(-4.3, -226.3, 4.3, -223.7); }); Kit.Boss("Contact tongue", Pl.Right, -41, -35.9, delegate { Kit.Rect(-3.2, -225.35, 3.2, -224.65); }); }), 0, OF, 0);
        foreach (double[] b in new double[][] { A(-20, -11), A(-241, -233) })
        {
            double lo = b[0], hi = b[1];
            Core.Put(C, Core.Def(F, lo > -100 ? "P2_Bumper_Wrist" : "P2_Bumper_Elbow", Core.Rub, Core.Dark, "Rubber ring that takes the knocks.", delegate { Core.Turned("Ring", 360, Ri(hi) + 2, hi, Ri(hi) + 3, hi, Ri(hi) + 4, hi - 1, Ri(lo) + 4, lo + 1, Ri(lo) + 3, lo, Ri(lo) + 2, lo); }), 0, OF, 0);
        }
        Core.Locked[C] = L;
    }

    // ================= ELBOW =================
    static void Elbow()
    {
        const string F = "06_Elbow", U = "Humerus", L = "Forearm", W = "08_Wiring"; const double ey = -280; double EY = ey + OF;
        Core.Put(L, Core.Def(F, "P2_Elbow_ForearmYoke", Core.Al7, Core.Frame, "Fork bolted under the forearm; one ear is drilled for the trunk cable.", delegate
        {
            Core.Disc("Plate", -252, -242, 30); Core.Ear("Ear, thumb side", 18, 24, ey, 14, -250); Core.Ear("Ear, far side", -24, -18, ey, 14, -250);
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, ey, 5); }); Kit.Cut("Cable drilling", Pl.Top, ey, -241, delegate { Kit.Circ(21, 0, 2.2); });
        }), 0, OF, 0);
        Core.Put(U, Core.Def(F, "P2_Elbow_Clevis", Core.Al7, Core.Frame, "Upper fork; both ears reach back to hold a motor, and the cross bar carries the cable.", delegate
        {
            Core.Box("Cross bar", -32, 32, -318, -308, -16, 16);
            foreach (double x in A(26, -32)) Kit.Boss("Motor ear at " + x, Pl.Right, x, x + 6, delegate { Kit.Line(14, -309, 14, ey); Kit.Arc(14, ey, 0, ey + 14, -14, ey); Kit.Poly2(-14, ey, -19, -266.5, -45, -266.5, -45, -293.5, -14, -309, 14, -309); });
            Core.Soften("Rounded ears", 1, delegate(double[] p, double[] q) { return Core.Is(p[0], q[0]) && Core.Is(Math.Abs(p[0]), 32) && p[1] > -307 && q[1] > -307; });
            Kit.Thru("Bearing seats", Pl.Right, delegate { Kit.Circ(0, ey, 11); }); Kit.Thru("Motor clamp holes", Pl.Right, delegate { Kit.Circ(-31.5, ey, 10.05); });
            Kit.Cut("Cable up from the hub", Pl.Top, -319, -311.3, delegate { Kit.Circ(0, 0, 2.4); }); Kit.Cut("Cable across", Pl.Right, -1.6, 33, delegate { Kit.Circ(0, -313, 2.4); }); Kit.Cut("Room for the cable to turn", Pl.Front, -2.4, 2.4, delegate { Kit.Rect(-2.4, -318.5, 6, -310.6); });
            Kit.Cut("Tap for the elbow driver", Pl.Front, -17, 0, delegate { Kit.Circ(6, -313, 0.9); });
        }), 0, OF, 0);
        Part bi, bo;
        Core.Bearing(F, "P2_Elbow_Bearing", false, 5, 11, 8, 3, 8, L, U, new double[][] { P(29, EY, 0), P(-29, EY, 0) }, out bi, out bo);
        Core.Joint("Elbow", U, bo, L, bi, 29, EY, 0, false, 85);
        Core.Put(L, Core.Def(F, "P2_Elbow_HollowAxle", Core.St, Core.Steel, "10 mm main axle; the trunk cable enters its end so it only twists when the elbow bends.", delegate
        { Core.DiscX("Axle", -40, 40, 5); Kit.Cut("Cable bore", Pl.Right, 18.8, 41, delegate { Kit.Circ(0, 0, 2.4); }); Kit.Cut("Cable exit window", Pl.Front, -2.4, 2.4, delegate { Kit.Rect(18.8, 0, 26, 6); }); }), 0, EY, 0);
        Part g = Core.Involute(F, "P2_Elbow_Gear_51T", Core.St, "Hardened main elbow gear: 4.25 to 1, chosen so the elbow can lift a useful load.", 51, 1, 0, 4, 5, false, 6, 15, 5);
        Part p1 = Core.Involute(F, "P2_Elbow_Pinion_12T", Core.St, "Shared by both elbow motors.", 12, 1, 0, 4, 2, true);
        Part m = Core.GearMotor(F, "P2_Elbow_Motor", "20 x 46 mm metal gearmotor (391:1, 12 V class); two of them double the lifting torque.", 10, 46, 6, 2, -0.1);
        Core.Put(L, g, 0, EY, 0); Core.Put(U, m, 0, EY, -31.5, Core.YtoNegX); Core.Put(U, m, 0, EY, -31.5, Core.YtoX); Core.Put("ElbowPinion", p1, 0, EY, -31.5, Core.YtoNegX);
        Core.Joint("Elbow pinion", U, m, "ElbowPinion", p1, 0, EY, -31.5, true, 0);
        Core.Mesh("Elbow", L, g, P(0, EY, 0), false, 51, "ElbowPinion", p1, P(0, EY, -31.5), true, 12);
        Part spc = Core.Def(F, "P2_Elbow_Spacer", Core.Al, Core.Steel, "Centres the gear.", delegate { Core.DiscX("Tube", -7, 7, 8, 5); });
        Part th = Core.Def(F, "P2_Elbow_ThrustWasher", Core.Ptfe, Core.White, "Low-friction washer between forks.", delegate { Core.DiscX("Washer", -1, 1, 6.8, 5); });
        Part cl = Core.Def(F, "P2_Elbow_AxleClip", Core.St, Core.Dark, "Snap ring that keeps the axle in place.", delegate { Core.DiscX("Clip", -0.75, 0.75, 6.8, 5); Kit.Thru("Gap", Pl.Right, delegate { Kit.Rect(-1.2, -8, 1.2, 0); }); });
        foreach (int s in new int[] { 1, -1 }) { Core.Put(L, spc, 11 * s, EY, 0); Core.Put(L, th, 25 * s, EY, 0); Core.Put(L, cl, 32.75 * s, EY, 0); }
        Core.Put(L, Core.Def(F, "P2_Elbow_LiftSpring", Core.St, Core.Steel, "Spiral spring that carries some of the forearm's weight.", delegate { Core.Spiral("Spring strip", -16, -6, 8.6, 13, 3, 0.8); }), 0, EY, 0);
        Core.Put(L, Core.Def(F, "P2_Elbow_BrakeDisc", Core.SS, Core.Steel, "Brake disc on the axle.", delegate
        { Core.DiscX("Disc", -38, -35, 15, 5); Kit.Thru("Cooling holes", Pl.Right, delegate { for (int k = 0; k < 8; k++) Kit.Circ(10 * Math.Cos(k * Math.PI / 4), 10 * Math.Sin(k * Math.PI / 4), 1.6); }); }), 0, EY, 0);
        Core.Put(U, Core.Def(F, "P2_Elbow_BrakeCaliper", Core.Al7, Core.Red, "Clamps on power loss, so a heavy bag never drops.", delegate { Core.Box("Block", -41, -32, -19, -9, -7, 7); Kit.Thru("Disc slot", Pl.Front, delegate { Kit.Rect(-38.4, -15.6, -34.6, -8); }); }), 0, EY, 0);
        Core.Put(U, Core.Def(F, "P2_Elbow_BrakeCoil", Core.Cu, Core.Orange, "Electromagnet that releases the brake.", delegate { Kit.Boss("Coil", Pl.Right, -48, -41, delegate { Kit.Circ(0, -14, 4.8); }); Kit.Cut("Winding grooves", Pl.Right, -46.5, -42.5, delegate { Kit.Circ(0, -14, 6); Kit.Circ(0, -14, 4.3); }); }), 0, EY, 0);
        Core.Put(U, Core.Def(F, "P2_Elbow_AngleSensor", Core.Ep, Core.Orange, "Reads the exact elbow angle.", delegate { Core.DiscX("Ring", 33.6, 38, 12, 5.05); }), 0, EY, 0);
        Part st = Core.Def(F, "P2_Elbow_BumpStop", Core.Rub, Core.Dark, "Rubber stop.", delegate { Core.Box("Block", -4.5, 4.5, -308, -304, 6, 16); Core.SoftBox(1); });
        Core.Put(U, st, 13, OF, 0); Core.Put(U, st, -13, OF, 0);
        Core.Put(U, Core.Def(F, "P2_Elbow_Driver", Core.Ep, Core.Green, "Drives both elbow motors and the brake, right beside them.", delegate
        {
            Core.Board(Pl.Front, -20, -318, 20, -301, -17.6, -16, -1, Core.C(-5, -315, 5, -306, 1.6), Core.C(17, -313, 20, -309, 2), Core.C(-20, -313, -17, -309, 2), Core.C(17, -318, 20, -314.4, 2), Core.C(-20, -318, -17, -314.4, 2), Core.C(8, -308, 13, -303, 1.6), Core.C(-13, -308, -8, -303, 1.6), Core.C(9, -315, 14, -311, 3), Core.C(-14, -315, -9, -311, 3));
        }), 0, OF, 0);
        Core.Wire(W, U, "P2_Wire_Humerus_Trunk", "Upper-arm hub", "Elbow axle", "Battery +/- and data (trunk)", "16 AWG", 1.8, Core.Black, OF, 0, -349, 0, 0, -313, 0, 44, -313, 0, 44, -280, 0, 30.4, -280, 0);
        Core.Wire(W, U, "P2_Wire_Elbow_Driver", "Trunk at the cross bar", "Elbow driver", "Battery +/- and data", "18 AWG", 0.6, Core.Red, OF, 6, -313, -1.9, 6, -313, -15.9);
        foreach (int s in new int[] { 1, -1 })
            Core.Wire(W, U, "P2_Wire_Elbow_Motor_" + (s > 0 ? "A" : "B"), "Elbow driver", "Elbow motor " + (s > 0 ? "A" : "B"), "Motor power (2-core)", "18 AWG", 0.6, Core.Orange, OF, 20.1 * s, -311, -16.9, 35 * s, -311, -16.9, 35 * s, -292, -31.5, 52.9 * s, -292, -31.5, 52.9 * s, -285.4, -31.5);
        Core.Wire(W, U, "P2_Wire_Elbow_Brake", "Elbow driver", "Brake coil", "Brake power (2-core)", "22 AWG", 0.5, Core.Orange, OF, -20.1, -316, -16.8, -44, -316, -16.8, -44, -316, 0, -44, -298.9, 0);
        Core.Wire(W, U, "P2_Wire_Elbow_AngleSensor", "Elbow driver", "Elbow angle sensor", "Data and power (4-core)", "28 AWG", 0.5, Core.Yellow, OF, 20.1, -316, -16.8, 36, -316, -16.8, 36, -316, -6, 36, -290.6, -6);
    }

    // ================= UPPER ARM AND SOCKET =================
    static double So(double y) { return 49 + 13 * (-458 - y) / 138.0; }
    static double Lo(double y) { return 45 + 13 * (-464 - y) / 132.0; }
    static double[] R4(double r, double y, int side)   // a point at radius r on side 0:+X 1:+Z 2:-X 3:-Z
    { return side == 0 ? P(r, y, 0) : side == 1 ? P(0, y, r) : side == 2 ? P(-r, y, 0) : P(0, y, -r); }

    static void UpperArm()
    {
        const string F = "07_UpperArm_Socket", B = "UpperArm", U = "Humerus", W = "08_Wiring"; const double S = 22;
        Core.Put(B, Core.Def(F, "P2_Humeral_Housing", Core.Mg, Core.Frame, "Holds the upper-arm rotation bearing.", delegate
        { Core.Disc("Plate", -338, -327, 36); Kit.Cut("Bearing seat", Pl.Top, -336.5, -326, delegate { Kit.Circ(0, 0, 20); }); Kit.Cut("Retaining lip", Pl.Top, -339, -336.5, delegate { Kit.Circ(0, 0, 17.5); }); Rods(-339, -330, 3.05, S); Rods(-330, -326, 3.2, S); }), 0, OF, 0);
        Core.Put(U, Core.Def(F, "P2_Humeral_Rotor", Core.Al7, Core.Frame, "Turntable under the elbow with a hollow hub for the trunk cable.", delegate
        {
            Core.Turned("Disc and hub", 360, 0, -348, 12, -348, 12, -329.5, 14, -329.5, 14, -324, 32, -324, 32, -318, 0, -318); Kit.Thru("Cable bore", Pl.Top, delegate { Kit.Circ(0, 0, 2.6); });
            Kit.Cut("Lightening pockets", Pl.Top, -325, -320, delegate { for (int k = 0; k < 6; k++) Kit.Circ(23 * Math.Cos(k * Math.PI / 3), 23 * Math.Sin(k * Math.PI / 3), 6); });
        }), 0, OF, 0);
        Part hi, ho;
        Core.Bearing(F, "P2_Humeral_Bearing", true, 12, 20, 15.5, 3.5, 14, U, B, new double[][] { P(0, -333 + OF, 0) }, out hi, out ho);
        Core.Joint("Upper arm rotation", B, ho, U, hi, 0, -333 + OF, 0, true, 0);
        Part g = Core.Involute(F, "P2_Humeral_Gear_40T", Core.Al7, "Turns the whole forearm.", 40, 1, 0, 3, 12, true, 8, 15.4, 2);
        Part p = Core.Involute(F, "P2_Humeral_Pinion_12T", Core.St, "Driven by the rotation motor.", 12, 1, 15, 3, 1.5, true);
        Part m = Core.GearMotor(F, "P2_Humeral_Motor", "16 mm planetary gearmotor for upper-arm rotation, 45 mm long.", 8, 45, 7, 1.5, 3);
        Core.Put(U, g, 0, -343 + OF, 0); Core.Put(B, m, 0, -343 + OF, -26); Core.Put("HumeralPinion", p, 0, -343 + OF, -26);
        Core.Joint("Humeral pinion", B, m, "HumeralPinion", p, 0, -343 + OF, -26, true, 0);
        Core.Mesh("Upper arm rotation", U, g, P(0, -343 + OF, 0), true, 40, "HumeralPinion", p, P(0, -343 + OF, -26), true, 12);
        Core.Put(U, Core.Def(F, "P2_Humeral_RetainingRing", Core.St, Core.Dark, "Keeps the gear on the hub.", delegate { Core.Disc("Ring", -347.4, -346.1, 14.5, 12); }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P2_UpperArm_MidPlate", Core.Mg, Core.Frame, "Shelf for the motor, pump and power board.", delegate
        {
            Core.Disc("Plate", -380, -376, 36); Rods(-381, -375, 3.05, S);
            Kit.Thru("Motor clamp hole", Pl.Top, delegate { Kit.Circ(0, -26, 8.1); });
            Kit.Thru("Cable holes", Pl.Top, delegate { foreach (double z in A(-12, -8, 4, 8, 12)) Kit.Circ(-31.5, z, 1.1); Kit.Circ(-34, 0, 1); });
            Kit.Thru("Air hose hole", Pl.Top, delegate { Kit.Circ(8, 31.5, 1.7); }); Kit.Thru("Lightening hole", Pl.Top, delegate { Kit.Circ(24, 0, 6); });
        }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P2_UpperArm_SocketPlate", Core.Al7, Core.Frame, "Strong plate joining the frame to the socket.", delegate
        {
            Core.Disc("Plate", -458, -450, 36); Rods(-455, -449, 3.05, S); Rods(-459, -455, 3.2, S); FloorHoles();
            Kit.Thru("Muscle sensor cable holes", Pl.Top, delegate { Kit.Circ(33.5, 0, 1); Kit.Circ(-33.5, 0, 1); Kit.Circ(0, 33.5, 1); Kit.Circ(0, -33.5, 1); }); Kit.Thru("Air hose hole", Pl.Top, delegate { Kit.Circ(8, 31.5, 1.7); });
        }), 0, OF, 0);
        PutSpars(B, Spar(F, "P2_UpperArm_Spar", -455, -330), S, -455, -330);

        // Four in series: neighbours face opposite ways.
        cellSpots = delegate(Part c) { foreach (double x in A(-9.5, 9.5)) foreach (double z in A(-9.5, 9.5)) Core.Put(B, c, x, -416.8 + OF, z, x * z > 0 ? Core.I : Core.FlipZ); };
        Part hold = Core.Def(F, "P2_Battery_Holder", Core.Abs, Core.Dark, "Spaces the four main cells.", delegate
        { Kit.Boss("Block", Pl.Top, -2, 2, delegate { Kit.Rect(-19.5, -19.5, 19.5, 19.5); }); Kit.Thru("Cell holes", Pl.Top, delegate { foreach (double x in A(-9.5, 9.5)) foreach (double z in A(-9.5, 9.5)) Kit.Circ(x, z, 9.35); }); Kit.Thru("Balance wire hole", Pl.Top, delegate { Kit.Circ(0, 0, 2); }); Kit.Thru("Motor clearance", Pl.Top, delegate { Kit.Circ(0, -26, 8.3); }); });
        Core.Put(B, hold, 0, -392 + OF, 0); Core.Put(B, hold, 0, -446 + OF, 0);
        Part bar = Core.Def(F, "P2_Battery_BusBar", "Nickel", Core.Steel, "Nickel strip joining two cells.", delegate { Kit.Boss("Strip", Pl.Top, 0, 0.3, delegate { Kit.Rect(-12.5, -3, 12.5, 3); }); });
        Core.Put(B, bar, 0, -384.2 + OF, 9.5); Core.Put(B, bar, 0, -384.2 + OF, -9.5); Core.Put(B, bar, -9.5, -449.7 + OF, 0, Core.TurnY(90));
        Part tab = Core.Def(F, "P2_Battery_EndTab", "Nickel", Core.Steel, "Output tab at the end of the series string.", delegate { Kit.Boss("Strip", Pl.Top, 0, 0.3, delegate { Kit.Rect(-3, -3, 11, 3); }); });
        Core.Put(B, tab, 9.5, -449.7 + OF, 9.5); Core.Put(B, tab, 9.5, -449.7 + OF, -9.5);
        Core.Put(B, Core.Def(F, "P2_Battery_Insulator", Core.Ptfe, Core.White, "Keeps the cell ends from shorting on the metal plate.", delegate { Kit.Boss("Sheet", Pl.Top, -450, -449.7, delegate { Kit.Rect(-21, -20, 21, 20); }); Kit.Thru("Corner notches", Pl.Top, delegate { foreach (double x in A(-22, 22)) foreach (double z in A(-22, 22)) Kit.Circ(x, z, 3.6); }); }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P2_Battery_Manager", Core.Ep, Core.Green, "Protects and balances the main cells.", delegate
        { Core.Board(Pl.Right, -14, -440, 14, -400, 21.5, 23.1, 1, Core.C(-7, -430, 7, -418, 1.6), Core.C(-12, -414, -7, -406, 1.2), Core.C(7, -414, 12, -406, 1.2), Core.C(-4, -412, 4, -405, 2.4)); }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P2_Power_And_Muscle_Board", Core.Ep, Core.Green, "Master power switch, muscle-signal amplifiers and pump control.", delegate
        {
            Core.Board(Pl.Right, -16, -376, 16, -350, -28, -26.4, 1, Core.C(-5, -373, 5, -362, 1.6), Core.C(-3, -360.5, 3, -355.5, 2.4), Core.C(8, -366, 13, -360, 1.6), Core.C(-13, -366, -8, -360, 1.6), Core.C(6, -358, 11, -353, 2.4), Core.C(-12, -357, -9, -354, 0.8), Core.C(-8, -357, -5, -354, 0.8));
        }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P2_Vacuum_Pump", Core.Mot, Core.Red, "Pulls a light vacuum so the socket never slips.", delegate
        {
            Core.Box("Pump head", -10, 10, -376, -364, 5, 25); Core.SoftBox(1.5); Kit.Boss("Motor", Pl.Top, -364, -354.2, delegate { Kit.Circ(0, 15, 7); });
            Kit.Boss("Hose nozzle", Pl.Front, 25, 27, delegate { Kit.Circ(8, -368, 1.4); }); Kit.Cut("Hollow inside the motor", Pl.Top, -363, -355.5, delegate { Kit.Circ(0, 15, 5.8); Kit.Circ(0, 15, 2); });
        }), 0, OF, 0);
        foreach (int s in new int[] { 1, -1 })
        {
            int q = s;
            Core.Put("UpperCovers", Core.Def(F, s > 0 ? "P2_UpperArm_Shell_ThumbSide" : "P2_UpperArm_Shell_FarSide", Core.Abs, Core.White, "Outer cover of the upper arm.", delegate
            { Core.Turned("Half shell", 180, q * 36.2, -458, q * 38.2, -458, q * 38.2, -327, q * 36.2, -327); Kit.Cut("Vents", Pl.Right, q > 0 ? 26 : -46, q > 0 ? 46 : -26, delegate { for (int k = 0; k < 4; k++) Kit.Rect(-12, -412 - 9 * k, 12, -408 - 9 * k); }); }), 0, OF, 0);
        }
        Core.Locked["UpperCovers"] = B;

        // Power wiring.
        Core.Wire(W, B, "P2_Wire_Main_Trunk", "Power board", "Upper-arm hub", "Battery +/- and data (trunk)", "16 AWG", 1.8, Core.Black, OF, -23.9, -358, 0, 0, -358, 0, 0, -349.2, 0);
        Core.Wire(W, B, "P2_Wire_Humeral_Motor", "Power board", "Upper-arm rotation motor", "Motor power (2-core)", "20 AWG", 0.6, Core.Orange, OF, 0, -395.2, -26, 0, -398.4, -26, -9, -398.4, -25, -18, -398.4, -18, -26, -398.4, -10, -31.5, -391, -8, -31.5, -370, -8, -28.1, -370, -8);
        Core.Wire(W, B, "P2_Wire_Vacuum_Pump", "Power board", "Vacuum pump", "Motor power (2-core)", "24 AWG", 0.5, Core.Orange, OF, -10.1, -370, 14, -20, -370, 14, -26.3, -368, 14);
        Core.Wire(W, B, "P2_Wire_Main_Cells_Positive", "Main cells +", "Battery manager", "Battery +", "16 AWG", 0.6, Core.Red, OF, 20.7, -448.8, -9.5, 22.3, -447, -9.5, 22.3, -440.1, -9.5);
        Core.Wire(W, B, "P2_Wire_Main_Cells_Negative", "Main cells -", "Battery manager", "Battery -", "16 AWG", 0.6, Core.Black, OF, 20.7, -448.8, 9.5, 22.3, -447, 9.5, 22.3, -440.1, 9.5);
        foreach (int s in new int[] { 1, -1 }) Core.Wire(W, B, "P2_Wire_Balance_" + (s > 0 ? "1" : "3"), "Joint between two cells", "Battery manager", "Cell balancing", "28 AWG", 0.35, Core.Green, OF, 12.6, -383.7, 9.5 * s, 22.3, -383.7, 9.5 * s, 22.3, -399.9, 9.5 * s);
        Core.Wire(W, B, "P2_Wire_Balance_2", "Joint between two cells", "Battery manager", "Cell balancing", "28 AWG", 0.3, Core.Green, OF, -6.3, -449.3, 0, 0, -449.3, 0, 0, -385, 0, 2, -383.8, -3, 22.3, -383.8, -4.2, 22.3, -399.9, -4.2);
        Core.Wire(W, B, "P2_Wire_Battery_To_Board", "Battery manager", "Power board", "Protected battery power", "16 AWG", 0.7, Core.Red, OF, 22.3, -399.9, 0, 22.3, -382.7, 0, -31.5, -382.7, 4, -31.5, -372, 4, -28.1, -372, 4);

        // Socket.
        foreach (double[] q in new double[][] { A(28, 0), A(-28, 0), A(0, 28), A(0, -28) }) Core.Put(B, m3L, q[0], -450 + OF, q[1]);
        Core.Put(B, Core.Def(F, "P2_Socket_Shell", "PA Type 6", Core.Teal, "Rigid cup with cable grooves. A real one is shaped from a scan of the wearer.", delegate
        {
            Core.Turned("Cup", 360, 0, -458, 49, -458, 62, -596, 58, -596, 45, -464, 0, -464); FloorHoles();
            Kit.Thru("Comfort windows", Pl.Front, delegate { Kit.Rect(20, -540, 32, -480); Kit.Rect(-32, -540, -20, -480); });
            Kit.Cut("Cable grooves", Pl.Top, -460.4, -457, delegate { Kit.Rect(32, -1.1, 51, 1.1); Kit.Rect(-51, -1.1, -32, 1.1); Kit.Rect(-1.1, 32, 1.1, 51); Kit.Rect(-1.1, -51, 1.1, -32); });
            Kit.Thru("Side sensor cable holes", Pl.Right, delegate { foreach (double y in A(-490, -525, -541)) Kit.Circ(0, y, 1.1); });
            Kit.Thru("Front and back sensor cable holes", Pl.Front, delegate { foreach (double y in A(-490, -525)) Kit.Circ(0, y, 1.1); });
            Kit.Cut("Air hose hole", Pl.Top, -465, -457, delegate { Kit.Circ(8, 31.5, 1.7); });
        }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P2_Socket_Liner", Core.Sil, Core.Soft, "Soft sleeve against the skin.", delegate
        {
            Core.Turned("Liner", 360, 0, -464, 45, -464, 58, -596, 55, -596, 42, -467, 0, -467);
            Kit.Thru("Sensor windows, sides", Pl.Right, delegate { Kit.Circ(0, -490, 7); Kit.Circ(0, -525, 7); Kit.Circ(0, -541, 7); }); Kit.Thru("Sensor windows, front and back", Pl.Front, delegate { Kit.Circ(0, -490, 7); Kit.Circ(0, -525, 7); });
            Kit.Cut("Air hose hole", Pl.Top, -468, -463, delegate { Kit.Circ(8, 31.5, 1.7); });
        }), 0, OF, 0);
        Part emg = Core.Def(F, "P2_EMG_Sensor", Core.SS, Core.Gold, "Muscle-signal electrode (ring and centre pair); seven of them recognise different grips.", delegate { Core.DiscX("Electrode", -1.4, 1.4, 6); Kit.Cut("Contact rings", Pl.Right, -1.5, -1, delegate { Kit.Circ(0, 0, 4.4); Kit.Circ(0, 0, 3.4); }); });
        Part refE = Core.Def(F, "P2_EMG_Reference", Core.SS, Core.Steel, "Reference electrode: muscle signals are measured against it.", delegate { Core.DiscX("Electrode", -1.4, 1.4, 6); });
        Part tac = Core.Def(F, "P2_Touch_Buzzer", Core.Br, Core.Orange, "Plays fingertip force back onto the skin, so you feel your grip.", delegate { Core.DiscX("Buzzer", -1.4, 1.4, 6); });
        Part race = Core.Def(F, "P2_Cable_Cover_Long", Core.Abs, Core.White, "Protects the sensor cable on the outside of the socket.", delegate { Raceway(-543); });
        Part raceS = Core.Def(F, "P2_Cable_Cover_Short", Core.Abs, Core.White, "Protects the front and back sensor cables.", delegate { Raceway(-527); });
        string[] sideName = { "Thumb_Side", "Front", "Far_Side", "Back" }; double[][] turn = { Core.I, Core.TurnY(90), Core.TurnY(180), Core.TurnY(-90) };
        double[][] from = { P(-28.1, -368, 8), P(-28.1, -366, 12), P(-28.1, -374, 0), P(-28.1, -366, -12) };
        double[][] under = { A(-31.5, 8), A(-31.5, 12), A(-34, 0), A(-31.5, -12) };
        for (int k = 0; k < 4; k++)
        {
            double end = k % 2 == 0 ? -541 : -525; List<double> w = new List<double>(); Action<double[]> add = delegate(double[] q) { w.AddRange(q); };
            add(from[k]); add(P(under[k][0], from[k][1], under[k][1]));
            if (k == 3) { add(P(-31.5, -403, -12)); add(P(-26, -403, -10)); add(P(-18, -403, -18)); add(P(-8, -403, -28.5)); add(R4(33.5, -403, k)); add(R4(33.5, -410, k)); }
            else { if (k != 2) { add(P(under[k][0], -381.2, under[k][1])); if (k == 1) add(P(-12, -381.2, 14)); add(R4(33.5, -381.2, k)); } else add(P(-34, -385, 0)); add(R4(33.5, -390, k)); } add(R4(33.5, -459, k)); add(R4(So(-459) + 0.9, -459, k)); add(R4(So(end) + 0.8, end, k)); add(R4(Lo(end) - 1.0, end, k));
            Core.Wire(W, B, "P2_Wire_Muscle_" + sideName[k], "Power board", k % 2 == 0 ? "Side sensors and touch buzzer" : "Front/back sensors", "Muscle signals (shielded)", "32 AWG", 0.45, Core.Blue, OF, w.ToArray());
            foreach (double y in k % 2 == 0 ? A(-490, -525) : A(-490))
            { double[] a = R4(So(y) + 0.25, y, k), b = R4(Lo(y) - 1.0, y, k); Core.Wire(W, B, "P2_Wire_Muscle_" + sideName[k] + (y > -500 ? "_Branch1" : "_Branch2"), "Sensor cable", "Muscle sensor", "Muscle signal", "32 AWG", 0.4, Core.Blue, OF, a[0], a[1], a[2], b[0], b[1], b[2]); }
            foreach (double y in A(-490, -525)) { double[] e = R4(Lo(y) - 2.5, y + OF, k); Core.Put(B, k == 3 && y == -490 ? refE : emg, e[0], e[1], e[2], turn[k]); }
            if (k % 2 == 0) { double[] e = R4(Lo(-541) - 2.5, -541 + OF, k); Core.Put(B, tac, e[0], e[1], e[2], turn[k]); }
            Core.Put(B, k % 2 == 0 ? race : raceS, 0, OF, 0, turn[k]);
        }
        Core.Wire(W, B, "P2_Hose_Vacuum", "Vacuum pump", "Inside of the socket", "Air", "2.8 mm hose", 1.2, Core.White, OF, 8, -368, 27.1, 8, -368, 31.5, 8, -466.8, 31.5);
        double[] t30 = Core.TurnY(30); double cc = Math.Cos(Math.PI / 6), ss = 0.5, rd = So(-530) + 0.1, rv = So(-526) + 0.1;
        Core.Put(B, Core.Def(F, "P2_Fit_Dial", Core.Abs, Core.Orange, "Twist to tighten the socket with one hand.", delegate { Core.DiscX("Base", 0, 2, 9); Kit.Boss("Knurled dial", Pl.Right, 2, 8, delegate { Kit.Poly(Core.Knurl(24, 8.8, 0.9)); }); }), rd * cc, -520 + OF, rd * ss, t30);
        Core.Put(B, Core.Def(F, "P2_Vacuum_Valve", Core.Br, Core.Red, "Press to let air in and take the arm off.", delegate { Core.DiscX("Body", -4, 0, 5); Core.DiscX("Button", -7, -4, 3.4); }), -rv * cc, -520 + OF, -rv * ss, t30);
        Core.Put(B, Core.Def(F, "P2_Socket_Strap", Core.Ny, Core.Dark, "Safety strap.", delegate { Core.Turned("Band", 360, So(-550), -550, So(-550) + 2, -550, So(-568) + 2, -568, So(-568), -568); }), 0, OF, 0);
        Core.Put(B, Core.Def(F, "P2_Strap_Buckle", Core.Al, Core.Steel, "Strap buckle.", delegate { double z = So(-568) + 2; Kit.Boss("Frame", Pl.Front, z, z + 3, delegate { Kit.Rect(-12, -569, 12, -549); Kit.Rect(-8, -565, 8, -553); }); Core.Soften("Rounded corners", 2, delegate(double[] a, double[] b) { return Core.Is(a[0], b[0]) && Core.Is(a[1], b[1]) && Core.Is(Math.Abs(a[0]), 12); }); }), 0, OF, 0);
    }
    static Action<Part> cellSpots;
    static void Raceway(double end)
    {
        Kit.Boss("Cover", Pl.Front, -3.2, 3.2, delegate { Kit.Poly(So(-458.2) + 0.05, -458.2, So(-458.2) + 2.8, -458.2, So(end) + 2.8, end, So(end) + 0.05, end); });
        Kit.Cut("Cable space", Pl.Front, -1.6, 1.6, delegate { Kit.Poly(So(-455) - 1, -455, So(-455) + 1.7, -455, So(end + 1) + 1.7, end + 1, So(end + 1) - 1, end + 1); });
    }
    static void FloorHoles() { Kit.Cut("Socket screw holes", Pl.Top, -465, -449, delegate { Kit.Circ(28, 0, 1.55); Kit.Circ(-28, 0, 1.55); Kit.Circ(0, 28, 1.55); Kit.Circ(0, -28, 1.55); }); }

    // ================= TOOLS =================
    static void Tools()
    {
        cellSpots(Core.Parts.Find(delegate(Part q) { return q.Name == "P2_Battery_Cell_18650"; }));
        const string F = "10_Tools";
        Part cb = Core.Parts.Find(delegate(Part q) { return q.Name == "P2_Contact_Board_Tool"; });
        Action<string> start = delegate(string t) { Core.Put(t, plug, 0, 0, 0); Core.Put(t, cb, 0, 0, 0); Core.Put(t, m3, 17, -3, -2, Core.FlipZ); Core.Put(t, m3, -17, -3, -2, Core.FlipZ); };
        Action seat = delegate { Kit.Cut("Plug screw holes", Pl.Top, -1, 7.5, delegate { Kit.Circ(17, -2, 1.55); Kit.Circ(-17, -2, 1.55); }); };
        start("Tool_CarryHook");
        Core.Put("Tool_CarryHook", Core.Def(F, "P2_Tool_Hook", Core.Al7, Core.Orange, "Carry hook for bags and buckets.", delegate
        {
            Core.Disc("Base", 0, 10, 23);
            Kit.Boss("Hook", Pl.Right, -5, 5, delegate { Kit.Line(-6, 9, -6, 60); Kit.Arc(-6, 60, 17, 83, 40, 60); Kit.Line(40, 60, 30, 60); Kit.Arc(30, 60, 17, 73, 4, 60); Kit.Line(4, 60, 4, 9); Kit.Line(4, 9, -6, 9); });
            Core.Soften("Rounded hook", 2, delegate(double[] p, double[] q) { return Core.Is(p[0], q[0]) && Core.Is(Math.Abs(p[0]), 5) && p[1] > 10.5 && q[1] > 10.5; }); seat();
        }), 0, 0, 0);
        start("Tool_HandlebarClamp");
        Core.Put("Tool_HandlebarClamp", Core.Def(F, "P2_Tool_Clamp_Body", Core.Al, Core.Orange, "Fixed half of the bike handlebar clamp (22 mm bar).", delegate
        {
            Core.Disc("Base", 0, 10, 23); Core.Box("Saddle", -24, 24, 9, 34, -12, 12); Kit.Cut("Bar groove", Pl.Front, -13, 13, delegate { Kit.Circ(0, 34.5, 11.2); });
            Kit.Cut("Bolt holes", Pl.Top, 18, 35, delegate { Kit.Circ(18, 0, 1.55); Kit.Circ(-18, 0, 1.55); }); seat();
            Core.Soften("Rounded corners", 3, delegate(double[] p, double[] q) { return Core.Is(p[0], q[0]) && Core.Is(p[2], q[2]) && Core.Is(Math.Abs(p[0]), 24); });
        }), 0, 0, 0);
        Core.Put("Tool_HandlebarClamp", Core.Def(F, "P2_Tool_Clamp_Cap", Core.Al, Core.Frame, "Removable half, two bolts.", delegate
        {
            Core.Box("Cap", -24, 24, 35, 50, -12, 12); Kit.Cut("Bar groove", Pl.Front, -13, 13, delegate { Kit.Circ(0, 34.5, 11.2); }); Kit.Thru("Bolt holes", Pl.Top, delegate { Kit.Circ(18, 0, 1.6); Kit.Circ(-18, 0, 1.6); });
            Kit.Cut("Bolt head recess", Pl.Top, 41, 51, delegate { Kit.Circ(18, 0, 3); Kit.Circ(-18, 0, 3); }); Core.Soften("Rounded top", 5, delegate(double[] p, double[] q) { return Core.Is(p[0], q[0]) && Core.Is(p[1], q[1]) && Core.Is(p[1], 50) && Core.Is(Math.Abs(p[0]), 24); });
        }), 0, 0, 0);
        Core.Put("Tool_HandlebarClamp", m3L, 18, 41, 0); Core.Put("Tool_HandlebarClamp", m3L, -18, 41, 0);
        start("Tool_CameraMount");
        Core.Put("Tool_CameraMount", Core.Def(F, "P2_Tool_Camera_Base", Core.Al, Core.Orange, "Post for the camera platform.", delegate { Core.Turned("Post", 360, 0, 0, 23, 0, 23, 6, 12, 10, 8, 16, 7, 40, 0, 40); seat(); }), 0, 0, 0);
        Core.Put("Tool_CameraMount", Core.Def(F, "P2_Tool_Camera_Plate", Core.Al, Core.Frame, "Camera platform.", delegate { Kit.Boss("Plate", Pl.Top, 40, 45, delegate { Kit.Rect(-20, -16, 20, 16); }); Core.Soften("Rounded corners", 4, delegate(double[] p, double[] q) { return Core.Is(p[0], q[0]) && Core.Is(p[2], q[2]); }); Kit.Thru("Stud hole", Pl.Top, delegate { Kit.Circ(0, 0, 3.2); }); }), 0, 0, 0);
        Core.Put("Tool_CameraMount", Core.Def(F, "P2_Tool_Camera_Stud", Core.SS, Core.Steel, "Standard 1/4 inch camera stud, real 20 per inch thread.", delegate { Core.Disc("Stud", 40, 51, 3.175); Core.Thread(45.5, 51.5, 3.175, 1.27, 0.7); }), 0, 0, 0);
        start("Tool_UtensilHolder");
        Core.Put("Tool_UtensilHolder", Core.Def(F, "P2_Tool_Utensil_Sleeve", Core.Abs, Core.Orange, "Takes cutlery, a brush or a pen.", delegate
        { Core.Turned("Sleeve", 360, 0, 0, 23, 0, 23, 6, 14, 12, 13, 50, 0, 50); Kit.Cut("Handle slot", Pl.Top, 14, 51, delegate { Kit.Rect(-8, -3.5, 8, 3.5); }); Kit.Cut("Thumbscrew hole", Pl.Front, 0, 20, delegate { Kit.Circ(0, 38, 2); }); seat(); }), 0, 0, 0);
        Core.Put("Tool_UtensilHolder", Core.Def(F, "P2_Tool_Thumbscrew", Core.Br, Core.Gold, "Finger-tight clamp screw.", delegate { Core.Disc("Shank", 3.6, 15, 2); Kit.Boss("Knurled knob", Pl.Top, 15, 21, delegate { Kit.Poly(Core.Knurl(20, 7, 0.7)); }); }), 0, 38, 0, Core.YtoZ);
    }

    // ================= POSES =================
    static Pose Grip(string n, string about, double f1, double f2, double f3, double opp, double t1, double t2)
    {
        Pose p = Core.AddPose(n, about);
        foreach (string f in new string[] { "Index", "Middle", "Ring", "Little" }) { p.Bend[f + " joint 1"] = f1; p.Bend[f + " joint 2"] = f2; p.Bend[f + " joint 3"] = f3; }
        p.Bend["Thumb opposition"] = opp; p.Bend["Thumb joint 1"] = t1; p.Bend["Thumb joint 2"] = t2; return p;
    }
    static void Index(Pose p, double a, double b, double c) { p.Bend["Index joint 1"] = a; p.Bend["Index joint 2"] = b; p.Bend["Index joint 3"] = c; }
    static void PosesList()
    {
        Grip("Grip_Relaxed", "Natural resting hand.", 20, 25, 15, 45, 35, 20).Bend["Elbow"] = 20;
        Grip("Grip_Power", "Wraps around a bottle or handle.", 60, 60, 40, 92, 30, 30).Bend["Elbow"] = 80;
        Pose pi = Grip("Grip_Pinch", "Thumb and index meet tip to tip, for small objects.", 15, 20, 10, 104, 0, 0); Index(pi, 59, 40.2, 0); pi.Bend["Elbow"] = 70;
        Pose ke = Grip("Grip_Key", "Thumb clamps against the side of the index finger, for keys and cards.", 60, 75, 45, 0, 88, 0); Index(ke, 0, 75, 45); ke.Bend["Elbow"] = 70;
        Pose po = Grip("Grip_Point", "One finger out for buttons and phones.", 68, 75, 45, 60, 40, 30); Index(po, 0, 0, 0); po.Bend["Elbow"] = 60;
        Pose ca = Grip("Grip_Carry", "Hooked fingers for bags, wrist bent back.", 30, 80, 50, 0, 40, 10); ca.Bend["Wrist bend"] = -20;
        Pose fl = Grip("Wrist_Reach", "Wrist and elbow bent, open hand.", 5, 10, 5, 30, 25, 5); fl.Bend["Wrist bend"] = 45; fl.Bend["Elbow"] = 85;
        Core.AddPose("Service_CoversOff", "Covers removed to show the wiring and everything inside.").Hide.AddRange(new string[] { "ForearmCovers", "UpperCovers", "HandCovers" });
    }
}
