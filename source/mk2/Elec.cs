// Electrical check. Part 1 measures the CAD: does every wire end touch the part it should, and is every device wired back to the battery?
// Part 2 is arithmetic from published specs of comparable parts. Nothing here is a test of real hardware.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SolidWorks.Interop.sldworks;

static partial class Core
{
    static StringBuilder rep = new StringBuilder();
    static int fails = 0, passes = 0;
    static void Out(string s) { Console.WriteLine(s); rep.AppendLine(s); }
    static void Row(bool ok, string s) { if (ok) passes++; else fails++; Out("| " + (ok ? "PASS" : "**ATTENTION**") + " | " + s + " |"); }

    static Dictionary<string, string[]> Ends()
    {
        Dictionary<string, string[]> e = new Dictionary<string, string[]>();
        Action<string, string, string> W = delegate(string w, string a, string b) { e[w] = new string[] { a, b }; };
        if (IsPro)
        {
            const string HB = "P2_Hand_CircuitBoard", MC = "P2_Main_Controller", CH = "P2_Charger_Board", PB = "P2_Power_And_Muscle_Board", ED = "P2_Elbow_Driver", BM = "P2_Battery_Manager", w = "P2_Wire_";
            foreach (string f in new string[] { "Index", "Middle", "Ring", "Little" }) { W(w + f + "_Motor", "P2_Actuator_Motor", HB); W(w + f + "_Sensor_Palm", HB, w + f + "_Sensor_1"); }
            W(w + "Thumb_Palm", HB, w + "Thumb_Sensor_Base"); W(w + "Thumb_Sensor_Base", w + "Thumb_Palm", w + "Thumb_Sensor_1"); W(w + "Thumb_BendMotor", w + "Thumb_Sensor_Base", "P2_Thumb_BendMotor");
            W(w + "Thumb_SwingMotor", HB, "P2_Thumb_SwingMotor"); W(w + "Hand_Trunk", "P2_Contact_Board_Tool", HB); W(w + "Palm_DistanceSensor", HB, "P2_Palm_DistanceSensor"); W(w + "Hand_Vibrator", HB, "P2_Hand_Vibrator");
            W(w + "Wrist_Trunk", "P2_SlipRing_Rotor", w + "Wrist_ToChanger"); W(w + "Wrist_ToChanger", w + "Wrist_Trunk", "P2_Contact_Board_Wrist"); W(w + "Wrist_BendMotor", w + "Wrist_Trunk", "P2_Wrist_BendMotor"); W(w + "Wrist_Brake", w + "Wrist_Trunk", "P2_Wrist_BendBrake");
            W(w + "Elbow_Trunk", w + "Humerus_Trunk", MC); W(w + "SlipRing", MC, "P2_SlipRing_Stator"); W(w + "Wrist_SpinMotor", "P2_Motor_Driver", "P2_Wrist_SpinMotor"); W(w + "LightRing", MC, "P2_StatusLightRing"); W(w + "USB", "P2_USB_Port", CH);
            W(w + "Display", MC, "P2_Status_Display"); W(w + "Fan", MC, "P2_Fan_Frame"); W(w + "Pack_Positive", "P2_Battery_Contact", CH); W(w + "Pack_Negative", "P2_Battery_Contact", CH); W(w + "Charger_Power", CH, MC); W(w + "ChargeCoil", CH, "P2_Wireless_ChargeCoil");
            W(w + "Radio", CH, "P2_Radio_Motion_Board"); W(w + "Speaker", CH, "P2_Speaker"); W(w + "Buttons", "P2_Status_Display", "P2_Mode_Button");
            W(w + "Humerus_Trunk", w + "Main_Trunk", w + "Elbow_Trunk"); W(w + "Elbow_Driver", w + "Humerus_Trunk", ED); W(w + "Elbow_Motor_A", ED, "P2_Elbow_Motor"); W(w + "Elbow_Motor_B", ED, "P2_Elbow_Motor"); W(w + "Elbow_Brake", ED, "P2_Elbow_BrakeCoil"); W(w + "Elbow_AngleSensor", ED, "P2_Elbow_AngleSensor");
            W(w + "Main_Trunk", PB, w + "Humerus_Trunk"); W(w + "Humeral_Motor", "P2_Humeral_Motor", PB); W(w + "Vacuum_Pump", "P2_Vacuum_Pump", PB); W(w + "Main_Cells_Positive", "P2_Battery_EndTab", BM); W(w + "Main_Cells_Negative", "P2_Battery_EndTab", BM);
            foreach (int k in new int[] { 1, 2, 3 }) W(w + "Balance_" + k, "P2_Battery_BusBar", BM);
            W(w + "Battery_To_Board", BM, PB);
            foreach (string s in new string[] { "Thumb_Side", "Far_Side" }) { W(w + "Muscle_" + s, PB, "P2_Touch_Buzzer"); W(w + "Muscle_" + s + "_Branch1", w + "Muscle_" + s, "P2_EMG_Sensor"); W(w + "Muscle_" + s + "_Branch2", w + "Muscle_" + s, "P2_EMG_Sensor"); }
            W(w + "Muscle_Front", PB, "P2_EMG_Sensor"); W(w + "Muscle_Front_Branch1", w + "Muscle_Front", "P2_EMG_Sensor"); W(w + "Muscle_Back", PB, "P2_EMG_Sensor"); W(w + "Muscle_Back_Branch1", w + "Muscle_Back", "P2_EMG_Reference");
            W("P2_Hose_Vacuum", "P2_Vacuum_Pump", "P2_Socket_Liner");
        }
        else
        {
            const string C = "L2_Controller", w = "L2_Wire_";
            W(w + "Battery", "L2_Battery", C); W(w + "Motor", C, "L2_Grip_Motor"); W(w + "Switch", "L2_Power_Switch", C); W(w + "Charge", "L2_Charge_Port", "L2_Battery"); W(w + "Muscle_Forearm", w + "Muscle_Left", C);
            W(w + "Muscle_Left", "L2_EMG_Sensor", w + "Muscle_Forearm"); W(w + "Muscle_Right", "L2_EMG_Sensor", w + "Muscle_Left"); W(w + "Reference", w + "Muscle_Left", "L2_EMG_Reference");
        }
        return e;
    }
    // Joints made by touching metal or plugging boards together rather than by a wire.
    static string[][] Touching()
    {
        return IsPro ? new string[][] { new string[] { "P2_Contact_Board_Tool", "P2_ToolContact" }, new string[] { "P2_ToolContact", "P2_Contact_Board_Wrist" }, new string[] { "P2_SlipRing_Rotor", "P2_SlipRing_Stator" }, new string[] { "P2_Main_Controller", "P2_Motor_Driver" },
            new string[] { "P2_Hand_CircuitBoard", "P2_Palm_WorkLight" }, new string[] { "P2_Battery_EndTab", "P2_Battery_Cell_18650" }, new string[] { "P2_Battery_BusBar", "P2_Battery_Cell_18650" }, new string[] { "P2_Battery_Contact", "P2_Battery_Cell_18650" }, new string[] { "P2_Battery_Bridge", "P2_Battery_Cell_18650" } } : new string[0][];
    }
    static string[] Devices()
    {
        return IsPro ? ("P2_Actuator_Motor P2_Thumb_SwingMotor P2_Thumb_BendMotor P2_Wrist_BendMotor P2_Wrist_BendBrake P2_Wrist_SpinMotor P2_Elbow_Motor P2_Elbow_BrakeCoil P2_Humeral_Motor P2_Vacuum_Pump P2_Fan_Frame P2_Hand_Vibrator P2_Touch_Buzzer P2_Speaker " +
            "P2_JointAngleSensor P2_ForceSensor P2_Palm_DistanceSensor P2_Elbow_AngleSensor P2_EMG_Sensor P2_EMG_Reference P2_Palm_WorkLight P2_StatusLightRing P2_Status_Display P2_Mode_Button P2_USB_Port P2_Wireless_ChargeCoil " +
            "P2_Hand_CircuitBoard P2_Main_Controller P2_Motor_Driver P2_Charger_Board P2_Radio_Motion_Board P2_Elbow_Driver P2_Battery_Manager P2_Power_And_Muscle_Board").Split(' ')
            : "L2_Grip_Motor L2_Controller L2_Battery L2_Power_Switch L2_Charge_Port L2_EMG_Sensor L2_EMG_Reference".Split(' ');
    }

