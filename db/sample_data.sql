-- CRM - Enhanced Sample Data with Varied RFM Distribution
-- Sales spread across 2024-2026 for proper RFM segmentation

DELETE FROM RFM_Table;
DELETE FROM Leads;
DELETE FROM Complaints_Suggestions_Table;
DELETE FROM Sales_Table;
DELETE FROM Customer_Table;
DELETE FROM Product_Table;
DELETE FROM Gender_Table;
DELETE FROM Hobby_Table;
DELETE FROM Situation_Table;
DELETE FROM LeadSource;
DELETE FROM LeadStatus;
DELETE FROM Loyal;

-- Reference tables
INSERT INTO Gender_Table (gender_id, gender_name) VALUES (1, 'Kadın'), (2, 'Erkek');

INSERT INTO Hobby_Table ([hobby _id], hobby_name) VALUES
(1, 'Teknoloji'), (2, 'Moda'), (3, 'Spor'), (4, 'Müzik'), (5, 'Seyahat');

INSERT INTO Situation_Table (situation_id, situation) VALUES
(1, 'Beklemede'), (2, 'Çözülmüş'), (3, 'Çözülemedi');

INSERT INTO LeadSource (leadsource_id, leadsource_name) VALUES
(101, 'Reklam'), (102, 'Referans'), (103, 'Fuar'), (104, 'Sosyal Medya');

INSERT INTO LeadStatus (leadstatus_id, leadstatus_name) VALUES
(301, 'Yeni'), (302, 'Askıda'), (303, 'Başarılı'), (304, 'Başarısız'), (305, 'İletişimde');

INSERT INTO Loyal (loyal_id, loyal_name) VALUES
(1, 'Şampiyonlar'), (2, 'Sadık Müşteriler'), (3, 'Potansiyel Sadıklar'),
(4, 'Yeni Müşteriler'), (5, 'Umut Vadedenler'), (6, 'İlgi Gerekenler'),
(7, 'Uyumaya Yakınlar'), (8, 'Risk Altındakiler'), (9, 'Kaybedilmemesi Gerekenler'),
(10, 'Kış Uykusunda Olanlar');

-- Products with varied prices for monetary differentiation
INSERT INTO Product_Table (product_id, product_name, product_price) VALUES
(1,  'Akıllı Telefon X',     25000),
(2,  'Dizüstü Bilgisayar Pro', 42000),
(3,  'Bluetooth Kulaklık',     2500),
(4,  'Akıllı Saat',            5000),
(5,  'Tablet 10"',             15000),
(6,  'Kablosuz Mouse',          800),
(7,  'Mekanik Klavye',         1500),
(8,  'USB-C Hub',              1200),
(9,  'Taşınabilir Şarj',        600),
(10, 'Monitör 27" 4K',         22000),
(11, 'Web Kamera HD',           3500),
(12, 'Oyun Koltuğu',           28000);

