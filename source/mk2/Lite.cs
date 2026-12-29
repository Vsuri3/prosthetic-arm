// Lite arm Mk2: one motor, one finger design, one screw size, no tools to open. Now fully wired, and the hand closes.
using System;
using System.Collections.Generic;

static class Lite
{
    static Part m3, cap;
    static double c40 = Math.Cos(40 * Math.PI / 180), s40 = Math.Sin(40 * Math.PI / 180);
    static double[] ThumbRot = { c40, -s40, 0, s40, c40, 0, 0, 0, 1 };
    static double[] A(params double[] v) { return v; }
    const double Curl = 36;   // degrees each printed hinge bends when the hand is closed

    public const string Notes =
@"A concept design at student-engineer level. It has **not** been strength-tested, electrically tested, medically reviewed or made safe to wear.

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

";
    public static void Define()
    {
        m3 = Core.Screw("06_Hardware", "L2_Screw_M3x10", 1.5, 2.75, 3, 10);
        Upper(); Forearm(); Hand();
        Core.HiddenAtHome.Add("FingersClosed");
        Pose h = Core.AddPose("Hand_Closed", "Motor pulls the cord, bars drop, all four fingers curl."); Close(h); h.Bend["Elbow"] = 60; h.Bend["Thumb swing"] = 85;
        Core.AddPose("Elbow_30", "Elbow locked in its second hole.").Bend["Elbow"] = 30;
        Pose a = Core.AddPose("Elbow_90_Open", "Elbow at its last lock hole, hand open."); a.Bend["Elbow"] = 90; a.Bend["Thumb swing"] = 60;
        Core.AddPose("Service_LidOff", "Bands and lids off: motor, battery and wiring in view.").Hide.AddRange(new string[] { "Lids", "PalmLid" });
    }
    static void Close(Pose p) { p.Hide.Add("FingersOpen"); p.Show.Add("FingersClosed"); }

