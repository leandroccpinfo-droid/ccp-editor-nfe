using System.Diagnostics;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Threading;
using static CCP.EditorNFe.Tests.Program;
using static CCP.EditorNFe.Tests.SyntheticEnvironment;

namespace CCP.EditorNFe.Tests;

internal static class WindowTests
{
    private static MainWindow window = null!;

    public static void Run()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(app.Dispatcher));
        try
        {
            var empty = new SyntheticEnvironment();
            empty.Folders.Clear();
            Show(empty);
            Test("TA-12", window.IsVisible && !window.StartButton.IsEnabled && window.Warning.Text.Contains("Nenhum"));
            empty.Add("04");
            Refresh();
            Test("S15", window.StorePreview.Text == "Não selecionada");
            window.Close();

            var env = new SyntheticEnvironment();
            Show(env);
            Test("TD-01", window.Summary.Text.Contains("aprovado") && window.StorePreview.Text == "01" &&
                window.FolderPreview.Text == OperationalPaths.Xml("01") && window.StorePreview is TextBlock);
            Test("TB-07", window.ControlPreview.IsReadOnly && window.ControlPreview.Text == @"C:\TEMPOR\DEBUG.txt");
            Edit(dialog =>
            {
                Test("TD-02", (string)dialog.Store.SelectedItem == "01" &&
                    dialog.FolderInput.Text == window.FolderPreview.Text && !dialog.Store.IsEditable && dialog.Icon != null);
                Test("TB-08", dialog.ControlInput.IsReadOnly && dialog.ControlInput.Text == window.ControlPreview.Text);
                dialog.Store.SelectedItem = "04";
                Click(dialog, "Cancelar");
            });
            Test("TD-05", window.StorePreview.Text == "01" && env.Searches == 1);
            Edit(dialog => { dialog.FolderInput.Text = Custom; Click(dialog, "Cancelar"); });
            Test("TD-06", window.FolderPreview.Text == OperationalPaths.Xml("01"));
            Edit(dialog => { dialog.Store.SelectedItem = "04"; SystemCommands.CloseWindow(dialog); });
            Test("TD-07", window.StorePreview.Text == "01" && env.Searches == 1);
            Edit(dialog => { dialog.FolderInput.Text = Custom; Click(dialog.Apply); });
            Test("TD-04", window.FolderPreview.Text == Custom && window.StartButton.IsEnabled);
            Test("TC-16", env.Searches == 2);
            Edit(dialog =>
            {
                Click(dialog.RestoreButton);
                Test("TB-06", dialog.FolderInput.Text == OperationalPaths.Xml("01"));
                dialog.Close();
            });
            Edit(dialog =>
            {
                dialog.Store.SelectedItem = "04";
                bool changed = dialog.FolderInput.Text == OperationalPaths.Xml("04");
                dialog.Store.SelectedItem = "01";
                Test("S02", changed && dialog.FolderInput.Text == OperationalPaths.Xml("01"));
                dialog.Store.SelectedItem = "04";
                Click(dialog.Apply);
            });
            Test("TA-13", window.StoreBadge.Text == "Loja 04");
            Test("TD-03", window.StorePreview.Text == "04" && window.StartButton.IsEnabled);
            Test("TB-05", window.FolderPreview.Text == OperationalPaths.Xml("04"));
            Test("TB-09", window.ControlPreview.Text == @"C:\TEMPOR\DEBUG.txt");
            Edit(dialog =>
            {
                dialog.Store.SelectedItem = "01";
                env.Folders.Remove(OperationalPaths.Monitor("01"));
                Click(dialog.Apply);
            });
            Test("S03", !window.StartButton.IsEnabled && window.StorePreview.Text == "01");
            Test("TD-12", window.Details.IsExpanded && window.DiagnosticText.Text.Contains("Não verificado") &&
                window.DiagnosticText.Text.Contains("Falha: Caminho inexistente") && window.DiagnosticText.Text.Contains("Aprovado"));
            env.Add("01");
            Refresh();
            env.Control = Check.Fail("DEBUG.txt preexistente.");
            int before = env.Searches;
            Click(window.StartButton);
            Click(window.StartButton);
            Wait(() => window.RefreshButton.IsEnabled);
            Test("S10", env.Searches == before + 1);
            Test("TC-15", window.Start.IsVisible && !window.StartButton.IsEnabled && window.Warning.Text.Contains("DEBUG.txt"));
            env.Control = Check.Ok("Ausente.");
            Refresh();
            Simulate(env);
            Edit(dialog => { dialog.FolderInput.Text = Custom; Click(dialog.Apply); });
            window.Close();
            using var restart = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, "--nova-janela")
                { UseShellExecute = false, CreateNoWindow = true })!;
            if (!restart.WaitForExit(20000)) throw new TimeoutException("Reabertura do executor.");
            Test("TD-10", restart.ExitCode == 0);
            Test("TD-11", restart.ExitCode == 0);
            Test("TE-10", restart.ExitCode == 0);
        }
        finally { app.Shutdown(); }
    }

    internal static int FreshProcess()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(app.Dispatcher));
        var env = new SyntheticEnvironment { Ini = "[Empresa]\nLoja=04" };
        Show(env);
        bool fresh = env.Reads == 1 && window.StorePreview.Text == "04" &&
            window.FolderPreview.Text == OperationalPaths.Xml("04") && window.FolderPreview.Text != Custom;
        window.Close();
        app.Shutdown();
        return fresh ? 0 : 1;
    }

    private static void Simulate(SyntheticEnvironment env)
    {
        bool locked = true;
        var visited = new HashSet<string>();
        void CheckState(FrameworkElement page)
        {
            if (!page.IsVisible) throw new InvalidOperationException(page.Name);
            visited.Add(page.Name);
            locked &= !window.SettingsButton.IsEnabled && !window.SettingsButton.IsVisible;
            // Evento direto: verifica a guarda lógica mesmo sem botão acessível.
            Click(window.SettingsButton);
            locked &= window.OwnedWindows.Count == 0;
        }
        Click(window.StartButton);
        Wait(() => window.Waiting.IsVisible);
        CheckState(window.Waiting);
        Click(window, "Simular falha de leitura");
        CheckState(window.ErrorPage);
        env.Control = Check.Unknown("Não confirmado.");
        Click(window.RetryButton);
        Wait(() => window.RetryButton.IsEnabled);
        Test("S09", window.ErrorPage.IsVisible && window.ErrorFeedback.Text.Contains("bloqueado"));
        env.Control = Check.Ok("Ausente.");
        Click(window.RetryButton);
        Wait(() => window.Waiting.IsVisible);
        Click(window, "Cancelar");
        bool restored = window.SettingsButton.IsEnabled;
        Click(window.StartButton);
        Wait(() => window.Waiting.IsVisible);
        Click(window, "Simular chegada do XML");
        CheckState(window.Editor);
        var tabs = window.Tabs.Items.Cast<TabItem>().ToArray();
        foreach (var tab in tabs) tab.IsSelected = true;
        Test("TF-02", tabs.Select(t => t.Header.ToString()).SequenceEqual(
            ["Cabeçalho", "Tributações", "Produtos", "Informações adicionais", "XML bruto"]));
        window.Tabs.SelectedIndex = 2;
        var original = window.OriginalXml.Text;
        window.Description.Text = "Teste & revisão";
        window.ProductList.SelectedIndex = 1;
        window.ProductList.SelectedIndex = 0;
        Click(window, "Revisar alterações");
        Test("S12", window.Description.Text == "Teste & revisão" && window.Editor.IsVisible &&
            window.ProductFeedback.Text.Contains("Salve"));
        Click(window, "Salvar edição do produto");
        Click(window, "Revisar alterações");
        CheckState(window.Review);
        bool edit = window.ChangeList.Items.Count == 1 && window.OriginalXml.Text == original &&
            window.WorkingXml.Text.Contains("Teste &amp; revisão") && window.OriginalXml.IsReadOnly;
        Click(window, "Voltar ao editor");
        Click(window, "Revisar alterações");
        Click(window, "Simular gravação e liberação do ACBr");
        CheckState(window.Done);
        Click(window, "Nova simulação");
        Test("S11", locked && visited.Count == 5);
        Test("TD-08", locked);
        Test("TD-09", restored && window.SettingsButton.IsEnabled && window.Start.IsVisible);
        Test("TF-01", visited.Count == 5 && window.Start.IsVisible && modals > 0);
        Test("W01", edit && window.Icon != null && window.Width == 640 && window.Height == 460);
    }

    private static int modals;
    private static void Show(SyntheticEnvironment env)
    {
        window = new MainWindow(env) { ShowInTaskbar = false, ShowActivated = false, Opacity = 0, Width = 640, Height = 460 };
        window.Show();
        Wait(() => window.RefreshButton.IsEnabled);
    }

    private static void Refresh()
    {
        Click(window.RefreshButton);
        Wait(() => window.RefreshButton.IsEnabled);
    }

    private static void Edit(Action<SettingsWindow> operation)
    {
        window.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            var dialog = window.OwnedWindows.OfType<SettingsWindow>().Single();
            dialog.Opacity = 0;
            modals++;
            operation(dialog);
        });
        Click(window.SettingsButton);
        Wait(() => window.RefreshButton.IsEnabled);
    }

    private static void Wait(Func<bool> condition)
    {
        var timer = Stopwatch.StartNew();
        while (!condition())
        {
            if (timer.Elapsed.TotalSeconds > 10) throw new TimeoutException(window.Heading.Text);
            window.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { }));
            Thread.Sleep(2);
        }
    }

    private static void Click(DependencyObject parent, string content)
    {
        window.UpdateLayout();
        var button = Descendants(parent).OfType<Button>().Single(b => b.IsVisible && Equals(b.Content, content));
        if (button.IsCancel)
            ((IInvokeProvider)new ButtonAutomationPeer(button).GetPattern(PatternInterface.Invoke)!).Invoke();
        else Click(button);
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
        {
            yield return child;
            foreach (var descendant in Descendants(child)) yield return descendant;
        }
    }

    private static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
}
