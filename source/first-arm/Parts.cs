// Every part definition and where each copy of it goes.
using System;

partial class Arm
{
    static PartDef m3x10, m3x6, m3x16;

    static void Define()
    {
        m3x10 = Screw("Screw_M3x10", 10);
        m3x6 = Screw("Screw_M3x6", 6);
        Hand();
        Wrist();
        Forearm();
        Elbow();
        UpperArm();
    }

    static void Hand()
    {
        const string F = "01_Hand";
        string[] names = { "Index", "Middle", "Ring", "Little" };
        double[] cx = { 27, 9, -9, -27 };          // finger centre line
        double[] mcp = { 90, 95, 91, 82 };         // height of the big knuckle
        double[] lp = { 40, 44, 41, 32 }, lm = { 25, 28, 26, 21 }, ld = { 22, 23, 22, 20 };
        const double tx = 48, ty = 40, th = 40 * Math.PI / 180;   // thumb joint and splay angle
        double s = Math.Sin(th), c = Math.Cos(th);
        double[] thumbRot = { c, -s, 0, s, c, 0, 0, 0, 1 };
        Func<double, double, double[]> T = delegate(double x, double y) { return new double[] { tx + x * c + y * s, ty - x * s + y * c }; };

        PartDef palm = Def(F, "Palm_Chassis", "6061 Alloy", Frame, "The backbone of the hand: carries all five digits, routes the tendons and bolts to the wrist.", delegate
        {
            Kit.Boss("Palm outline", Pl.Front, -7, 7, delegate
            {
                Kit.Poly(-28, 0, 28, 0, 36, 66, 36, 82, 18, 82, 18, 87, 0, 87, 0, 83, -18, 83, -18, 74, -36, 74, -36, 58);
            });
            for (int i = 0; i < 4; i++)
            {
                double x = cx[i], h = mcp[i];
                Kit.Boss(names[i] + " knuckle tongue", Pl.Right, x - 3.4, x + 3.4, delegate
                {
                    Kit.Line(-7, h - 10, -7, h);
                    Kit.Arc(-7, h, 0, h + 7, 7, h);
                    Kit.Line(7, h, 7, h - 10);
                    Kit.Line(7, h - 10, -7, h - 10);
                });
                Kit.Cut(names[i] + " knuckle pin hole", Pl.Right, x - 4, x + 4, delegate { Kit.Circ(0, h, 1.55); });
            }
            Kit.Thru("Four tendon channels", Pl.Top, delegate { for (int i = 0; i < 4; i++) Kit.Circ(cx[i], 4.5, 0.8); });
            Kit.Thru("Thumb mount notch", Pl.Front, delegate
            {
                double[] a = T(-7, -26), b = T(7, -26), d = T(7, -8), e = T(-7, -8);
                Kit.Poly(a[0], a[1], b[0], b[1], d[0], d[1], e[0], e[1]);
            });
            Kit.Cut("Back cover recess", Pl.Front, -8, -4.5, delegate { Kit.Rect(-22, 12, 22, 60); });
            Kit.Cut("Cover screw holes", Pl.Front, -8, 0, delegate
            {
                foreach (double x in new double[] { -17, 17 }) foreach (double y in new double[] { 18, 54 }) Kit.Circ(x, y, 1.55);
            });
            Kit.Cut("Wrist flange screw holes", Pl.Top, -1, 5, delegate { Kit.Circ(-18, -2, 1.55); Kit.Circ(18, -2, 1.55); });
        });
        Put(palm, 0, 0, 0);

        PartDef cover = Def(F, "Palm_BackCover", "ABS", Shell, "Snap-flat lid on the back of the hand. Remove four screws to reach the tendon anchors.", delegate
        {
            Kit.Boss("Cover plate", Pl.Front, -7, -4.5, delegate { Kit.Rect(-21.8, 12.2, 21.8, 59.8); });
            Kit.Thru("Screw clearance holes", Pl.Front, delegate
            {
                foreach (double x in new double[] { -17, 17 }) foreach (double y in new double[] { 18, 54 }) Kit.Circ(x, y, 1.6);
            });
        });
        Put(cover, 0, 0, 0);
        foreach (double x in new double[] { -17, 17 }) foreach (double y in new double[] { 18, 54 }) Put(m3x6, x, y, -7, YtoMinusZ);

        PartDef palmPad = Def(F, "Palm_GripPad", "Silicon Rubber", Soft, "Soft silicone pad so objects do not slip out of the palm.", delegate
        {
            Kit.Boss("Pad outline", Pl.Front, 7, 9, delegate { Kit.Poly(-23, 10, 20, 10, 28, 55, 28, 70, -28, 66, -30, 50); });
        });
        Put(palmPad, 0, 0, 0);

        PartDef mount = Def(F, "Thumb_Mount", "7075-T6 (SN)", Frame, "Seats in the palm notch and sets the thumb at 40 degrees so it opposes the fingers.", delegate
        {
            Kit.Boss("Mount block", Pl.Front, -7, 7, delegate { Kit.Rect(-7, -26, 7, -8); });
            Kit.Boss("Thumb knuckle tongue", Pl.Right, -3.4, 3.4, delegate
            {
                Kit.Line(-7, -9, -7, 0);
                Kit.Arc(-7, 0, 0, 7, 7, 0);
                Kit.Line(7, 0, 7, -9);
                Kit.Line(7, -9, -7, -9);
            });
            Kit.Cut("Pin hole", Pl.Right, -4, 4, delegate { Kit.Circ(0, 0, 1.55); });
        });
        Put(mount, tx, ty, 0, thumbRot);

        PartDef pin = Def(F, "Finger_JointPin", "AISI 304", Steel, "3 mm stainless pin, the axle of every finger joint.", delegate
        {
            Kit.Revolve("Pin body", Pl.Front, 360, false, delegate { Kit.Poly(-8, 0, 8, 0, 8, 1.5, -8, 1.5); Kit.Axis(-9, 0, 9, 0); });
        });

        PartDef pad = Def(F, "Finger_GripPad", "Silicon Rubber", Soft, "Grip pad on the palm side of each finger bone.", delegate
        {
            Kit.Boss("Pad", Pl.Front, 0, 1.5, delegate
            {
                Kit.Line(-5, -5, -5, 5); Kit.Arc(-5, 5, 0, 7, 5, 5); Kit.Line(5, 5, 5, -5); Kit.Arc(5, -5, 0, -7, -5, -5);
            });
        });

        for (int i = 0; i < 4; i++)
        {
            double L1 = lp[i], L2 = lm[i], L3 = ld[i], x = cx[i], h = mcp[i];
            PartDef a = Def(F, names[i] + "_1_Proximal", "Nylon 101", Shell, names[i] + " finger, first bone (nearest the palm).", delegate { Bone(L1, false); });
            PartDef b = Def(F, names[i] + "_2_Middle", "Nylon 101", Shell, names[i] + " finger, middle bone.", delegate { Bone(L2, false); });
            PartDef d = Def(F, names[i] + "_3_Distal", "Nylon 101", Shell, names[i] + " fingertip. The tendon is tied off inside it.", delegate { Bone(L3, true); });
            Put(a, x, h, 0); Put(b, x, h + L1, 0); Put(d, x, h + L1 + L2, 0);
            Put(pin, x, h, 0); Put(pin, x, h + L1, 0); Put(pin, x, h + L1 + L2, 0);
            Put(pad, x, h + L1 * 0.5, 7); Put(pad, x, h + L1 + L2 * 0.5, 7); Put(pad, x, h + L1 + L2 + L3 * 0.6, 7);
            double len = L1 + L2 + L3 * 0.6 + 6;
            PartDef strap = Def(F, names[i] + "_ReturnStrap", "Natural Rubber", Red, "Elastic band on the back of the " + names[i].ToLower() + " finger: it straightens the finger when the tendon relaxes.", delegate
            {
                Kit.Boss("Band", Pl.Front, -8.2, -7, delegate { Kit.Rect(-2.5, 0, 2.5, len); });
            });
            Put(strap, x, h - 6, 0);
        }

        PartDef t1 = Def(F, "Thumb_1_Proximal", "Nylon 101", Shell, "Thumb, first bone.", delegate { Bone(34, false); });
        PartDef t2 = Def(F, "Thumb_2_Distal", "Nylon 101", Shell, "Thumb tip.", delegate { Bone(24, true); });
        PartDef ts = Def(F, "Thumb_ReturnStrap", "Natural Rubber", Red, "Elastic return band for the thumb.", delegate
        {
            Kit.Boss("Band", Pl.Front, -8.2, -7, delegate { Kit.Rect(-2.5, 0, 2.5, 54); });
        });
        double[] j2 = T(0, 34), sp = T(0, -6), p1 = T(0, 17), p2 = T(0, 34 + 24 * 0.6);
        Put(t1, tx, ty, 0, thumbRot); Put(t2, j2[0], j2[1], 0, thumbRot); Put(ts, sp[0], sp[1], 0, thumbRot);
        Put(pin, tx, ty, 0, thumbRot); Put(pin, j2[0], j2[1], 0, thumbRot);
        Put(pad, p1[0], p1[1], 7, thumbRot); Put(pad, p2[0], p2[1], 7, thumbRot);
    }

