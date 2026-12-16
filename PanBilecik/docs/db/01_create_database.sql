-- Tworzy bazę PanBilecik i użytkownika aplikacji.
-- Uruchom jako root (lokalnie):  mysql -u root -p < docs/db/01_create_database.sql
-- Hasło ustaw własne i nie commituj prawdziwego hasła do repozytorium.

CREATE DATABASE IF NOT EXISTS panbilecik
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

CREATE USER IF NOT EXISTS 'pan_app'@'localhost' IDENTIFIED BY 'ZMIEN_MNIE';

-- Na razie aplikacja ma pełne prawa do własnej bazy (potrzebne do migracji EF Core).
-- Podział na role (administrator, pracownik, raport) zostanie zrobiony w ramach projektu z przedmiotu.
GRANT ALL PRIVILEGES ON panbilecik.* TO 'pan_app'@'localhost';

FLUSH PRIVILEGES;
