CREATE TABLE Turler (
    Tur_ID INT PRIMARY KEY IDENTITY(1,1),
    Tur_Adi VARCHAR(50) NOT NULL,
    Aciklama TEXT NOT NULL
);
INSERT INTO Turler (Tur_Adi, Aciklama) 
VALUES
('Romantik', 'Aşk, ilişkiler ve duygusal temalar üzerine kurulu yazın türüdür.'),
('Şiir', 'Duyguların ve düşüncelerin ölçülü bir biçimde, estetik bir dilde ifade edildiği yazın türüdür.'),
('Tarih', 'Geçmişte yaşanmış olayların anlatıldığı, geçmişi inceleyen yazın türüdür.'),
('Felsefe', 'Varoluş, bilgi, anlam ve değer üzerine yapılan derin düşünce çalışmalarının yazılı halidir.'),
('Bilim Kurgu', 'Bilimsel ve teknolojik gelişmelerin öngörüldüğü kurgu türüdür.'),
('Fantastik', 'Gerçek dışı öğelerle, olağanüstü olaylarla kurulan hayali dünyaların anlatıldığı türdür.'),
('Polisiye', 'Suç ve cinayet gibi olayların çözülmesini anlatan yazın türüdür.'),
('Korku', 'Gerilim, korku ve ürpertici olayların anlatıldığı yazın türüdür.'),
('Biyografi', 'Bir kişinin hayatını, yaşamını ve önemli anlarını anlatan yazı türüdür.'),
('Politik', 'Toplum yönetimi, yönetim biçimleri ve siyasi olaylar hakkında yazılmış eserlerdir.');

CREATE TABLE Yazarlar (
    Yazar_ID INT PRIMARY KEY IDENTITY(1,1),
    Ad VARCHAR(50) NOT NULL,
    Soyad VARCHAR(50) NOT NULL,
    Ulke VARCHAR(50) NOT NULL
);

INSERT INTO Yazarlar (Ad, Soyad, Ulke) 
VALUES
('Jane', 'Austen', 'İngiltere'),
('Nicholas', 'Sparks', 'Amerika'),
('E.L.', 'James', 'İngiltere'),
('William', 'Shakespeare', 'İngiltere'),
('Pablo', 'Neruda', 'Şili'),
('Maya', 'Angelou', 'Amerika'),
('Herodotus', 'N/A', 'Yunanistan'),
('Winston', 'Churchill', 'İngiltere'),
('David', 'McKee', 'Amerika'),
('Socrates', 'N/A', 'Yunanistan'),
('Friedrich', 'Nietzsche', 'Almanya'),
('Jean-Paul', 'Sartre', 'Fransa'),
('Isaac', 'Asimov', 'Amerika'),
('Philip', 'K. Dick', 'Amerika'),
('Arthur C.', 'Clarke', 'Birleşik Krallık'),
('J.R.R.', 'Tolkien', 'Birleşik Krallık'),
('C.S.', 'Lewis', 'Birleşik Krallık'),
('George R.R.', 'Martin', 'Amerika'),
('Agatha', 'Christie', 'İngiltere'),
('Arthur Conan', 'Doyle', 'İngiltere'),
('Raymond', 'Chandler', 'Amerika'),
('Stephen', 'King', 'Amerika'),
('H.P.', 'Lovecraft', 'Amerika'),
('Edgar Allan', 'Poe', 'Amerika'),
('Walter', 'Isaacson', 'Amerika'),
('Stephen', 'Ambrose', 'Amerika'),
('Laura', 'Hillenbrand', 'Amerika'),
('Karl', 'Marx', 'Almanya'),
('John', 'Locke', 'İngiltere'),
('Machiavelli', 'Niccolò', 'İtalya');

CREATE TABLE Kitaplar (
    Kitap_ID INT PRIMARY KEY IDENTITY(1,1),
    Kitap_Adi VARCHAR(100) NOT NULL,
    Yazar_ID INT,
    Tur_ID INT,
    Yayin_Tarihi VARCHAR(50) NOT NULL,
    FOREIGN KEY (Yazar_ID) REFERENCES Yazarlar(Yazar_ID) ON DELETE SET NULL,
    FOREIGN KEY (Tur_ID) REFERENCES Turler(Tur_ID) ON DELETE SET NULL
);

