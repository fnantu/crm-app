using System.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using CRM_uygulamas.Services;

namespace CRM.Linux;

public class ComplaintItem
{
    public int TicketNo { get; set; }
    public string Customer { get; set; } = "";
    public string Email { get; set; } = "";
    public string Product { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
}

public partial class MainWindow : Window
{
    private int? _selectedTicketId;

    public MainWindow()
    {
        InitializeComponent();

        btnUpdateSituation.Click += btnUpdateSituation_Click;
        btnSalesByGender.Click += btnLoadSales;
        btnSalesByMonth.Click += btnLoadSales;
        btnSalesByAge.Click += btnLoadSales;
        btnSalesByHobby.Click += btnLoadSales;
        btnAIAssistantSales.Click += (_, _) => _ = ShowMessage("Bilgi", "AI Asistan yakında");
        btnSourceLead.Click += btnLoadLead;
        btnAgeLead.Click += btnLoadLead;
        btnGanderLead.Click += btnLoadLead;
        btnStatusLead.Click += btnLoadLead;
        btnAIAssistantLead.Click += (_, _) => _ = ShowMessage("Bilgi", "AI Asistan yakında");
        btnRfm.Click += btnRfm_Click;
        btnRFMChard.Click += btnRFMChard_Click;
        btnLoadData1.Click += btnLoadData1_Click;
        cmbLoyalGroups.SelectionChanged += cmbLoyalGroups_SelectionChanged;
        lstComplaints.SelectionChanged += (_, _) =>
        {
            _selectedTicketId = (lstComplaints.SelectedItem as ComplaintItem)?.TicketNo;
        };
    }

    private async Task ShowMessage(string title, string msg)
    {
        try
        {
            var dlg = new Window
            {
                Title = title,
                Content = new TextBlock { Text = msg, Margin = new Thickness(20) },
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            await dlg.ShowDialog(this);
        }
        catch { }
    }

    private static TextBlock MakeCell(string text, int width = 120, bool bold = false)
        => new() { Text = text, Width = width, FontWeight = bold ? FontWeight.Bold : FontWeight.Normal, Margin = new(3, 1) };

    private static void FillPanel(StackPanel panel, DataTable data, params (string col, int width)[] columns)
    {
        panel.Children.Clear();

        var hdr = new StackPanel { Orientation = Orientation.Horizontal, Background = new SolidColorBrush(Color.Parse("#E0E0E0")) };
        foreach (var (col, w) in columns)
            hdr.Children.Add(MakeCell(col, w, true));
        panel.Children.Add(hdr);
        panel.Children.Add(new Border { BorderBrush = new SolidColorBrush(Color.Parse("#CCC")), BorderThickness = new(0, 1) });

        foreach (DataRow r in data.Rows)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (var (col, w) in columns)
            {
                var val = data.Columns.Contains(col) ? r[col]?.ToString() ?? "" : "";
                row.Children.Add(MakeCell(val, w));
            }
            panel.Children.Add(row);
            panel.Children.Add(new Border { BorderBrush = new SolidColorBrush(Color.Parse("#EEE")), BorderThickness = new(0, 0, 0, 1) });
        }

        panel.Children.Add(new TextBlock { Text = $"Toplam: {data.Rows.Count} kayıt", FontStyle = FontStyle.Italic, Margin = new(0, 5) });
    }

    // ─── INIT ────────────────────────────────────────

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        try
        {
            var sit = await ComplaintService.GetSituationsAsync();
            cmbSituations.Items.Clear();
            foreach (DataRow r in sit.Rows)
                cmbSituations.Items.Add(new ComboBoxItem { Content = r["situation"].ToString(), Tag = r["situation_id"] });
            if (cmbSituations.Items.Count > 0) cmbSituations.SelectedIndex = 0;

            var loyal = await RFMService.GetLoyalGroupsAsync();
            cmbLoyalGroups.Items.Clear();
            foreach (DataRow r in loyal.Rows)
                cmbLoyalGroups.Items.Add(new ComboBoxItem { Content = r["loyal_name"]?.ToString() ?? "" });
            if (cmbLoyalGroups.Items.Count > 0) cmbLoyalGroups.SelectedIndex = 0;

            var comp = await ComplaintService.GetComplaintsSuggestionsAsync();
            comp.Columns["ticket_id"]!.ColumnName = "Şikayet No";
            comp.Columns["customer_name"]!.ColumnName = "Müşteri";
            comp.Columns["email"]!.ColumnName = "Email";
            comp.Columns["product_name"]!.ColumnName = "Ürün";
            comp.Columns["complaints_suggestions"]!.ColumnName = "Açıklama";
            comp.Columns["situation"]!.ColumnName = "Durum";
            lstComplaints.ItemsSource = comp.AsEnumerable().Select(r => new ComplaintItem
            {
                TicketNo = Convert.ToInt32(r["Şikayet No"]),
                Customer = r["Müşteri"]?.ToString() ?? "",
                Email = r["Email"]?.ToString() ?? "",
                Product = r["Ürün"]?.ToString() ?? "",
                Description = r["Açıklama"]?.ToString() ?? "",
                Status = r["Durum"]?.ToString() ?? ""
            }).ToList();
        }
        catch (Exception ex)
        {
            await ShowMessage("Hata", $"Başlangıç hatası: {ex.Message}");
        }
    }

