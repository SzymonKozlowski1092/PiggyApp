# OCR paragonów

Projekt udostępnia dwie implementacje `IReceiptParser`, rozdzielone katalogami i przestrzeniami nazw:

- `Services/Azure` — Azure Document Intelligence, model `prebuilt-receipt`, wraz z dotychczasowym uzgadnianiem polskich pozycji.
- `Services/Google` — Google Cloud Vision, `DOCUMENT_TEXT_DETECTION`, oraz własny parser tekstu polskich paragonów. Google rozpoznaje tekst; pozycje i datę wyodrębnia kod aplikacji.

`AddOcr(configuration)` wybiera implementację na podstawie `Ocr__Provider`. Obsługiwane wartości to `Azure` i `Google`, bez rozróżniania wielkości liter. Brak ustawienia oznacza `Azure`, co zachowuje działanie istniejących wdrożeń. Nieprawidłowa wartość zatrzymuje start aplikacji. Zmiana dostawcy wymaga ponownego uruchomienia procesu.

Klient SDK wybranego dostawcy jest współdzielony w procesie, a parser ma czas życia zakresu żądania. Klienci są inicjalizowani przy pierwszym użyciu. Konfiguracja Azure jest wymagana tylko dla Azure; wybranie Google nie wymaga konta ani klucza Azure.

## Google Cloud Vision

W projekcie Google Cloud należy włączyć Cloud Vision API i rozliczenia. Uwierzytelnianie można skonfigurować przez Application Default Credentials (ADC) albo klucz API. Przykład PowerShell dla ADC:

```powershell
$env:Ocr__Provider = "Google"
$env:GOOGLE_APPLICATION_CREDENTIALS = "C:\secrets\google-vision-service-account.json"
dotnet run --project Backend/src/ExpensesService/PiggyApp.Expenses.Api
```

Ścieżka wskazuje plik poświadczeń dostępny dla procesu aplikacji. Przy uruchomieniu w kontenerze plik musi być zamontowany i ścieżka musi wskazywać jego lokalizację wewnątrz kontenera. Alternatywnie ADC może pochodzić z tożsamości środowiska Google Cloud albo lokalnego `gcloud auth application-default login`. W razie potrzeby można ustawić `GOOGLE_CLOUD_QUOTA_PROJECT` na identyfikator projektu rozliczającego żądania.

Przykład z kluczem API:

```powershell
$env:Ocr__Provider = "Google"
$env:Ocr__Google__ApiKey = "<klucz Google Cloud Vision>"
dotnet run --project Backend/src/ExpensesService/PiggyApp.Expenses.Api
```

Niepusty `Ocr__Google__ApiKey` ma pierwszeństwo przed ADC. Klucz powinien być ograniczony do Cloud Vision API i przechowywany poza repozytorium. Aby wrócić do ADC, usuń tę zmienną z konfiguracji procesu. Ustawienia niezwiązane z OCR wymagane przez Expenses API pozostają wymagane.