INSERT INTO Kitaplar (Kitap_Adi, Yazar_ID, Tur_ID, Yayin_Tarihi)
VALUES
('Pride and Prejudice', 1, 1, '1813-01-28'), 
('Sense and Sensibility', 1, 1, '1811-10-30'), 
('The Fault in Our Stars', 2, 1, '2012-01-10'),
('Fifty Shades of Grey', 3, 1, '2011-06-20'),
('Romeo and Juliet', 4, 1, '1597-01-01'),
('The Divine Comedy', 5, 2, '1320-01-01'),
('Cien sonetos de amor', 5, 2, '1924-01-01'),
('Leaves of Grass', 6, 2, '1855-01-01'),
('The Road Not Taken', 6, 2, '1915-01-01'),
('History of the Peloponnesian War', 7, 3, '431 BCE'), 
('The History of Herodotus', 7, 3, '440 BCE'),          
('The Republic', 10, 4, '380 BCE'),                    
('Meditations', 10, 4, '180 AD'),                    
('The Metamorphosis', 11, 4, '1915-01-01'),
('Thus Spoke Zarathustra', 11, 4, '1883-01-01'),
('Foundation', 13, 5, '1951-01-01'),
('I, Robot', 13, 5, '1950-01-01'),
('Do Androids Dream of Electric Sheep?', 14, 5, '1968-01-01'),
('The Left Hand of Darkness', 15, 5, '1969-01-01'),
('A Game of Thrones', 16, 6, '1996-08-06'),
('The Hobbit', 16, 6, '1937-09-21'),
('The Chronicles of Narnia', 17, 6, '1950-10-16'),
('The Screwtape Letters', 17, 6, '1942-01-01'),
('Murder on the Orient Express', 19, 7, '1934-01-01'),
('The Hound of the Baskervilles', 20, 7, '1902-01-01'),
('The Maltese Falcon', 21, 7, '1930-01-01'),
('The Shining', 22, 8, '1977-01-28'),
('The Call of Cthulhu', 23, 8, '1928-02-01'),
('The Lottery', 24, 8, '1948-06-26'),
('Einstein: His Life and Universe', 25, 9, '2007-04-10'),
('Band of Brothers', 26, 9, '1992-09-03'),
('Unbroken', 27, 9, '2010-11-16'),
('The Communist Manifesto', 28, 10, '1848-02-21'),
('Two Treatises of Government', 29, 10, '1689-01-01'),
('The Prince', 30, 10, '1532-01-01');

CREATE TABLE Uyeler (
    Uye_ID INT PRIMARY KEY IDENTITY(1,1),
    Ad VARCHAR(50)  NOT NULL,
    Soyad VARCHAR(50) NOT NULL,
    Telefon VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Uyelik_Tarihi DATE NOT NULL,
    Adres TEXT NOT NULL
);
INSERT INTO Uyeler (Ad, Soyad, Telefon, Email, Uyelik_Tarihi, Adres)
VALUES
('Ahmet', 'Yılmaz', '05321234567', 'ahmet.yilmaz@example.com', '2023-01-15', 'Istanbul, Kadikoy, Sokak 5'),
('Ayşe', 'Kara', '05337654321', 'ayse.kara@example.com', '2022-12-20', 'Ankara, Cankaya, Mahalle 10'),
('Mehmet', 'Demir', '05449876543', 'mehmet.demir@example.com', '2023-03-12', 'Izmir, Bornova, Sokak 2'),
('Elif', 'Şahin', '05537891234', 'elif.sahin@example.com', '2023-05-30', 'Antalya, Muratpasa, Mahalle 8'),
('Can', 'Aydın', '05328887766', 'can.aydin@example.com', '2021-11-11', 'Bursa, Nilüfer, Sokak 12'),
('Fatma', 'Çelik', '05432221122', 'fatma.celik@example.com', '2020-06-15', 'Adana, Seyhan, Mahalle 4'),
('Ali', 'Kurt', '05311122334', 'ali.kurt@example.com', '2023-02-22', 'Mersin, Mezitli, Cadde 6'),
('Zeynep', 'Polat', '05445678901', 'zeynep.polat@example.com', '2023-08-01', 'Trabzon, Ortahisar, Sokak 7'),
('Emre', 'Arslan', '05333332211', 'emre.arslan@example.com', '2022-09-18', 'Gaziantep, Şahinbey, Mahalle 3'),
('Hülya', 'Güneş', '05559876432', 'hulya.gunes@example.com', '2021-04-25', 'Denizli, Pamukkale, Sokak 1'),
('Burak', 'Erdoğan', '05451234876', 'burak.erdogan@example.com', '2023-07-05', 'Konya, Selçuklu, Cadde 9'),
('Ece', 'Yıldız', '05547658392', 'ece.yildiz@example.com', '2020-11-20', 'Kayseri, Melikgazi, Sokak 11'),
('Murat', 'Aksoy', '05325558877', 'murat.aksoy@example.com', '2022-03-03', 'Edirne, Merkez, Cadde 10'),
('Aslı', 'Gül', '05467891234', 'asli.gul@example.com', '2021-05-15', 'Samsun, Atakum, Mahalle 6'),
('Yasin', 'Taş', '05339998822', 'yasin.tas@example.com', '2023-10-01', 'Eskişehir, Odunpazarı, Sokak 3'),
('Nalan', 'Er', '05443456789', 'nalan.er@example.com', '2022-07-12', 'Hatay, Antakya, Cadde 2'),
('Hakan', 'Uzun', '05321112233', 'hakan.uzun@example.com', '2021-01-22', 'Kocaeli, İzmit, Sokak 8'),
('Deniz', 'Toprak', '05433211223', 'deniz.toprak@example.com', '2020-10-10', 'Sakarya, Serdivan, Cadde 5'),
('Buse', 'Ateş', '05561234567', 'buse.ates@example.com', '2023-09-09', 'Balıkesir, Altıeylül, Mahalle 12'),
('Serkan', 'Koç', '05478889900', 'serkan.koc@example.com', '2023-11-30', 'Manisa, Yunusemre, Sokak 4');

