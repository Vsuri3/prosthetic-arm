// The low-cost arm: one motor closes the whole hand through a balancing bar, fingers are one-piece prints
// with living hinges, wrist/elbow/thumb are set by hand, and every screw is the same size.
using System;
using System.Collections.Generic;

static class Lite
{
    static Part m3;
    static double c40 = Math.Cos(40 * Math.PI / 180), s40 = Math.Sin(40 * Math.PI / 180);
    static double[] ThumbRot = { c40, -s40, 0, s40, c40, 0, 0, 0, 1 };

    public const string Notes =
@"A concept design at student-engineer level. It has **not** been strength-tested, electrically designed, medically reviewed or made safe to wear.

## Why it is cheap and easy to fix

- **One motor** closes all four fingers. A balancing bar shares the pull, so fingers wrap around odd shapes without any computer control.
- **One finger design, used five times** (thumb included), so a single spare fits everywhere. Push out one pin to swap it.
- **One screw size** (M3 x 10) in the whole arm.
- **No tools to open it:** two rubber bands hold the forearm lid.
- **Mostly 3D-printed**, with an off-the-shelf pipe for the upper arm.
- Wrist, thumb and elbow are positioned with the other hand. The elbow locks every 30 degrees.

## Simplifications

The flexible fingers are drawn straight. In real use they curl by bending at the thin hinges, which SolidWorks cannot show with rigid parts. The thumb is set by hand and has no tendon. Motor, battery and electronics are envelope shapes; wiring and threads are not modelled.

";

    public static void Define()
    {
        m3 = Core.Screw("06_Hardware", "L_Screw_M3x10", 1.5, 2.75, 3, 10);
        Upper(); Forearm(); Hand();
        Core.AddPose("Elbow_30", "Elbow locked in its second hole.").Bend["Elbow"] = 30;
        Pose a = Core.AddPose("Elbow_60_ThumbAcross", "Ready to grip a cup."); a.Bend["Elbow"] = 60; a.Bend["Thumb swing"] = 80;
        Pose s = Core.AddPose("Service_LidOff", "Bands and lids off."); s.Hide.AddRange(new string[] { "Lids", "PalmLid" });
    }

