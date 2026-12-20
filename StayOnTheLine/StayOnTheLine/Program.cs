namespace StayOnTheLine
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            StayOnTheLine.Systems.FontManager.EnsureLoaded();
            ApplicationConfiguration.Initialize();
            Application.Run(new LoadingForm());
        }
    }
}