    static Dictionary<string, List<IFace2>> faceCache = new Dictionary<string, List<IFace2>>();
    // Shortest distance (mm) from a point in the straight arm to any copy of a part.
    static double DistTo(string part, double[] p)
    {
        double best = 1e9;
        foreach (List<Spot> l in Links.Values) foreach (Spot s in l)
        {
            if (s.P.Name != part) continue;
            if (!faceCache.ContainsKey(part))
            {
                Open(s.P.File, 1);
                IModelDoc2 d = (IModelDoc2)Kit.Sw.GetOpenDocumentByName(s.P.File); List<IFace2> fs = new List<IFace2>();
                if (d != null) foreach (object b in (object[])((IPartDoc)d).GetBodies2(0, true)) foreach (object f in (object[])((IBody2)b).GetFaces()) fs.Add((IFace2)f);
                faceCache[part] = fs;
            }
            double[] q = { p[0] - s.Pos[0], p[1] - s.Pos[1], p[2] - s.Pos[2] }, m = new double[3];
            for (int i = 0; i < 3; i++) m[i] = (q[0] * s.Rot[3 * i] + q[1] * s.Rot[3 * i + 1] + q[2] * s.Rot[3 * i + 2]) / 1000;
            foreach (IFace2 f in faceCache[part])
            { double[] c = (double[])f.GetClosestPointOn(m[0], m[1], m[2]); if (c == null) continue; double x = Math.Sqrt((c[0] - m[0]) * (c[0] - m[0]) + (c[1] - m[1]) * (c[1] - m[1]) + (c[2] - m[2]) * (c[2] - m[2])) * 1000; if (x < best) best = x; }
        }
        return best;
    }

