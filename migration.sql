CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `Kategori` (
    `IdKategori` int NOT NULL AUTO_INCREMENT,
    `NamaKategori` varchar(100) NOT NULL,
    PRIMARY KEY (`IdKategori`)
);

CREATE TABLE `Meja` (
    `IdMeja` int NOT NULL AUTO_INCREMENT,
    `NomorMeja` varchar(20) NOT NULL,
    `StatusMeja` varchar(30) NOT NULL,
    `JumlahKursi` int NOT NULL,
    `MulaiDigunakan` datetime(6) NULL,
    PRIMARY KEY (`IdMeja`)
);

CREATE TABLE `User` (
    `IdUser` int NOT NULL AUTO_INCREMENT,
    `NamaUser` varchar(100) NOT NULL,
    `Username` varchar(50) NOT NULL,
    `PasswordHash` varchar(255) NOT NULL,
    `Role` varchar(30) NOT NULL,
    PRIMARY KEY (`IdUser`)
);

CREATE TABLE `Menu` (
    `IdMenu` int NOT NULL AUTO_INCREMENT,
    `IdKategori` int NOT NULL,
    `NamaMenu` varchar(150) NOT NULL,
    `Harga` decimal(12,2) NOT NULL,
    `Stok` int NOT NULL,
    `StatusTersedia` tinyint(1) NOT NULL,
    `Gambar` varchar(255) NULL,
    PRIMARY KEY (`IdMenu`),
    CONSTRAINT `FK_Menu_Kategori_IdKategori` FOREIGN KEY (`IdKategori`) REFERENCES `Kategori` (`IdKategori`) ON DELETE CASCADE
);

CREATE TABLE `Pesanan` (
    `IdPesanan` int NOT NULL AUTO_INCREMENT,
    `IdMeja` int NOT NULL,
    `IdUser` int NOT NULL,
    `TanggalPesanan` datetime(6) NOT NULL,
    `StatusPesanan` varchar(30) NOT NULL,
    `Total` decimal(12,2) NOT NULL,
    PRIMARY KEY (`IdPesanan`),
    CONSTRAINT `FK_Pesanan_Meja_IdMeja` FOREIGN KEY (`IdMeja`) REFERENCES `Meja` (`IdMeja`) ON DELETE CASCADE,
    CONSTRAINT `FK_Pesanan_User_IdUser` FOREIGN KEY (`IdUser`) REFERENCES `User` (`IdUser`) ON DELETE CASCADE
);

CREATE TABLE `ReservasiStok` (
    `IdReservasi` int NOT NULL AUTO_INCREMENT,
    `IdMeja` int NOT NULL,
    `IdMenu` int NOT NULL,
    `SessionId` varchar(200) NOT NULL,
    `Jumlah` int NOT NULL,
    `WaktuReservasi` datetime(6) NOT NULL,
    `WaktuKedaluwarsa` datetime(6) NOT NULL,
    PRIMARY KEY (`IdReservasi`),
    CONSTRAINT `FK_ReservasiStok_Meja_IdMeja` FOREIGN KEY (`IdMeja`) REFERENCES `Meja` (`IdMeja`) ON DELETE CASCADE,
    CONSTRAINT `FK_ReservasiStok_Menu_IdMenu` FOREIGN KEY (`IdMenu`) REFERENCES `Menu` (`IdMenu`) ON DELETE CASCADE
);

CREATE TABLE `DetailPesanan` (
    `IdDetailPesanan` int NOT NULL AUTO_INCREMENT,
    `IdPesanan` int NOT NULL,
    `IdMenu` int NOT NULL,
    `Jumlah` int NOT NULL,
    `HargaSatuan` decimal(12,2) NOT NULL,
    `Subtotal` decimal(12,2) NOT NULL,
    PRIMARY KEY (`IdDetailPesanan`),
    CONSTRAINT `FK_DetailPesanan_Menu_IdMenu` FOREIGN KEY (`IdMenu`) REFERENCES `Menu` (`IdMenu`) ON DELETE CASCADE,
    CONSTRAINT `FK_DetailPesanan_Pesanan_IdPesanan` FOREIGN KEY (`IdPesanan`) REFERENCES `Pesanan` (`IdPesanan`) ON DELETE CASCADE
);

CREATE TABLE `Pembayaran` (
    `IdPembayaran` int NOT NULL AUTO_INCREMENT,
    `IdPesanan` int NOT NULL,
    `TanggalPembayaran` datetime(6) NOT NULL,
    `MetodePembayaran` varchar(30) NOT NULL,
    `TotalBayar` decimal(12,2) NOT NULL,
    `UangDiterima` decimal(12,2) NOT NULL,
    `Kembalian` decimal(12,2) NOT NULL,
    PRIMARY KEY (`IdPembayaran`),
    CONSTRAINT `FK_Pembayaran_Pesanan_IdPesanan` FOREIGN KEY (`IdPesanan`) REFERENCES `Pesanan` (`IdPesanan`) ON DELETE CASCADE
);

CREATE INDEX `IX_DetailPesanan_IdMenu` ON `DetailPesanan` (`IdMenu`);

CREATE INDEX `IX_DetailPesanan_IdPesanan` ON `DetailPesanan` (`IdPesanan`);

CREATE INDEX `IX_Menu_IdKategori` ON `Menu` (`IdKategori`);

CREATE INDEX `IX_Pembayaran_IdPesanan` ON `Pembayaran` (`IdPesanan`);

CREATE INDEX `IX_Pesanan_IdMeja` ON `Pesanan` (`IdMeja`);

CREATE INDEX `IX_Pesanan_IdUser` ON `Pesanan` (`IdUser`);

CREATE INDEX `IX_ReservasiStok_IdMeja` ON `ReservasiStok` (`IdMeja`);

CREATE INDEX `IX_ReservasiStok_IdMenu` ON `ReservasiStok` (`IdMenu`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261117125305_InitialCreate', '10.0.12');

COMMIT;