    static void Wrist()
    {
        const string F = "02_Wrist";
        PartDef flange = Def(F, "Wrist_HandFlange", "6061 Alloy", Frame, "Disc the hand bolts onto. It turns with the wrist shaft.", delegate
        {
            Disc("Flange disc", -6, 0, 26, 0);
            Kit.Thru("Screw holes", Pl.Top, delegate { Kit.Circ(-18, -2, 1.6); Kit.Circ(18, -2, 1.6); });
        });
        Put(flange, 0, 0, 0);
        Put(m3x10, -18, -6, -2, FlipZ180); Put(m3x10, 18, -6, -2, FlipZ180);

        PartDef shaft = Def(F, "Wrist_Shaft", "7075-T6 (SN)", Steel, "Rotation axle of the wrist; its shoulder presses on the bearing.", delegate
        {
            Turned("Stepped shaft", 360, 0, -32, 7.5, -32, 7.5, -11, 9, -11, 9, -6, 0, -6);
        });
        Put(shaft, 0, 0, 0);

        PartDef inner = Def(F, "Wrist_Bearing_InnerRace", "Alloy Steel", Steel, "Inner ring of the wrist ball bearing, with its ball groove.", delegate
        {
            Kit.Revolve("Ring with ball groove", Pl.Front, 360, false, delegate
            {
                Kit.Line(7.5, -3.5, 9.9, -3.5); Kit.Line(9.9, -3.5, 9.9, -1.02);
                Kit.Arc(9.9, -1.02, 9.5, 0, 9.9, 1.02);
                Kit.Line(9.9, 1.02, 9.9, 3.5); Kit.Line(9.9, 3.5, 7.5, 3.5); Kit.Line(7.5, 3.5, 7.5, -3.5);
                Kit.Axis(0, -5, 0, 5);
            });
        });
        PartDef outer = Def(F, "Wrist_Bearing_OuterRace", "Alloy Steel", Steel, "Outer ring of the wrist ball bearing.", delegate
        {
            Kit.Revolve("Ring with ball groove", Pl.Front, 360, false, delegate
            {
                Kit.Line(16, -3.5, 12.1, -3.5); Kit.Line(12.1, -3.5, 12.1, -1.02);
                Kit.Arc(12.1, -1.02, 12.5, 0, 12.1, 1.02);
                Kit.Line(12.1, 1.02, 12.1, 3.5); Kit.Line(12.1, 3.5, 16, 3.5); Kit.Line(16, 3.5, 16, -3.5);
                Kit.Axis(0, -5, 0, 5);
            });
        });
        PartDef ball = Def(F, "Wrist_Bearing_Ball", "Alloy Steel", Steel, "3 mm bearing ball.", delegate
        {
            Kit.Revolve("Sphere", Pl.Front, 360, false, delegate
            {
                Kit.Arc(0, -1.5, 1.5, 0, 0, 1.5); Kit.Line(0, 1.5, 0, -1.5); Kit.Axis(0, -2, 0, 2);
            });
        });
        Put(inner, 0, -14.5, 0); Put(outer, 0, -14.5, 0);
        for (int k = 0; k < 10; k++) { double a = k * Math.PI / 5; Put(ball, 11 * Math.Cos(a), -14.5, 11 * Math.Sin(a)); }

        PartDef gear = Def(F, "Wrist_Gear_32T", "POM Acetal Copolymer", Gold, "32-tooth gear keyed to the wrist shaft. With the 12-tooth pinion it gives 2.67:1 reduction.", delegate
        {
            Kit.Boss("32 tooth profile", Pl.Top, -3, 3, delegate { Teeth(32, 1, 0); });
            Kit.Thru("Shaft bore", Pl.Top, delegate { Kit.Circ(0, 0, 7.5); });
        });
        Put(gear, 0, -25, 0);

        PartDef clip = Def(F, "Wrist_RetainingRing", "Alloy Steel", Dark, "Stops the gear sliding off the shaft.", delegate { Disc("Ring", -0.6, 0.6, 10, 7.5); });
        Put(clip, 0, -28.6, 0);

        PartDef pinion = Def(F, "Wrist_Pinion_12T", "Brass", Gold, "Small driving gear on the wrist motor.", delegate
        {
            Kit.Boss("12 tooth profile", Pl.Top, -3, 3, delegate { Teeth(12, 1, 15); });
            Kit.Thru("Motor shaft bore", Pl.Top, delegate { Kit.Circ(0, 0, 1.5); });
        });
        Put(pinion, 0, -25, -22);

        PartDef motor = Def(F, "Wrist_Motor", "Plain Carbon Steel", Dark, "16 mm gearmotor that rotates the hand (envelope model).", delegate
        {
            Turned("Can and shaft", 360, 0, -26, 8, -26, 8, 0, 1.5, 0, 1.5, 10, 0, 10);
        });
        Put(motor, 0, -32, -22);

        PartDef bracket = Def(F, "Wrist_MotorBracket", "6061 Alloy", Frame, "L bracket holding the wrist motor under the forearm bulkhead.", delegate
        {
            Kit.Boss("Motor plate", Pl.Top, -32, -30, delegate { Kit.Rect(-10, -32, 10, -12); });
            Kit.Boss("Upright wall", Pl.Front, -32, -29.2, delegate { Kit.Rect(-10, -30, 10, -20); });
            Kit.Thru("Shaft hole", Pl.Top, delegate { Kit.Circ(0, -22, 2.5); });
        });
        Put(bracket, 0, 0, 0);
    }

