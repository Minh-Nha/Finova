using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace GUI.Controls
{
    public static class LucideGeometries
    {
        private static readonly Dictionary<string, Geometry> _cache = new Dictionary<string, Geometry>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, string> _rawPathData = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        static LucideGeometries()
        {
            Register("alarm-clock", "AlarmClock", "M 4,13 A 8,8 0 1 0 20,13 A 8,8 0 1 0 4,13 M 12 9 V 13 L 14 15 M 5 3 L 2 6 M 19 3 L 22 6 M 6.38 18.7 L 4 21 M 17.64 18.67 L 20 21");
            Register("arrow-down-right", "ArrowDownRight", "m7 7 10 10 M17 7v10H7");
            Register("arrow-down", "ArrowDown", "M 12 5 V 19 M 19 12 L 12 19 L 5 12");
            Register("arrow-left-right", "ArrowLeftRight", "M 8 3 L 4 7 L 8 11 M 4 7 H 20 M 16 21 L 20 17 L 16 13 M 20 17 H 4");
            Register("arrow-right", "ArrowRight", "M 5 12 H 19 M 12 5 L 19 12 L 12 19");
            Register("arrow-up-down", "ArrowUpDown", "M 21 16 L 17 20 L 13 16 M 17 20 V 4 M 3 8 L 7 4 L 11 8 M 7 4 V 20");
            Register("arrow-up-right", "ArrowUpRight", "M7 7h10v10 M7 17 17 7");
            Register("arrow-up", "ArrowUp", "m5 12 7-7 7 7 M12 19V5");
            Register("banknote-arrow-down", "BanknoteArrowDown", "M 12 18 H 4 A 2,2 0 0 1 2,16 V 8 A 2,2 0 0 1 4,6 H 20 A 2,2 0 0 1 22,8 V 13 M 16 19 L 19 22 L 22 19 M 18 12 h.01 M 19 16 v 6 M 6 12 h.01 M 10,12 A 2,2 0 1 0 14,12 A 2,2 0 1 0 10,12");
            Register("banknote-arrow-up", "BanknoteArrowUp", "M 12 18 H 4 A 2,2 0 0 1 2,16 V 8 A 2,2 0 0 1 4,6 H 20 A 2,2 0 0 1 22,8 V 13 M 18 12 h.01 M 19 22 v -6 M 22 19 L 19 16 L 16 19 M 6 12 h.01 M 10,12 A 2,2 0 1 0 14,12 A 2,2 0 1 0 10,12");
            Register("banknote", "Banknote", "M 4,6 H 20 A 2,2 0 0 1 22,8 V 16 A 2,2 0 0 1 20,18 H 4 A 2,2 0 0 1 2,16 V 8 A 2,2 0 0 1 4,6 Z M 10,12 A 2,2 0 1 0 14,12 A 2,2 0 1 0 10,12 M6 12h.01M18 12h.01");
            Register("bell", "Bell", "M10.268 21a2 2 0 0 0 3.464 0 M3.262 15.326A1 1 0 0 0 4 17h16a1 1 0 0 0 .74-1.673C19.41 13.956 18 12.499 18 8A6 6 0 0 0 6 8c0 4.499-1.411 5.956-2.738 7.326");
            Register("bot", "Bot", "M12 8V4H8 M 6,8 H 18 A 2,2 0 0 1 20,10 V 18 A 2,2 0 0 1 18,20 H 6 A 2,2 0 0 1 4,18 V 10 A 2,2 0 0 1 6,8 Z M2 14h2 M20 14h2 M15 13v2 M9 13v2");
            Register("calendar-sync", "CalendarSync", "M 11 10 v 4 h 4 M 11 14 L 12.535 12.395 A 5,5 0 0 1 20.535 13.895 M 16 2 v 3 M 21 18 L 19.465 19.605 A 5,5 0 0 1 11.465 18.105 M 21 22 v -4 h -4 M 21 8.517 V 5 A 2,2 0 0 0 19,3 H 5 A 2,2 0 0 0 3,5 V 19 A 2,2 0 0 0 5,21 H 8.517 M 3 9 H 7 M 8 2 v 3");
            Register("calendar", "Calendar", "M8 2v3 M16 2v3 M 5,3 H 19 A 2,2 0 0 1 21,5 V 19 A 2,2 0 0 1 19,21 H 5 A 2,2 0 0 1 3,19 V 5 A 2,2 0 0 1 5,3 Z M3 9h18");
            Register("camera", "Camera", "M13.997 4a2 2 0 0 1 1.76 1.05l.486.9A2 2 0 0 0 18.003 7H20a2 2 0 0 1 2 2v9a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V9a2 2 0 0 1 2-2h1.997a2 2 0 0 0 1.759-1.048l.489-.904A2 2 0 0 1 10.004 4z M 9,13 A 3,3 0 1 0 15,13 A 3,3 0 1 0 9,13");
            Register("chart-column", "ChartColumn", "M3 3v16a2 2 0 0 0 2 2h16 M18 17V9 M13 17V5 M8 17v-3");
            Register("chart-pie", "ChartPie", "M21 12c.552 0 1.005-.449.95-.998a10 10 0 0 0-8.953-8.951c-.55-.055-.998.398-.998.95v8a1 1 0 0 0 1 1z M21.21 15.89A10 10 0 1 1 8 2.83");
            Register("check", "Check", "M20 6 9 17l-5-5");
            Register("check-check", "CheckCheck", "M 18 6 L 7 17 L 2 12 M 22 10 L 14.5 17.5 L 13 16");
            Register("chevron-down", "ChevronDown", "m6 9 6 6 6-6");
            Register("chevron-left", "ChevronLeft", "m15 18-6-6 6-6");
            Register("chevron-right", "ChevronRight", "m9 18 6-6-6-6");
            Register("chevron-up", "ChevronUp", "m18 15-6-6-6 6");
            Register("circle-alert", "CircleAlert", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M 12,8 L 12,12 M 12,16 L 12.01,16");
            Register("circle-check", "CircleCheck", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M 9 12 L 11 14 L 15 10");
            Register("circle-dollar-sign", "CircleDollarSign", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M 16 8 H 10 A 2,2 0 1 0 10 12 H 14 A 2,2 0 1 1 14 16 H 8 M 12 18 V 6");
            Register("circle-plus", "CirclePlus", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M8 12h8 M12 8v8");
            Register("circle-x", "CircleX", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M 15 9 L 9 15 M 9 9 L 15 15");
            Register("clipboard-copy", "ClipboardCopy", "M 9,2 H 15 A 1,1 0 0 1 16,3 V 5 A 1,1 0 0 1 15,6 H 9 A 1,1 0 0 1 8,5 V 3 A 1,1 0 0 1 9,2 Z M 8 4 H 6 A 2,2 0 0 0 4,6 V 20 A 2,2 0 0 0 6,22 H 18 A 2,2 0 0 0 20,20 V 18 M 16 4 H 18 A 2,2 0 0 1 20,6 V 10 M 21 14 H 11 M 15 10 L 11 14 L 15 18");
            Register("coins", "Coins", "M 2,8 A 6,6 0 1 0 14,8 A 6,6 0 1 0 2,8 M 18.09 10.37 A 6,6 0 1 1 10.34 18 M 7 6 H 8 V 10 M 16.71 13.88 L 17.41 14.29 L 19.41 10.83");
            Register("copy", "Copy", "M 10,8 H 20 A 2,2 0 0 1 22,10 V 20 A 2,2 0 0 1 20,22 H 10 A 2,2 0 0 1 8,20 V 10 A 2,2 0 0 1 10,8 Z M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2");
            Register("credit-card", "CreditCard", "M 4,5 H 20 A 2,2 0 0 1 22,7 V 17 A 2,2 0 0 1 20,19 H 4 A 2,2 0 0 1 2,17 V 7 A 2,2 0 0 1 4,5 Z M 2,10 L 22,10 M6 14h2");
            Register("dollar-sign", "DollarSign", "M 12,2 L 12,22 M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6");
            Register("download", "Download", "M 21 15 V 19 A 2,2 0 0 1 19,21 H 5 A 2,2 0 0 1 3,19 V 15 M 7 10 L 12 15 L 17 10 M 12 15 V 3");
            Register("eye-off", "EyeOff", "M 10.733 5.076 A 10.744,10.744 0 0 1 21.938 11.651 A 1,1 0 0 1 21.938 12.347 A 10.747,10.747 0 0 1 20.494 14.837 M 14.084 14.158 A 3,3 0 0 1 9.842 9.916 M 17.479 17.499 A 10.75,10.75 0 0 1 2.062 12.348 A 1,1 0 0 1 2.062 11.652 A 10.75,10.75 0 0 1 6.508 6.509 M 2 2 L 22 22");
            Register("eye", "Eye", "M2.062 12.348a1 1 0 0 1 0-.696 10.75 10.75 0 0 1 19.876 0 1 1 0 0 1 0 .696 10.75 10.75 0 0 1-19.876 0 M 9,12 A 3,3 0 1 0 15,12 A 3,3 0 1 0 9,12");
            Register("file-text", "FileText", "M6 22a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h8a2.4 2.4 0 0 1 1.704.706l3.588 3.588A2.4 2.4 0 0 1 20 8v12a2 2 0 0 1-2 2z M14 2v5a1 1 0 0 0 1 1h5 M10 9H8 M16 13H8 M16 17H8");
            Register("filter", "Filter", "M10 20a1 1 0 0 0 .553.895l2 1A1 1 0 0 0 14 21v-7a2 2 0 0 1 .517-1.341L21.74 4.67A1 1 0 0 0 21 3H3a1 1 0 0 0-.742 1.67l7.225 7.989A2 2 0 0 1 10 14z");
            Register("folder-open", "FolderOpen", "m6 14 1.5-2.9A2 2 0 0 1 9.24 10H20a2 2 0 0 1 1.94 2.5l-1.54 6a2 2 0 0 1-1.95 1.5H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h3.9a2 2 0 0 1 1.69.9l.81 1.2a2 2 0 0 0 1.67.9H18a2 2 0 0 1 2 2v2");
            Register("funnel", "Funnel", "M10 20a1 1 0 0 0 .553.895l2 1A1 1 0 0 0 14 21v-7a2 2 0 0 1 .517-1.341L21.74 4.67A1 1 0 0 0 21 3H3a1 1 0 0 0-.742 1.67l7.225 7.989A2 2 0 0 1 10 14z");
            Register("globe", "Globe", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20 M2 12h20");
            Register("hand", "Hand", "M18 11V6a2 2 0 0 0-2-2a2 2 0 0 0-2 2 M14 10V4a2 2 0 0 0-2-2a2 2 0 0 0-2 2v2 M10 10.5V6a2 2 0 0 0-2-2a2 2 0 0 0-2 2v8 M18 8a2 2 0 1 1 4 0v6a8 8 0 0 1-8 8h-2c-2.8 0-4.5-.86-5.99-2.34l-3.6-3.6a2 2 0 0 1 2.83-2.82L7 15");
            Register("history", "History", "M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8 M3 3v5h5");
            Register("hourglass", "Hourglass", "M5 22h14 M5 2h14 M17 22v-4.172a2 2 0 0 0-.586-1.414L12 12l-4.414 4.414A2 2 0 0 0 7 17.828V22 M7 2v4.172a2 2 0 0 0 .586 1.414L12 12l4.414-4.414A2 2 0 0 0 17 6.172V2");
            Register("inbox", "Inbox", "M 22,12 L 16,12 L 14,15 L 10,15 L 8,12 L 2,12 M5.45 5.11 2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6l-3.45-6.89A2 2 0 0 0 16.76 4H7.24a2 2 0 0 0-1.79 1.11z");
            Register("info", "Info", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M12 16v-4 M12 8h.01");
            Register("key-round", "KeyRound", "M2.586 17.414A2 2 0 0 0 2 18.828V21a1 1 0 0 0 1 1h3a1 1 0 0 0 1-1v-1a1 1 0 0 1 1-1h1a1 1 0 0 0 1-1v-1a1 1 0 0 1 1-1h.172a2 2 0 0 0 1.414-.586l.814-.814a6.5 6.5 0 1 0-4-4z M 16,7.5 A 0.5,0.5 0 1 0 17,7.5 A 0.5,0.5 0 1 0 16,7.5");
            Register("landmark", "Landmark", "M10 18v-7 M11.119 2.205a2 2 0 0 1 1.762 0l7.84 3.846A.5.5 0 0 1 20.5 7h-17a.5.5 0 0 1-.22-.949z M14 18v-7 M18 18v-7 M3 22h18 M6 18v-7");
            Register("laptop", "Laptop", "M18 5a2 2 0 0 1 2 2v8.526a2 2 0 0 0 .212.897l1.068 2.127a1 1 0 0 1-.9 1.45H3.62a1 1 0 0 1-.9-1.45l1.068-2.127A2 2 0 0 0 4 15.526V7a2 2 0 0 1 2-2z M20.054 15.987H3.946");
            Register("layers", "Layers", "M 12.83 2.18 A 2,2 0 0 0 11.17 2.18 L 2.6 6.08 A 1,1 0 0 0 2.6 7.91 L 11.18 11.82 A 2,2 0 0 0 12.84 11.82 L 21.42 7.91 A 1,1 0 0 0 21.42 6.08 Z M 22 17.65 L 12.83 21.81 A 2,2 0 0 1 11.17 21.81 L 2 17.65 M 22 12.65 L 12.83 16.81 A 2,2 0 0 1 11.17 16.81 L 2 12.65");
            Register("layout-dashboard", "LayoutDashboard", "M 4,3 H 9 A 1,1 0 0 1 10,4 V 11 A 1,1 0 0 1 9,12 H 4 A 1,1 0 0 1 3,11 V 4 A 1,1 0 0 1 4,3 Z M 15,3 H 20 A 1,1 0 0 1 21,4 V 7 A 1,1 0 0 1 20,8 H 15 A 1,1 0 0 1 14,7 V 4 A 1,1 0 0 1 15,3 Z M 15,12 H 20 A 1,1 0 0 1 21,13 V 20 A 1,1 0 0 1 20,21 H 15 A 1,1 0 0 1 14,20 V 13 A 1,1 0 0 1 15,12 Z M 4,16 H 9 A 1,1 0 0 1 10,17 V 20 A 1,1 0 0 1 9,21 H 4 A 1,1 0 0 1 3,20 V 17 A 1,1 0 0 1 4,16 Z");
            Register("lightbulb", "Lightbulb", "M15 14c.2-1 .7-1.7 1.5-2.5 1-.9 1.5-2.2 1.5-3.5A6 6 0 0 0 6 8c0 1 .2 2.2 1.5 3.5.7.7 1.3 1.5 1.5 2.5 M9 18h6 M10 22h4");
            Register("lock-keyhole", "LockKeyhole", "M 11,16 A 1,1 0 1 0 13,16 A 1,1 0 1 0 11,16 M 5,10 H 19 A 2,2 0 0 1 21,12 V 20 A 2,2 0 0 1 19,22 H 5 A 2,2 0 0 1 3,20 V 12 A 2,2 0 0 1 5,10 Z M7 10V7a5 5 0 0 1 10 0v3");
            Register("lock-open", "LockOpen", "M 5,11 H 19 A 2,2 0 0 1 21,13 V 20 A 2,2 0 0 1 19,22 H 5 A 2,2 0 0 1 3,20 V 13 A 2,2 0 0 1 5,11 Z M7 11V7a5 5 0 0 1 9.9-1");
            Register("lock", "Lock", "M 5,11 H 19 A 2,2 0 0 1 21,13 V 20 A 2,2 0 0 1 19,22 H 5 A 2,2 0 0 1 3,20 V 13 A 2,2 0 0 1 5,11 Z M7 11V7a5 5 0 0 1 10 0v4");
            Register("log-out", "LogOut", "m16 17 5-5-5-5 M21 12H9 M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4");
            Register("mail-open", "MailOpen", "M 21.2 8.4 C 21.7 8.78 22 9.37 22 10 V 20 A 2,2 0 0 1 20,22 H 4 A 2,2 0 0 1 2,20 V 10 C 2 9.37 2.3 8.78 2.8 8.4 L 10.8 2.4 A 2,2 0 0 1 13.2 2.4 Z M 22 10 L 13.03 15.7 A 1.94,1.94 0 0 1 10.97 15.7 L 2 10");
            Register("mail", "Mail", "m22 7-8.991 5.727a2 2 0 0 1-2.009 0L2 7 M 4,4 H 20 A 2,2 0 0 1 22,6 V 18 A 2,2 0 0 1 20,20 H 4 A 2,2 0 0 1 2,18 V 6 A 2,2 0 0 1 4,4 Z");
            Register("message-circle", "MessageCircle", "M2.992 16.342a2 2 0 0 1 .094 1.167l-1.065 3.29a1 1 0 0 0 1.236 1.168l3.413-.998a2 2 0 0 1 1.099.092 10 10 0 1 0-4.777-4.719");
            Register("minus", "Minus", "M5 12h14");
            Register("monitor", "Monitor", "M 4,3 H 20 A 2,2 0 0 1 22,5 V 15 A 2,2 0 0 1 20,17 H 4 A 2,2 0 0 1 2,15 V 5 A 2,2 0 0 1 4,3 Z M 8,21 L 16,21 M 12,17 L 12,21");
            Register("moon", "Moon", "M20.985 12.486a9 9 0 1 1-9.473-9.472c.405-.022.617.46.402.803a6 6 0 0 0 8.268 8.268c.344-.215.825-.004.803.401");
            Register("notebook-pen", "NotebookPen", "M13.4 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-7.4 M2 6h4 M2 10h4 M2 14h4 M2 18h4 M21.378 5.626a1 1 0 1 0-3.004-3.004l-5.01 5.012a2 2 0 0 0-.506.854l-.837 2.87a.5.5 0 0 0 .62.62l2.87-.837a2 2 0 0 0 .854-.506z");
            Register("octagon-alert", "OctagonAlert", "M12 16h.01 M12 8v4 M15.312 2a2 2 0 0 1 1.414.586l4.688 4.688A2 2 0 0 1 22 8.688v6.624a2 2 0 0 1-.586 1.414l-4.688 4.688a2 2 0 0 1-1.414.586H8.688a2 2 0 0 1-1.414-.586l-4.688-4.688A2 2 0 0 1 2 15.312V8.688a2 2 0 0 1 .586-1.414l4.688-4.688A2 2 0 0 1 8.688 2z");
            Register("pause", "Pause", "M 15,3 H 18 A 1,1 0 0 1 19,4 V 20 A 1,1 0 0 1 18,21 H 15 A 1,1 0 0 1 14,20 V 4 A 1,1 0 0 1 15,3 Z M 6,3 H 9 A 1,1 0 0 1 10,4 V 20 A 1,1 0 0 1 9,21 H 6 A 1,1 0 0 1 5,20 V 4 A 1,1 0 0 1 6,3 Z");
            Register("pencil-line", "PencilLine", "M 13 21 H 21 M 15 5 L 19 9 M 21.174 6.812 A 1,1 0 0 0 17.188 2.825 L 3.842 16.174 A 2,2 0 0 0 3.342 17.004 L 2.021 21.356 A 0.5,0.5 0 0 0 2.644 21.978 L 6.997 20.658 A 2,2 0 0 0 7.827 20.161 Z");
            Register("pencil", "Pencil", "M 21.174 6.812 A 1,1 0 0 0 17.188 2.825 L 3.842 16.174 A 2,2 0 0 0 3.342 17.004 L 2.021 21.356 A 0.5,0.5 0 0 0 2.644 21.978 L 6.997 20.658 A 2,2 0 0 0 7.827 20.161 Z M 15 5 L 19 9");
            Register("piggy-bank", "PiggyBank", "M11 17h3v2a1 1 0 0 0 1 1h2a1 1 0 0 0 1-1v-3a3.16 3.16 0 0 0 2-2h1a1 1 0 0 0 1-1v-2a1 1 0 0 0-1-1h-1a5 5 0 0 0-2-4V3a4 4 0 0 0-3.2 1.6l-.3.4H11a6 6 0 0 0-6 6v1a5 5 0 0 0 2 4v3a1 1 0 0 0 1 1h2a1 1 0 0 0 1-1z M16 10h.01 M2 8v1a2 2 0 0 0 2 2h1");
            Register("pin", "Pin", "M12 17v5 M9 10.76a2 2 0 0 1-1.11 1.79l-1.78.9A2 2 0 0 0 5 15.24V16a1 1 0 0 0 1 1h12a1 1 0 0 0 1-1v-.76a2 2 0 0 0-1.11-1.79l-1.78-.9A2 2 0 0 1 15 10.76V7a1 1 0 0 1 1-1 2 2 0 0 0 0-4H8a2 2 0 0 0 0 4 1 1 0 0 1 1 1z");
            Register("play", "Play", "M5 5a2 2 0 0 1 3.008-1.728l11.997 6.998a2 2 0 0 1 .003 3.458l-12 7A2 2 0 0 1 5 19z");
            Register("plus-circle", "PlusCircle", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M8 12h8 M12 8v8");
            Register("plus", "Plus", "M5 12h14 M12 5v14");
            Register("receipt-text", "ReceiptText", "M13 16H8 M14 8H8 M16 12H8 M4 3a1 1 0 0 1 1-1 1.3 1.3 0 0 1 .7.2l.933.6a1.3 1.3 0 0 0 1.4 0l.934-.6a1.3 1.3 0 0 1 1.4 0l.933.6a1.3 1.3 0 0 0 1.4 0l.933-.6a1.3 1.3 0 0 1 1.4 0l.934.6a1.3 1.3 0 0 0 1.4 0l.933-.6A1.3 1.3 0 0 1 19 2a1 1 0 0 1 1 1v18a1 1 0 0 1-1 1 1.3 1.3 0 0 1-.7-.2l-.933-.6a1.3 1.3 0 0 0-1.4 0l-.934.6a1.3 1.3 0 0 1-1.4 0l-.933-.6a1.3 1.3 0 0 0-1.4 0l-.933.6a1.3 1.3 0 0 1-1.4 0l-.934-.6a1.3 1.3 0 0 0-1.4 0l-.933.6a1.3 1.3 0 0 1-.7.2 1 1 0 0 1-1-1z");
            Register("refresh-cw", "RefreshCw", "M3 12a9 9 0 0 1 9-9 9.75 9.75 0 0 1 6.74 2.74L21 8 M21 3v5h-5 M21 12a9 9 0 0 1-9 9 9.75 9.75 0 0 1-6.74-2.74L3 16 M8 16H3v5");
            Register("repeat", "Repeat", "M 17 2 L 21 6 L 17 10 M 3 11 V 10 A 4,4 0 0 1 7,6 H 21 M 7 22 L 3 18 L 7 14 M 21 13 V 14 A 4,4 0 0 1 17,18 H 3");
            Register("search", "Search", "m21 21-4.34-4.34 M 3,11 A 8,8 0 1 0 19,11 A 8,8 0 1 0 3,11");
            Register("send-horizontal", "SendHorizontal", "M3.714 3.048a.498.498 0 0 0-.683.627l2.843 7.627a2 2 0 0 1 0 1.396l-2.842 7.627a.498.498 0 0 0 .682.627l18-8.5a.5.5 0 0 0 0-.904z M6 12h16");
            Register("settings", "Settings", "M9.671 4.136a2.34 2.34 0 0 1 4.659 0 2.34 2.34 0 0 0 3.319 1.915 2.34 2.34 0 0 1 2.33 4.033 2.34 2.34 0 0 0 0 3.831 2.34 2.34 0 0 1-2.33 4.033 2.34 2.34 0 0 0-3.319 1.915 2.34 2.34 0 0 1-4.659 0 2.34 2.34 0 0 0-3.32-1.915 2.34 2.34 0 0 1-2.33-4.033 2.34 2.34 0 0 0 0-3.831A2.34 2.34 0 0 1 6.35 6.051a2.34 2.34 0 0 0 3.319-1.915 M 9,12 A 3,3 0 1 0 15,12 A 3,3 0 1 0 9,12");
            Register("shield-check", "ShieldCheck", "M 20 13 C 20 18 16.5 20.5 12.34 21.95 A 1,1 0 0 1 11.67 21.94 C 7.5 20.5 4 18 4 13 V 6 A 1,1 0 0 1 5,5 C 7 5 9.5 3.8 11.24 2.28 A 1.17,1.17 0 0 1 12.76 2.28 C 14.51 3.81 17 5 19 5 A 1,1 0 0 1 20 6 Z M 9 12 L 11 14 L 15 10");
            Register("sliders-horizontal", "SlidersHorizontal", "M10 5H3 M12 19H3 M14 3v4 M16 17v4 M21 12h-9 M21 19h-5 M21 5h-7 M8 10v4 M8 12H3");
            Register("smartphone", "Smartphone", "M 7,2 H 17 A 2,2 0 0 1 19,4 V 20 A 2,2 0 0 1 17,22 H 7 A 2,2 0 0 1 5,20 V 4 A 2,2 0 0 1 7,2 Z M12 18h.01");
            Register("sparkles", "Sparkles", "M11.017 2.814a1 1 0 0 1 1.966 0l1.051 5.558a2 2 0 0 0 1.594 1.594l5.558 1.051a1 1 0 0 1 0 1.966l-5.558 1.051a2 2 0 0 0-1.594 1.594l-1.051 5.558a1 1 0 0 1-1.966 0l-1.051-5.558a2 2 0 0 0-1.594-1.594l-5.558-1.051a1 1 0 0 1 0-1.966l5.558-1.051a2 2 0 0 0 1.594-1.594z M20 2v4 M22 4h-4 M 2,20 A 2,2 0 1 0 6,20 A 2,2 0 1 0 2,20");
            Register("star", "Star", "M11.525 2.295a.53.53 0 0 1 .95 0l2.31 4.679a2.123 2.123 0 0 0 1.595 1.16l5.166.756a.53.53 0 0 1 .294.904l-3.736 3.638a2.123 2.123 0 0 0-.611 1.878l.882 5.14a.53.53 0 0 1-.771.56l-4.618-2.428a2.122 2.122 0 0 0-1.973 0L6.396 21.01a.53.53 0 0 1-.77-.56l.881-5.139a2.122 2.122 0 0 0-.611-1.879L2.16 9.795a.53.53 0 0 1 .294-.906l5.165-.755a2.122 2.122 0 0 0 1.597-1.16z");
            Register("tag", "Tag", "M12.586 2.586A2 2 0 0 0 11.172 2H4a2 2 0 0 0-2 2v7.172a2 2 0 0 0 .586 1.414l8.704 8.704a2.426 2.426 0 0 0 3.42 0l6.58-6.58a2.426 2.426 0 0 0 0-3.42z M 7,7.5 A 0.5,0.5 0 1 0 8,7.5 A 0.5,0.5 0 1 0 7,7.5");
            Register("tags", "Tags", "M13.172 2a2 2 0 0 1 1.414.586l6.71 6.71a2.4 2.4 0 0 1 0 3.408l-4.592 4.592a2.4 2.4 0 0 1-3.408 0l-6.71-6.71A2 2 0 0 1 6 9.172V3a1 1 0 0 1 1-1z M2 7v6.172a2 2 0 0 0 .586 1.414l6.71 6.71a2.4 2.4 0 0 0 3.191.193 M 10,6.5 A 0.5,0.5 0 1 0 11,6.5 A 0.5,0.5 0 1 0 10,6.5");
            Register("target", "Target", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M 6,12 A 6,6 0 1 0 18,12 A 6,6 0 1 0 6,12 M 10,12 A 2,2 0 1 0 14,12 A 2,2 0 1 0 10,12");
            Register("timer", "Timer", "M 10,2 L 14,2 M 12,14 L 15,11 M 4,14 A 8,8 0 1 0 20,14 A 8,8 0 1 0 4,14");
            Register("trash-2", "Trash2", "M10 11v6 M14 11v6 M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6 M3 6h18 M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2");
            Register("trash", "Trash", "M10 11v6 M14 11v6 M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6 M3 6h18 M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2");
            Register("trending-down", "TrendingDown", "M 2 7 L 8.5 13.5 L 13.5 8.5 L 22 17 M 16 17 H 22 V 11");
            Register("trending-up", "TrendingUp", "M 2 17 L 8.5 10.5 L 13.5 15.5 L 22 7 M 16 7 H 22 V 13");
            Register("triangle-alert", "TriangleAlert", "m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3 M12 9v4 M12 17h.01");
            Register("trophy", "Trophy", "M10 14.66V17a1 1 0 0 1-1 1 2 2 0 0 0-2 2v2 M14 14.66V17a1 1 0 0 0 1 1 2 2 0 0 1 2 2v2 M17.916 10H19.5A2.5 2.5 0 0 0 22 7.5V5a1 1 0 0 0-1-1h-3 M4 22h16 M6 9a6 6 0 0 0 12 0V3a1 1 0 0 0-1-1H7a1 1 0 0 0-1 1z M6.084 10H4.5A2.5 2.5 0 0 1 2 7.5V5a1 1 0 0 1 1-1h3");
            Register("user", "User", "M19 21v-2a4 4 0 0 0-4-4H9a4 4 0 0 0-4 4v2 M 8,7 A 4,4 0 1 0 16,7 A 4,4 0 1 0 8,7");
            Register("wallet", "Wallet", "M19 7V4a1 1 0 0 0-1-1H5a2 2 0 0 0 0 4h15a1 1 0 0 1 1 1v4h-3a2 2 0 0 0 0 4h3a1 1 0 0 0 1-1v-2a1 1 0 0 0-1-1 M3 5v14a2 2 0 0 0 2 2h15a1 1 0 0 0 1-1v-4");
            Register("x", "X", "M 18 6 L 6 18 M 6 6 L 18 18");
            Register("zap", "Zap", "M15.914 4a1.5 1.5 0 00-2.474-1.561l-9 9A1.5 1.5 0 005.5 14h4.002a.5.5 0 01.471.666L8.086 20a1.5 1.5 0 002.475 1.56l9-9A1.5 1.5 0 0018.5 10h-3.997a.5.5 0 01-.472-.667z");
            
            // Icon cho Danh mục Cố định & Khác
            Register("house", "House", "M 15 21 V 13 A 1,1 0 0 0 14,12 H 10 A 1,1 0 0 0 9,13 V 21 M 3 10 A 2,2 0 0 1 3.71,8.47 L 10.71,2.47 A 2,2 0 0 1 13.29,2.47 L 20.29,8.47 A 2,2 0 0 1 21,10 V 19 A 2,2 0 0 1 19,21 H 5 A 2,2 0 0 1 3,19 Z");
            Register("droplets", "Droplets", "M 7 16.3 C 9.2 16.3 11 14.47 11 12.25 C 11 11.09 10.43 9.99 9.29 9.06 S 7.29 6.75 7 5.3 C 6.71 6.75 5.86 8.14 4.71 9.06 S 3 11.1 3 12.25 C 3 14.47 4.8 16.3 7 16.3 Z M 12.56 6.6 A 10.97 10.97 0 0 0 14 3.02 C 14.5 5.52 16 7.92 18 9.52 S 21 13.02 21 15.02 A 6.98 6.98 0 0 1 9.09 19.99");
            Register("wifi", "Wifi", "M 12 20 h .01 M 2 8.82 A 15,15 0 0 1 22,8.82 M 5 12.859 A 10,10 0 0 1 19,12.859 M 8.5 16.429 A 5,5 0 0 1 15.5,16.429");
            Register("graduation-cap", "GraduationCap", "M 21.42 10.922 A 1,1 0 0 0 21.4,9.08 L 12.83 5.18 A 2,2 0 0 0 11.17 5.18 L 2.6 9.08 A 1,1 0 0 0 2.6,10.91 L 11.17 14.82 A 2,2 0 0 0 12.83 14.82 Z M 22 10 V 16 M 6 12.5 V 16 A 6,3 0 0 0 18,16 V 12.5");
            Register("calendar-clock", "CalendarClock", "M 21 7.5 V 6 A 2,2 0 0 0 19,4 H 5 A 2,2 0 0 0 3,6 V 20 A 2,2 0 0 0 5,22 H 8.5 M 16 2 V 6 M 8 2 V 6 M 3 10 H 5 M 17.5 17.5 L 16 16.25 V 14 M 10,16 A 6,6 0 1 0 22,16 A 6,6 0 1 0 10,16");
            Register("parking-circle", "ParkingCircle", "M 2,12 A 10,10 0 1 0 22,12 A 10,10 0 1 0 2,12 M 9 17 V 7 H 13 A 3,3 0 0 1 13,13 H 9");
            Register("receipt", "Receipt", "M 4 2 V 22 L 6 21 L 8 22 L 10 21 L 12 22 L 14 21 L 16 22 L 18 21 L 20 22 V 2 L 18 3 L 16 2 L 14 3 L 12 2 L 10 3 L 8 2 L 6 3 Z M 16 8 H 10 A 2,2 0 1 0 10,12 H 14 A 2,2 0 1 1 14,16 H 8 M 12 17.5 V 6.5");
            Register("utensils", "Utensils", "M 18 2 V 8 A 3,3 0 0 1 15,11 A 3,3 0 0 1 12,8 V 2 M 15 2 V 20 M 5 2 C 5 4.8 6.4 7.3 8.5 8.4 L 8 20 A 1,1 0 0 0 9,21 A 1,1 0 0 0 10,20 L 9.5 8.4 C 11.6 7.3 13 4.8 13 2 Z");
            Register("coffee", "Coffee", "M 10 2 V 4 M 14 2 V 4 M 6 2 V 4 M 16 8 A 1,1 0 0 1 17,9 V 17 A 4,4 0 0 1 13,21 H 7 A 4,4 0 0 1 3,17 V 9 A 1,1 0 0 1 4,8 H 18 A 4,4 0 1 1 18,16 H 17");
            Register("shopping-basket", "ShoppingBasket", "M 15 11 L 14 20 M 19 11 L 15 4 M 2 11 H 22 M 3.5 11 L 5.1 18.4 A 2,2 0 0 0 7.1,20 H 16.9 A 2,2 0 0 0 18.9,18.4 L 20.6 11 M 4.5 15.5 H 19.5 M 5 11 L 9 4 M 9 11 L 10 20");
            Register("shopping-bag", "ShoppingBag", "M 6 2 L 3 6 V 20 A 2,2 0 0 0 5,22 H 19 A 2,2 0 0 0 21,20 V 6 L 18 2 Z M 3 6 H 21 M 8,10 A 4,4 0 0 0 16,10");
            Register("car", "Car", "M 19 17 H 21 A 1,1 0 0 0 22,16 V 13 A 2,2 0 0 0 20.5,11.1 C 18.7 10.6 16 10 16 10 S 14.7 8.6 13.8 7.7 A 2,2 0 0 0 12,7 H 5 A 1.5,1.5 0 0 0 3.6,7.9 L 2.2 10.8 A 3.7,3.7 0 0 0 2,12 V 16 A 1,1 0 0 0 3,17 H 5 M 5,17 A 2,2 0 1 0 9,17 A 2,2 0 1 0 5,17 M 9 17 H 15 M 15,17 A 2,2 0 1 0 19,17 A 2,2 0 1 0 15,17");
            Register("fuel", "Fuel", "M 3 22 V 14 A 2,2 0 0 1 5,12 H 11 A 2,2 0 0 1 13,14 V 22 M 14 13 H 16 A 2,2 0 0 1 18,15 V 17 A 2,2 0 0 0 20,19 A 2,2 0 0 0 22,17 V 9.83 A 2,2 0 0 0 21.41,8.41 L 18 5 M 3 9 H 13 M 3 5 H 13 M 7 2 V 5 M 9 2 V 5");
            Register("heart-pulse", "HeartPulse", "M 19 14 C 20.49 12.54 22 10.79 22 8.5 A 5.5,5.5 0 0 0 16.5,3 C 14.74 3 13.5 3.5 12,5 C 10.5 3.5 9.26 3 7.5 3 A 5.5,5.5 0 0 0 2,8.5 C 2 10.8 3.5 12.55 5,14 L 12 21 Z M 3.22 12 H 9.5 L 10 11 L 12 15.5 L 14 8.5 L 15.5 12 H 20.77");
            Register("pill", "Pill", "M 10.5 20.5 L 20.5 10.5 A 4.95,4.95 0 1 0 13.5,3.5 L 3.5 13.5 A 4.95,4.95 0 1 0 10.5,20.5 Z M 8.5 8.5 L 15.5 15.5");
            Register("gamepad-2", "Gamepad2", "M 6 12 H 10 M 8 10 V 14 M 15 13 H 15.01 M 18 11 H 18.01 M 8,6 H 16 A 6,6 0 0 1 22,12 A 6,6 0 0 1 16,18 H 8 A 6,6 0 0 1 2,12 A 6,6 0 0 1 8,6 Z");
            Register("plane", "Plane", "M 17.8 19.2 L 16 11 L 19.5 7.5 C 21 6 21.5 4 21 3 C 20 2.5 18 3 16.5 4.5 L 13 8 L 4.8 6.2 A 1,1 0 0 0 3.7,6.7 L 3.4 7.2 A 1,1 0 0 0 3.7,8.5 L 9 12 L 7 15 H 4 L 3 16 L 6 18 L 8 21 L 9 20 V 17 L 12 15 L 15.5 20.3 A 1,1 0 0 0 16.8,20.6 L 17.3 20.4 A 1,1 0 0 0 17.8,19.2 Z");
            Register("shirt", "Shirt", "M 20.38 3.46 L 16 2 A 4,4 0 0 1 8,2 L 3.62 3.46 A 2,2 0 0 0 2.28,5.69 L 2.86 9.16 A 1,1 0 0 0 3.85,10 H 6 V 20 A 2,2 0 0 0 8,22 H 16 A 2,2 0 0 0 18,20 V 10 H 20.15 A 1,1 0 0 0 21.14,9.16 L 21.72 5.69 A 2,2 0 0 0 20.38,3.46 Z");
            Register("gift", "Gift", "M 4,8 H 20 A 1,1 0 0 1 21,9 V 11 A 1,1 0 0 1 20,12 H 4 A 1,1 0 0 1 3,11 V 9 A 1,1 0 0 1 4,8 Z M 12 8 V 21 M 19 12 V 19 A 2,2 0 0 1 17,21 H 7 A 2,2 0 0 1 5,19 V 12 M 7.5 8 A 2.5,2.5 0 0 1 7.5,3 A 4.8,8 0 0 1 12,8 A 4.8,8 0 0 1 16.5,3 A 2.5,2.5 0 0 1 16.5,8");
            Register("paw-print", "PawPrint", "M 9,4 A 2,2 0 1 0 13,4 A 2,2 0 1 0 9,4 M 16,8 A 2,2 0 1 0 20,8 A 2,2 0 1 0 16,8 M 18,16 A 2,2 0 1 0 22,16 A 2,2 0 1 0 18,16 M 9 10 A 5,5 0 0 1 14,15 V 18.5 A 3.5,3.5 0 0 1 7.16,19.545 L 4.46 16.84 A 3.5,3.5 0 0 1 5.5,10 Z");
            Register("ellipsis", "Ellipsis", "M 11,12 A 1,1 0 1 0 13,12 A 1,1 0 1 0 11,12 M 18,12 A 1,1 0 1 0 20,12 A 1,1 0 1 0 18,12 M 4,12 A 1,1 0 1 0 6,12 A 1,1 0 1 0 4,12");
            // Aliases
            Alias("delete", "trash");
            Alias("remove", "trash");
            Alias("edit", "pencil");
            Alias("add", "plus");
            Alias("close", "x");
            Alias("save", "check");
            Alias("sync", "refresh-cw");
            Alias("refresh", "refresh-cw");
            Alias("filter", "funnel");
        }

        private static void Register(string kebab, string pascal, string data)
        {
            _rawPathData[kebab] = data;
            if (!string.Equals(kebab, pascal, StringComparison.OrdinalIgnoreCase))
                _rawPathData[pascal] = data;
        }

        private static void Alias(string aliasKey, string targetKey)
        {
            if (_rawPathData.TryGetValue(targetKey, out var data))
            {
                _rawPathData[aliasKey] = data;
            }
        }

        public static Geometry? GetGeometry(string? kind)
        {
            if (string.IsNullOrWhiteSpace(kind)) return null;
            var normalized = kind.Trim();
            if (_cache.TryGetValue(normalized, out var cached)) return cached;

            if (_rawPathData.TryGetValue(normalized, out var data))
            {
                try
                {
                    var geom = Geometry.Parse(data);
                    if (geom.CanFreeze) geom.Freeze();
                    _cache[normalized] = geom;
                    return geom;
                }
                catch { }
            }
            return null;
        }
    }
}
