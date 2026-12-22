using System.Windows;
using System.Windows.Controls;
using System.Xml;

namespace CCP.EditorNFe;

public partial class MainWindow : Window
{
    private readonly EnvironmentValidator validator;
    private Validation? current;
    private FrameworkElement? screen;
    private bool busy;
    private readonly Dictionary<string, string> drafts = new();
    private DemoSession session = new();
    private DemoSession.Product? currentProduct;

    public MainWindow() : this(new WindowsOperationalEnvironment()) { }

    internal MainWindow(IOperationalEnvironment environment)
    {
        InitializeComponent();
        validator = new(environment);
        ControlPreview.Text = OperationalPaths.Control;
        ShowScreen(Start, "Início da depuração");
        Loaded += InitializeEnvironment;
    }

    private async void InitializeEnvironment(object sender, RoutedEventArgs e)
    {
        Loaded -= InitializeEnvironment;
        await ValidateEnvironment(null);
    }

    private void ShowScreen(FrameworkElement page, string title)
    {
        screen = page;
        foreach (UIElement child in Screens.Children)
            child.Visibility = child == page ? Visibility.Visible : Visibility.Collapsed;
        Heading.Text = title;
        PageScroll.ScrollToTop();
        UpdateCommands();
    }

    private void UpdateCommands()
    {
        bool available = screen == Start && !busy && current != null;
        SettingsButton.IsEnabled = RefreshButton.IsEnabled = available;
        StartButton.IsEnabled = available && current!.Ready;
        RetryButton.IsEnabled = screen == ErrorPage && !busy;
        ErrorHome.IsEnabled = !busy;
    }

    private async Task<bool> ValidateEnvironment(OperationalConfiguration? configuration)
    {
        busy = true;
        UpdateCommands();
        Summary.Text = "Verificando ambiente…";
        try
        {
            current = await Task.Run(() => configuration == null ? validator.Start() : validator.Revalidate(configuration));
            var selected = current.Configuration;
            StorePreview.Text = selected.Store ?? "Não selecionada";
            StoreBadge.Text = selected.Store == null ? "Sem loja" : $"Loja {selected.Store}";
            FolderPreview.Text = selected.Xml;
            Summary.Text = current.Summary;
            DiagnosticText.Text = string.Join("\n\n", current.Details.Select(d => d.Display));
            Warning.Text = string.Join("\n", current.Details
                .Where(d => (d.Blocks && d.Resource is "Lojas" or "Loja e diretório ACBr" or "DEBUG.txt") ||
                    (selected.Store == null && !d.Required && !d.Result.Passed && d.Resource.Contains("INI")))
                .Select(d => $"{d.Resource}: {d.Result.Reason}"));
            Details.IsExpanded = !current.Ready;
            return current.Ready;
        }
        finally
        {
            busy = false;
            UpdateCommands();
        }
    }

    private async void Configure(object sender, RoutedEventArgs e)
    {
        if (busy || screen != Start || current == null) return;
        var settings = new SettingsWindow(this, current);
        busy = true;
        UpdateCommands();
        bool applied;
        try { applied = settings.ShowDialog() == true; }
        finally { busy = false; UpdateCommands(); }
        if (applied) await ValidateEnvironment(settings.Confirmed!);
    }

    private async void RefreshEnvironment(object sender, RoutedEventArgs e)
    {
        if (!busy && screen == Start && current != null)
            await ValidateEnvironment(current.Configuration);
    }

    private void Home(object sender, RoutedEventArgs e)
    {
        if (!busy) ShowScreen(Start, "Início da depuração");
    }

    private async void Begin(object sender, RoutedEventArgs e)
    {
        if (busy || current == null || (screen != Start && screen != ErrorPage)) return;
        if (!await ValidateEnvironment(current.Configuration))
        {
            if (screen == ErrorPage) ErrorFeedback.Text = Summary.Text + " Volte ao início para conferir o diagnóstico.\n" + Warning.Text;
            return;
        }
        WaitingPath.Text = current.Configuration.Xml;
        ShowScreen(Waiting, "Aguardando XML");
    }

    private void Fail(object sender, RoutedEventArgs e)
    {
        ErrorFeedback.Text = "";
        ErrorPath.Text = FolderPreview.Text;
        ShowScreen(ErrorPage, "Erro na simulação");
    }

    private void OpenEditor(object sender, RoutedEventArgs e)
    {
        currentProduct = null;
        drafts.Clear();
        session = new DemoSession();
        Model.Text = session.Model;
        Operation.Text = session.Operation;
        Notes.Text = session.Notes;
        OriginalXml.Text = session.OriginalXml;
        WorkingXml.Text = session.WorkingXml;
        ProductList.ItemsSource = session.Products.ToList();
        ProductList.SelectedIndex = 0;
        Tabs.SelectedIndex = 0;
        BackToEditor(sender, e);
    }

    private void RememberDraft()
    {
        if (currentProduct == null) return;
        if (currentProduct.Description == Description.Text)
            drafts.Remove(currentProduct.Number);
        else
            drafts[currentProduct.Number] = Description.Text;
    }

    private void SelectProduct(object sender, SelectionChangedEventArgs e)
    {
        RememberDraft();
        currentProduct = ProductList.SelectedItem as DemoSession.Product;
        if (currentProduct == null) return;
        ProductCode.Text = currentProduct.Code;
        Description.Text = drafts.GetValueOrDefault(currentProduct.Number, currentProduct.Description);
        ProductFeedback.Text = drafts.ContainsKey(currentProduct.Number) ? "Edição ainda não salva na sessão." : "";
    }

    private void SaveProduct(object sender, RoutedEventArgs e)
    {
        if (currentProduct == null) return;
        try
        {
            currentProduct.Description = XmlConvert.VerifyXmlChars(Description.Text);
        }
        catch (XmlException)
        {
            ProductFeedback.Text = "A descrição contém um caractere não permitido em XML.";
            return;
        }
        drafts.Remove(currentProduct.Number);
        WorkingXml.Text = session.WorkingXml;
        ProductFeedback.Text = "Edição salva apenas na sessão.";
    }

    private void ReviewChanges(object sender, RoutedEventArgs e)
    {
        RememberDraft();
        if (drafts.Count > 0)
        {
            Tabs.SelectedIndex = 2;
            ProductList.SelectedItem = ProductList.Items.Cast<DemoSession.Product>().First(p => drafts.ContainsKey(p.Number));
            ProductFeedback.Text = "Salve a edição deste item ou restaure a descrição antes de revisar.";
            Description.Focus();
            return;
        }
        var changes = session.Changes().ToList();
        ChangeList.ItemsSource = changes;
        ChangeCount.Text = changes.Count == 0 ? "Nenhum campo alterado." : $"Campos alterados: {changes.Count}";
        ShowScreen(Review, "Revisão final");
    }

    private void BackToEditor(object sender, RoutedEventArgs e) => ShowScreen(Editor, "Editor da NF-e");
    private void Finish(object sender, RoutedEventArgs e) => ShowScreen(Done, "Conclusão");
}
