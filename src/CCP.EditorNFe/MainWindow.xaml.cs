using System.Windows;
using System.Windows.Controls;
using System.Xml;

namespace CCP.EditorNFe;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, (string Control, string Folder)> paths = new();
    private readonly Dictionary<string, string> drafts = new();
    private DemoSession session = new();
    private DemoSession.Product? currentProduct;

    public MainWindow()
    {
        InitializeComponent();
        Store.ItemsSource = Enumerable.Range(1, 99).Select(n => n.ToString("00"));
        Store.SelectedIndex = 0;
        ShowScreen(Start, "Início da depuração");
    }

    private void ShowScreen(FrameworkElement page, string title)
    {
        foreach (UIElement child in Screens.Children)
            child.Visibility = child == page ? Visibility.Visible : Visibility.Collapsed;
        Heading.Text = title;
        PageScroll.ScrollToTop();
    }

    private void StoreChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Store.SelectedItem is not string store) return;
        StoreBadge.Text = $"Loja {store}";
        var location = paths.GetValueOrDefault(store, (Control: @"C:\TEMPOR\DEBUG.txt", Folder: $@"C:\ACBrMonitorPLUS{store}\XML\"));
        ControlPreview.Text = location.Control;
        FolderPreview.Text = location.Folder;
    }

    private void Configure(object sender, RoutedEventArgs e)
    {
        ControlInput.Text = ControlPreview.Text;
        FolderInput.Text = FolderPreview.Text;
        ShowScreen(Settings, "Configurações");
    }

    private void ApplySettings(object sender, RoutedEventArgs e)
    {
        paths[(string)Store.SelectedItem] = (ControlInput.Text, FolderInput.Text);
        ControlPreview.Text = ControlInput.Text;
        FolderPreview.Text = FolderInput.Text;
        Home(sender, e);
    }

    private void Home(object sender, RoutedEventArgs e) => ShowScreen(Start, "Início da depuração");

    private void Begin(object sender, RoutedEventArgs e)
    {
        WaitingPath.Text = FolderPreview.Text;
        ShowScreen(Waiting, "Aguardando XML");
    }

    private void Fail(object sender, RoutedEventArgs e)
    {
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