Dokumentacja: [Cloud Vision OCR](https://cloud.google.com/vision/docs/ocr), [uwierzytelnianie Cloud Vision](https://cloud.google.com/vision/docs/authentication), [ADC](https://cloud.google.com/docs/authentication/application-default-credentials).

## Azure Document Intelligence

Dotychczasowe nazwy ustawień pozostają obsługiwane:

```powershell
$env:Ocr__Provider = "Azure"
$env:Ocr__Endpoint = "https://<resource>.cognitiveservices.azure.com/"
$env:Ocr__ApiKey = "<klucz Azure Document Intelligence>"
dotnet run --project Backend/src/ExpensesService/PiggyApp.Expenses.Api
```

Endpoint musi być bezwzględnym adresem HTTPS, a klucz nie może być pusty. Te warunki są sprawdzane przy starcie.

## Aspire AppHost

Te same zmienne można ustawić przed uruchomieniem `Backend/src/PiggyApp.AppHost`. AppHost przekazuje wybór dostawcy i konfigurację do `expenses-api`:

- Azure: `Ocr__Endpoint` oraz `Ocr__ApiKey` mają pierwszeństwo. Gdy ich nie podano, wykorzystywane są dotychczasowe parametry Aspire `ocr-endpoint` i `ocr-api-key` (np. `Parameters:ocr-api-key` w user-secrets).
- Google: przekazywany jest `Ocr__Google__ApiKey`; alternatywnie można podać sekret Aspire `Parameters:ocr-google-api-key`. Przy ADC przekazywane są `GOOGLE_APPLICATION_CREDENTIALS` i `GOOGLE_CLOUD_QUOTA_PROJECT`, jeśli je ustawiono. Parametry Azure nie są wtedy tworzone ani wymagane.

## Parsowanie i weryfikacja

Obaj dostawcy zwracają model `Receipt`: pozycje z nazwą, opcjonalną kwotą, ilością i ceną jednostkową, kod waluty, datę oraz `RequiresReview`. Nieczytelna pozycja nie przerywa importu pozostałych: rozpoznana nazwa może zostać zwrócona z pustymi kwotami, a pozycja bez czytelnej nazwy jest pomijana. Brak danych jest reprezentowany przez `null`, nigdy przez domyślne zero. Brak jakiejkolwiek czytelnej nazwy, wiele paragonów lub sprzeczne waluty nadal kończą analizę błędem.

W parserze Google położenie słów służy do odtworzenia wierszy, także gdy OCR rozdzieli nazwy i ceny na osobne bloki. Parser obsługuje pozycje zawinięte do trzech wierszy, ilości wagowe, przecinki dziesiętne i kwotowe rabaty jako osobne ujemne pozycje. Sprawdza iloczyn ilości i ceny oraz zgodność sumy pozycji z odczytaną sumą paragonu. Przy nieczytelnych lub niespójnych kwotach zachowuje nazwę do ręcznego uzupełnienia. Brak jednoznacznej daty daje `null`; bez kodu waluty oznaczenie `PARAGON FISKALNY` pozwala przyjąć PLN, a nieoznaczony fragment pozostawia walutę jako `null`.

Odpowiedź API zawiera `requiresReview: true`, gdy dane wymagają sprawdzenia, np. pominięto pozycję, brakuje kwoty albo suma się nie zgadza. Frontend wczytuje dostępne produkty i wyświetla message box „Paragon wymaga uzupełnienia” z prośbą o sprawdzenie listy, uzupełnienie pól i dodanie pominiętych produktów. Komunikat nie zapisuje wydatku: zapis nadal wymaga uzupełnienia obowiązkowych danych. Backend i frontend należy przebudować razem ze względu na nullable `totalOriginalCurrency` w kontrakcie szkicu.

Obsługiwane są również wydruki z nagłówkiem i stopką `NIEFISKALNY` oraz skróty podatków, np. `SP.OP.B`. Jeśli OCR zgubi znak mnożenia lub odczyta końcową literę VAT jako `0` albo `8` (np. `5.95B` jako `5.958`), parser może odtworzyć pozycję tylko przy zgodności ilości razy cena i sumy wszystkich pozycji z wydrukowaną sumą paragonu. Korekta dotyczy wyłącznie pojedynczej cyfry po dwóch miejscach dziesiętnych kwoty pozycji; nie zmienia precyzji ilości ani ceny jednostkowej.

Testy automatyczne obejmują wybór dostawcy, izolację konfiguracji, obsługę odpowiedzi/błędów Google oraz reguły parsowania na przykładowych tekstach, w tym zgłoszony tekst OCR wydruku ZETO. Nie wywołują płatnego API:

```powershell
dotnet test Backend/tests/PiggyApp.Expenses.Api.Tests/PiggyApp.Expenses.Api.Tests.csproj
```
