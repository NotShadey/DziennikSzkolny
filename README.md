# 📚 Dziennik Szkolny – WPF + SQLite

Aplikacja desktopowa symulująca elektroniczny dziennik szkolny.

## Wymagania systemowe

- **Windows 10/11** (x64)
- **[.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** (wymagane do budowania)
- Visual Studio 2022 lub VS Code z C# DevKit (opcjonalne)

## Szybki start

### Sposób 1 – Uruchomienie z linii poleceń

```powershell
cd DziennikSzkolny
dotnet restore
dotnet run
```

### Sposób 2 – Visual Studio 2022

1. Otwórz `DziennikSzkolny.csproj`
2. Naciśnij **F5** lub **Ctrl+F5**

### Sposób 3 – Publish (samodzielny .exe)

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
Plik `DziennikSzkolny.exe` pojawi się w `bin\Release\net8.0-windows\win-x64\publish\`

---

## Domyślne konto

| Login | Hasło    | Rola          |
|-------|----------|---------------|
| admin | admin123 | Administrator |

Konto tworzone automatycznie przy pierwszym uruchomieniu.

---

## Baza danych

Plik SQLite tworzony jest automatycznie w:
```
%APPDATA%\DziennikSzkolny\dziennik.db
```

---

## Struktura projektu

```
DziennikSzkolny/
├── Models/
│   └── Models.cs               # User, Student, Teacher, Class, Subject, Grade, SubjectGrades
├── ViewModels/
│   ├── BaseViewModel.cs        # INotifyPropertyChanged
│   ├── LoginViewModel.cs
│   ├── AdminViewModel.cs
│   ├── TeacherViewModel.cs
│   └── StudentViewModel.cs
├── Views/
│   ├── LoginWindow.xaml/.cs
│   ├── AdminWindow.xaml/.cs
│   ├── TeacherWindow.xaml/.cs
│   └── StudentWindow.xaml/.cs
├── Commands/
│   └── RelayCommand.cs         # ICommand implementacja
├── Services/
│   └── DatabaseService.cs      # Cały dostęp do SQLite
├── Converters/
│   ├── Converters.cs           # StringToVisibility, BoolToVisibility, etc.
│   └── MoreConverters.cs       # StringEquals, NullToBool, etc.
├── App.xaml                    # Globalne style i zasoby
└── DziennikSzkolny.csproj
```

---

## Funkcje

### 👑 Administrator
- Zarządzanie klasami (CRUD)
- Zarządzanie przedmiotami (CRUD)
- Tworzenie kont nauczycieli z przypisaniem przedmiotów i klas
- Tworzenie kont uczniów z przypisaniem do klasy
- Edycja i usuwanie użytkowników

### 👨‍🏫 Nauczyciel
- Przełączanie między klasami (sidebar)
- DataGrid z ocenami – sortowanie, filtrowanie po przedmiocie, wyszukiwanie ucznia
- Dodawanie, edycja i usuwanie ocen (zakres 1–6)
- Walidacja formularza ocen

### 🎓 Uczeń
- Widok ocen pogrupowany po przedmiotach
- Kolorowe znaczniki ocen (1=czerwony … 6=fioletowy)
- Statystyki dla każdego przedmiotu:
  - Średnia, Min, Max, Rozstęp
  - Mediana, Dominanta, Wariancja, Odchylenie standardowe

---

## Bezpieczeństwo

Hasła przechowywane jako **bcrypt hash** (biblioteka BCrypt.Net-Next).

---

## Wzorzec MVVM

- **Models** – czyste klasy danych
- **ViewModels** – logika, `INotifyPropertyChanged`, `ObservableCollection`, `ICommand`
- **Views** – tylko XAML + minimal code-behind (obsługa PasswordBox)
- **RelayCommand** – implementacja `ICommand`
- **DatabaseService** – warstwa dostępu do danych (SQLite)