-- 25 Customers with varied profiles
INSERT INTO Customer_Table (customer_id, customer_name, email, phone_number, age, gender_id, hobby_id) VALUES
(1,  'Ali Yılmaz',     'ali.yilmaz@mail.com',     '555-1001', 32, 2, 1),
(2,  'Ayşe Demir',     'ayse.demir@mail.com',    '555-1002', 27, 1, 2),
(3,  'Mehmet Kaya',    'mehmet.kaya@mail.com',   '555-1003', 45, 2, 3),
(4,  'Zeynep Çelik',   'zeynep.celik@mail.com',  '555-1004', 22, 1, 4),
(5,  'Can Öztürk',     'can.ozturk@mail.com',    '555-1005', 38, 2, 5),
(6,  'Elif Koç',       'elif.koc@mail.com',      '555-1006', 29, 1, 1),
(7,  'Burak Şahin',    'burak.sahin@mail.com',   '555-1007', 41, 2, 3),
(8,  'Seda Arslan',    'seda.arslan@mail.com',   '555-1008', 34, 1, 2),
(9,  'Emre Yıldız',    'emre.yildiz@mail.com',   '555-1009', 19, 2, 4),
(10, 'İrem Aydın',     'irem.aydin@mail.com',    '555-1010', 26, 1, 5),
(11, 'Oğuzhan Polat',  'oguzhan.polat@mail.com', '555-1011', 52, 2, 1),
(12, 'Dilara Kurt',    'dilara.kurt@mail.com',   '555-1012', 23, 1, 2),
(13, 'Hakan Yalçın',   'hakan.yalcin@mail.com',  '555-1013', 47, 2, 5),
(14, 'Ceren Tok',      'ceren.tok@mail.com',     '555-1014', 31, 1, 3),
(15, 'Murat Ateş',     'murat.ates@mail.com',    '555-1015', 55, 2, 4),
(16, 'Buse Güneş',     'buse.gunes@mail.com',    '555-1016', 20, 1, 1),
(17, 'Kemal Özkan',    'kemal.ozkan@mail.com',   '555-1017', 36, 2, 2),
(18, 'Nazlı Eren',     'nazli.eren@mail.com',    '555-1018', 28, 1, 4),
(19, 'Tolga Sezer',    'tolga.sezer@mail.com',   '555-1019', 43, 2, 3),
(20, 'Pınar Oral',     'pinar.oral@mail.com',    '555-1020', 39, 1, 5),
(21, 'Serkan Dağ',     'serkan.dag@mail.com',    '555-1021', 48, 2, 1),
(22, 'Melis Tan',      'melis.tan@mail.com',     '555-1022', 25, 1, 2),
(23, 'Uğur Kılıç',     'ugur.kilic@mail.com',    '555-1023', 33, 2, 3),
(24, 'Aslı Karadeniz', 'asli.karadeniz@mail.com','555-1024', 30, 1, 4),
(25, 'Cemal Şen',      'cemal.sen@mail.com',     '555-1025', 60, 2, 5);

-- ===================================================================
-- SALES — Designed for proper RFM distribution
-- ===================================================================
-- Segment mapping:
-- Customers 1-5  → Champions  (recent, frequent, high)
-- Customers 6-8  → Loyal      (moderate recency, frequent)
-- Customers 9-10 → Potential  (recent, mid-freq)
-- Customers 11-12→ New        (very recent, 1-2 purchases)
-- Customers 13-14→ Promising  (recent, few purchases)
-- Customers 15-16→ Need Attn  (3+ months ago, mid-freq)
-- Customers 17-18→ AboutSleep (4+ months ago, few)
-- Customers 19-21→ AtRisk     (5+ months ago, 1-2 purchases)
-- Customer 22   → CantLose   (was champion, 6+ months inactive)
-- Customer 23-25→ Hibernating(8+ months, 1 purchase)
-- ===================================================================

INSERT INTO Sales_Table (sales_id, customer_id, product_id, amount, purchase_date) VALUES

-- Champions: Customer 1-5, recent + frequent + high-value
(1,  1,  1,  1, '2026-07-20'),
(2,  1,  10, 1, '2026-07-22'),
(3,  1,  3,  2, '2026-07-25'),
(4,  1,  2,  1, '2026-07-01'),
(5,  1,  8,  3, '2026-06-15'),
(6,  1,  12, 1, '2026-05-20'),
(7,  1,  4,  2, '2026-04-10'),
(8,  1,  6,  5, '2026-03-05'),
(9,  1,  1,  1, '2026-02-01'),
(10, 1,  7,  2, '2025-12-10'),

(11, 2,  2,  1, '2026-07-18'),
(12, 2,  5,  1, '2026-07-16'),
(13, 2,  1,  1, '2026-06-28'),
(14, 2,  10, 1, '2026-06-01'),
(15, 2,  3,  3, '2026-05-15'),
(16, 2,  8,  2, '2026-04-20'),
(17, 2,  12, 1, '2026-03-10'),
(18, 2,  4,  1, '2026-02-15'),

(19, 3,  12, 1, '2026-07-15'),
(20, 3,  2,  1, '2026-07-10'),
(21, 3,  5,  1, '2026-06-20'),
(22, 3,  10, 1, '2026-05-25'),
(23, 3,  1,  1, '2026-05-01'),
(24, 3,  3,  2, '2026-04-05'),
(25, 3,  7,  3, '2026-03-01'),

(26, 4,  1,  2, '2026-07-21'),
(27, 4,  4,  3, '2026-07-14'),
(28, 4,  2,  1, '2026-07-04'),
(29, 4,  5,  1, '2026-06-10'),
(30, 4,  10, 1, '2026-05-05'),
(31, 4,  3,  4, '2026-04-01'),
(32, 4,  8,  2, '2026-03-15'),
(33, 4,  12, 1, '2026-02-20'),
(34, 4,  6,  3, '2026-01-10'),