    static readonly double[][] RodXZ = { new double[] { 21.2, 21.2 }, new double[] { -21.2, 21.2 }, new double[] { -21.2, -21.2 }, new double[] { 21.2, -21.2 } };
    static readonly double[][] MotorXY = { new double[] { -13, -110 }, new double[] { 0, -140 }, new double[] { 13, -170 } };

    static void RodHoles(double y0, double y1, double r)
    {
        Kit.Cut("Rod holes r" + r, Pl.Top, y0, y1, delegate { foreach (double[] p in RodXZ) Kit.Circ(p[0], p[1], r); });
    }

    static void Forearm()
    {
        const string F = "03_Forearm";
        PartDef distal = Def(F, "Forearm_DistalBulkhead", "6061 Alloy", Frame, "Wrist-end frame plate and housing for the wrist bearing.", delegate
        {
            Disc("Bulkhead disc", -20, -9, 34, 0);
            Kit.Cut("Bearing seat", Pl.Top, -18, -9, delegate { Kit.Circ(0, 0, 16); });
            Kit.Cut("Bearing retaining lip", Pl.Top, -21, -18, delegate { Kit.Circ(0, 0, 13); });
            RodHoles(-21, -14, 3.05);
            RodHoles(-14, -8, 3.2);
        });
        Put(distal, 0, 0, 0);

        PartDef proximal = Def(F, "Forearm_ProximalBulkhead", "6061 Alloy", Frame, "Elbow-end frame plate.", delegate
        {
            Disc("Bulkhead disc", -242, -236, 39.8, 0);
            RodHoles(-239, -235, 3.05);
            RodHoles(-243, -239, 3.2);
        });
        Put(proximal, 0, 0, 0);

        PartDef rod = Def(F, "Forearm_Spar", "7075-T6 (SN)", Steel, "One of four rods that form the forearm skeleton; tapped at both ends.", delegate
        {
            Kit.Boss("Rod", Pl.Top, -239, -14, delegate { Kit.Circ(0, 0, 3); });
            Kit.Cut("Tapped hole, wrist end", Pl.Top, -24, -14, delegate { Kit.Circ(0, 0, 1.55); });
            Kit.Cut("Tapped hole, elbow end", Pl.Top, -239, -229, delegate { Kit.Circ(0, 0, 1.55); });
        });
        foreach (double[] p in RodXZ)
        {
            Put(rod, p[0], 0, p[1]);
            Put(m3x10, p[0], -14, p[1]);
            Put(m3x10, p[0], -239, p[1], FlipZ180);
        }

        PartDef guide = Def(F, "Tendon_GuidePlate", "POM Acetal Copolymer", Gold, "Keeps the six tendons spaced apart so they cannot tangle.", delegate
        {
            Disc("Plate", -70, -66, 35.3, 8);
            RodHoles(-71, -65, 3.05);
            Kit.Thru("Tendon eyelets", Pl.Top, delegate
            {
                foreach (double[] m in MotorXY) { Kit.Circ(m[0] + 4.5, 18.5, 1); Kit.Circ(m[0] + 4.5, -18.5, 1); }
            });
        });
        Put(guide, 0, 0, 0);

        PartDef deck = Def(F, "Forearm_MotorDeck", "6061 Alloy", Frame, "Central plate carrying the six finger motors, three per side.", delegate
        {
            Kit.Boss("Deck plate", Pl.Front, -1.5, 1.5, delegate { Kit.Rect(-20, -236, 20, -70); });
        });
        Put(deck, 0, 0, 0);

        PartDef motor = Def(F, "Finger_Motor", "Plain Carbon Steel", Dark, "Micro gearmotor, one per tendon (envelope model).", delegate
        {
            Kit.Boss("Gearbox body", Pl.Front, 0, 14, delegate { Kit.Rect(-6, -10, 6, 10); });
            Kit.Boss("Output shaft", Pl.Front, 14, 20.5, delegate { Kit.Circ(0, 0, 1.5); });
        });
        PartDef spool = Def(F, "Tendon_Spool", "Brass", Gold, "Winds the tendon: the motor turns it and the finger curls.", delegate
        {
            Turned("Grooved drum", 360, 1.5, -2.5, 5, -2.5, 5, -1.5, 4, -1.5, 4, 1.5, 5, 1.5, 5, 2.5, 1.5, 2.5);
        });
        string[] which = { "Short", "Medium", "Long" };
        for (int i = 0; i < 3; i++)
        {
            double x = MotorXY[i][0], y = MotorXY[i][1], len = -62 - y;
            PartDef tendon = Def(F, "Tendon_" + which[i], "Nylon 6/10", Red, "Braided nylon cord from a spool toward the wrist. The routing through the wrist itself is not modelled.", delegate
            {
                Kit.Boss("Cord", Pl.Top, 0, len, delegate { Kit.Circ(0, 0, 0.5); });
            });
            Put(motor, x, y, 1.5); Put(motor, x, y, -1.5, FlipY180);
            Put(spool, x, y, 18.5, YtoPlusZ); Put(spool, x, y, -18.5, YtoMinusZ);
            Put(tendon, x + 4.5, y, 18.5); Put(tendon, x + 4.5, y, -18.5);
        }

        PartDef pcb = Def(F, "Controller_Board", "Epoxy, Unfilled", Green, "Microcontroller and motor drivers. Reads the muscle sensors and drives the motors.", delegate
        {
            Kit.Boss("Circuit board", Pl.Front, 1.5, 3.1, delegate { Kit.Rect(-18, -232, 18, -198); });
            Kit.Boss("Chips", Pl.Front, 3.1, 5, delegate
            {
                Kit.Rect(-7, -222, 5, -210); Kit.Rect(8, -228, 15, -220); Kit.Rect(-15, -206, -6, -201); Kit.Rect(7, -208, 15, -202);
            });
        });
        Put(pcb, 0, 0, 0);

        PartDef battery = Def(F, "Battery_Pack", "ABS", Soft, "Rechargeable lithium pack on the back of the deck (envelope model).", delegate
        {
            Kit.Boss("Pack", Pl.Front, -15.5, -1.5, delegate { Kit.Rect(-17, -234, 17, -196); });
        });
        Put(battery, 0, 0, 0);

        PartDef lateral = Def(F, "Forearm_Shell_Lateral", "ABS", Skin, "Thumb-side half of the outer forearm cover.", delegate
        {
            Turned("Tapered half shell", 180, 34.2, -9, 36.2, -9, 42.2, -242, 40.2, -242);
        });
        PartDef medial = Def(F, "Forearm_Shell_Medial", "ABS", Skin, "Little-finger-side half of the outer forearm cover.", delegate
        {
            Turned("Tapered half shell", 180, -34.2, -9, -36.2, -9, -42.2, -242, -40.2, -242);
        });
        Put(lateral, 0, 0, 0); Put(medial, 0, 0, 0);
    }

