using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// Single source of truth for the English control-panel navigation.
/// Drawer menu, Home dashboard tiles and legacy sidebar are all built from
/// these nodes so the role (config_AdminsPrivileges) checks never drift apart.
/// Arabic Users pages reuse the same tree with localized labels.
/// </summary>
public class CP_AppMenuNode
{
    public string Key;
    public string Title;
    public string TitleAr;
    public string Description;
    public string DescriptionAr;
    public string Url;
    public string Icon;
    public bool IsGroup;
    public List<CP_AppMenuNode> Children = new List<CP_AppMenuNode>();
}

public static class CP_AppMenu
{
    private static bool P(bool[] privileges, int index)
    {
        if (privileges == null || index < 0 || index >= privileges.Length) { return false; }
        return Basic.bool_isTrue(privileges[index]);
    }

    private static CP_AppMenuNode Node(string key, string title, string titleAr, string description, string descriptionAr, string url, string icon)
    {
        CP_AppMenuNode n = new CP_AppMenuNode();
        n.Key = key;
        n.Title = title;
        n.TitleAr = titleAr;
        n.Description = description;
        n.DescriptionAr = descriptionAr;
        n.Url = url;
        n.Icon = icon;
        return n;
    }

    private static CP_AppMenuNode Group(string key, string title, string titleAr, string icon)
    {
        CP_AppMenuNode n = Node(key, title, titleAr, "", "", "", icon);
        n.IsGroup = true;
        return n;
    }

    /// <summary>Arabic/RTL sections of the control panel (Home + Users menu group + account password page).</summary>
    public static bool IsArabicPath(string currentPath)
    {
        string path = (currentPath ?? "").ToLowerInvariant();
        return path.Contains("/home/")
            || path.Contains("/users/")
            || path.Contains("/users-articles/")
            || path.Contains("/users-quizzes/")
            || path.Contains("/users-coinsupdates/")
            || path.Contains("/change-login/")
            || path.Contains("/change-password/");
    }

    public static string LocalTitle(CP_AppMenuNode node, bool arabic)
    {
        if (node == null) { return ""; }
        return arabic && !string.IsNullOrEmpty(node.TitleAr) ? node.TitleAr : node.Title;
    }

    public static string LocalDescription(CP_AppMenuNode node, bool arabic)
    {
        if (node == null) { return ""; }
        return arabic && !string.IsNullOrEmpty(node.DescriptionAr) ? node.DescriptionAr : node.Description;
    }

    public static string Icon(string key)
    {
        switch (key)
        {
            case "home":
                return "<path d=\"M3 11.5 12 4l9 7.5\"></path><path d=\"M5 10v10h14V10\"></path>";
            case "settings":
                return "<path d=\"M4 21v-7M4 10V3M12 21v-9M12 8V3M20 21v-5M20 12V3\"></path><path d=\"M1 14h6M9 8h6M17 16h6\"></path>";
            case "organizations":
                return "<path d=\"M3 21h18\"></path><path d=\"M5 21V7l7-4 7 4v14\"></path><path d=\"M9 21v-6h6v6\"></path><path d=\"M9 10h.01M15 10h.01\"></path>";
            case "admins":
                return "<path d=\"M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z\"></path><path d=\"M9 12l2 2 4-4\"></path>";
            case "categories":
                return "<rect x=\"3\" y=\"3\" width=\"7\" height=\"7\" rx=\"2\"></rect><rect x=\"14\" y=\"3\" width=\"7\" height=\"7\" rx=\"2\"></rect><rect x=\"3\" y=\"14\" width=\"7\" height=\"7\" rx=\"2\"></rect><rect x=\"14\" y=\"14\" width=\"7\" height=\"7\" rx=\"2\"></rect>";
            case "points":
                return "<path d=\"M6 9H4.5a2.5 2.5 0 0 1 0-5H6\"></path><path d=\"M18 9h1.5a2.5 2.5 0 0 0 0-5H18\"></path><path d=\"M4 22h16\"></path><path d=\"M10 14.66V17c0 .55-.47.98-.97 1.21C7.85 18.75 7 20.24 7 22\"></path><path d=\"M14 14.66V17c0 .55.47.98.97 1.21C16.15 18.75 17 20.24 17 22\"></path><path d=\"M18 2H6v7a6 6 0 0 0 12 0V2Z\"></path>";
            case "content":
                return "<path d=\"M12 2 2 7l10 5 10-5-10-5Z\"></path><path d=\"M2 17l10 5 10-5\"></path><path d=\"M2 12l10 5 10-5\"></path>";
            case "main":
                return "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"3\"></rect><path d=\"M3 9h18M9 21V9\"></path>";
            case "articles":
                return "<path d=\"M4 19.5A2.5 2.5 0 0 1 6.5 17H20\"></path><path d=\"M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z\"></path>";
            case "users":
                return "<path d=\"M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2\"></path><circle cx=\"9\" cy=\"7\" r=\"4\"></circle><path d=\"M23 21v-2a4 4 0 0 0-3-3.87\"></path><path d=\"M16 3.13a4 4 0 0 1 0 7.75\"></path>";
            case "users-list":
                return "<path d=\"M8 6h13M8 12h13M8 18h13\"></path><path d=\"M3 6h.01M3 12h.01M3 18h.01\"></path>";
            case "users-articles":
                return "<path d=\"M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z\"></path><path d=\"M14 2v6h6\"></path><path d=\"M9 15l2 2 4-4\"></path>";
            case "users-quizzes":
                return "<path d=\"M9 11l3 3L22 4\"></path><path d=\"M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11\"></path>";
            case "users-coins":
                return "<circle cx=\"12\" cy=\"12\" r=\"9\"></circle><path d=\"M12 7v10M9.5 9.5a2.5 2.5 0 0 1 5 0c0 1.4-1.1 2-2.5 2.5s-2.5 1.1-2.5 2.5a2.5 2.5 0 0 0 5 0\"></path>";
            case "tools":
                return "<path d=\"M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9\"></path><path d=\"M13.73 21a2 2 0 0 1-3.46 0\"></path>";
            case "notifications":
                return "<path d=\"M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9\"></path><path d=\"M13.73 21a2 2 0 0 1-3.46 0\"></path>";
            case "password":
                return "<path d=\"M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4\"></path>";
            case "logout":
                return "<path d=\"M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4\"></path><path d=\"M16 17l5-5-5-5\"></path><path d=\"M21 12H9\"></path>";
            default:
                return "<circle cx=\"12\" cy=\"12\" r=\"9\"></circle>";
        }
    }