(35, 5,  2,  1, '2026-07-23'),
(36, 5,  1,  1, '2026-07-12'),
(37, 5,  10, 1, '2026-06-22'),
(38, 5,  4,  2, '2026-05-30'),
(39, 5,  5,  1, '2026-04-15'),
(40, 5,  3,  2, '2026-03-20'),

-- Loyal Customers 6-8: moderate recency, 5-6 purchases each
(41, 6,  3,  3, '2026-06-25'),
(42, 6,  1,  1, '2026-06-05'),
(43, 6,  5,  1, '2026-05-10'),
(44, 6,  8,  2, '2026-04-20'),
(45, 6,  4,  2, '2026-03-15'),
(46, 6,  7,  1, '2026-02-01'),

(47, 7,  2,  1, '2026-05-28'),
(48, 7,  10, 1, '2026-05-01'),
(49, 7,  1,  1, '2026-04-10'),
(50, 7,  6,  4, '2026-03-05'),
(51, 7,  3,  2, '2026-02-10'),

(52, 8,  4,  2, '2026-06-18'),
(53, 8,  1,  1, '2026-05-22'),
(54, 8,  10, 1, '2026-05-05'),
(55, 8,  5,  1, '2026-04-01'),
(56, 8,  8,  3, '2026-03-10'),

-- Potential Loyalists 9-10: recent but fewer purchases
(57, 9,  1,  1, '2026-07-08'),
(58, 9,  3,  2, '2026-07-01'),
(59, 9,  5,  1, '2026-06-15'),
(60, 9,  8,  1, '2026-05-20'),

(61, 10, 2,  1, '2026-06-28'),
(62, 10, 4,  1, '2026-06-01'),
(63, 10, 7,  2, '2026-05-05'),

-- New Customers 11-12: very recent, 1-2 purchases
(64, 11, 1,  1, '2026-07-26'),
(65, 11, 4,  1, '2026-07-19'),

(66, 12, 3,  2, '2026-07-22'),

-- Promising 13-14: recent, few purchases, moderate spend
(67, 13, 5,  1, '2026-06-20'),
(68, 13, 3,  1, '2026-06-15'),

(69, 14, 10, 1, '2026-07-02'),
(70, 14, 6,  3, '2026-06-18'),

-- Need Attention 15-16: 3+ months ago, mid-frequency
(71, 15, 2,  1, '2026-04-10'),
(72, 15, 5,  1, '2026-03-20'),
(73, 15, 8,  2, '2026-03-01'),

(74, 16, 4,  2, '2026-04-05'),
(75, 16, 1,  1, '2026-03-10'),
(76, 16, 7,  1, '2026-02-15'),

-- About to Sleep 17-18: 4+ months ago
(77, 17, 3,  3, '2026-03-15'),
(78, 17, 10, 1, '2026-03-01'),

(79, 18, 5,  1, '2026-03-20'),
(80, 18, 6,  2, '2026-02-28'),

-- At Risk 19-21: 5+ months ago, low frequency
(81, 19, 1,  1, '2026-02-10'),
(82, 19, 8,  2, '2026-01-25'),

(83, 20, 4,  1, '2026-01-15'),

(84, 21, 2,  1, '2026-02-20'),
(85, 21, 3,  1, '2026-02-05'),

-- Can't Lose 22: was champion, 8+ months inactive
(86, 22, 2,  1, '2025-11-15'),
(87, 22, 1,  2, '2025-10-20'),
(88, 22, 10, 1, '2025-09-10'),
(89, 22, 4,  2, '2025-08-05'),
(90, 22, 12, 1, '2025-07-01'),

-- Hibernating 23-25: 1+ year ago
(91, 23, 3,  1, '2025-05-10'),

(92, 24, 1,  1, '2025-03-15'),
(93, 24, 6,  2, '2025-02-28'),

(94, 25, 4,  1, '2024-11-20');