CREATE TABLE Odunc_Islemleri (
    Uye_ID INT NOT NULL,
    Kitap_ID INT NOT NULL,
    Alis_Tarihi DATE NOT NULL,
    Iade_Tarihi DATE,
    Iade_Durumu VARCHAR(10) NOT NULL,
    FOREIGN KEY (Uye_ID) REFERENCES Uyeler(Uye_ID) ON DELETE CASCADE,
    FOREIGN KEY (Kitap_ID) REFERENCES Kitaplar(Kitap_ID) ON DELETE CASCADE,
	PRIMARY KEY (Uye_ID, Kitap_ID)
);

INSERT INTO Odunc_Islemleri (Uye_ID, Kitap_ID, Alis_Tarihi, Iade_Tarihi, Iade_Durumu)
VALUES
(1, 1, '2023-10-01', '2023-10-15', 'Evet'),
(2, 2, '2023-10-03', '2023-10-18', 'Evet'),
(3, 3, '2023-10-05', NULL, 'Hayır'),
(4, 4, '2023-10-07', '2023-10-22', 'Evet'),
(5, 5, '2023-10-09', NULL, 'Hayır'),
(6, 6, '2023-10-11', '2023-10-26', 'Evet'),
(7, 7, '2023-10-13', '2023-10-28', 'Evet'),
(8, 8, '2023-10-15', NULL, 'Hayır'),
(9, 9, '2023-10-17', '2023-11-01', 'Evet'),
(10, 10, '2023-10-19', NULL, 'Hayır'),
(11, 11, '2023-10-21', '2023-11-05', 'Evet'),
(12, 12, '2023-10-23', '2023-11-07', 'Evet'),
(13, 13, '2023-10-25', NULL, 'Hayır'),
(14, 14, '2023-10-27', '2023-11-11', 'Evet'),
(15, 15, '2023-10-29', '2023-11-13', 'Evet'),
(16, 16, '2023-11-01', NULL, 'Hayır'),
(17, 17, '2023-11-03', '2023-11-18', 'Evet'),
(18, 18, '2023-11-05', NULL, 'Hayır'),
(19, 19, '2023-11-07', '2023-11-22', 'Evet'),
(20, 20, '2023-11-09', NULL, 'Hayır');
create table Calisanlar(
Kullanici_Adi varchar(50),
Sifre varchar(50),
Primary Key(Kullanici_Adi, Sifre)
)

insert into Calisanlar values('Beyza','1234'),('Defne','4321')



CREATE TRIGGER Odunc_Islemi_Ekle 
ON Odunc_Islemleri
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON; 

    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        WHERE EXISTS (
            SELECT 1
            FROM Odunc_Islemleri o
            WHERE o.Kitap_ID = i.Kitap_ID
              AND o.Iade_Durumu = 'Hayır'
        )
    )
    BEGIN
        RAISERROR('Bu kitap zaten ödünç alınmış. Yeni bir işlem yapılamaz.', 16, 1);
        RETURN; 
    END
    ELSE
    BEGIN
        INSERT INTO Odunc_Islemleri (Uye_ID, Kitap_ID, Alis_Tarihi, Iade_Tarihi, Iade_Durumu)
        SELECT Uye_ID, Kitap_ID, Alis_Tarihi, Iade_Tarihi, Iade_Durumu
        FROM INSERTED;

        PRINT 'Ödünç alma işlemi başarıyla eklendi.'; 
    END
END;

