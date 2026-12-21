using System.Windows;
using System.Windows.Controls;

namespace CCP.EditorNFe;

internal partial class SettingsWindow : Window
{
    public OperationalConfiguration? Confirmed { get; private set; }

    public SettingsWindow(Window owner, Validation current)
    {
        InitializeComponent();
        Owner = owner;
        Resources.MergedDictionaries.Add(owner.Resources);
        ControlInput.Text = OperationalPaths.Control;
        Store.ItemsSource = current.Stores;
        Store.SelectedItem = current.Configuration.Store;
        FolderInput.Text = current.Configuration.Xml;
        UpdateSelection();
        if (Store.SelectedItem == null && current.Configuration.Store != null)
            Hint.Text = $"Loja vigente {current.Configuration.Store} indisponível. Escolha outra ou cancele e revalide.";
    }

    private void UpdateSelection()
    {
        bool selected = Store.SelectedItem != null;
        Apply.IsEnabled = FolderInput.IsEnabled = RestoreButton.IsEnabled = selected;
        Hint.Text = selected ? "" : Store.Items.Count == 0 ?
            "Nenhuma loja disponível. Cancele e revalide o ambiente." : "Selecione uma loja.";
    }

    private void StoreChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateSelection();
        Restore(sender, e);
    }

    private void Restore(object sender, RoutedEventArgs e)
    {
        if (Store.SelectedItem is string store) FolderInput.Text = OperationalPaths.Xml(store);
    }

    private void Confirm(object sender, RoutedEventArgs e)
    {
        if (Store.SelectedItem is not string store) return;
        if (!OperationalPaths.ValidSyntax(FolderInput.Text))
        {
            Hint.Text = "Informe uma pasta local absoluta válida, por exemplo D:\\Exemplo\\XML.";
            FolderInput.Focus();
            return;
        }
        Confirmed = new(store, FolderInput.Text);
        DialogResult = true;
    }
}