-- Complaints (15)
INSERT INTO Complaints_Suggestions_Table (ticket_id, customer_id, product_id, complaints_suggestions, situation_id) VALUES
(1,  1,  3,  'Kulaklık sesi çok düşük, değişim talep ediyorum.',                   1),
(2,  2,  2,  'Bilgisayar çok geç açılıyor, yardım alabilir miyim?',               2),
(3,  3,  5,  'Tablet şarj olmuyor, garanti kapsamında mı?',                       1),
(4,  4,  1,  'Telefonun kamerası bozuk, lütfen dönüş yapın.',                     3),
(5,  5,  10, 'Monitörde ölü piksel var, değişim istiyorum.',                       1),
(6,  6,  1,  'Telefon çabuk ısınıyor, normal mi?',                                2),
(7,  7,  2,  'Klavye tuşları takılıyor, servise gönderir misiniz?',               1),
(8,  8,  4,  'Saatin pil ömrü çok kısa, şarj etmekten bıktım.',                   2),
(9,  9,  9,  'Taşınabilir şarj cihazı çok yavaş şarj ediyor.',                    3),
(10, 10, 6,  'Mouse tıklama sesi rahatsız ediyor, sessiz model var mı?',          1),
(11, 11, 12, 'Koltuk süngeri çöktü, garanti kapsamında değişim talep ediyorum.',  1),
(12, 12, 3,  'Kulaklık mikrofonu çalışmıyor, lütfen yardım.',                     2),
(13, 13, 8,  'USB-C hub birden fazla cihazı desteklemiyor, sorun ne?',            1),
(14, 14, 5,  'Tablet ekran koruyucu önerir misiniz?',                             2),
(15, 15, 7,  'Klavye arka aydınlatması yanıp sönüyor, arıza var.',                1);

-- Leads (15)
INSERT INTO Leads (lead_id, lead_name, age, gender_id, leadsource_id, leadstatus_id) VALUES
(1,  'Ahmet Şen',     29, 2, 101, 301),
(2,  'Elif Korkmaz',  35, 1, 102, 303),
(3,  'Burak Aydın',   42, 2, 104, 302),
(4,  'Selin Yıldız',  24, 1, 103, 301),
(5,  'Okan Güneş',    55, 2, 101, 304),
(6,  'Deniz Arıkan',  31, 1, 102, 305),
(7,  'Fatih Erdoğan', 27, 2, 104, 301),
(8,  'Gamze Özdemir', 38, 1, 101, 303),
(9,  'Hüseyin Korkut',45, 2, 103, 302),
(10, 'İpek Yıldırım', 22, 1, 102, 301),
(11, 'Jale Sağlam',   33, 1, 104, 305),
(12, 'Kerem Aslan',   49, 2, 101, 302),
(13, 'Lale Bahar',    26, 1, 103, 301),
(14, 'Mert Can',      41, 2, 102, 304),
(15, 'Nalan Su',      37, 1, 104, 303);

-- Pre-calculated RFM data for immediate use (also can be recalculated via button)
-- Designed to populate all 10 segments
INSERT INTO RFM_Table (customer_id, recency, frequency, monetary, r_score, f_score, rf, loyal_id) VALUES
(1,   3,   10, 89700,  5, 5, '55', 1),
(2,   8,   8,  80700,  5, 5, '55', 1),
(3,   15,  7,  93900,  5, 4, '54', 1),
(4,   5,   9,  126200, 5, 5, '55', 1),
(5,   7,   6,  70500,  5, 3, '53', 1),
(6,   30,  6,  54900,  4, 3, '43', 2),
(7,   55,  5,  71600,  3, 3, '33', 2),
(8,   35,  5,  51700,  4, 3, '43', 2),
(9,   18,  4,  33700,  5, 3, '53', 3),
(10,  28,  3,  44500,  4, 2, '42', 3),
(11,  3,   2,  35000,  5, 1, '51', 4),
(12,  5,   1,  5000,   5, 1, '51', 4),
(13,  30,  2,  17500,  4, 1, '41', 5),
(14,  20,  2,  24400,  4, 1, '41', 5),
(15,  100, 3,  48000,  2, 2, '22', 6),
(16,  95,  3,  36500,  2, 2, '22', 6),
(17,  120, 2,  14500,  2, 1, '21', 7),
(18,  115, 2,  17200,  2, 1, '21', 7),
(19,  150, 2,  27400,  1, 1, '11', 8),
(20,  180, 1,  5000,   1, 1, '11', 8),
(21,  140, 2,  44500,  1, 1, '11', 8),
(22,  240, 5,  106000, 1, 3, '13', 9),
(23,  420, 1,  2500,   1, 1, '11', 10),
(24,  490, 2,  26600,  1, 1, '11', 10),
(25,  590, 1,  5000,   1, 1, '11', 10);