    static void Elbow()
    {
        const string F = "04_Elbow";
        const double ey = -280, pz = -31.5;   // elbow axis height, motor offset behind it
        PartDef yoke = Def(F, "Elbow_ForearmYoke", "7075-T6 (SN)", Frame, "Fork on the forearm side of the elbow.", delegate
        {
            Disc("Mounting plate", -252, -242, 30, 0);
            foreach (double x0 in new double[] { 18, -24 })
                Kit.Boss("Ear at x=" + x0, Pl.Right, x0, x0 + 6, delegate
                {
                    Kit.Line(-14, -250, 14, -250); Kit.Line(14, -250, 14, ey);
                    Kit.Arc(14, ey, 0, ey - 14, -14, ey);
                    Kit.Line(-14, ey, -14, -250);
                });
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, ey, 5.05); });
        });
        Put(yoke, 0, 0, 0);

        PartDef clevis = Def(F, "Elbow_UpperClevis", "7075-T6 (SN)", Frame, "Fork on the upper-arm side; one ear extends back to carry the elbow motor.", delegate
        {
            Kit.Boss("Cross bar", Pl.Front, -16, 16, delegate { Kit.Rect(-32, -318, 32, -308); });
            Kit.Boss("Ear with motor arm", Pl.Right, 26, 32, delegate
            {
                Kit.Line(14, -309, 14, ey);
                Kit.Arc(14, ey, 0, ey + 14, -14, ey);
                Kit.Poly2(-14, ey, -20, -269, -42, -269, -42, -291, -14, -309, 14, -309);
            });
            Kit.Boss("Plain ear", Pl.Right, -32, -26, delegate
            {
                Kit.Line(14, -309, 14, ey);
                Kit.Arc(14, ey, 0, ey + 14, -14, ey);
                Kit.Poly2(-14, ey, -14, -309, 14, -309);
            });
            Kit.Cut("Bushing bore, motor side", Pl.Right, 25, 33, delegate { Kit.Circ(0, ey, 8); });
            Kit.Cut("Bushing bore, plain side", Pl.Right, -33, -25, delegate { Kit.Circ(0, ey, 8); });
        });
        Put(clevis, 0, 0, 0);

        PartDef axle = Def(F, "Elbow_Axle", "Alloy Steel", Steel, "10 mm axle the elbow swings on.", delegate
        {
            Kit.Revolve("Axle", Pl.Front, 360, false, delegate { Kit.Poly(-34, 0, 34, 0, 34, 5, -34, 5); Kit.Axis(-36, 0, 36, 0); });
        });
        Put(axle, 0, ey, 0);

        Func<string, string, string, double[], double, double, double, string, PartDef> Ring =
            delegate(string name, string mat, string about, double[] col, double len, double ro, double ri, string feat)
            {
                return Def(F, name, mat, col, about, delegate
                {
                    Kit.Boss(feat, Pl.Right, -len / 2, len / 2, delegate { Kit.Circ(0, 0, ro); Kit.Circ(0, 0, ri); });
                });
            };
        PartDef bush = Ring("Elbow_Bushing", "Tin Bearing Bronze", "Bronze plain bearing pressed into each clevis ear.", Gold, 6, 8, 5.05, "Sleeve");
        PartDef washer = Ring("Elbow_ThrustWasher", "PTFE (general)", "Low friction spacer between the two forks.", Shell, 2, 9, 5.05, "Washer");
        PartDef spacer = Ring("Elbow_GearSpacer", "6061 Alloy", "Centres the elbow gear between the yoke ears.", Steel, 14, 8, 5.05, "Spacer tube");
        PartDef cap = Ring("Elbow_AxleRetainer", "Alloy Steel", "Clip that keeps the axle in.", Dark, 1.5, 8, 5, "Clip ring");
        foreach (double s in new double[] { 1, -1 })
        {
            Put(bush, 29 * s, ey, 0); Put(washer, 25 * s, ey, 0); Put(spacer, 11 * s, ey, 0); Put(cap, 32.75 * s, ey, 0);
        }

        PartDef gear = Def(F, "Elbow_Gear_30T", "7075-T6 (SN)", Gold, "Large elbow gear, fixed to the forearm side. 2.5:1 reduction from the pinion.", delegate
        {
            Kit.Boss("30 tooth profile", Pl.Right, -4, 4, delegate { Teeth(30, 1.5, 0); });
            Kit.Thru("Axle bore", Pl.Right, delegate { Kit.Circ(0, 0, 5); });
        });
        Put(gear, 0, ey, 0);

        PartDef pinion = Def(F, "Elbow_Pinion_12T", "Brass", Gold, "Elbow motor's driving gear.", delegate
        {
            Kit.Boss("12 tooth profile", Pl.Right, -4, 4, delegate { Teeth(12, 1.5, 15); });
            Kit.Thru("Motor shaft bore", Pl.Right, delegate { Kit.Circ(0, 0, 2); });
        });
        Put(pinion, 0, ey, pz);

        PartDef motor = Def(F, "Elbow_Motor", "Plain Carbon Steel", Dark, "18 mm gearmotor that bends the elbow (envelope model).", delegate
        {
            Turned("Can and shaft", 360, 0, -20, 9, -20, 9, 0, 2, 0, 2, 10, 0, 10);
        });
        Put(motor, 6, ey, pz, YtoMinusX);
    }

    static double SocketR(double y) { return 49 + 13 * (-442 - y) / 138.0; }

    static void UpperArm()
    {
        const string F = "05_UpperArm_Socket";
        m3x16 = Screw("Screw_M3x16", 16);
        m3x16.Folder = F;
        PartDef rotator = Def(F, "UpperArm_RotatorDisc", "POM Acetal Copolymer", Gold, "Friction turntable so the forearm can be rotated inward or outward.", delegate { Disc("Disc", -328, -318, 32, 0); });
        Put(rotator, 0, 0, 0);
        PartDef tube = Def(F, "UpperArm_Tube", "6061 Alloy", Steel, "Structural pylon of the upper arm.", delegate { Disc("Tube", -430, -328, 20, 17); });
        Put(tube, 0, 0, 0);
        PartDef collar = Def(F, "UpperArm_ClampCollar", "6061 Alloy", Frame, "Split collar that clamps the tube; used at both ends.", delegate
        {
            Disc("Collar", -7, 7, 24, 20);
            Kit.Cut("Clamp slit", Pl.Top, -8, 8, delegate { Kit.Rect(18, -1.5, 26, 1.5); });
        });
        Put(collar, 0, -341, 0); Put(collar, 0, -417, 0);

        PartDef adapter = Def(F, "Socket_AdapterPlate", "7075-T6 (SN)", Frame, "Joins the socket to the tube.", delegate
        {
            Disc("Plate", -442, -430, 38, 0);
            Kit.Thru("Screw holes", Pl.Top, delegate { Kit.Circ(28, 0, 1.55); Kit.Circ(-28, 0, 1.55); Kit.Circ(0, 28, 1.55); Kit.Circ(0, -28, 1.55); });
        });
        Put(adapter, 0, 0, 0);
        Put(m3x16, 28, -430, 0); Put(m3x16, -28, -430, 0); Put(m3x16, 0, -430, 28); Put(m3x16, 0, -430, -28);

        PartDef socket = Def(F, "Socket_Shell", "PA Type 6", Skin, "Rigid cup that fits over the residual limb. A real one is moulded from a cast of the wearer.", delegate
        {
            Turned("Tapered cup", 360, 0, -442, 49, -442, 62, -580, 58, -580, 45, -448, 0, -448);
            Kit.Cut("Floor screw holes", Pl.Top, -449, -440, delegate { Kit.Circ(28, 0, 1.55); Kit.Circ(-28, 0, 1.55); Kit.Circ(0, 28, 1.55); Kit.Circ(0, -28, 1.55); });
        });
        Put(socket, 0, 0, 0);
        PartDef liner = Def(F, "Socket_Liner", "Silicon Rubber", Soft, "Soft sleeve against the skin, with windows for the two muscle sensors.", delegate
        {
            Turned("Liner cup", 360, 0, -448, 45, -448, 58, -580, 55, -580, 42, -451, 0, -451);
            Kit.Thru("Sensor windows", Pl.Right, delegate { Kit.Circ(0, -500, 7); });
        });
        Put(liner, 0, 0, 0);
        PartDef emg = Def(F, "EMG_Sensor", "AISI 304", Gold, "Electrode that picks up muscle signals; one over biceps, one over triceps.", delegate
        {
            Kit.Boss("Electrode puck", Pl.Right, -1.4, 1.4, delegate { Kit.Circ(0, 0, 6); });
        });
        Put(emg, 47.9, -500, 0); Put(emg, -47.9, -500, 0);

        PartDef strap = Def(F, "Socket_Strap", "Nylon 101", Dark, "Band that tightens the socket on the arm.", delegate
        {
            Turned("Band", 360, SocketR(-534), -534, SocketR(-534) + 2, -534, SocketR(-552) + 2, -552, SocketR(-552), -552);
        });
        Put(strap, 0, 0, 0);
        PartDef buckle = Def(F, "Strap_Buckle", "6061 Alloy", Steel, "Buckle for the socket strap.", delegate
        {
            Kit.Boss("Frame", Pl.Front, 61.4, 64.4, delegate { Kit.Rect(-12, -553, 12, -533); Kit.Rect(-8, -549, 8, -537); });
        });
        Put(buckle, 0, 0, 0);
    }
}