    // ---------- hand ----------
    // Point (toward palm z, along finger y) on segment n of a finger bent by a degrees at each hinge.
    static double[] Seg(int n, double z, double y, double a)
    {
        double r = a * Math.PI / 180; double[] p = { z, y };
        for (int k = n; k >= 1; k--) { double hy = k == 1 ? 22 : 46, hz = -5, dz = p[0] - hz, dy = p[1] - hy; p = A(hz + dz * Math.Cos(r) + dy * Math.Sin(r), hy + dy * Math.Cos(r) - dz * Math.Sin(r)); }
        return p;
    }
    static void Finger(double a)
    {
        Kit.Boss("Side profile with living hinges", Pl.Right, -7.5, 7.5, delegate
        {
            List<double> f = new List<double>(); Action<int, double, double> add = delegate(int n, double z, double y) { f.AddRange(Seg(n, z, y, a)); };
            double[] tip = Seg(2, 6, 72, a); add(2, 6, 72); add(2, 6, 50); add(2, -4, 46.5); add(1, -4, 45.5); add(1, 6, 42); add(1, 6, 26); add(1, -4, 22.5); add(0, -4, 21.5); add(0, 6, 18); add(0, 6, 0); add(0, -6, 0);
            if (a == 0) { add(2, -6, 72); }
            else { add(0, -6, 21); add(1, -6, 23); add(1, -6, 45); add(2, -6, 47); add(2, -6, 72); }
            Kit.Poly2(f.ToArray()); double[] b = Seg(2, -6, 72, a), m = Seg(2, 0, 78, a); Kit.Arc(b[0], b[1], m[0], m[1], tip[0], tip[1]);
        });
        Core.Box("Plug", -5, 5, -12, 0, -5, 5);
        Kit.Thru("Pin hole", Pl.Front, delegate { Kit.Circ(3, -6, 1.3); });
        Kit.Cut("Tendon channel", Pl.Top, -13, a == 0 ? 66 : 17, delegate { Kit.Circ(0, 3, 0.8); });
    }
    static void Bars(string link, string suffix, double drop, Part main, Part sub, Part lk)
    {
        const string F = "01_Hand";
        Core.Put(link, main, 0, -drop, 0);
        foreach (double x in A(18, -18)) { Core.Put(link, sub, x, -drop, 0); Core.Put(link, lk, x, -drop, 3); }
        Core.Put(link, Core.Def(F, "L2_Main_Cord_Hand_" + suffix, "Nylon 6/10", Core.Red, "Main cord inside the hand, hand " + suffix.ToLower() + ".", delegate { Core.Disc("Cord", -24, 35 - drop, 0.5); }), 0, 0, 3);
        Part cord = Core.Def(F, "L2_Finger_Cord_" + suffix, "Nylon 6/10", Core.Red, "Fishing line from the bar to a finger, hand " + suffix.ToLower() + ".", delegate { Core.Disc("Cord", 49 - drop, 74, 0.5); });
        foreach (double x in A(27, 9, -9, -27)) Core.Put(link, cord, x, 0, 3);
    }
    static void Hand()
    {
        const string F = "01_Hand", L = "Hand"; double[] cx = { 27, 9, -9, -27 }, top = { 80, 84, 81, 74 };
        Core.Put(L, Core.Def(F, "L2_Palm", Core.Abs, Core.White, "One-piece printed palm.", delegate
        {
            Kit.Boss("Palm outline", Pl.Front, -9, 9, delegate { Kit.Poly(-30, 0, 33, 0, 33, 50, 36, 56, 36, 80, 18, 80, 18, 84, 0, 84, 0, 81, -18, 81, -18, 74, -36, 74, -36, 10); });
            Core.Soften("Rounded outline", 2, delegate(double[] p, double[] q) { return Core.Is(p[2], 9) && Core.Is(q[2], 9) && Math.Abs(p[0]) > 29 && Math.Abs(q[0]) > 29; });
            foreach (double y in A(4, 27)) Kit.Boss("Thumb hinge arm at " + y, Pl.Top, y, y + 5, delegate { Kit.Line(30, -8, 44, -8); Kit.Arc(44, -8, 52, 0, 44, 8); Kit.Line(44, 8, 30, 8); Kit.Line(30, 8, 30, -8); });
            Kit.Cut("Thumb bolt holes", Pl.Top, 3, 33, delegate { Kit.Circ(44, 0, 2.55); });
            for (int i = 0; i < 4; i++) { double x = cx[i], t = top[i]; Kit.Cut("Finger socket " + (i + 1), Pl.Top, t - 12.2, t + 1, delegate { Kit.Rect(x - 5.1, -5.1, x + 5.1, 5.1); }); }
            Kit.Thru("Finger pin holes", Pl.Front, delegate { for (int i = 0; i < 4; i++) Kit.Circ(cx[i] + 3, top[i] - 6, 1.3); });
            Kit.Cut("Lid recess", Pl.Front, -10, -7, delegate { Kit.Rect(-31.5, 5.5, 31.5, 61); });
            Kit.Cut("Mechanism bay", Pl.Front, -10, 5, delegate { Kit.Rect(-29, 8.5, 29, 59); });
            Kit.Cut("Finger cord holes", Pl.Top, 58, 75, delegate { foreach (double x in cx) Kit.Circ(x, 3, 0.8); });
            Kit.Cut("Main cord hole", Pl.Top, -1, 10, delegate { Kit.Circ(0, 3, 1.5); });
            Kit.Cut("Wrist screw holes", Pl.Top, -1, 8.4, delegate { Kit.Circ(17, 0, 1.55); Kit.Circ(-17, 0, 1.55); });
        }), 0, 0, 0);
        Core.Put("PalmLid", Core.Def(F, "L2_Palm_Lid", Core.Abs, Core.Teal, "Friction-fit lid over the balancing bars, with a finger pull.", delegate { Core.Box("Lid", -31.3, 31.3, 5.7, 60.8, -9, -7); Core.SoftBox(1); Kit.Cut("Finger pull", Pl.Front, -10, -8, delegate { Kit.Rect(-8, 7, 8, 11); }); }), 0, 0, 0);
        Core.Locked["PalmLid"] = L;
        Part open = Core.Def(F, "L2_Flex_Finger", Core.Ny, Core.Teal, "One-piece finger with two living hinges. Same part for every finger and the thumb.", delegate { Finger(0); });
        Part closed = Core.Def(F, "L2_Flex_Finger_Curled", Core.Ny, Core.Teal, "The same printed finger, drawn bent at its hinges. Not an extra part to make.", delegate { Finger(Curl); });
        Part grip = Core.Def(F, "L2_Finger_Grip", Core.Sil, Core.Soft, "Stick-on rubber grip.", delegate { Core.Box("Grip", -6, 6, -6, 6, 6, 7.5); Core.SoftBox(2); Kit.Cut("Grip grooves", Pl.Front, 7, 8, delegate { for (int k = -1; k < 2; k++) Kit.Rect(-7, 3 * k - 0.4, 7, 3 * k + 0.4); }); });
        Part fpin = Core.Def(F, "L2_Finger_Pin", Core.SS, Core.Steel, "Push out to change a finger.", delegate { Kit.Boss("Pin", Pl.Front, -9, 9, delegate { Kit.Circ(0, 0, 1.25); }); });
        double[] gy = { 9, 34, 61 };
        for (int i = 0; i < 4; i++)
        {
            Core.Put(L, fpin, cx[i] + 3, top[i] - 6, 0);
            Core.Put("FingersOpen", open, cx[i], top[i], 0); Core.Put("FingersClosed", closed, cx[i], top[i], 0);
            for (int n = 0; n < 3; n++)
            {
                Core.Put("FingersOpen", grip, cx[i], top[i] + gy[n], 0);
                double r = n * Curl * Math.PI / 180; double[] q = Seg(n, 0, gy[n], Curl);
                Core.Put("FingersClosed", grip, cx[i], top[i] + q[1], q[0], A(1, 0, 0, 0, Math.Cos(r), Math.Sin(r), 0, -Math.Sin(r), Math.Cos(r)));
            }
        }
        Part bm = Core.Def(F, "L2_Balance_Bar_Main", Core.Al, Core.Orange, "Splits the motor's pull evenly between two finger pairs.", delegate
        { Core.Box("Bar", -21, 21, 30, 35, 1, 5); Kit.Thru("Cord holes", Pl.Top, delegate { Kit.Circ(0, 3, 0.6); Kit.Circ(18, 3, 0.6); Kit.Circ(-18, 3, 0.6); }); Core.SoftBox(1.5); });
        Part bs = Core.Def(F, "L2_Balance_Bar_Pair", Core.Al, Core.Orange, "Shares the pull between two fingers.", delegate
        { Core.Box("Bar", -10.5, 10.5, 44, 49, 1, 5); Kit.Thru("Cord holes", Pl.Top, delegate { Kit.Circ(0, 3, 0.6); Kit.Circ(9, 3, 0.6); Kit.Circ(-9, 3, 0.6); }); });
        Part lk = Core.Def(F, "L2_Balance_Cord", "Nylon 6/10", Core.Red, "Joins the bars.", delegate { Core.Disc("Cord", 30, 49, 0.5); });
        Bars("FingersOpen", "Open", 0, bm, bs, lk); Bars("FingersClosed", "Closed", 14, bm, bs, lk);
        Core.Locked["FingersOpen"] = L; Core.Locked["FingersClosed"] = L;
        Core.Put(L, Core.Def(F, "L2_Palm_Grip", Core.Sil, Core.Soft, "Stick-on palm rubber.", delegate { Core.Box("Pad", -28, 26, 8, 62, 9, 10.5); Core.SoftBox(4); Kit.Cut("Grip grooves", Pl.Front, 10, 11, delegate { for (int k = 0; k < 6; k++) Kit.Rect(-29, 14 + 8 * k, 27, 15 + 8 * k); }); }), 0, 0, 0);

        const double ax = 44, ay = 4, bx = 70, by = 34;
        Part bolt = Core.Def(F, "L2_Thumb_Bolt", Core.SS, Core.Steel, "Hinge bolt; its tightness sets the thumb's friction.", delegate { Core.Disc("Shank", 0, 32, 2.5); Core.Disc("Head", -3.5, 0, 4.5); });
        Part tur = Core.Def(F, "L2_Thumb_Base", Core.Abs, Core.White, "Swings by hand: side grip or across the palm.", delegate
        {
            double[] q = new double[8], lx = { -8.5, 8.5, 8.5, -8.5 }, ly = { -16, -16, 0, 0 };
            for (int k = 0; k < 4; k++) { q[2 * k] = bx - ax + lx[k] * c40 + ly[k] * s40; q[2 * k + 1] = by - ay - lx[k] * s40 + ly[k] * c40; }
            Core.Disc("Barrel", 5.2, 22.8, 8);
            Kit.Boss("Arm", Pl.Front, -8, 8, delegate { Kit.Poly(0, 5.5, 16, 5.5, q[2] + 0.3, q[3] + 0.3, q[0] + 0.3, q[1] + 0.3, 6, 22.5, 0, 22.5); });
            Kit.Boss("Finger holder", Pl.Front, -8, 8, delegate { Kit.Poly(q); });
            Kit.Cut("Finger socket", Pl.Front, -5.1, 5.1, delegate
            { double[] p = new double[8], hx = { -5.1, 5.1, 5.1, -5.1 }, hy = { -12.2, -12.2, 1, 1 }; for (int k = 0; k < 4; k++) { p[2 * k] = bx - ax + hx[k] * c40 + hy[k] * s40; p[2 * k + 1] = by - ay - hx[k] * s40 + hy[k] * c40; } Kit.Poly(p); });
            Kit.Thru("Finger pin hole", Pl.Front, delegate { Kit.Circ(bx - ax + 3 * c40 - 6 * s40, by - ay - 3 * s40 - 6 * c40, 1.3); }); Kit.Thru("Hinge bore", Pl.Top, delegate { Kit.Circ(0, 0, 2.5); });
        });
        Core.Put(L, bolt, ax, ay, 0);
        Core.Put(L, Core.Def(F, "L2_Thumb_Nut", Core.SS, Core.Dark, "Locking nut.", delegate { double[] h = new double[12]; for (int k = 0; k < 6; k++) { h[2 * k] = 4.6 * Math.Cos(k * Math.PI / 3); h[2 * k + 1] = 4.6 * Math.Sin(k * Math.PI / 3); } Kit.Boss("Hex", Pl.Top, 28, 32, delegate { Kit.Poly(h); Kit.Circ(0, 0, 2.5); }); }), ax, ay, 0);
        Core.Put("Thumb", tur, ax, ay, 0); Core.Put("Thumb", open, bx, by, 0, ThumbRot); Core.Put("Thumb", fpin, bx + 3 * c40 - 6 * s40, by - 3 * s40 - 6 * c40, 0, ThumbRot);
        foreach (double y in gy) Core.Put("Thumb", grip, bx + y * s40, by + y * c40, 0, ThumbRot);
        Core.Joint("Thumb swing", L, bolt, "Thumb", tur, ax, ay, 0, true, 85);

        Part spig = Core.Def("02_Wrist", "L2_Wrist_Spigot", Core.Pom, Core.White, "Turns in the forearm by hand.", delegate
        {
            Core.Disc("Flange", 8, 13, 24); Core.Disc("Spigot", -11, 8, 10); Kit.Thru("Cord passage", Pl.Top, delegate { Kit.Circ(0, 0, 5); });
            Kit.Thru("Screw holes", Pl.Top, delegate { Kit.Circ(17, 0, 1.6); Kit.Circ(-17, 0, 1.6); }); Kit.Cut("Sunk screw heads", Pl.Top, 7, 11, delegate { Kit.Circ(17, 0, 2.9); Kit.Circ(-17, 0, 2.9); });
        });
        Core.Put(L, spig, 0, -13, 0); Core.Put(L, m3, 17, -2, 0, Core.FlipZ); Core.Put(L, m3, -17, -2, 0, Core.FlipZ);
        Core.Put(L, Core.Def("02_Wrist", "L2_Wrist_Clip", Core.St, Core.Dark, "Keeps the hand on; prise off to remove it.", delegate { Core.Disc("Clip", -22, -20.2, 12.5, 10); Kit.Thru("Gap", Pl.Top, delegate { Kit.Rect(-2, 0, 2, 14); }); }), 0, 0, 0);
        Core.Joint("Wrist turn", "Forearm", cap, L, spig, 0, -13, 0, true, 0);
    }

