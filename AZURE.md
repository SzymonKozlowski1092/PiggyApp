# Wdrożenie PiggyApp na Azure

Backend to jeden proces ASP.NET Core 10 i jedna baza Azure SQL Database. Moduły Identity, UserProfile, Threads i Expenses mają własne warstwy, konteksty EF oraz schematy SQL `identity`, `user_profile`, `threads` i `expenses`. Korzystają ze wspólnego połączenia, a komunikacja między modułami przechodzi przez kontrakty w procesie. Klient .NET MAUI jest aplikacją natywną dystrybuowaną jako instalator lub przez sklep.

## Konfiguracja

Ustawienia backendu wpisz w **App Service → Settings → Environment variables → App settings**. Nazwy z podwójnym podkreśleniem odpowiadają sekcjom w `appsettings.json`. W środowisku lokalnym można podać te same klucze jako zmienne środowiskowe lub użyć `dotnet user-secrets` i zamienić `__` na `:`. W portalu dla wielowierszowych PEM użyj **Advanced edit** i zapisz znaki nowej linii jako `\n` w ciągu JSON. [Konfiguracja App Service](https://learn.microsoft.com/en-us/azure/app-service/configure-common)

| Zmienna | Przeznaczenie i przykładowa wartość | Sekret |
|---|---|---|
| `ConnectionStrings__PiggyApp` | Wymagana. Jedno połączenie SQL dla czterech modułów. Format poniżej. | Tak, przy haśle SQL |
| `Jwt__PrivateKeyPem` | Wymagany. Pełny prywatny klucz RSA w PEM, np. PKCS #8 z nagłówkiem `BEGIN PRIVATE KEY`. | Tak |
| `Jwt__PublicKeyPem` | Wymagany. Odpowiadający klucz publiczny RSA w PEM z nagłówkiem `BEGIN PUBLIC KEY`. | Nie |
| `Jwt__KeyId` | Identyfikator pary kluczy w nagłówku JWT, np. `piggyapp-rsa-01`. Przy przenosinach użyj dotychczasowego. | Nie |
| `Jwt__Issuer` | Wystawca tokenu, domyślnie `piggy-app`. | Nie |
| `Jwt__Audience` | Odbiorca tokenu, domyślnie `piggy-app-client`. | Nie |
| `Jwt__AccessTokenExpirationMinutes` | Ważność tokenu dostępu, domyślnie `15`. | Nie |
| `Jwt__RefreshTokenExpirationDays` | Ważność sesji odświeżania, domyślnie `15`. | Nie |
| `VerificationCodes__Salt` | Wymagany. Sekret używany do weryfikacji kodów e-mail. Zachowaj istniejący lub wygeneruj losową wartość, np. `openssl rand -base64 32`. | Tak |
| `GmailEmailSettings__Host` | Host SMTP, domyślnie `smtp.gmail.com`. | Nie |
| `GmailEmailSettings__Port` | Domyślnie `465`. Dla Gmail z STARTTLS ustaw na Azure `587`. | Nie |
| `GmailEmailSettings__UseSsl` | `true` dla TLS od nawiązania połączenia (465), `false` dla wymaganego STARTTLS (587). Domyślnie `true`. | Nie |
| `GmailEmailSettings__UserName` | Wymagany w produkcji. Login SMTP, np. `piggyapp@example.com`. | Nie |
| `GmailEmailSettings__Password` | Wymagany w produkcji. Hasło aplikacji Gmail lub hasło do używanego SMTP. | Tak |
| `GmailEmailSettings__From` | Wymagany w produkcji. Adres nadawcy dozwolony przez SMTP, np. `piggyapp@example.com`. | Nie |
| `GmailEmailSettings__FromName` | Nazwa nadawcy, domyślnie `PiggyApp`. | Nie |
| `Mailpit__Smtp__Host`, `Mailpit__Smtp__Port` | Tylko Development. Domyślne `localhost` i `1025`. | Nie |
| `Ocr__Endpoint` | Wymagany. Adres HTTPS Azure Document Intelligence, np. `https://my-ocr.cognitiveservices.azure.com/`. | Nie |
| `Ocr__ApiKey` | Wymagany. Klucz Azure Document Intelligence do importu paragonów. | Tak |
| `Database__ApplyMigrationsOnStartup` | Domyślnie `true` w Development, `false` w produkcji. W produkcji uruchamiaj `--migrate` w ramach wdrożenia. | Nie |
| `ASPNETCORE_ENVIRONMENT` | Na Azure `Production` (wartość domyślna). `Development` lokalnie w profilach uruchamiania. | Nie |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` na Linux App Service za jego proxy. ASP.NET Core odczyta poprawny schemat HTTPS m.in. dla nagłówków `Location`. | Nie |
| `ASPNETCORE_URLS` | Opcjonalne poza Azure. Profile lokalne ustawiają `http://localhost:8081` i opcjonalnie `https://localhost:8080`. Na Azure port ustawia platforma. | Nie |
| `AllowedHosts` | Opcjonalna lista hostów HTTP. Domyślnie `*`. | Nie |
| `Logging__LogLevel__Default`, `Logging__LogLevel__Microsoft.AspNetCore` | Opcjonalne poziomy logowania, domyślnie `Information` i `Warning`. | Nie |
| `PIGGYAPP_API_BASE_URL` | Podaj przy publikacji klienta MAUI do produkcji, np. `https://api.example.com` albo `https://api.example.com/api/`. Zmienna środowiskowa może nadpisać ustawienie przy uruchomieniu, np. na Windows. Bez konfiguracji emulator Androida używa `http://10.0.2.2:8081`, pozostałe platformy `http://localhost:8081`. | Nie |

Przykład połączenia produkcyjnego. Podstaw użytkownika aplikacji i hasło, podając hasło w cudzysłowie, jeśli zawiera średnik.

```text
Server=tcp:<sql-server>.database.windows.net,1433;Database=PiggyApp;User ID=piggyapp_api;Password="<hasło>";Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

W przypadku nowej instalacji wygeneruj parę RSA z `openssl genpkey -algorithm RSA -pkeyopt rsa_keygen_bits:2048 -out jwt-private.pem` i `openssl pkey -in jwt-private.pem -pubout -out jwt-public.pem`. Przy przejściu z czterech baz zachowaj dotychczasową parę, `Issuer`, `Audience`, `KeyId` i sól weryfikacji. Istniejące tokeny i kody pozostaną dzięki temu zgodne.

## Zasoby i sieć

1. Utwórz jedną grupę zasobów, jeden **Linux App Service Plan B1** i jedną **Web App**, ze stosem **.NET 10**. Przykład w PowerShell z zalogowanym Azure CLI. Zastąp przykładową nazwę aplikacji nazwą dostępną globalnie.

   ```powershell
   $rg = 'piggyapp-rg'
   $region = 'westeurope'
   $plan = 'piggyapp-plan'
   $web = '<unikalna-nazwa-aplikacji>'
   az group create --name $rg --location $region
   az appservice plan create -g $rg -n $plan --is-linux --sku B1
   az webapp create -g $rg -p $plan -n $web --runtime 'DOTNETCORE:10.0'
   az webapp update -g $rg -n $web --https-only true
   $hostName = az webapp show -g $rg -n $web --query defaultHostName -o tsv
   ```

   [Wdrażanie ASP.NET Core na App Service](https://learn.microsoft.com/en-us/azure/app-service/quickstart-dotnetcore?pivots=development-environment-cli) · [HTTPS za proxy](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0)

2. W portalu wybierz **SQL databases → Create**. W tej samej grupie i regionie utwórz logiczny serwer SQL oraz jedną bazę `PiggyApp` w warstwie **DTU Basic**. Ustaw uwierzytelnianie SQL i konto administratora do migracji. W **Networking** serwera SQL włącz dostęp publiczny dla wybranych sieci. Dodaj własny adres IPv4 na czas migracji oraz adresy wyjściowe Web App z **Properties → Outbound IP Addresses**. Przy zmianie planu zaktualizuj reguły. [Adresy wyjściowe App Service](https://learn.microsoft.com/en-us/azure/app-service/overview-inbound-outbound-ips)
3. Użyj istniejącego Azure Document Intelligence lub dodaj zasób w planie **F0**, jeśli jest dostępny. Przepisz endpoint i klucz do `Ocr__*`. Aplikacja używa tego zasobu do rozpoznawania paragonów i sprawdza jego konfigurację przy starcie. Dla e-maili ustaw istniejące uwierzytelnione SMTP i port 587 z STARTTLS. [Limity i ceny OCR](https://azure.microsoft.com/en-us/pricing/details/document-intelligence/) · [SMTP z Azure](https://learn.microsoft.com/en-us/azure/virtual-network/troubleshoot-outbound-smtp-connectivity)
4. Wprowadź pozostałe ustawienia z tabeli. Sekrety trzymaj w App Settings, które Azure szyfruje w spoczynku. Osobny Key Vault jest uzasadniony, gdy już go używasz do rotacji lub współdzielenia sekretów. [App Settings i odwołania do Key Vault](https://learn.microsoft.com/en-us/azure/app-service/configure-common)

## Migracja bazy

Dla nowej instalacji wystarczy utworzenie schematów. Jeśli przenosisz dane, zacznij od osobnej, pustej bazy docelowej. Przed przełączeniem wstrzymaj zapisy w starych usługach, zrób kopię każdej z czterech baz i przećwicz import na kopiach. Uruchom końcowy import i sprawdź wynik przed dopuszczeniem zapisów w nowym API. Zachowaj stare bazy do czasu odbioru. Po rozpoczęciu zapisów w monolicie powrót do starych usług wymaga uzgodnienia danych zapisanych po przełączeniu.

Uruchom migracje z komputera dopuszczonego przez zaporę Azure SQL. Ustaw `ConnectionStrings__PiggyApp` na połączenie **administratora** bazy docelowej w bieżącym procesie. Polecenie przygotowuje wszystkie cztery schematy i ich historie EF bez uruchamiania API oraz bez ustawień JWT, SMTP i OCR.

```powershell
$backend = 'Backend/src/PiggyApp.Backend/PiggyApp.Backend.csproj'
dotnet run --project $backend -c Release --no-launch-profile -- --migrate
```

Przy przenosinach ustaw poniższe zmienne tylko w środowisku procesu importu. Każda zawiera osobny connection string SQL Server z prawem odczytu tabel w schemacie `dbo`. To sekrety, jeśli zawierają hasła.

| Zmienna importu | Baza źródłowa z dotychczasowej konfiguracji |
|---|---|
| `LEGACY_IDENTITY_CONNECTION_STRING` | `piggyapp-identity` |
| `LEGACY_USER_PROFILE_CONNECTION_STRING` | `piggyapp-user-profile` |
| `LEGACY_THREADS_CONNECTION_STRING` | `piggyapp-threads` |
| `LEGACY_EXPENSES_CONNECTION_STRING` | `piggyapp-expenses` |

Pozostaw `ConnectionStrings__PiggyApp` wskazujące na pustą, zmigrowaną bazę docelową. Następnie uruchom:

```powershell
dotnet run --project Backend/tools/PiggyApp.DatabaseImport/PiggyApp.DatabaseImport.csproj -c Release
```

Importer sprawdza tabele, kopiuje rekordy w kolejności zależności i weryfikuje ich liczność przed zatwierdzeniem jednej transakcji. Zachowuje klucze, sesje i powiązania między modułami. Schematy izolują nazwy tabel oraz klucze, a dane słownikowe pochodzą z dotychczasowych baz. Oczekiwany wynik końcowy to `Import committed.`. W razie błędu sprawdź komunikat i stan bazy docelowej przed ponowieniem. Po zatwierdzeniu porównaj liczności z kopiami źródłowymi i sprawdź dane w nowej aplikacji.

Po migracji użyj konta aplikacyjnego z dostępem do danych. Połącz się jako administrator bezpośrednio z bazą `PiggyApp` i wykonaj poniższe polecenia. W ustawieniach Web App podaj połączenie dla `piggyapp_api`.

```sql
CREATE USER [piggyapp_api] WITH PASSWORD = '<losowe-hasło-aplikacji>';
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[identity] TO [piggyapp_api];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[user_profile] TO [piggyapp_api];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[threads] TO [piggyapp_api];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[expenses] TO [piggyapp_api];
```

## Publikacja API i aplikacji MAUI

```powershell
dotnet publish $backend -c Release -p:UseAppHost=false -o artifacts/azure/publish
Compress-Archive -Path artifacts/azure/publish/* -DestinationPath artifacts/azure/piggyapp.zip -Force
az webapp deploy -g $rg -n $web --type zip --src-path artifacts/azure/piggyapp.zip
Invoke-WebRequest "https://$hostName/health"
```

`/health` sprawdza dostępność procesu. Po wdrożeniu sprawdź w nowym kliencie logowanie i odświeżanie sesji, odczyt profilu, wątków i wydatków oraz rozpoznanie przykładowego paragonu. [Wdrażanie ZIP na App Service](https://learn.microsoft.com/en-us/azure/app-service/deploy-zip)

Jeśli używasz własnej domeny, dodaj ją w **Custom domains**. Dla subdomeny, np. `api.example.com`, dodaj rekord CNAME na nazwę domyślną Web App oraz rekord TXT podany przez portal. Wybierz bezpłatny **App Service Managed Certificate** i powiązanie SNI. Przed publikacją klienta przypisz np. `$hostName = 'api.example.com'`. CORS w App Service pozostaw pusty, ponieważ klient MAUI łączy się bez przeglądarki. [Własna domena i certyfikat w App Service](https://learn.microsoft.com/en-us/azure/app-service/tutorial-secure-domain-certificate)

```powershell
dotnet publish Frontend/src/PiggyApp.Mobile/PiggyApp.Mobile.csproj -f net10.0-android -c Release -p:TargetFrameworks=net10.0-android "-p:PIGGYAPP_API_BASE_URL=https://$hostName"
```

Podpisz i opublikuj AAB lub APK zgodnie z dotychczasowym kanałem dystrybucji. Dla Windows użyj `net10.0-windows10.0.19041.0`, a dla iOS lub Mac Catalyst hosta z odpowiednim workloadem i certyfikatem. Zainstalowane wcześniej wersje używają starych adresów poszczególnych serwisów. Udostępnij zaktualizowaną wersję klienta podczas przełączenia. [Publikacja i podpisywanie MAUI na Androidzie](https://learn.microsoft.com/en-us/dotnet/maui/android/deployment/publish-cli?view=net-maui-10.0)

## Koszty

- **Mała produkcja.** Jedna instancja Linux App Service **B1** i jedna baza SQL **Basic**, która oferuje 5 DTU i 2 GB. To założenie dla małego ruchu i danych mieszczących się w 2 GB. Porównaj ceny dla regionu i subskrypcji. [Cennik App Service Linux](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/) · [Cennik Azure SQL Database](https://azure.microsoft.com/en-us/pricing/details/azure-sql-database/single/)
- **Demonstracja lub testy.** App Service **F1** z adresem platformy ma 60 minut CPU na dobę. Darmowa baza Azure SQL serverless, jeśli dostępna, daje miesięcznie 100 000 vCore‑sekund oraz 32 GB danych. Opcja pauzy po wyczerpaniu limitu utrzymuje koszt bazy w puli darmowej i blokuje dostęp do następnego miesiąca. [Darmowa baza Azure SQL](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier)
- Platforma udostępnia domenę HTTPS `azurewebsites.net`. W podstawowej konfiguracji wystarczą wbudowane logi, istniejące SMTP i Document Intelligence **F0** z limitem do 500 stron na miesiąc. Dodatkowy rejestr obrazów, brama API, osobny hosting klienta, broker i płatna telemetria nie są potrzebne. [Cennik OCR](https://azure.microsoft.com/en-us/pricing/details/document-intelligence/)

## Uruchomienie lokalne

Użyj jednej lokalnej bazy SQL Server, np. `Server=(localdb)\MSSQLLocalDB;Database=PiggyApp;Trusted_Connection=True;TrustServerCertificate=True` na Windows. Podaj połączenie, ustawienia JWT, sól kodów i ustawienia OCR w zmiennych środowiskowych lub w sekretach projektu backendu. Do odbierania e-maili w Development uruchom Mailpit na porcie SMTP 1025, np. za pomocą `docker run --rm -p 127.0.0.1:1025:1025 -p 127.0.0.1:8025:8025 axllent/mailpit`. Profil `http` uruchamia API na domyślnym porcie klienta, stosuje migracje i udostępnia `/swagger`.

```powershell
dotnet run --project Backend/src/PiggyApp.Backend/PiggyApp.Backend.csproj --launch-profile http
```

Próbę importu możesz powtórzyć poleceniem `pwsh -NoProfile -File Backend/tools/PiggyApp.DatabaseImport/Test-DatabaseImport.ps1`. Skrypt wymaga SQL Server LocalDB, `sqlcmd` oraz `dotnet-ef`. Sam tworzy i usuwa bazy testowe.