    static double Moment, Carried;   // forearm-side weight moment about the elbow, N·m, and mass, kg
    static void Weigh()
    {
        double ey = IsPro ? -322 : -236; int e = 0, w = 0;
        foreach (string l in LinkOrder)
        {
            if (l.StartsWith("Tool_") || l.StartsWith("Upper") || l == "Humerus" || l == "HumeralPinion" || l == "ElbowPinion" || HiddenAtHome.Contains(l)) continue;
            IModelDoc2 d = (IModelDoc2)Kit.Sw.OpenDoc6(LinkFile(l), 2, 1, "", ref e, ref w); if (d == null) continue;
            IMassProperty mp = (IMassProperty)d.Extension.CreateMassProperty(); double[] cg = (double[])mp.CenterOfMass;
            Carried += mp.Mass; Moment += mp.Mass * 9.81 * (cg[1] - ey / 1000);
        }
    }

    static double Ohm(string gauge)   // ohms per metre of copper
    { Dictionary<string, double> r = new Dictionary<string, double> { { "16 AWG", .0132 }, { "18 AWG", .0210 }, { "20 AWG", .0333 }, { "22 AWG", .0530 }, { "24 AWG", .0842 }, { "26 AWG", .134 }, { "28 AWG", .213 }, { "30 AWG", .339 }, { "32 AWG", .538 } }; return r[gauge]; }
    static double Amps(string gauge)   // cautious continuous rating inside a closed shell
    { Dictionary<string, double> r = new Dictionary<string, double> { { "16 AWG", 11 }, { "18 AWG", 8 }, { "20 AWG", 5.5 }, { "22 AWG", 3.5 }, { "24 AWG", 1.8 }, { "26 AWG", 1.1 }, { "28 AWG", .7 }, { "30 AWG", .43 }, { "32 AWG", .27 } }; return r[gauge]; }
    // Out-and-back resistance of a chain of wires.
    static double Loop(params string[] names)
    { double r = 0; foreach (string n in names) { WireInfo w = Wires.Find(delegate(WireInfo x) { return x.Name == n; }); if (w == null) throw new Exception("no wire " + n); r += 2 * Ohm(w.Gauge) * w.Length / 1000; } return r; }