    static void Hand()
    {
        const string F = "01_Hand", L = "Hand";
        double[] cx = { 27, 9, -9, -27 }, top = { 80, 84, 81, 74 };
        Core.Put(L, Core.Def(F, "L_Palm", Core.Abs, Core.White, "One-piece printed palm.", delegate
        {
            Kit.Boss("Palm outline", Pl.Front, -9, 9, delegate { Kit.Poly(-30, 0, 33, 0, 33, 50, 36, 56, 36, 80, 18, 80, 18, 84, 0, 84, 0, 81, -18, 81, -18, 74, -36, 74, -36, 10); });
            foreach (double y in new double[] { 4, 27 })
                Kit.Boss("Thumb hinge arm at " + y, Pl.Top, y, y + 5, delegate { Kit.Line(30, -8, 44, -8); Kit.Arc(44, -8, 52, 0, 44, 8); Kit.Line(44, 8, 30, 8); Kit.Line(30, 8, 30, -8); });
            Kit.Cut("Thumb bolt holes", Pl.Top, 3, 33, delegate { Kit.Circ(44, 0, 2.55); });
            for (int i = 0; i < 4; i++)
            {
                double x = cx[i], t = top[i];
                Kit.Cut("Finger socket " + (i + 1), Pl.Top, t - 12.2, t + 1, delegate { Kit.Rect(x - 5.1, -5.1, x + 5.1, 5.1); });
            }
            Kit.Thru("Finger pin holes", Pl.Front, delegate { for (int i = 0; i < 4; i++) Kit.Circ(cx[i] + 3, top[i] - 6, 1.3); });
            Kit.Cut("Lid recess", Pl.Front, -10, -7, delegate { Kit.Rect(-31.5, 5.5, 31.5, 61); });
            Kit.Cut("Mechanism bay", Pl.Front, -10, 5, delegate { Kit.Rect(-29, 8.5, 29, 59); });
            Kit.Cut("Finger cord holes", Pl.Top, 58, 75, delegate { foreach (double x in cx) Kit.Circ(x, 3, 0.8); });
            Kit.Cut("Main cord hole", Pl.Top, -1, 10, delegate { Kit.Circ(0, 3, 1.5); });
            Kit.Cut("Wrist screw holes", Pl.Top, -1, 8.4, delegate { Kit.Circ(17, 0, 1.55); Kit.Circ(-17, 0, 1.55); });
        }), 0, 0, 0);
        Core.Put("PalmLid", Core.Def(F, "L_Palm_Lid", Core.Abs, Core.Teal, "Friction-fit lid over the balancing bars.", delegate { Core.Box("Lid", -31.3, 31.3, 5.7, 60.8, -9, -7); }), 0, 0, 0);
        Core.Locked["PalmLid"] = L;

        Part finger = Core.Def(F, "L_Flex_Finger", Core.Ny, Core.Teal, "One-piece finger with two living hinges. Same part for every finger and the thumb.", delegate
        {
            Kit.Boss("Side profile with hinge notches", Pl.Right, -7.5, 7.5, delegate
            {
                Kit.Poly2(6, 72, 6, 50, -4, 46.5, -4, 45.5, 6, 42, 6, 26, -4, 22.5, -4, 21.5, 6, 18, 6, 0, -6, 0, -6, 72);
                Kit.Arc(-6, 72, 0, 78, 6, 72);
            });
            Core.Box("Plug", -5, 5, -12, 0, -5, 5);
            Kit.Thru("Pin hole", Pl.Front, delegate { Kit.Circ(3, -6, 1.3); });
            Kit.Cut("Tendon channel", Pl.Top, -13, 66, delegate { Kit.Circ(0, 3, 0.8); });
        });
        Part grip = Core.Def(F, "L_Finger_Grip", Core.Sil, Core.Soft, "Stick-on rubber grip.", delegate { Core.Box("Grip", -6, 6, -6, 6, 6, 7.5); });
        Part fpin = Core.Def(F, "L_Finger_Pin", Core.SS, Core.Steel, "Push out to change a finger.", delegate { Kit.Boss("Pin", Pl.Front, -9, 9, delegate { Kit.Circ(0, 0, 1.25); }); });
        Part cord = Core.Def(F, "L_Finger_Cord", "Nylon 6/10", Core.Red, "Fishing line from the bar to a finger.", delegate { Core.Disc("Cord", 49, 74, 0.5); });
        for (int i = 0; i < 4; i++)
        {
            Core.Put(L, finger, cx[i], top[i], 0); Core.Put(L, fpin, cx[i] + 3, top[i] - 6, 0); Core.Put(L, cord, cx[i], 0, 3);
            foreach (double y in new double[] { 9, 34, 61 }) Core.Put(L, grip, cx[i], top[i] + y, 0);
        }
        Core.Put(L, Core.Def(F, "L_Balance_Bar_Main", Core.Al, Core.Orange, "Splits the motor's pull evenly between two finger pairs.", delegate
        { Core.Box("Bar", -21, 21, 30, 35, 1, 5); Kit.Thru("Cord holes", Pl.Top, delegate { Kit.Circ(0, 3, 0.6); Kit.Circ(18, 3, 0.6); Kit.Circ(-18, 3, 0.6); }); }), 0, 0, 0);
        Part sub = Core.Def(F, "L_Balance_Bar_Pair", Core.Al, Core.Orange, "Shares the pull between two fingers.", delegate
        { Core.Box("Bar", -10.5, 10.5, 44, 49, 1, 5); Kit.Thru("Cord holes", Pl.Top, delegate { Kit.Circ(0, 3, 0.6); Kit.Circ(9, 3, 0.6); Kit.Circ(-9, 3, 0.6); }); });
        Part lk = Core.Def(F, "L_Balance_Cord", "Nylon 6/10", Core.Red, "Joins the bars.", delegate { Core.Disc("Cord", 30, 49, 0.5); });
        foreach (double x in new double[] { 18, -18 }) { Core.Put(L, sub, x, 0, 0); Core.Put(L, lk, x, 0, 3); }
        Core.Put(L, Core.Def(F, "L_Main_Cord_Hand", "Nylon 6/10", Core.Red, "Main cord inside the hand.", delegate { Core.Disc("Cord", -24, 35, 0.5); }), 0, 0, 3);
        Core.Put(L, Core.Def(F, "L_Palm_Grip", Core.Sil, Core.Soft, "Stick-on palm rubber.", delegate { Core.Box("Pad", -28, 26, 8, 62, 9, 10.5); }), 0, 0, 0);

        // Thumb: hand-set swing
        const double ax = 44, ay = 4, bx = 70, by = 34;
        Part bolt = Core.Def(F, "L_Thumb_Bolt", Core.SS, Core.Steel, "Hinge bolt; its tightness sets the thumb's friction.", delegate { Core.Disc("Shank", 0, 32, 2.5); Core.Disc("Head", -3.5, 0, 4.5); });
        Part tur = Core.Def(F, "L_Thumb_Base", Core.Abs, Core.White, "Swings by hand: side grip or across the palm.", delegate
        {
            double[] q = new double[8], lx = { -8.5, 8.5, 8.5, -8.5 }, ly = { -16, -16, 0, 0 };
            for (int k = 0; k < 4; k++) { q[2 * k] = bx - ax + lx[k] * c40 + ly[k] * s40; q[2 * k + 1] = by - ay - lx[k] * s40 + ly[k] * c40; }
            Core.Disc("Barrel", 5.2, 22.8, 8);
            Kit.Boss("Arm", Pl.Front, -8, 8, delegate { Kit.Poly(0, 5.5, 16, 5.5, q[2] + 0.3, q[3] + 0.3, q[0] + 0.3, q[1] + 0.3, 6, 22.5, 0, 22.5); });
            Kit.Boss("Finger holder", Pl.Front, -8, 8, delegate { Kit.Poly(q); });
            Kit.Cut("Finger socket", Pl.Front, -5.1, 5.1, delegate
            {
                double[] p = new double[8], hx = { -5.1, 5.1, 5.1, -5.1 }, hy = { -12.2, -12.2, 1, 1 };
                for (int k = 0; k < 4; k++) { p[2 * k] = bx - ax + hx[k] * c40 + hy[k] * s40; p[2 * k + 1] = by - ay - hx[k] * s40 + hy[k] * c40; }
                Kit.Poly(p);
            });
            Kit.Thru("Finger pin hole", Pl.Front, delegate { Kit.Circ(bx - ax + 3 * c40 - 6 * s40, by - ay - 3 * s40 - 6 * c40, 1.3); });
            Kit.Thru("Hinge bore", Pl.Top, delegate { Kit.Circ(0, 0, 2.5); });
        });
        Core.Put(L, bolt, ax, ay, 0);
        Core.Put(L, Core.Def(F, "L_Thumb_Nut", Core.SS, Core.Dark, "Locking nut.", delegate
        { double[] h = new double[12]; for (int k = 0; k < 6; k++) { h[2 * k] = 4.6 * Math.Cos(k * Math.PI / 3); h[2 * k + 1] = 4.6 * Math.Sin(k * Math.PI / 3); } Kit.Boss("Hex", Pl.Top, 28, 32, delegate { Kit.Poly(h); Kit.Circ(0, 0, 2.5); }); }), ax, ay, 0);
        Core.Put("Thumb", tur, ax, ay, 0);
        Core.Put("Thumb", finger, bx, by, 0, ThumbRot);
        Core.Put("Thumb", fpin, bx + 3 * c40 - 6 * s40, by - 3 * s40 - 6 * c40, 0, ThumbRot);
        foreach (double y in new double[] { 9, 34, 61 }) Core.Put("Thumb", grip, bx + y * s40, by + y * c40, 0, ThumbRot);
        Core.Joint("Thumb swing", L, bolt, "Thumb", tur, ax, ay, 0, true, 85);

        // Wrist spigot (belongs to the hand)
        Part spig = Core.Def("02_Wrist", "L_Wrist_Spigot", Core.Pom, Core.White, "Turns in the forearm by hand.", delegate
        {
            Core.Disc("Flange", 8, 13, 24); Core.Disc("Spigot", -11, 8, 10);
            Kit.Thru("Cord passage", Pl.Top, delegate { Kit.Circ(0, 0, 5); });
            Kit.Thru("Screw holes", Pl.Top, delegate { Kit.Circ(17, 0, 1.6); Kit.Circ(-17, 0, 1.6); });
            Kit.Cut("Sunk screw heads", Pl.Top, 7, 11, delegate { Kit.Circ(17, 0, 2.9); Kit.Circ(-17, 0, 2.9); });
        });
        Core.Put(L, spig, 0, -13, 0);
        Core.Put(L, m3, 17, -2, 0, Core.FlipZ); Core.Put(L, m3, -17, -2, 0, Core.FlipZ);
        Core.Put(L, Core.Def("02_Wrist", "L_Wrist_Clip", Core.St, Core.Dark, "Keeps the hand on; prise off to remove it.", delegate { Core.Disc("Clip", -22, -20.2, 12.5, 10); }), 0, 0, 0);
        Core.Joint("Wrist turn", "Forearm", cap, L, spig, 0, -13, 0, true, 0);
    }