    // ─── TAB 1: UPDATE ───────────────────────────────

    private async void btnUpdateSituation_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (_selectedTicketId == null) { await ShowMessage("Uyarı", "Kayıt seçin."); return; }
            if (cmbSituations.SelectedItem is not ComboBoxItem si || si.Tag == null)
            { await ShowMessage("Uyarı", "Durum seçin."); return; }

            await ComplaintService.UpdateSituationAsync(_selectedTicketId.Value, (int)si.Tag);
            await ShowMessage("Başarılı", "Güncellendi.");

            var comp = await ComplaintService.GetComplaintsSuggestionsAsync();
            comp.Columns["ticket_id"]!.ColumnName = "Şikayet No";
            comp.Columns["customer_name"]!.ColumnName = "Müşteri";
            comp.Columns["email"]!.ColumnName = "Email";
            comp.Columns["product_name"]!.ColumnName = "Ürün";
            comp.Columns["complaints_suggestions"]!.ColumnName = "Açıklama";
            comp.Columns["situation"]!.ColumnName = "Durum";
            lstComplaints.ItemsSource = comp.AsEnumerable().Select(r => new ComplaintItem
            {
                TicketNo = Convert.ToInt32(r["Şikayet No"]),
                Customer = r["Müşteri"]?.ToString() ?? "",
                Email = r["Email"]?.ToString() ?? "",
                Product = r["Ürün"]?.ToString() ?? "",
                Description = r["Açıklama"]?.ToString() ?? "",
                Status = r["Durum"]?.ToString() ?? ""
            }).ToList();
        }
        catch (Exception ex) { await ShowMessage("Hata", ex.Message); }
    }

    // ─── TAB 2: SALES ────────────────────────────────

    private async void btnLoadSales(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (sender == btnSalesByGender)
            {
                var d = await SalesService.GetSalesByGenderAsync();
                var t = new DataTable();
                t.Columns.Add("Cinsiyet", typeof(string));
                t.Columns.Add("Toplam Satış", typeof(int));
                foreach (DataRow r in d.Rows)
                {
                    var gid = Convert.ToInt32(r["gender_id"]);
                    t.Rows.Add(gid == 1 ? "Kadın" : gid == 2 ? "Erkek" : "Belirtilmemiş",
                                Convert.ToInt32(r["TotalSales"]));
                }
                FillPanel(spSales, t, ("Cinsiyet", 150), ("Toplam Satış", 120));
            }
            else if (sender == btnSalesByMonth)
            {
                var d = await SalesService.GetMonthlySalesAsync();
                var t = new DataTable();
                t.Columns.Add("Ay", typeof(string));
                t.Columns.Add("Toplam Satış", typeof(int));
                foreach (DataRow r in d.Rows)
                {
                    var yil = Convert.ToInt32(r["Year"]);
                    var ay = Convert.ToInt32(r["Month"]);
                    t.Rows.Add(new DateTime(yil, ay, 1).ToString("MMMM yyyy"),
                                Convert.ToInt32(r["TotalSales"]));
                }
                FillPanel(spSales, t, ("Ay", 160), ("Toplam Satış", 120));
            }
            else if (sender == btnSalesByAge)
            {
                var d = await SalesService.GetSalesByAgeRangeAsync();
                var t = new DataTable();
                t.Columns.Add("Yaş Aralığı", typeof(string));
                t.Columns.Add("Toplam Satış", typeof(int));
                foreach (DataRow r in d.Rows)
                {
                    t.Rows.Add(r["AgeRange"]?.ToString() ?? "",
                                Convert.ToInt32(r["TotalSales"]));
                }
                FillPanel(spSales, t, ("Yaş Aralığı", 120), ("Toplam Satış", 120));
            }
            else if (sender == btnSalesByHobby)
            {
                var d = await SalesService.GetCustomerHobbiesAsync();
                var t = new DataTable();
                t.Columns.Add("Hobi", typeof(string));
                t.Columns.Add("Müşteri Sayısı", typeof(int));
                foreach (DataRow r in d.Rows)
                {
                    t.Rows.Add(r["hobby_name"]?.ToString() ?? "",
                                Convert.ToInt32(r["PersonCount"]));
                }
                FillPanel(spSales, t, ("Hobi", 150), ("Müşteri Sayısı", 120));
            }
        }
        catch (Exception ex) { await ShowMessage("Hata", ex.Message); }
    }

    // ─── TAB 3: LEAD ─────────────────────────────────

    private async void btnLoadLead(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (sender == btnSourceLead)
            {
                var raw = await LeadService.GetLeadsBySourceAsync();
                var t = new DataTable();
                t.Columns.Add("Kaynak"); t.Columns.Add("Lead Sayısı", typeof(int));
                foreach (var s in new[] { "Reklam", "Referans", "Fuar", "Sosyal Medya" })
                    t.Rows.Add(s, raw.AsEnumerable().Count(r => r.Field<string>("leadsource_name") == s));
                FillPanel(spLead, t, ("Kaynak", 150), ("Lead Sayısı", 120));
            }
            else if (sender == btnAgeLead)
            {
                var raw = await LeadService.GetLeadsByAgeAsync();
                var t = new DataTable();
                t.Columns.Add("Yaş Aralığı"); t.Columns.Add("Lead Sayısı", typeof(int));
                foreach (var g in new[] { "18-25", "26-35", "36-45", "46-60", "60+" })
                    t.Rows.Add(g, raw.AsEnumerable().Count(r => r.Field<string>("age_group") == g));
                FillPanel(spLead, t, ("Yaş Aralığı", 120), ("Lead Sayısı", 120));
            }
            else if (sender == btnGanderLead)
            {
                var raw = await LeadService.GetLeadsByGenderAsync();
                var t = new DataTable();
                t.Columns.Add("Cinsiyet"); t.Columns.Add("Lead Sayısı", typeof(int));
                foreach (var g in new[] { "Male", "Female", "Other" })
                    t.Rows.Add(g, raw.AsEnumerable().Count(r =>
                        r.Field<string>("gender")?.Trim().Equals(g, StringComparison.OrdinalIgnoreCase) == true));
                FillPanel(spLead, t, ("Cinsiyet", 120), ("Lead Sayısı", 120));
            }
            else if (sender == btnStatusLead)
            {
                var raw = await LeadService.GetLeadsByStatusAsync();
                var t = new DataTable();
                t.Columns.Add("Durum"); t.Columns.Add("Lead Sayısı", typeof(int));
                var names = new[] { "Yeni", "Askıda", "Başarılı", "Başarısız", "İletişimde" };
                var ids = new[] { 301, 302, 303, 304, 305 };
                for (var i = 0; i < ids.Length; i++)
                    t.Rows.Add(names[i], raw.AsEnumerable().Count(r => r.Field<int>("leadstatus_id") == ids[i]));
                FillPanel(spLead, t, ("Durum", 120), ("Lead Sayısı", 120));
            }
        }
        catch (Exception ex) { await ShowMessage("Hata", ex.Message); }
    }

    // ─── TAB 4: RFM ANALYSIS ─────────────────────────

    private async void btnRfm_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            await RFMService.CalculateRFMAsync();
            await ShowMessage("Başarılı", "RFM hesaplama tamam!");
        }
        catch (Exception ex) { await ShowMessage("Hata", ex.Message); }
    }

    private async void btnRFMChard_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var d = await RFMService.GetRFMChartDataAsync();
            if (d.Rows.Count == 0) { await ShowMessage("Bilgi", "Önce RFM güncelle."); return; }
            d.Columns["loyal_name"]!.ColumnName = "Segment";
            d.Columns["customer_count"]!.ColumnName = "Müşteri Sayısı";
            FillPanel(spRFMChart, d, ("Segment", 200), ("Müşteri Sayısı", 120));
        }
        catch (Exception ex) { await ShowMessage("Hata", ex.Message); }
    }

    // ─── TAB 5: RFM DATA ─────────────────────────────

    private void cmbLoyalGroups_SelectionChanged(object? sender, SelectionChangedEventArgs e) { }

    private async void btnLoadData1_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (cmbLoyalGroups.SelectedItem is not ComboBoxItem item || item.Content == null)
            { await ShowMessage("Uyarı", "Segment seçin."); return; }

            var g = item.Content.ToString()!;
            var d = await RFMService.GetRFMDataByLoyalGroupAsync(g);
            d.Columns["CustomerName"]!.ColumnName = "Müşteri Adı";
            d.Columns["PhoneNumber"]!.ColumnName = "Telefon Numarası";
            d.Columns["SegmentGroup"]!.ColumnName = "Segment Grubu";
            FillPanel(spRFMData, d, ("Müşteri Adı", 160), ("Email", 200), ("Telefon Numarası", 140), ("Segment Grubu", 140));

            var st = await RFMService.GetRFMStatsAsync(g);
            lblRecencyAvg.Text = $"Recency: {st.recencyAvg:0.00}";
            lblFrequencyAvg.Text = $"Frequency: {st.frequencyAvg:0.00}";
            lblMonetaryAvg.Text = $"Monetary: {st.monetaryAvg:0.00}";
        }
        catch (Exception ex) { await ShowMessage("Hata", ex.Message); }
    }
}