    public static List<CP_AppMenuNode> GetGroups(bool[] privileges)
    {
        bool p1 = P(privileges, 1);
        bool p2 = P(privileges, 2);
        bool p3 = P(privileges, 3);
        bool p6 = P(privileges, 6);

        List<CP_AppMenuNode> groups = new List<CP_AppMenuNode>();

        if (p1 || p2)
        {
            CP_AppMenuNode g = Group("settings", "Settings", "الإعدادات", "settings");
            if (p1)
            {
                g.Children.Add(Node("organizations", "Organizations", "المؤسسات", "Manage church organizations and branches", "إدارة المؤسسات والفروع", "~/CP/en/Organizations/?T=1", "organizations"));
                g.Children.Add(Node("admins", "Admins", "المدراء", "Manage administrator accounts and access", "إدارة حسابات المدراء والصلاحيات", "~/CP/en/Admins/?T=1", "admins"));
            }
            g.Children.Add(Node("categories", "Categories", "التصنيفات", "Organize lessons and content categories", "تنظيم تصنيفات الدروس والمحتوى", "~/CP/en/Categories/?T=1", "categories"));
            if (p1)
            {
                g.Children.Add(Node("points", "Points Levels", "مستويات النقاط", "Configure points and rank levels", "ضبط النقاط ومستويات الترتيب", "~/CP/en/Points-Levels/?T=1", "points"));
            }
            groups.Add(g);
        }

        if (p2)
        {
            CP_AppMenuNode g = Group("content", "Content", "المحتوى", "content");
            g.Children.Add(Node("main", "Main", "الواجهة الرئيسية", "Manage home slots and featured content", "إدارة واجهات الصفحة الرئيسية والمحتوى المميز", "~/CP/en/CustomSlots-Articles/", "main"));
            g.Children.Add(Node("articles", "Articles", "المقالات", "Create and edit lessons and articles", "إنشاء وتعديل الدروس والمقالات", "~/CP/en/Articles/", "articles"));
            groups.Add(g);
        }

        if (p3 || p6)
        {
            CP_AppMenuNode g = Group("users", "Users", "المستخدمون", "users");
            g.Children.Add(Node("users-list", "List", "القائمة", "Browse users, coins and activity", "تصفح المستخدمين والعملات والنشاط", "~/CP/en/Users/?T=1", "users-list"));
            g.Children.Add(Node("users-articles", "Articles Visited", "المقالات التي تمت زيارتها", "Review articles opened by users", "مراجعة المقالات التي فتحها المستخدمون", "~/CP/en/Users-Articles/", "users-articles"));
            g.Children.Add(Node("users-quizzes", "Quizzes Answers", "إجابات الامتحانات", "Check quiz results and answers", "مراجعة نتائج الامتحانات والإجابات", "~/CP/en/Users-Quizzes/", "users-quizzes"));
            g.Children.Add(Node("users-coins", "Coins Used", "المكافآت", "Review rewards and coins activity", "مراجعة المكافآت وحركة العملات", "~/CP/en/Users-CoinsUpdates/", "users-coins"));
            groups.Add(g);
        }

        if (p1)
        {
            CP_AppMenuNode g = Group("tools", "Tools", "الأدوات", "tools");
            g.Children.Add(Node("notifications", "Notifications", "الإشعارات", "Send notifications to users", "إرسال الإشعارات للمستخدمين", "~/CP/en/ADs/", "notifications"));
            groups.Add(g);
        }

        return groups;
    }

    public static List<CP_AppMenuNode> GetAllItems(bool[] privileges)
    {
        List<CP_AppMenuNode> items = new List<CP_AppMenuNode>();
        List<CP_AppMenuNode> groups = GetGroups(privileges);
        for (int i = 0; i < groups.Count; i++)
        {
            items.AddRange(groups[i].Children);
        }
        return items;
    }

    /// <summary>Matches the current request directory against a menu URL.</summary>
    public static bool IsActive(string url, string currentPath)
    {
        if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(currentPath)) { return false; }
        string cleanUrl = url.Replace("~/", "/");
        int q = cleanUrl.IndexOf('?');
        if (q >= 0) { cleanUrl = cleanUrl.Substring(0, q); }
        string cleanPath = currentPath.Replace("\\", "/");
        int lastSlash = cleanPath.LastIndexOf('/');
        string dir = lastSlash >= 0 ? cleanPath.Substring(0, lastSlash + 1) : cleanPath + "/";
        return string.Equals(dir, cleanUrl, StringComparison.OrdinalIgnoreCase);
    }

    public static CP_AppMenuNode FindCurrent(bool[] privileges, string currentPath)
    {
        List<CP_AppMenuNode> items = GetAllItems(privileges);
        for (int i = 0; i < items.Count; i++)
        {
            if (IsActive(items[i].Url, currentPath)) { return items[i]; }
        }
        return null;
    }
}