    static Part cap;
    static void Forearm()
    {
        const string F = "03_Forearm", L = "Forearm";
        cap = Core.Def(F, "L_Forearm_TopCap", Core.Abs, Core.White, "Holds the wrist and the frame.", delegate
        {
            Core.Disc("Cap", -7, 7, 38.4); Core.Disc("Lip", -13, -7, 36, 33);
            Kit.Thru("Wrist bore", Pl.Top, delegate { Kit.Circ(0, 0, 10.05); });
            Kit.Cut("Friction screw hole", Pl.Right, 9, 40, delegate { Kit.Circ(0, 0, 2.55); });
        });
        Core.Put(L, cap, 0, -13, 0);
        Core.Put(L, Core.Def("02_Wrist", "L_Wrist_FrictionKnob", Core.Pom, Core.Orange, "Finger-tight knob: sets how stiffly the wrist turns.", delegate { Core.DiscX("Shank", 10.1, 38.4, 2.5); Kit.Boss("Knob", Pl.Right, 38.4, 46, delegate { Kit.Poly(Core.ToothPts(12, 0.95, 0)); }); }), 0, -13, 0);
        Core.Put(L, Core.Def(F, "L_Frame_Tray", Core.Al, Core.Frame, "Flat aluminium strip everything is fixed to.", delegate { Core.Box("Tray", -18, 18, -200, -26, -29, -26); Kit.Thru("Lightening holes", Pl.Front, delegate { Kit.Circ(0, -45, 8); Kit.Circ(0, -70, 8); }); }), 0, 0, 0);
        const double mx = -9;
        Core.Put(L, Core.Def(F, "L_Grip_Motor", Core.Mot, Core.Dark, "The only motor: a hobby servo-size gearmotor (envelope model).", delegate { Core.Box("Body", -12, 12, -20, 20, -26, -2.2); Kit.Boss("Shaft", Pl.Front, -2.2, 5.5, delegate { Kit.Circ(0, 0, 3); }); }), mx, -110, 0);
        Core.Put(L, Core.Def(F, "L_Motor_Strap", Core.Al, Core.Frame, "Bent strip over the motor.", delegate
        {
            Kit.Boss("Strap", Pl.Right, -12, -5, delegate { Kit.Poly(-26, -26, -24, -26, -24, -22, -0.2, -22, -0.2, 22, -24, 22, -24, 26, -26, 26, -26, 20, -2.2, 20, -2.2, -20, -26, -20); });
        }), mx + 16, -110, 0);
        Core.Put(L, Core.Def(F, "L_Grip_Spool", Core.Pom, Core.Gold, "Winds the main cord.", delegate { Core.Turned("Drum", 360, 3, -2.5, 10, -2.5, 10, -1.2, 8.5, -1.2, 8.5, 1.2, 10, 1.2, 10, 2.5, 3, 2.5); }), mx, -110, 3, Core.YtoZ);
        Core.Put(L, Core.Def(F, "L_Main_Cord_Forearm", "Nylon 6/10", Core.Red, "Main cord from the spool to the wrist.", delegate { Core.Disc("Cord", -110, -26, 0.49); }), 0, 0, 3);
        Core.Put(L, Core.Def(F, "L_Battery", Core.Abs, Core.Soft, "Phone-style power bank (envelope model).", delegate { Core.Box("Pack", -17, 17, -198, -137, -26, -6); }), 0, 0, 0);
        Core.Put(L, Core.Def(F, "L_Battery_Strap", "Rubber", Core.Dark, "Stretchy strap over the battery.", delegate { Kit.Boss("Strap", Pl.Top, -145, -140, delegate { Kit.Poly(-17, -26, -18, -26, -18, -5, 18, -5, 18, -26, 17, -26, 17, -6, -17, -6); }); }), 0, 0, 0);
        Core.Put(L, Core.Def(F, "L_Controller", Core.Ep, Core.Green, "Small hobby controller board: squeeze muscle to close, relax to open.", delegate { Core.Box("Board", -15, 15, -196, -150, -3, -1.4); Kit.Boss("Chips", Pl.Front, -1.4, 1, delegate { Kit.Rect(-6, -180, 6, -168); Kit.Rect(-10, -194, -2, -186); }); }), 0, 0, 0);
        Part so = Core.Def(F, "L_Standoff", Core.Ny, Core.White, "Lifts the board off the battery.", delegate { Kit.Boss("Post", Pl.Front, -6, -3, delegate { Kit.Circ(0, 0, 2); }); });
        foreach (double x in new double[] { -12, 12 }) foreach (double y in new double[] { -193, -153 }) Core.Put(L, so, x, y, 0);
        Part shellB = Core.Def(F, "L_Forearm_BackShell", Core.Abs, Core.White, "Back half of the cover.", delegate { Kit.Revolve("Half tube", Pl.Right, 180, false, delegate { Kit.Poly(-36.1, -212, -38.4, -212, -38.4, -20, -36.1, -20); Kit.Axis(0, -215, 0, -15); }); });
        Part shellF = Core.Def(F, "L_Forearm_Lid", Core.Abs, Core.Teal, "Front lid: slide off the bands and lift.", delegate
        {
            Kit.Revolve("Half tube", Pl.Right, 180, false, delegate { Kit.Poly(36.1, -212, 38.4, -212, 38.4, -20, 36.1, -20); Kit.Axis(0, -215, 0, -15); });
            Kit.Cut("Viewing slots", Pl.Front, 20, 50, delegate { for (int k = 0; k < 5; k++) Kit.Rect(-12, -100 - 10 * k, 12, -96 - 10 * k); });
        });
        Core.Put(L, shellB, 0, 0, 0); Core.Put("Lids", shellF, 0, 0, 0);
        Part band = Core.Def(F, "L_Rubber_Band", "Natural Rubber", Core.Orange, "Holds the lid on. No tools needed.", delegate { Core.Disc("Band", -3, 3, 40, 38.4); });
        Core.Put("Lids", band, 0, -45, 0); Core.Put("Lids", band, 0, -185, 0);
        Core.Locked["Lids"] = L;

        const string E = "04_Elbow";
        const double ey = -236;
        Part bottom = Core.Def(E, "L_Elbow_ForearmPiece", Core.Ny, Core.White, "Forearm end cap and elbow tongue, with a lock hole every 30 degrees.", delegate
        {
            Core.Disc("Cap", 24, 36, 36); Core.Ear("Tongue", -12, 12, 0, 16, 25);
            Kit.Thru("Bolt hole", Pl.Right, delegate { Kit.Circ(0, 0, 4); });
            Kit.Thru("Lock holes", Pl.Right, delegate { for (int k = 0; k < 4; k++) Kit.Circ(11 * Math.Sin(k * Math.PI / 6), -11 * Math.Cos(k * Math.PI / 6), 2.1); });
        });
        Core.Put(L, bottom, 0, ey, 0);
        Part eb = Core.Def(E, "L_Elbow_Bolt", Core.SS, Core.Steel, "Hardware-store M8 bolt as the elbow axle.", delegate { Core.DiscX("Shank", -26, 18.3, 4); Core.DiscX("Head", 18.3, 23.5, 7); });
        Core.Put("UpperArm", eb, 0, ey, 0);
        Core.Joint("Elbow", "UpperArm", eb, L, bottom, 0, ey, 0, false, 90);
    }

