-- =====================================================
-- CRM Uygulaması - Veritabanı Şeması ve Örnek Veriler
-- SQL Server için hazırlanmıştır.
-- =====================================================

-- TABLO: Referans tablolar (önce bunlar oluşturulmalı)
-- =====================================================

CREATE TABLE Gender_Table (
    gender_id   INT PRIMARY KEY,
    gender_name NVARCHAR(20) NOT NULL
);

CREATE TABLE Hobby_Table (
    [hobby _id] INT PRIMARY KEY,       -- boşluklu isim, olduğu gibi korundu
    hobby_name  NVARCHAR(50) NOT NULL
);

CREATE TABLE Situation_Table (
    situation_id   INT PRIMARY KEY,
    situation      NVARCHAR(50) NOT NULL
);

CREATE TABLE LeadSource (
    leadsource_id   INT PRIMARY KEY,
    leadsource_name NVARCHAR(50) NOT NULL
);

CREATE TABLE LeadStatus (
    leadstatus_id   INT PRIMARY KEY,
    leadstatus_name NVARCHAR(50) NOT NULL
);

CREATE TABLE Loyal (
    loyal_id   INT PRIMARY KEY,
    loyal_name NVARCHAR(50) NOT NULL
);

-- TABLO: Ana tablolar
-- =====================================================

CREATE TABLE Product_Table (
    product_id    INT PRIMARY KEY,
    product_name  NVARCHAR(100) NOT NULL,
    product_price INT NOT NULL        -- kuruş cinsinden veya tam sayı
);

CREATE TABLE Customer_Table (
    customer_id   INT PRIMARY KEY,
    customer_name NVARCHAR(100) NOT NULL,
    email         NVARCHAR(100),
    phone_number  NVARCHAR(20),
    age           INT,
    gender_id     INT REFERENCES Gender_Table(gender_id),
    hobby_id      INT REFERENCES Hobby_Table([hobby _id])
);

CREATE TABLE Sales_Table (
    sales_id      INT PRIMARY KEY,
    customer_id   INT NOT NULL REFERENCES Customer_Table(customer_id),
    product_id    INT NOT NULL REFERENCES Product_Table(product_id),
    amount        INT NOT NULL,          -- satış adedi
    purchase_date DATETIME NOT NULL
);

CREATE TABLE Complaints_Suggestions_Table (
    ticket_id               INT PRIMARY KEY,
    customer_id             INT NOT NULL REFERENCES Customer_Table(customer_id),
    product_id              INT NOT NULL REFERENCES Product_Table(product_id),
    complaints_suggestions  NVARCHAR(MAX),
    situation_id            INT NOT NULL REFERENCES Situation_Table(situation_id)
);

CREATE TABLE Leads (
    lead_id         INT PRIMARY KEY,
    lead_name       NVARCHAR(100) NOT NULL,
    age             INT,
    gender_id       INT REFERENCES Gender_Table(gender_id),
    leadsource_id   INT REFERENCES LeadSource(leadsource_id),
    leadstatus_id   INT REFERENCES LeadStatus(leadstatus_id)
);

CREATE TABLE RFM_Table (
    customer_id INT PRIMARY KEY REFERENCES Customer_Table(customer_id),
    recency     INT,              -- son alışverişten geçen gün
    frequency   INT,              -- toplam alışveriş sayısı
    monetary    DECIMAL(18,2),    -- toplam harcama
    r_score     INT,              -- recency skoru (1-5)
    f_score     INT,              -- frequency skoru (1-5)
    rf          NVARCHAR(2),      -- birleşik skor (örn: "55")
    loyal_id    INT REFERENCES Loyal(loyal_id)
);

-- =====================================================
-- ÖRNEK VERİLER
-- =====================================================

INSERT INTO Gender_Table (gender_id, gender_name) VALUES
(1, 'Kadın'),
(2, 'Erkek');

INSERT INTO Hobby_Table ([hobby _id], hobby_name) VALUES
(1, 'Teknoloji'),
(2, 'Moda'),
(3, 'Spor'),
(4, 'Müzik'),
(5, 'Seyahat');

INSERT INTO Situation_Table (situation_id, situation) VALUES
(1, 'Beklemede'),
(2, 'Çözülmüş'),
(3, 'Çözülemedi');

INSERT INTO LeadSource (leadsource_id, leadsource_name) VALUES
(101, 'Reklam'),
(102, 'Referans'),
(103, 'Fuar'),
(104, 'Sosyal Medya');

