namespace Deticio_IT202WM_ASSIGNMENT1_MIDTERM;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}
