using System.Data;
using System.Windows.Forms.DataVisualization.Charting;
using CRM_uygulamas.Services;

namespace CRM_uygulamas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            tpComplaints.Text = "Şikayet ve Öneriler";
            tpSales.Text = "Satış Analizleri";
            tpLeads.Text = "Lead Yönetimi";
            tpRFMAnalysis.Text = "RFM analizi";
            tpRFMData.Text = "RFM verileri";

            await LoadSituationsAsync();
            await LoadLoyalGroupsAsync();
            await LoadComplaintsSuggestionsAsync();
        }

        #region Complaints & Suggestions

        private async Task LoadSituationsAsync()
        {
            try
            {
                var data = await ComplaintService.GetSituationsAsync();
                cmbSituations.DisplayMember = "situation";
                cmbSituations.ValueMember = "situation_id";
                cmbSituations.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Durumlar yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadComplaintsSuggestionsAsync()
        {
            try
            {
                var data = await ComplaintService.GetComplaintsSuggestionsAsync();
                dgvComplaints.DataSource = data;
                dgvComplaints.ReadOnly = true;

                data.Columns["ticket_id"]!.ColumnName = "Şikayet Numarası";
                data.Columns["customer_name"]!.ColumnName = "Müşteri Adı";
                data.Columns["email"]!.ColumnName = "Müşteri E-mail";
                data.Columns["product_name"]!.ColumnName = "Ürün Adı";
                data.Columns["complaints_suggestions"]!.ColumnName = "Şikayet/Talep Açıklaması";
                data.Columns["situation"]!.ColumnName = "Şikayet Durumu";

                dgvComplaints.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veriler yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int GetSelectedTicketId()
        {
            if (dgvComplaints.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dgvComplaints.SelectedRows[0].Cells["Şikayet Numarası"].Value);
            }
            return -1;
        }

        private async void btnUpdateSituation_Click(object sender, EventArgs e)
        {
            if (cmbSituations.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir durum seçin.");
                return;
            }

            var ticketId = GetSelectedTicketId();
            if (ticketId == -1)
            {
                MessageBox.Show("Lütfen bir kayıt seçin.");
                return;
            }

            try
            {
                await ComplaintService.UpdateSituationAsync(ticketId, (int)cmbSituations.SelectedValue);
                MessageBox.Show("Durum başarıyla güncellendi.");
                await LoadComplaintsSuggestionsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme sırasında hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Sales Analysis

        private async void btnSalesByGender_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await SalesService.GetSalesByGenderAsync();
                chartSales.Series.Clear();
                chartSales.Titles.Clear();
                chartSales.Titles.Add("Satışların Cinsiyete Göre Dağılımları");

                var erkek = new Series("Erkek") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true };
                var kadin = new Series("Kadın") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true };
                var belirtilmemis = new Series("Belirtilmemiş") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true };

                chartSales.Series.Add(erkek);
                chartSales.Series.Add(kadin);
                chartSales.Series.Add(belirtilmemis);
                chartSales.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
                chartSales.ChartAreas[0].AxisX.Title = "Cinsiyetler";

                foreach (DataRow row in data.Rows)
                {
                    var genderId = Convert.ToInt32(row["gender_id"]);
                    var total = Convert.ToInt32(row["TotalSales"]);

                    if (genderId == 1)
                        kadin.Points.AddXY("Kadın", total);
                    else if (genderId == 2)
                        erkek.Points.AddXY("Erkek", total);
                    else
                        belirtilmemis.Points.AddXY("Belirtilmemiş", total);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Grafik yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnSalesByMonth_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await SalesService.GetMonthlySalesAsync();
                chartSales.Series.Clear();
                chartSales.Titles.Clear();
                chartSales.Titles.Add("Aylık Satış Miktarları");
                chartSales.ChartAreas[0].AxisX.Title = "Aylar";
                chartSales.ChartAreas[0].AxisY.Title = "Toplam Satış (Adet)";

                var colors = new List<Color>
                {
                    Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange, Color.Purple,
                    Color.Cyan, Color.Magenta, Color.Brown, Color.Gray, Color.Pink, Color.LightBlue
                };

                var index = 0;
                foreach (DataRow row in data.Rows)
                {
                    var yil = Convert.ToInt32(row["Year"]);
                    var ay = Convert.ToInt32(row["Month"]);
                    var toplamSatis = Convert.ToInt32(row["TotalSales"]);
                    var ayIsmi = new DateTime(yil, ay, 1).ToString("MMMM");

                    var series = new Series($"{ayIsmi} {yil}")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        Color = colors[index % colors.Count]
                    };

                    chartSales.Series.Add(series);
                    series.Points.AddXY($"{ayIsmi} {yil}", toplamSatis);
                    index++;
                }

                chartSales.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Grafik yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnSalesByAge_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await SalesService.GetSalesByAgeRangeAsync();
                chartSales.Series.Clear();
                chartSales.Titles.Clear();
                chartSales.Titles.Add("Satışların Yaş Aralığına Göre Dağılımları");
                chartSales.ChartAreas[0].AxisX.Title = "Yaş Aralıkları";

                var seriesMap = new Dictionary<string, Series>
                {
                    ["18-25"] = new Series("18-25 Yaş") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, Color = Color.Blue },
                    ["26-35"] = new Series("26-35 Yaş") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, Color = Color.Green },
                    ["36-45"] = new Series("36-45 Yaş") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, Color = Color.Red },
                    ["46-55"] = new Series("46-55 Yaş") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, Color = Color.Purple },
                    ["56+"] = new Series("56+ Yaş") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, Color = Color.Orange }
                };

                foreach (var s in seriesMap.Values)
                    chartSales.Series.Add(s);

                foreach (DataRow row in data.Rows)
                {
                    var aralik = row["AgeRange"]?.ToString() ?? string.Empty;
                    var total = Convert.ToInt32(row["TotalSales"]);

                    if (seriesMap.TryGetValue(aralik, out var series))
                        series.Points.AddXY(aralik, total);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Grafik yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnSalesByHobby_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await SalesService.GetCustomerHobbiesAsync();
                chartSales.Series.Clear();
                chartSales.Titles.Clear();
                chartSales.ChartAreas[0].AxisX.Title = "Hobiler";
                chartSales.Titles.Add("Müşterilerin ilgilendiği ürünler");

                foreach (DataRow row in data.Rows)
                {
                    var name = row["hobby_name"].ToString();
                    var count = Convert.ToInt32(row["PersonCount"]);
                    var series = chartSales.Series.Add(name);
                    series.Points.AddXY(name, count);
                    series.IsValueShownAsLabel = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Grafik yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAIAssistantSales_Click(object sender, EventArgs e)
        {
            MessageBox.Show("AI Asistan özelliği yakında eklenecektir.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Lead Management

        private async void btnSourceLead_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await LeadService.GetLeadsBySourceAsync();

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Veri bulunamadı.");
                    return;
                }

                var leadSources = new[] { "Reklam", "Referans", "Fuar", "Sosyal Medya" };
                chartLead.Series.Clear();

                foreach (var source in leadSources)
                {
                    var series = new Series(source)
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        XValueType = ChartValueType.String
                    };

                    var count = data.AsEnumerable()
                        .Count(r => r.Field<string>("leadsource_name") == source);

                    series.Points.AddXY(source, count);
                    chartLead.Series.Add(series);
                }

                chartLead.ChartAreas[0].AxisY.Title = "Lead Sayısı";
                chartLead.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
                chartLead.ChartAreas[0].AxisX.Title = "Lead Kaynakları";
                chartLead.Legends[0].Docking = Docking.Bottom;
                chartLead.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAgeLead_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await LeadService.GetLeadsByAgeAsync();

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Veri bulunamadı.");
                    return;
                }

                var ageGroups = new[] { "18-25", "26-35", "36-45", "46-60", "60+" };
                chartLead.Series.Clear();

                foreach (var group in ageGroups)
                {
                    var series = new Series(group)
                    {
                        ChartType = SeriesChartType.Column,
                        XValueType = ChartValueType.String,
                        IsValueShownAsLabel = true
                    };

                    var count = data.AsEnumerable()
                        .Count(r => r.Field<string>("age_group") == group);

                    series.Points.AddXY(group, count);
                    chartLead.Series.Add(series);
                }

                chartLead.ChartAreas[0].AxisY.Title = "Lead Sayısı";
                chartLead.Legends[0].Docking = Docking.Bottom;
                chartLead.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
                chartLead.ChartAreas[0].AxisX.Title = "Yaş Aralıkları";
                chartLead.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnGanderLead_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await LeadService.GetLeadsByGenderAsync();

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Veri bulunamadı.");
                    return;
                }

                var genders = new[] { "Male", "Female", "Other" };
                chartLead.Series.Clear();

                foreach (var gender in genders)
                {
                    var series = new Series(gender)
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        XValueType = ChartValueType.String
                    };

                    var count = data.AsEnumerable()
                        .Count(r => r.Field<string>("gender")?.Trim()
                            .Equals(gender, StringComparison.OrdinalIgnoreCase) == true);

                    series.Points.AddXY(gender, count);
                    chartLead.Series.Add(series);
                }

                chartLead.ChartAreas[0].AxisX.Title = "Cinsiyet";
                chartLead.ChartAreas[0].AxisY.Title = "Lead Sayısı";
                chartLead.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
                chartLead.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStatusLead_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await LeadService.GetLeadsByStatusAsync();

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Veri bulunamadı.");
                    return;
                }

                var statusNames = new[] { "Yeni", "Askıda", "Başarılı", "Başarısız", "İletişimde" };
                var statusIds = new[] { 301, 302, 303, 304, 305 };
                chartLead.Series.Clear();

                for (int i = 0; i < statusIds.Length; i++)
                {
                    var series = new Series(statusNames[i])
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        XValueType = ChartValueType.String
                    };

                    var count = data.AsEnumerable()
                        .Count(r => r.Field<int>("leadstatus_id") == statusIds[i]);

                    series.Points.AddXY(statusNames[i], count);
                    chartLead.Series.Add(series);
                }

                chartLead.ChartAreas[0].AxisX.Title = "Lead Durumları";
                chartLead.ChartAreas[0].AxisY.Title = "Lead Sayısı";
                chartLead.Legends[0].Docking = Docking.Bottom;
                chartLead.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAIAssistantLead_Click(object sender, EventArgs e)
        {
            MessageBox.Show("AI Asistan özelliği yakında eklenecektir.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region RFM Analysis

        private async void btnRfm_Click(object sender, EventArgs e)
        {
            try
            {
                await RFMService.CalculateRFMAsync();
                MessageBox.Show("RFM hesaplama ve veriler başarıyla güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRFMChard_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await RFMService.GetRFMChartDataAsync();

                if (data.Rows.Count == 0)
                {
                    MessageBox.Show("Veri bulunamadı.");
                    return;
                }

                chartLoyal.Series.Clear();
                chartLoyal.ChartAreas.Clear();
                chartLoyal.Titles.Clear();

                var chartArea = new ChartArea("LoyaltyArea");
                chartLoyal.ChartAreas.Add(chartArea);

                chartArea.AxisX.Title = "Müşteri Segmentleri";
                chartArea.AxisY.Title = "Müşteri Sayısı";
                chartLoyal.ChartAreas[0].AxisX.LabelStyle.Enabled = false;

                foreach (DataRow row in data.Rows)
                {
                    var name = row["loyal_name"].ToString();
                    var count = Convert.ToInt32(row["customer_count"]);

                    var series = new Series(name)
                    {
                        ChartType = SeriesChartType.Column,
                        XValueType = ChartValueType.String,
                        YValueType = ChartValueType.Int32,
                        IsValueShownAsLabel = true
                    };

                    series.Points.AddXY(name, count);
                    chartLoyal.Series.Add(series);
                }

                chartLoyal.Titles.Add("Loyalty Distribution by Name");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region RFM Data

        private async Task LoadLoyalGroupsAsync()
        {
            try
            {
                var data = await RFMService.GetLoyalGroupsAsync();
                cmbLoyalGroups.Items.Clear();

                foreach (DataRow row in data.Rows)
                    cmbLoyalGroups.Items.Add(row["loyal_name"]?.ToString() ?? string.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loyal gruplar yüklenirken hata oluştu: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbLoyalGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = cmbLoyalGroups.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selected))
            {
                txtSegmentDetails.Text = "Lütfen bir segment seçin.";
                return;
            }

            txtSegmentDetails.Text = segmentDescriptions.TryGetValue(selected, out var desc)
                ? desc
                : "Seçilen segment için açıklama bulunamadı.";
        }

        private async void btnLoadData1_Click(object sender, EventArgs e)
        {
            var selectedGroup = cmbLoyalGroups.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedGroup))
            {
                MessageBox.Show("Lütfen bir Loyal Group seçin!");
                return;
            }

            try
            {
                var data = await RFMService.GetRFMDataByLoyalGroupAsync(selectedGroup);
                dgvRFM.DataSource = data;

                if (segmentDescriptions.TryGetValue(selectedGroup, out var desc))
                    txtSegmentDetails.Text = desc;

                var stats = await RFMService.GetRFMStatsAsync(selectedGroup);
                lblRecencyAvg.Text = $"Recency Average: {stats.recencyAvg:0.00}";
                lblFrequencyAvg.Text = $"Frequency Average: {stats.frequencyAvg:0.00}";
                lblMonetaryAvg.Text = $"Monetary Average: {stats.monetaryAvg:0.00}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Segment Descriptions

        private static readonly Dictionary<string, string> segmentDescriptions = new()
        {
            ["Şampiyonlar"] =
                "Özellikler: En iyi müşterilerinizdir. Son zamanlarda alışveriş yapmış, sık ve yüksek harcamaları olan müşteriler.\n" +
                "Stratejiler:\n" +
                "- VIP etkinlik davetiyeleri gönderin.\n" +
                "- Kişiselleştirilmiş teşekkür mesajları ile sadakati ödüllendirin.\n" +
                "- Yeni ürün lansmanlarında özel erişim sağlayın.\n" +
                "- Sadakat programlarında ek avantajlar sunarak bu müşterilerin mutluluğunu koruyun.\n" +
                "- Tavsiye programlarıyla diğer müşterileri çekmelerini teşvik edin.",

            ["Sadık Müşteriler"] =
                "Özellikler: Sık alışveriş yapar, markanızla güçlü bir bağ kurmuşlardır.\n" +
                "Stratejiler:\n" +
                "- Özel sadakat indirimleri ve promosyonlar sunun.\n" +
                "- Yeni ürün veya hizmetleri ilk deneyimleme fırsatı verin.\n" +
                "- Onları marka elçisi olarak tanıtmak için teşvik edin.\n" +
                "- Ürün önerileri yaparak alışverişlerini daha kişisel hale getirin.\n" +
                "- Düzenli müşteri memnuniyeti anketleriyle geri bildirim alın.",

            ["Potansiyel Sadıklar"] =
                "Özellikler: Son zamanlarda alışveriş yapmaya başlamış, potansiyel olarak sadık hale gelebilecek müşteriler.\n" +
                "Stratejiler:\n" +
                "- İndirim kuponları veya ücretsiz gönderim teklifleri sunarak alışverişlerini artırın.\n" +
                "- E-posta yoluyla kişiselleştirilmiş öneriler gönderin.\n" +
                "- Sadakat programlarına katılmalarını teşvik edin.\n" +
                "- Alışveriş deneyimlerini iyileştirmek için düzenli iletişim kurun.",

            ["Yeni Müşteriler"] =
                "Özellikler: İlk kez alışveriş yapmış veya çok yeni müşterilerdir.\n" +
                "Stratejiler:\n" +
                "- Hoş geldin e-postası göndererek markayı tanıtın.\n" +
                "- İlk alışveriş sonrası teşekkür mesajları paylaşın.\n" +
                "- Gelecek alışverişlerde kullanılmak üzere indirim kuponu verin.\n" +
                "- Satın aldıkları ürünlere yönelik kullanım rehberleri veya öneriler sunun.\n" +
                "- Alışveriş deneyimleri hakkında geri bildirim isteyin.",

            ["Umut Vadedenler"] =
                "Özellikler: Yakın zamanda alışveriş yapmış, fakat sadık müşteriler kadar sık alışveriş yapmayanlar.\n" +
                "Stratejiler:\n" +
                "- Düzenli iletişimle onları markaya daha fazla bağlayın.\n" +
                "- Çapraz satış teklifleri ile sepet değerlerini artırın.\n" +
                "- Abonelik bazlı teklifler sunun (örneğin, aylık ürün paketleri).\n" +
                "- Onlara özel, sınırlı süreli kampanyalar düzenleyin.",

            ["İlgi Gerekenler"] =
                "Özellikler: Alışveriş sıklığı ve harcamaları düşüşte olan müşteriler.\n" +
                "Stratejiler:\n" +
                "- Alışverişlerine devam etmeleri için kişiselleştirilmiş indirimler sunun.\n" +
                "- İlgilendikleri ürünleri hedefleyen kampanyalar gönderin.\n" +
                "- Geri bildirim alarak sorunlarını anlamaya çalışın.\n" +
                "- Eski alışveriş geçmişlerine dayalı ürün önerileri yapın.",

            ["Uyumaya Yakınlar"] =
                "Özellikler: Yakında tamamen alışveriş yapmayı bırakabilecek müşteriler.\n" +
                "Stratejiler:\n" +
                "- \"Seni özledik\" kampanyaları düzenleyin.\n" +
                "- İlgi çekici e-posta başlıkları ve teklifler kullanarak dikkatlerini çekin.\n" +
                "- Sadakat programına katılmaları için cazip tekliflerle teşvik edin.\n" +
                "- Geçmiş satın alımlarıyla ilgili hatırlatıcılar gönderin.",

            ["Risk Altındakiler"] =
                "Özellikler: Uzun zamandır alışveriş yapmayan ve ilgisi azalan müşteriler.\n" +
                "Stratejiler:\n" +
                "- Özel geri kazanım kampanyaları (örneğin, %50 indirim).\n" +
                "- Telefon veya kişisel e-posta ile ulaşarak bağlantıyı güçlendirin.\n" +
                "- Onlara özel 'ilk dönüşte ekstra ödül' programları sunun.\n" +
                "- Daha kişisel ve duygusal bir iletişim dili kullanarak eski bağlılığı yeniden kazanın.",

            ["Kaybedilmemesi Gerekenler"] =
                "Özellikler: Önceki şampiyonlarınızdan olup uzun süredir alışveriş yapmıyorlar.\n" +
                "Stratejiler:\n" +
                "- Geçmişteki başarılarını vurgulayarak eski günlere dönüş kampanyaları sunun.\n" +
                "- Müşteri kaybını önlemek için özel teklifler ve kişisel iletişim.\n" +
                "- Onların neden ayrıldığını anlamak için anketler yapın.\n" +
                "- Eski alışkanlıklarını yeniden canlandırmak için hatırlatıcı e-postalar gönderin.",

            ["Kış Uykusunda Olanlar"] =
                "Özellikler: Çok uzun süredir alışveriş yapmayan düşük harcamalı müşteriler.\n" +
                "Stratejiler:\n" +
                "- Onlara 'yeniden hoş geldiniz' kampanyaları düzenleyin.\n" +
                "- Geçmişteki alışverişlerine özel öneriler yapın.\n" +
                "- Onları yeniden kazanmaya yönelik duygusal mesajlar ile kampanyalar hazırlayın.\n" +
                "- Geri kazanma çabalarının başarılı olmaması durumunda pazarlama kaynaklarını başka segmentlere kaydırın."
        };

        #endregion
    }
}
