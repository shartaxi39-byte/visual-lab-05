namespace Lab05.StudentRegistration;
internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new MainForm();
        if (args.Contains("--test")) form.Verify();
        else Application.Run(form);
    }
}