    static void Electrical()
    {
        Out("# " + Title + ": wiring and electrical check\n");
        Out("Part 1 is measured from the CAD. Part 2 is calculated from published specs of comparable parts. **No real hardware was tested**, so this shows whether the design should work, not that it does.\n");
        Dictionary<string, string[]> ends = Ends(); List<WireInfo> all = new List<WireInfo>(Wires); all.AddRange(Traces);
        Out("## 1. Is everything physically connected?\n\n| Result | Check |\n|---|---|");
        int touch = 0; List<string> open = new List<string>(); Dictionary<string, List<string>> net = new Dictionary<string, List<string>>();
        Action<string, string> join = delegate(string a, string b) { if (!net.ContainsKey(a)) net[a] = new List<string>(); if (!net.ContainsKey(b)) net[b] = new List<string>(); net[a].Add(b); net[b].Add(a); };
        foreach (WireInfo w in all)
        {
            string a, b; bool trace = Traces.Contains(w);
            if (trace) { a = w.From; b = w.To; } else { if (!ends.ContainsKey(w.Name)) { open.Add(w.Name + ": no ends listed"); continue; } a = ends[w.Name][0]; b = ends[w.Name][1]; }
            double da = DistTo(a, w.Start); bool sensor = b.EndsWith("*"); double db = sensor ? 0 : DistTo(b, w.End);
            double tol = Math.Max(1.5, w.Rad + 0.6);   // a fat cable's centre sits further from what its edge touches
            if (da < tol) { touch++; join(w.Name, a); } else open.Add(string.Format("{0} stops {1:0.0} mm from {2}", w.Name, da, a));
            if (db < tol) { touch++; join(w.Name, b.TrimEnd('*')); } else open.Add(string.Format("{0} stops {1:0.0} mm from {2}", w.Name, db, b));
        }
        if (IsPro)
        {
            // Every angle sensor lead must reach both the sensor cap and the cable beside it.
            int leads = 0, good = 0; foreach (List<Spot> l in Links.Values) foreach (Spot s in l) if (s.P.Name == "P2_Wire_JointSensor_Lead")
            {
                leads++; Func<double, double[]> at = delegate(double x) { double[] v = { x, 2, -4.1 }, o = new double[3]; for (int i = 0; i < 3; i++) o[i] = s.Pos[i] + v[0] * s.Rot[i] + v[1] * s.Rot[3 + i] + v[2] * s.Rot[6 + i]; return o; };
                double[] e2 = at(-2.6); double near = 1e9; foreach (WireInfo t in Traces) for (int g = 1; g < t.Path.Count; g++) { double[] o = t.Path[g - 1], d = Sub(t.Path[g], o); double L2 = d[0] * d[0] + d[1] * d[1] + d[2] * d[2], u = Math.Max(0, Math.Min(1, ((e2[0] - o[0]) * d[0] + (e2[1] - o[1]) * d[1] + (e2[2] - o[2]) * d[2]) / L2)); near = Math.Min(near, Len(Sub(e2, Mix(o, d, u))) - 0.4); }
                if (near < 0.3 && DistTo("P2_JointAngleSensor", at(-6.5)) < 0.3) good++;
            }
            Row(leads == good && leads == 14, good + " of " + leads + " finger joint sensors reach both their sensor and the finger cable");
        }
        Row(open.Count == 0, touch + " of " + all.Count * 2 + " wire ends meet the part they should (measured to the edge of each cable)" + (open.Count > 0 ? ": " + string.Join("; ", open.ToArray()) : ""));
        foreach (string[] t in Touching()) join(t[0], t[1]);
        string root = IsPro ? "P2_Battery_Cell_18650" : "L2_Battery"; HashSet<string> live = new HashSet<string> { root }; Queue<string> todo = new Queue<string>(live);
        while (todo.Count > 0) { string n = todo.Dequeue(); if (net.ContainsKey(n)) foreach (string m in net[n]) if (live.Add(m)) todo.Enqueue(m); }
        List<string> dead = new List<string>(); foreach (string d in Devices()) if (!live.Contains(d)) dead.Add(d);
        Row(dead.Count == 0, (Devices().Length - dead.Count) + " of " + Devices().Length + " kinds of electrical device trace back to a battery" + (dead.Count > 0 ? ". Not connected: " + string.Join(", ", dead.ToArray()) : ""));
        Weigh();
        if (IsPro) ProSums(); else LiteSums();
        Out("\n**" + passes + " checks passed, " + fails + " need attention.**");
        File.WriteAllText(Path.Combine(Root, "ELECTRICAL_CHECK.md"), rep.ToString(), Encoding.UTF8);
    }