    // ---------- forearm ----------
    static void Forearm()
    {
        const string F = "03_Forearm", L = "Forearm", W = "07_Wiring", E = "04_Elbow"; const double mx = -9, ey = -236;
        cap = Core.Def(F, "L2_Forearm_TopCap", Core.Abs, Core.White, "Holds the wrist and the frame.", delegate
        { Core.Disc("Cap", -7, 7, 38.4); Core.Disc("Lip", -13, -7, 36, 33); Kit.Thru("Wrist bore", Pl.Top, delegate { Kit.Circ(0, 0, 10.05); }); Kit.Cut("Friction screw hole", Pl.Right, 9, 40, delegate { Kit.Circ(0, 0, 2.55); }); });
        Core.Put(L, cap, 0, -13, 0);
        Core.Put(L, Core.Def("02_Wrist", "L2_Wrist_FrictionKnob", Core.Pom, Core.Orange, "Finger-tight knob: sets how stiffly the wrist turns.", delegate { Core.DiscX("Shank", 10.1, 38.4, 2.5); Kit.Boss("Knob", Pl.Right, 38.4, 46, delegate { Kit.Poly(Core.Knurl(16, 7, 0.9)); }); }), 0, -13, 0);
        Core.Put(L, Core.Def(F, "L2_Frame_Tray", Core.Al, Core.Frame, "Flat aluminium strip everything is fixed to.", delegate { Core.Box("Tray", -18, 18, -200, -26, -29, -26); Kit.Thru("Lightening holes", Pl.Front, delegate { Kit.Circ(0, -42, 8); Kit.Circ(0, -64, 8); }); }), 0, 0, 0);
        Core.Put(L, Core.Def(F, "L2_Grip_Motor", Core.Mot, Core.Dark, "The only motor: a common hobby gearmotor. Outside is detailed; the windings are left as a hollow.", delegate
        {
            Core.Box("Body", -12, 12, -20, 20, -26, -2.2); Core.SoftBox(1.5); Kit.Boss("Shaft", Pl.Front, -2.2, 5.5, delegate { Kit.Circ(0, 0, 3); });
            Kit.Cut("Hollow for windings", Pl.Front, -23, -8, delegate { Kit.Rect(-9, -17, 9, 6); });
            Kit.Cut("Case joint", Pl.Front, -8.4, -7.8, delegate { Kit.Rect(-14, -22, 14, 22); Kit.Rect(-11.6, -19.6, 11.6, 19.6); });
        }), mx, -110, 0);
        Core.Put(L, Core.Def(F, "L2_Motor_Strap", Core.Al, Core.Frame, "Bent strip over the motor.", delegate { Kit.Boss("Strap", Pl.Right, -12, -5, delegate { Kit.Poly(-26, -26, -24, -26, -24, -22, -0.2, -22, -0.2, 22, -24, 22, -24, 26, -26, 26, -26, 20, -2.2, 20, -2.2, -20, -26, -20); }); }), mx + 16, -110, 0);
        Core.Put(L, Core.Def(F, "L2_Grip_Spool", Core.Pom, Core.Gold, "Winds the main cord.", delegate { Core.Turned("Drum", 360, 3, -2.5, 10, -2.5, 10, -1.2, 8.5, -1.2, 8.5, 1.2, 10, 1.2, 10, 2.5, 3, 2.5); }), mx, -110, 3, Core.YtoZ);
        Core.Put(L, Core.Def(F, "L2_Main_Cord_Forearm", "Nylon 6/10", Core.Red, "Main cord from the spool to the wrist.", delegate { Core.Disc("Cord", -110, -26, 0.49); }), 0, 0, 3);
        Core.Put(L, Core.Def(F, "L2_Battery", Core.Abs, Core.Soft, "Phone-style power bank: replace it anywhere.", delegate { Core.Box("Pack", -17, 17, -198, -137, -26, -6); Core.SoftBox(3); Kit.Cut("Output socket", Pl.Top, -139, -136, delegate { Kit.Rect(6.5, -17.5, 13.5, -14.5); Kit.Rect(-16, -17.5, -11, -14.5); }); }), 0, 0, 0);
        Core.Put(L, Core.Def(F, "L2_Battery_Strap", Core.Rub, Core.Dark, "Stretchy strap over the battery.", delegate { Kit.Boss("Strap", Pl.Top, -145, -140.5, delegate { Kit.Poly(-17, -26, -18, -26, -18, -5, 18, -5, 18, -26, 17, -26, 17, -6, -17, -6); }); }), 0, 0, 0);
        Core.Put(L, Core.Def(F, "L2_Controller", Core.Ep, Core.Green, "Small hobby controller board: squeeze a muscle to close, relax to open.", delegate
        { Core.Board(Pl.Front, -15, -196, 15, -150, -3, -1.4, 1, Core.C(-6, -180, 6, -168, 1.6), Core.C(-10, -194, -2, -186, 1.6), Core.C(7, -153, 13, -150, 2.4), Core.C(-12, -153, -6, -150, 2.4), Core.C(12, -183, 15, -177, 2.4), Core.C(-15, -173, -12, -167, 2.4), Core.C(7, -165, 11, -160, 1), Core.C(8, -192, 10, -189, 0.8)); }), 0, 0, 0);
        Part so = Core.Def(F, "L2_Standoff", Core.Ny, Core.White, "Lifts the board off the battery.", delegate { Kit.Boss("Post", Pl.Front, -6, -3, delegate { Kit.Circ(0, 0, 2); }); });
        foreach (double x in A(-12, 12)) foreach (double y in A(-193, -156)) Core.Put(L, so, x, y, 0);
        Core.Put(L, Core.Def(F, "L2_Power_Switch", Core.Abs, Core.Red, "Rocker switch under the forearm.", delegate { Core.Box("Body", 14.2, 23.8, -212, -198, 14.2, 21.8); Core.Box("Rocker", 15, 23, -213.8, -212, 15.5, 20.5); }), 0, 0, 0);
        Core.Put(L, Core.Def(F, "L2_Charge_Port", Core.St, Core.Steel, "USB charging port under the forearm.", delegate { Core.Box("Body", -23.8, -14.2, -212, -201, 15.2, 20.8); Kit.Cut("Plug opening", Pl.Top, -213, -203, delegate { Kit.Rect(-23, 16.3, -15, 19.7); }); }), 0, 0, 0);
        Core.Put(L, Core.Def(F, "L2_Forearm_BackShell", Core.Abs, Core.White, "Back half of the cover.", delegate { Kit.Revolve("Half tube", Pl.Right, 180, false, delegate { Kit.Poly(-36.1, -212, -38.4, -212, -38.4, -20, -36.1, -20); Kit.Axis(0, -215, 0, -15); }); }), 0, 0, 0);
        Core.Put("Lids", Core.Def(F, "L2_Forearm_Lid", Core.Abs, Core.Teal, "Front lid: slide off the bands and lift.", delegate
        { Kit.Revolve("Half tube", Pl.Right, 180, false, delegate { Kit.Poly(36.1, -212, 38.4, -212, 38.4, -20, 36.1, -20); Kit.Axis(0, -215, 0, -15); }); Kit.Cut("Viewing slots", Pl.Front, 20, 50, delegate { for (int k = 0; k < 5; k++) Kit.Rect(-12, -100 - 10 * k, 12, -96 - 10 * k); }); }), 0, 0, 0);
        Part band = Core.Def(F, "L2_Rubber_Band", "Natural Rubber", Core.Orange, "Holds the lid on. No tools needed.", delegate { Core.Disc("Band", -3, 3, 40, 38.4); });
        Core.Put("Lids", band, 0, -45, 0); Core.Put("Lids", band, 0, -185, 0); Core.Locked["Lids"] = L;

        Part bottom = Core.Def(E, "L2_Elbow_ForearmPiece", Core.Ny, Core.White, "Forearm end cap and elbow tongue, with a lock hole every 30 degrees.", delegate
        {
            Core.Disc("Cap", 24, 36, 36); Core.Ear("Tongue", -12, 12, 0, 16, 25);
            Kit.Thru("Bolt hole", Pl.Right, delegate { Kit.Circ(0, 0, 4); }); Kit.Thru("Lock holes", Pl.Right, delegate { for (int k = 0; k < 4; k++) Kit.Circ(11 * Math.Sin(k * Math.PI / 6), -11 * Math.Cos(k * Math.PI / 6), 2.1); });
            Kit.Thru("Switch and charge port openings", Pl.Top, delegate { Kit.Rect(14.1, 14.1, 23.9, 21.9); Kit.Rect(-23.9, 15.1, -14.1, 20.9); }); Kit.Thru("Sensor cable hole", Pl.Top, delegate { Kit.Circ(-30, 0, 1); });
        });
        Core.Put(L, bottom, 0, ey, 0);
        Part eb = Core.Def(E, "L2_Elbow_Bolt", Core.SS, Core.Steel, "Hardware-store M8 bolt as the elbow axle.", delegate { Core.DiscX("Shank", -26, 18.3, 4); Kit.Boss("Hex head", Pl.Right, 18.3, 23.5, delegate { double[] h = new double[12]; for (int k = 0; k < 6; k++) { h[2 * k] = 7.5 * Math.Cos(k * Math.PI / 3); h[2 * k + 1] = 7.5 * Math.Sin(k * Math.PI / 3); } Kit.Poly(h); }); });
        Core.Put("UpperArm", eb, 0, ey, 0);
        Core.Joint("Elbow", "UpperArm", eb, L, bottom, 0, ey, 0, false, 90);

        Core.Wire(W, L, "L2_Wire_Battery", "Battery", "Controller", "Battery +/- (2-core)", "20 AWG", 0.6, Core.Red, 0, 10, -138.6, -16, 10, -134, -16, 10, -134, -0.3, 10, -149.9, -0.3);
        Core.Wire(W, L, "L2_Wire_Motor", "Controller", "Grip motor", "Motor power (2-core)", "20 AWG", 0.6, Core.Orange, 0, -9, -149.9, -0.3, -9, -133.4, -0.3, -9, -133.4, -14, -9, -130.1, -14);
        Core.Wire(W, L, "L2_Wire_Switch", "Power switch", "Controller", "Switched battery (2-core)", "20 AWG", 0.6, Core.Black, 0, 19, -197.9, 18, 19, -186, 18, 19, -180, -0.2, 15.1, -180, -0.2);
        Core.Wire(W, L, "L2_Wire_Charge", "Charge port", "Battery input", "5 V charging (2-core)", "22 AWG", 0.6, Core.Grey, 0, -19, -200.9, 18, -19, -190, 12, -20, -180, -4, -20, -133.6, -10, -13.5, -133.6, -16, -13.5, -138.6, -16);
        Core.Wire(W, L, "L2_Wire_Muscle_Forearm", "Elbow pivot", "Controller", "Two muscle signals (shielded, 4-core)", "28 AWG", 0.6, Core.Blue, 0, -30, -236, 0, -30, -176, 0, -24, -170, -0.2, -15.1, -170, -0.2);
    }

