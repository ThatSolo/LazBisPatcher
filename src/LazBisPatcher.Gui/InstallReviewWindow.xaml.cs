using System.Windows;
using LazBisPatcher.Core;

namespace LazBisPatcher.Gui;

public partial class InstallReviewWindow : Window
{
    // True when the player chose to back up and replace differing files.
    public bool ReplaceConflicts { get; private set; }
    private readonly bool replacing;

    public InstallReviewWindow(InstallPreview plan, string action)
    {
        InitializeComponent();
        var added = plan.Changes.Count(file => file.Action == "Add");
        var replaced = plan.Changes.Count(file => file.Action == "Replace");
        var conflicts = plan.Changes.Where(file => file.Action == "Conflict").ToArray();
        var canApply = conflicts.Length == 0;
        var unverifiedConflict = !canApply && plan.Installed is null;
        const string stop = "MacroQuest can stay open. Run /lua stop lazbis on every character using it. If this copy runs the background helper, also run /lua stop lazbis/bg on those characters.";

        Title = Heading.Text = canApply ? action : unverifiedConflict ? "Existing LazBis copy found" : "Review your existing LazBis files";
        Folder.Text = plan.Root;
        ConfirmButton.Content = action == "Review existing LazBis" ? "Verify LazBis" : action;

        if (canApply)
        {
            Summary.Text = (added, replaced) switch
            {
                (0, 0) => $"Your files match LazBis {plan.Release.Tag}. Confirm to record this version.",
                (0, _) => $"LazBis {plan.Release.Tag} will replace {FileCount(replaced)}.",
                (_, 0) => $"LazBis {plan.Release.Tag} will add {FileCount(added)}.",
                _ => $"LazBis {plan.Release.Tag} will add {FileCount(added)} and replace {FileCount(replaced)}."
            };
            if (plan.Official10Upgrade || plan.OfficialUpgrade) Summary.Text = "Official LazBis files recognized. " + Summary.Text;
            Guidance.Text = added + replaced == 0 ? "No LazBis files need to change." : stop;
        }
        else
        {
            replacing = true;
            Summary.Text = (conflicts.Length == 1 ? "One file differs" : $"{conflicts.Length} files differ") +
                " from any official LazBis release. It may contain your own edits or come from another copy. Nothing has changed yet.";
            Guidance.Text = stop + "\n\nBack up and replace saves the files marked Review to lazbis-backups in your MacroQuest folder, then installs ThatSolo's LazBis " +
                plan.Release.Tag + ". Your character data in resources\\lazbis.db and config is not touched." +
                (unverifiedConflict ? "\n\nIf this copy is a fork with its own database format, use a separate MacroQuest test copy instead." : "");
            ConfirmButton.Content = "Back up and replace";
            Details.IsExpanded = true;
        }

        FileList.Text = string.Join("\n", plan.Changes.OrderBy(file => file.Action != "Conflict")
            .Select(file => $"{(file.Action == "Conflict" ? "Review" : file.Action)}  {file.Path}"));
        Loaded += (_, _) => DismissButton.Focus();
    }

    private static string FileCount(int count) => count == 1 ? "1 file" : $"{count} files";

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        ReplaceConflicts = replacing;
        DialogResult = true;
    }
}