INSERT INTO LeadStatus (leadstatus_id, leadstatus_name) VALUES
(301, 'Yeni'),
(302, 'Askıda'),
(303, 'Başarılı'),
(304, 'Başarısız'),
(305, 'İletişimde');

INSERT INTO Loyal (loyal_id, loyal_name) VALUES
(1,  'Şampiyonlar'),
(2,  'Sadık Müşteriler'),
(3,  'Potansiyel Sadıklar'),
(4,  'Yeni Müşteriler'),
(5,  'Umut Vadedenler'),
(6,  'İlgi Gerekenler'),
(7,  'Uyumaya Yakınlar'),
(8,  'Risk Altındakiler'),
(9,  'Kaybedilmemesi Gerekenler'),
(10, 'Kış Uykusunda Olanlar');

INSERT INTO Product_Table (product_id, product_name, product_price) VALUES
(1,  'Akıllı Telefon',   15000),
(2,  'Dizüstü Bilgisayar', 35000),
(3,  'Kulaklık',          2500),
(4,  'Saat',              5000),
(5,  'Tablet',            12000);

INSERT INTO Customer_Table (customer_id, customer_name, email, phone_number, age, gender_id, hobby_id) VALUES
(1, 'Ali Yılmaz',     'ali@mail.com',     '555-1111', 32, 2, 1),
(2, 'Ayşe Demir',     'ayse@mail.com',    '555-2222', 27, 1, 2),
(3, 'Mehmet Kaya',    'mehmet@mail.com',  '555-3333', 45, 2, 3),
(4, 'Zeynep Çelik',   'zeynep@mail.com',  '555-4444', 22, 1, 4),
(5, 'Can Öztürk',     'can@mail.com',     '555-5555', 38, 2, 5);

INSERT INTO Sales_Table (sales_id, customer_id, product_id, amount, purchase_date) VALUES
(1, 1, 1, 2, '2025-01-15'),
(2, 1, 3, 1, '2025-02-10'),
(3, 2, 2, 1, '2025-01-20'),
(4, 2, 4, 3, '2025-03-05'),
(5, 3, 5, 1, '2025-02-28'),
(6, 4, 1, 1, '2025-03-15'),
(7, 5, 2, 1, '2025-01-10'),
(8, 5, 3, 2, '2025-04-01');

INSERT INTO Complaints_Suggestions_Table (ticket_id, customer_id, product_id, complaints_suggestions, situation_id) VALUES
(1, 1, 3, 'Kulaklık sesi çok düşük, değişim talep ediyorum.', 1),
(2, 2, 2, 'Bilgisayar çok geç açılıyor, yardım alabilir miyim?', 2),
(3, 3, 5, 'Tablet şarj olmuyor, garanti kapsamında mı?', 1),
(4, 4, 1, 'Telefonun kamerası bozuk, lütfen dönüş yapın.', 3);

INSERT INTO Leads (lead_id, lead_name, age, gender_id, leadsource_id, leadstatus_id) VALUES
(1, 'Ahmet Şen',     29, 2, 101, 301),
(2, 'Elif Korkmaz',  35, 1, 102, 303),
(3, 'Burak Aydın',   42, 2, 104, 302),
(4, 'Selin Yıldız',  24, 1, 103, 301),
(5, 'Okan Güneş',    55, 2, 101, 304);

-- =====================================================
-- ÖRNEK SORGULAR (kullanım için)
-- =====================================================

-- Tüm şikayetleri müşteri ve ürün bilgisiyle listele
-- SELECT 
--     cs.ticket_id,
--     c.customer_name,
--     p.product_name,
--     cs.complaints_suggestions,
--     s.situation
-- FROM Complaints_Suggestions_Table cs
-- JOIN Customer_Table c ON cs.customer_id = c.customer_id
-- JOIN Product_Table p ON cs.product_id = p.product_id
-- JOIN Situation_Table s ON cs.situation_id = s.situation_id;

-- Cinsiyet bazlı satış toplamı
-- SELECT 
--     g.gender_name,
--     SUM(s.amount) AS ToplamSatis
-- FROM Sales_Table s
-- JOIN Customer_Table c ON s.customer_id = c.customer_id
-- JOIN Gender_Table g ON c.gender_id = g.gender_id
-- GROUP BY g.gender_name;
