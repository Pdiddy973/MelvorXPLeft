using System;
using System.Collections.Generic;
using System.Reflection;
using GamesByMalcs.Melvor2.Components.Experience;
using GamesByMalcs.Melvor2.Components.Trackers;
using Godot;
using MelvorModLoader;

namespace XpLeft;

/// <summary>
/// Shows how much XP is left to the level goal next to the game's "time left to Level N" in the skill footer.
/// The goal is the level picked with the arrows, so changing it changes the XP shown.
/// </summary>
public class XpLeftMod : IMod
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly PropertyInfo? s_timeToLevel = typeof(TrackerExperienceView).GetProperty("TimeToLevel", Private);
    static readonly PropertyInfo? s_tracker = typeof(BaseTrackerRateView).GetProperty("Tracker", Private);
    static readonly PropertyInfo? s_container = typeof(TrackerExperienceView).GetProperty("TimeToLevelContainer", Private);

    const string LabelName = "XpLeftLabel";
    const string WidthMeta = "xp_left_width";
    const string OtherMeta = "xp_left_other_width";
    /// <summary>The XP text at its longest: past level 99 the XP to a goal has at most eight digits.</summary>
    const string Longest = "88,888,888 XP · ";
    /// <summary>Widths are rounded up to this step.</summary>
    const float WidthStep = 20;

    ModContext _ctx = null!;
    int _frame;
    readonly List<TrackerExperienceView> _views = new();
    readonly HashSet<string> _told = new();

    public void OnLoad(ModContext ctx)
    {
        _ctx = ctx;
        if (s_timeToLevel == null || s_tracker == null)
            ctx.Log("This game version's skill footer is not the one this mod knows: no XP will be shown.");
        ctx.Frame += Tick;
    }

    /// <summary>Every frame the text; once a second a fresh search for the footers.</summary>
    void Tick()
    {
        if (GameAccess.IsComputingOffline || s_timeToLevel == null || s_tracker == null) return;
        try
        {
            if (++_frame % 60 == 1) FindViews();
            foreach (TrackerExperienceView view in _views)
                if (GodotObject.IsInstanceValid(view)) Update(view);
        }
        catch (Exception e) { Once("the XP left could not be shown: " + e.Message); }
    }

    void FindViews()
    {
        _views.Clear();
        if (Engine.GetMainLoop() is SceneTree tree) Collect(tree.Root);
    }

    void Collect(Node node)
    {
        if (node is TrackerExperienceView view) { _views.Add(view); return; }
        foreach (Node child in node.GetChildren(includeInternal: true)) Collect(child);
    }

    /// <summary>
    /// A copy of the game's time label in the same place, showing the XP left followed by the game's own text.
    /// The game's label stays in the layout but is drawn see-through, so only the copy shows.
    /// </summary>
    void Update(TrackerExperienceView view)
    {
        if (s_timeToLevel!.GetValue(view) is not RichTextLabel time || time.GetParent() is not Node parent) return;
        var label = parent.GetNodeOrNull<RichTextLabel>(LabelName);
        if (label == null)
        {
            label = (RichTextLabel)time.Duplicate((int)(Node.DuplicateFlags.Groups | Node.DuplicateFlags.UseInstantiation));
            label.Name = LabelName;
            parent.AddChild(label);
            parent.MoveChild(label, time.GetIndex() + 1);
            time.SelfModulate = Colors.Transparent;
        }

        string xp = Text(s_tracker!.GetValue(view) as TrackerComponent);
        string text = xp + time.Text;
        if (label.Text != text) label.Text = text;
        Widen(view, label, time);
    }

    /// <summary>
    /// Gives the time and bar area one fixed width that fits the longest XP text ("88,888,888 XP · ") on top of
    /// the game's own width, so the bar does not move as the XP and time change. If a text is ever wider still,
    /// the width grows to fit it and stays there.
    /// </summary>
    void Widen(TrackerExperienceView view, RichTextLabel label, RichTextLabel time)
    {
        if (s_container?.GetValue(view) is not Control box || !box.IsVisibleInTree()) return;
        if (!box.HasMeta(WidthMeta))
        {
            if (box.Size.X <= 0) return;
            Font font = label.GetThemeFont("bold_font");
            int size = label.GetThemeFontSize("bold_font_size");
            float longest = font.GetStringSize(Longest, HorizontalAlignment.Left, -1, size).X;
            float other = Math.Max(box.CustomMinimumSize.X, box.Size.X) - time.GetContentWidth();
            box.SetMeta(OtherMeta, other);
            box.SetMeta(WidthMeta, Step(Math.Max(box.CustomMinimumSize.X, box.Size.X) + longest));
            Once("footer layout: " + Describe(box, 0));
        }
        float width = (float)box.GetMeta(WidthMeta).AsDouble();
        float needed = (float)box.GetMeta(OtherMeta).AsDouble() + label.GetContentWidth();
        if (needed > width)
        {
            width = Step(needed);
            box.SetMeta(WidthMeta, width);
        }
        if (Math.Abs(box.CustomMinimumSize.X - width) >= 1) box.CustomMinimumSize = new Vector2(width, box.CustomMinimumSize.Y);
    }

    static float Step(float width) => MathF.Ceiling(width / WidthStep) * WidthStep;

    /// <summary>One line per node under the time area (type, name, size), for the log when the layout needs a look.</summary>
    static string Describe(Node node, int depth)
    {
        string line = "\n" + new string(' ', depth * 2) + node.GetType().Name + " " + node.Name + (node is Control c ? $" {c.Size.X:0}x{c.Size.Y:0} min {c.CustomMinimumSize.X:0}" : "");
        if (depth > 3) return line;
        foreach (Node child in node.GetChildren()) line += Describe(child, depth + 1);
        return line;
    }

    /// <summary>"[b]12,345 XP[/b] ·" for the tracked skill's level goal, or "--" when there is no single skill.</summary>
    static string Text(TrackerComponent? tracker)
    {
        if (tracker == null || tracker.TrackedExperience.Count != 1) return "[b]-- XP[/b] · ";
        ExperienceComponent skill = tracker.TrackedExperience[0];
        double left = Math.Max(0, Math.Ceiling(skill.Table.GetXpForLevel(tracker.LevelGoal) - skill.Xp));
        return $"[b]{left:N0} XP[/b] · ";
    }

    void Once(string message)
    {
        if (_told.Add(message)) _ctx.Log(message);
    }
}