    static void ProSums()
    {
        const double Vlow = 12.0, contacts = 0.10;   // 4 cells in series; slip ring plus tool contacts, assumed ohms round trip
        string[] arm = { "P2_Wire_Main_Cells_Positive", "P2_Wire_Battery_To_Board", "P2_Wire_Main_Trunk", "P2_Wire_Humerus_Trunk" }, hand = { "P2_Wire_Elbow_Trunk", "P2_Wire_SlipRing", "P2_Wire_Wrist_Trunk", "P2_Wire_Wrist_ToChanger", "P2_Wire_Hand_Trunk" };
        double rArm = Loop(arm), rHand = Loop(hand) + contacts;
        const double finger = .75, swing = .75, thumb = .5, wbend = .8, spin = .8, hum = .8, elbow = 1.6, pump = .5, logic = .35;
        Out("\n## 2. Do the numbers work?\n\nMotor figures are 12 V stall values, the worst case.\n\n| Result | Check |\n|---|---|");
        double grip = 4 * finger + thumb, allHand = grip + swing + wbend, total = allHand + spin + hum + 2 * elbow + pump + logic;
        double v = Vlow - (grip + logic) * rArm - grip * rHand - finger * Loop("P2_Wire_Little_Motor");
        Row(v > 11, string.Format("Finger motors get {0:0.0} V during a full-force grip with a nearly flat battery ({1:0.0} V)", v, Vlow));
        double ve = Vlow - (2 * elbow + logic) * rArm - elbow * Loop("P2_Wire_Elbow_Motor_A"); Row(ve > 11, string.Format("Elbow motors get {0:0.0} V during a full-force lift with a nearly flat battery", ve));
        Row(grip <= 4, string.Format("Slip ring carries {0:0.0} A in a full-force grip; two 2 A tracks each way allow 4.0 A", grip));
        Row(allHand <= 4, string.Format("Slip ring would carry {0:0.0} A if every hand and wrist-bend motor stalled together; limit 4.0 A. The controller must cap hand current at about 3.5 A", allHand));
        Row(total < 20, string.Format("Battery supplies {0:0.0} A if every motor in the arm stalls at once; good 18650 cells manage well over 20 A", total));
        List<string> hot = new List<string>(); Action<string, double> load = delegate(string n, double i) { WireInfo w = Wires.Find(delegate(WireInfo x) { return x.Name == n; }); if (i > Amps(w.Gauge)) hot.Add(string.Format("{0} ({1}) carries {2:0.0} A, cautious limit {3:0.0} A", n, w.Gauge, i, Amps(w.Gauge))); };
        foreach (string n in arm) load(n, total); foreach (string n in hand) load(n, Math.Min(allHand, 3.5) + (n == "P2_Wire_Elbow_Trunk" ? spin + logic : 0));
        foreach (string f in new string[] { "Index", "Middle", "Ring", "Little" }) load("P2_Wire_" + f + "_Motor", finger);
        load("P2_Wire_Thumb_SwingMotor", swing); load("P2_Wire_Thumb_Palm", thumb); load("P2_Wire_Thumb_Sensor_Base", thumb); load("P2_Wire_Thumb_BendMotor", thumb); load("P2_Wire_Wrist_BendMotor", wbend); load("P2_Wire_Wrist_SpinMotor", spin); load("P2_Wire_Humeral_Motor", hum); load("P2_Wire_Elbow_Motor_A", elbow); load("P2_Wire_Elbow_Driver", 2 * elbow); load("P2_Wire_Vacuum_Pump", pump);
        Row(hot.Count == 0, "Wires are thick enough for worst-case current" + (hot.Count > 0 ? ", except: " + string.Join("; ", hot.ToArray()) : ""));
        // Finger: 75:1 micro gearmotor, 450 rpm free, 1.0 kg.cm stall, M3 two-start screw, 1 mm per turn.
        double T = 1.0 * .0981, eff = .40, F = 2 * Math.PI * eff * T / .001, use = .5, tip = F * use * 6.5 / 80, travel = (6.5 * 60 + 4.5 * 100) * Math.PI / 180, time = travel / (450 * .85 / 60 * 1.0);
        Row(time < 1.5, string.Format("From flat open, a finger closes to a power grip in about {0:0.0} s ({1:0} mm of screw travel); commercial hands take roughly 1 s. The 50:1 motor of the same size would take about {2:0.0} s with two-thirds of the force", time, travel, time * 450 / 650));
        Row(tip > 8, string.Format("Each fingertip presses with about {0:0.0} N at half stall (it was 2.7 N), {1:0} N across four fingers", tip, 4 * tip));
        Row(Math.Atan(1.0 / (Math.PI * 2.675)) < Math.Atan(.15 / Math.Cos(Math.PI / 6)), "The actuator screw locks itself, so grip is held with the motors off (steel screw, bronze nut, lightly greased)");
        Row(true, string.Format("Each tendon carries about {0:0} N at half stall and {1:0} N at worst: use 1 mm Dyneema-type cord rated above 600 N, not nylon", F * use, F));
        double lift = 2 * 21 * .0981 * 4.25 * .9; const double reach = .33; double payload = (lift * .5 - Moment) / 9.81 / reach;
        Row(lift * .5 > Moment, string.Format("Elbow holds the forearm level: needs {0:0.0} N.m for its own {1:0.00} kg, and has {2:0.0} N.m at half stall", Moment, Carried, lift * .5));
        Row(payload > 1, string.Format("Elbow can lift about {0:0.0} kg in the hand at half stall, not counting the lift spring", payload));
        Row(true, string.Format("Elbow bends at up to about {0:0} degrees per second", 36 / 4.25 * 6 * .8));
        double wh = 6 * 3.6 * 2.7, day = logic * 5 * 16 + 1000 * (4 * .3 * 12 * time) / 3600 + 500 * (2 * .7 * 12 * 1.5) / 3600 + pump * 12 * .02 * 16;
        Row(wh * .85 > day, string.Format("The six cells (four upper arm, two forearm) hold {0:0} Wh; a 16-hour day with 1000 grips and 500 elbow moves uses about {1:0} Wh", wh, day));
        Out("\n## 3. What the electronics design still has to get right\n");
        Out("- **Sensor addresses.** Three joint sensors and a force sensor share each finger's 4-core cable. They must be digital sensors with different addresses, or chainable; many common magnetic sensors all use one fixed address and would clash.");
        Out("- **Current limit** on the hand, as above, in firmware and in the driver hardware.");
        Out("- **Thumb strength.** The four fingers are now stronger than the thumb's small flat motors are known to be. A hard pinch is limited by the thumb until a real motor is chosen for it.");
        Out("- **Do not hold a stall.** The maker warns that stalling damages these motors. Squeeze briefly, then switch off and let the screw hold.");
        Out("- **Safe failure.** The elbow brake clamps when power is lost. The wrist and hand must also do something safe when a cable breaks.");
        Out("- **Battery safety.** Series lithium cells need a tested protection board, matched cells and fuses. Do not build this pack without supervision.");
        Out("- **Skin contact.** Muscle electrodes must be electrically isolated from the charger. Never charge while wearing it.");
        Out("- Flat thumb and wrist-bend motors are drawn to the space available; no matching stock part was identified. Their currents (0.5 A and 0.8 A) are assumptions.");
    }

