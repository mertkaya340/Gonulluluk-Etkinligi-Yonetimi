-- Önce SELECT DATABASE() ile ayrılan boş şemayı doğrulayın.
CREATE TABLE etkinlik (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(150) NOT NULL,
    aciklama TEXT NOT NULL,
    yer VARCHAR(150) NOT NULL,
    tarih DATE NOT NULL,
    aktif BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE gonullu (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    soyad VARCHAR(100) NOT NULL,
    ogrenci_no VARCHAR(32) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE gorev (
    id INT AUTO_INCREMENT PRIMARY KEY,
    etkinlik_id INT NOT NULL,
    ad VARCHAR(150) NOT NULL,
    kontenjan INT NOT NULL CHECK (kontenjan > 0),
    baslangic TIME NOT NULL,
    bitis TIME NOT NULL,
    CHECK (bitis > baslangic),
    FOREIGN KEY (etkinlik_id) REFERENCES etkinlik(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE basvuru (
    id INT AUTO_INCREMENT PRIMARY KEY,
    gonullu_id INT NOT NULL,
    gorev_id INT NOT NULL,
    durum ENUM('Bekliyor', 'Atandi') NOT NULL DEFAULT 'Bekliyor',
    UNIQUE (gonullu_id, gorev_id),
    FOREIGN KEY (gonullu_id) REFERENCES gonullu(id),
    FOREIGN KEY (gorev_id) REFERENCES gorev(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE katilim (
    basvuru_id INT PRIMARY KEY,
    katildi BOOLEAN NOT NULL,
    FOREIGN KEY (basvuru_id) REFERENCES basvuru(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