    static double So(double y) { return 49 + 13 * (-353 - y) / 130.0; }
    static double Lo(double y) { return 45.5 + 13 * (-358 - y) / 125.0; }

    static void Upper()
    {
        const string E = "04_Elbow", F = "05_UpperArm_Socket", U = "UpperArm";
        const double ey = -236;
        Core.Put(U, Core.Def(E, "L_Elbow_UpperPiece", Core.Ny, Core.White, "Elbow fork with a sleeve for the pipe.", delegate
        {
            Core.Disc("Base", -262, -254, 20); Core.Disc("Pipe sleeve", -285, -262, 20, 16);
            Core.Ear("Ear, thumb side", 12.3, 18.3, ey, 14, -258); Core.Ear("Ear, far side", -18.3, -12.3, ey, 14, -258);
            Kit.Thru("Bolt hole", Pl.Right, delegate { Kit.Circ(0, ey, 4); Kit.Circ(0, ey - 11, 2.1); });
        }), 0, 0, 0);
        Core.Put(U, Core.Def(E, "L_Elbow_LockPin", Core.SS, Core.Orange, "Pull, bend the elbow, push back in.", delegate { Core.DiscX("Pin", -20, 24, 2); Core.DiscX("Pull knob", 24, 31, 6); }), 0, ey - 11, 0);
        Core.Put(U, Core.Def(E, "L_Elbow_Wingnut", Core.SS, Core.Dark, "Tighten by hand.", delegate
        { Core.DiscX("Hub", -25, -18.3, 7, 4); Kit.Boss("Wings", Pl.Right, -23, -20, delegate { Kit.Rect(6, -3, 14, 3); Kit.Rect(-14, -3, -6, 3); }); }), 0, ey, 0);
        Core.Put(U, Core.Def(F, "L_Upper_Pipe", Core.Al, Core.Steel, "32 mm pipe: cut to fit the wearer's arm length.", delegate { Core.Disc("Pipe", -345, -262, 16, 13); }), 0, 0, 0);
        Core.Put(U, Core.Def(F, "L_Socket_Adapter", Core.Ny, Core.White, "Joins the pipe to the socket.", delegate { Core.Disc("Flange", -353, -345, 38); Core.Disc("Pipe sleeve", -345, -322, 20, 16); Holes(); }), 0, 0, 0);
        foreach (double[] q in new double[][] { new double[] { 28, 0 }, new double[] { -28, 0 }, new double[] { 0, 28 }, new double[] { 0, -28 } }) Core.Put(U, m3, q[0], -345, q[1]);
        Core.Put(U, Core.Def(F, "L_Socket_Cup", Core.Ny, Core.Teal, "Printed cup with open windows to save plastic and stay cool.", delegate
        {
            Core.Turned("Cup", 360, 0, -353, 49, -353, 62, -483, 58.5, -483, 45.5, -358, 0, -358); Holes();
            Kit.Thru("Side windows", Pl.Right, delegate { Kit.Rect(16, -420, 30, -375); Kit.Rect(-30, -420, -16, -375); });
            Kit.Thru("Front and back windows", Pl.Front, delegate { Kit.Rect(-10, -420, 10, -375); });
        }), 0, 0, 0);
        Core.Put(U, Core.Def(F, "L_Foam_Liner", "Rubber", Core.Soft, "Washable foam padding.", delegate
        { Core.Turned("Liner", 360, 0, -358, 45.5, -358, 58.5, -483, 55.5, -483, 42.5, -361, 0, -361); Kit.Thru("Sensor windows", Pl.Right, delegate { Kit.Circ(0, -398, 7); }); }), 0, 0, 0);
        Part emg = Core.Def(F, "L_EMG_Sensor", Core.SS, Core.Gold, "Two muscle sensors: one opens, one closes.", delegate { Core.DiscX("Electrode", -1.4, 1.4, 6); });
        Core.Put(U, emg, Lo(-398) - 2.5, -398, 0); Core.Put(U, emg, -Lo(-398) + 2.5, -398, 0);
        for (int k = 0; k < 2; k++)
        {
            double hi = k == 0 ? -430 : -458, lo = hi - 16;
            string n = k == 0 ? "Upper" : "Lower";
            Core.Put(U, Core.Def(F, "L_Strap_" + n, Core.Ny, Core.Dark, "Hook-and-loop strap.", delegate { Core.Turned("Band", 360, So(hi), hi, So(hi) + 2, hi, So(lo) + 2, lo, So(lo), lo); }), 0, 0, 0);
            Core.Put(U, Core.Def(F, "L_Buckle_" + n, Core.Abs, Core.Orange, "Plastic buckle.", delegate { double z = So(lo) + 2; Kit.Boss("Frame", Pl.Front, z, z + 3, delegate { Kit.Rect(-12, lo - 1, 12, hi + 1); Kit.Rect(-8, lo + 3, 8, hi - 3); }); }), 0, 0, 0);
        }
    }
    static void Holes() { Kit.Cut("Screw holes", Pl.Top, -359, -344, delegate { Kit.Circ(28, 0, 1.55); Kit.Circ(-28, 0, 1.55); Kit.Circ(0, 28, 1.55); Kit.Circ(0, -28, 1.55); }); }
}
