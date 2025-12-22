# 💰 Aplikacja do Kursów Walut

Ten projekt pozwala na przeglądanie historycznych i bieżących kursów walut NBP. Składa się z trzech głównych części: strony internetowej (frontend), serwera API (backend) oraz bazy danych.

## 🛠️ Wymagania

Aby uruchomić projekt, musisz mieć zainstalowane:

* **Docker**
* **Docker Compose**

## ▶️ Jak Uruchomić Aplikację

Użyj tej komendy w głównym folderze projektu (tam, gdzie jest plik `docker-compose.yml`):

```bash
docker-compose up --build
```
### ⏳ Uwaga: Proces Startowy

Po uruchomieniu kontenerów system potrzebuje chwili na start (zwykle kilkanaście sekund). W tle automatycznie wykonują się poniższe ważne kroki: 

* **Przygotowanie Bazy Danych:** Serwer tworzy potrzebne tabele i konfiguruje bazę danych.
* **Pobieranie Historycznych Danych:** Aplikacja automatycznie pobiera kursy walut z NBP z ostatnich **20 dni roboczych** i zapisuje je w bazie.

**Aplikacja będzie gotowa, gdy w logach zobaczysz, że serwer .NET zaczął działać bez błędów.**

### 🖥️ Dostęp do Strony Internetowej

Strona internetowa (Frontend Angular) będzie dostępna w Twojej przeglądarce pod adresem:

➡️ **`http://localhost:4200`**

### 🔄 Jak Działa Aktualizacja Danych?

Baza danych działa jako **lokalny magazyn** (pamięć podręczna). Zapisujemy w niej kursy, żeby wyeliminować konieczność odpytywania serwera NBP za każdym razem, gdy użytkownik odświeża stronę lub przegląda dane.

* **Automatyczna Aktualizacja (Cron):** System jest tak ustawiony, że w każdy dzień roboczy o godzinie **9:00** automatycznie łączy się z API NBP, pobiera najnowsze kursy i aktualizuje lokalną bazę danych.