    // ---------- upper arm ----------
    static double So(double y) { return 49 + 13 * (-353 - y) / 130.0; }
    static double Lo(double y) { return 45.5 + 13 * (-358 - y) / 125.0; }
    static void Upper()
    {
        const string E = "04_Elbow", F = "05_UpperArm_Socket", U = "UpperArm", W = "07_Wiring"; const double ey = -236;
        Core.Put(U, Core.Def(E, "L2_Elbow_UpperPiece", Core.Ny, Core.White, "Elbow fork with a sleeve for the pipe.", delegate
        {
            Core.Disc("Base", -262, -254, 20); Core.Disc("Pipe sleeve", -285, -262, 20, 16); Core.Ear("Ear, thumb side", 12.3, 18.3, ey, 14, -258); Core.Ear("Ear, far side", -18.3, -12.3, ey, 14, -258);
            Kit.Thru("Bolt and lock pin holes", Pl.Right, delegate { Kit.Circ(0, ey, 4); Kit.Circ(0, ey - 11, 2.1); });
        }), 0, 0, 0);
        Core.Put(U, Core.Def(E, "L2_Elbow_LockPin", Core.SS, Core.Orange, "Pull, bend the elbow, push back in.", delegate { Core.DiscX("Pin", -20, 24, 2); Kit.Boss("Pull knob", Pl.Right, 24, 31, delegate { Kit.Poly(Core.Knurl(14, 6, 0.7)); }); }), 0, ey - 11, 0);
        Core.Put(U, Core.Def(E, "L2_Elbow_Wingnut", Core.SS, Core.Dark, "Tighten by hand.", delegate { Core.DiscX("Hub", -25, -18.3, 7, 4); Kit.Boss("Wings", Pl.Right, -23, -20, delegate { Kit.Rect(6, -3, 14, 3); Kit.Rect(-14, -3, -6, 3); }); }), 0, ey, 0);
        Core.Put(U, Core.Def(F, "L2_Upper_Pipe", Core.Al, Core.Steel, "32 mm pipe: cut to fit the wearer's arm length.", delegate { Core.Disc("Pipe", -345, -262, 16, 13); }), 0, 0, 0);
        Core.Put(U, Core.Def(F, "L2_Socket_Adapter", Core.Ny, Core.White, "Joins the pipe to the socket.", delegate { Core.Disc("Flange", -353, -345, 38); Core.Disc("Pipe sleeve", -345, -322, 20, 16); Holes(); }), 0, 0, 0);
        foreach (double[] q in new double[][] { A(28, 0), A(-28, 0), A(0, 28), A(0, -28) }) Core.Put(U, m3, q[0], -345, q[1]);
        Core.Put(U, Core.Def(F, "L2_Socket_Cup", Core.Ny, Core.Teal, "Printed cup with open windows to save plastic and stay cool.", delegate
        {
            Core.Turned("Cup", 360, 0, -353, 49, -353, 62, -483, 58.5, -483, 45.5, -358, 0, -358); Holes();
            Kit.Thru("Side windows", Pl.Right, delegate { Kit.Rect(16, -420, 30, -375); Kit.Rect(-30, -420, -16, -375); }); Kit.Thru("Front and back windows", Pl.Front, delegate { Kit.Rect(-10, -420, 10, -375); });
            Kit.Thru("Sensor cable holes", Pl.Right, delegate { Kit.Circ(0, -398, 1.3); }); Kit.Cut("Reference cable hole", Pl.Right, -70, 0, delegate { Kit.Circ(0, -381, 0.9); });
        }), 0, 0, 0);
        Core.Put(U, Core.Def(F, "L2_Foam_Liner", Core.Rub, Core.Soft, "Washable foam padding.", delegate { Core.Turned("Liner", 360, 0, -358, 45.5, -358, 58.5, -483, 55.5, -483, 42.5, -361, 0, -361); Kit.Thru("Sensor windows", Pl.Right, delegate { Kit.Circ(0, -398, 7); }); Kit.Cut("Reference window", Pl.Right, -70, 0, delegate { Kit.Circ(0, -381, 7); }); }), 0, 0, 0);
        Core.Put(U, Core.Def(F, "L2_EMG_Reference", Core.SS, Core.Steel, "Reference electrode: both muscle signals are measured against it.", delegate { Core.DiscX("Electrode", -1.4, 1.4, 6); }), -Lo(-381) + 2.5, -381, 0);
        Core.Wire(W, U, "L2_Wire_Reference", "Outer-arm cable", "Reference electrode", "Muscle signal reference", "28 AWG", 0.4, Core.White, 0, -So(-381) - 0.3, -381, 0, -Lo(-381) + 1.0, -381, 0);
        Part emg = Core.Def(F, "L2_EMG_Sensor", Core.SS, Core.Gold, "Two muscle sensors: one opens, one closes.", delegate { Core.DiscX("Electrode", -1.4, 1.4, 6); });
        Core.Put(U, emg, Lo(-398) - 2.5, -398, 0); Core.Put(U, emg, -Lo(-398) + 2.5, -398, 0);
        for (int k = 0; k < 2; k++)
        {
            double hi = k == 0 ? -430 : -458, lo = hi - 16; string n = k == 0 ? "Upper" : "Lower";
            Core.Put(U, Core.Def(F, "L2_Strap_" + n, Core.Ny, Core.Dark, "Hook-and-loop strap.", delegate { Core.Turned("Band", 360, So(hi), hi, So(hi) + 2, hi, So(lo) + 2, lo, So(lo), lo); }), 0, 0, 0);
            Core.Put(U, Core.Def(F, "L2_Buckle_" + n, Core.Abs, Core.Orange, "Plastic buckle.", delegate { double z = So(lo) + 2; Kit.Boss("Frame", Pl.Front, z, z + 3, delegate { Kit.Rect(-12, lo - 1, 12, hi + 1); Kit.Rect(-8, lo + 3, 8, hi - 3); }); Core.Soften("Rounded corners", 2, delegate(double[] p, double[] q) { return Core.Is(p[0], q[0]) && Core.Is(p[1], q[1]) && Core.Is(Math.Abs(p[0]), 12); }); }), 0, 0, 0);
        }
        double x1 = So(-398) + 0.9, x0 = So(-353) + 0.9;
        Core.Wire(W, U, "L2_Wire_Muscle_Left", "Muscle sensor, outer arm", "Elbow pivot", "Muscle signal (joined by the inner-arm cable)", "28 AWG", 0.6, Core.Blue, 0,
            -Lo(-398) + 1.0, -398, 0, -x1, -398, 0, -x0, -352, 0, -39.4, -343, 0, -21.4, -338, 0, -21.4, -260, 0, -30, -250, 0, -30, -236, 0);
        Core.Wire(W, U, "L2_Wire_Muscle_Right", "Muscle sensor, inner arm", "Joins the outer-arm cable", "Muscle signal", "28 AWG", 0.5, Core.Violet, 0,
            Lo(-398) - 1.0, -398, 0, x1, -398, 0, x0, -352, 0, 39.4, -343, 0, 21.4, -338, 0, 21.4, -308, 0, 13, -303, -13, 0, -303, -18.5, -13, -303, -13, -20.2, -303, -1);
    }
    static void Holes() { Kit.Cut("Screw holes", Pl.Top, -359, -344, delegate { Kit.Circ(28, 0, 1.55); Kit.Circ(-28, 0, 1.55); Kit.Circ(0, 28, 1.55); Kit.Circ(0, -28, 1.55); }); }
}