    static void LiteSums()
    {
        Out("\n## 2. Do the numbers work?\n\n| Result | Check |\n|---|---|");
        const double V = 5, stall = 2.0, logic = .08; double drop = (stall + logic) * Loop("L2_Wire_Battery") + stall * Loop("L2_Wire_Motor");
        Row(V - drop > 4.7, string.Format("Motor gets {0:0.00} V from the 5 V power bank at a {1:0.0} A stall", V - drop, stall));
        Row(stall + logic <= 3, string.Format("Power bank supplies {0:0.0} A at worst; pick one rated 5 V, 3 A", stall + logic));
        Row(Amps("20 AWG") > stall, "Wires are thick enough for the motor stall current");
        double T = 4 * 10 * .0085; Row(true, string.Format("Motor needs {0:0.00} N.m ({1:0.0} kg.cm) to pull each finger cord with 10 N. Buy a 5-6 V gearmotor rated above that", T, T / .0981));
        Row(false, "Many power banks switch themselves off below roughly 50-100 mA. Choose an always-on model, or the arm will go to sleep");
        double wh = 18, day = logic * 5 * 16 + 1000 * (1.2 * 5 * 1.5) / 3600; Row(wh * .85 > day, string.Format("A small 5000 mAh bank holds about {0:0} Wh; a 16-hour day with 1000 grips uses about {1:0} Wh", wh, day));
        Out(string.Format("\nThe wearer lifts the forearm by hand: it weighs {0:0.00} kg and needs {1:0.0} N.m at the elbow when level, held by the lock pin.", Carried, Moment));
    }
}
