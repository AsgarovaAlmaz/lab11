# Laboratoriya işi № 11 — İstisnaların idarə edilməsi, Logging və Debugging

**Layihə:** Universitet tədbirlərinin idarə edilməsi (C# konsol proqramı, .NET 8)

## 1. İşə salmaq

Visual Studio-da `EventManagementConsole.csproj` faylını açın və **F5** basın (və ya `dotnet run`).
`events-log.txt` faylı ilk əməliyyatdan sonra `bin/Debug/net8.0/` qovluğunda yaranır.

## 2. Fayllar və kodun izahı

| Fayl | Rolu |
|---|---|
| `Event.cs` | `Id`, `Name`, `EventDate`, `MaxParticipants` olan model |
| `InvalidEventException.cs` | Ad, iştirakçı sayı və ya tarix səhv olduqda atılan **custom exception** |
| `EventNotFoundException.cs` | ID tapılmadıqda atılır |
| `EventManager.cs` | Tədbir əlavə etmə, siyahı, ID ilə tapma, `ValidateEvent` yoxlaması |
| `EventLogger.cs` | `events-log.txt` faylına `tarix \| əməliyyat \| nəticə` yazır |
| `Program.cs` | Menyu, istifadəçi girişi və `Execute` metodu (try-catch-finally) |

### try-catch-finally (`Program.Execute`)

Hər menyu əməliyyatı `Execute(operation, action)` vasitəsilə işləyir:

- **try** — əməliyyat icra olunur.
- **catch** — `InvalidEventException`, `EventNotFoundException`, `FormatException` (ID rəqəm deyil),
  `OverflowException` və ümumi `Exception` ayrı-ayrılıqda tutulur, istifadəçiyə anlaşılan mesaj göstərilir.
  Stack trace göstərilmir.
- **finally** — nəticə (Success və ya Error: ...) həmişə `events-log.txt`-ə yazılır.

Proqram heç bir səhv daxiletmədə dayanmır, menyuya qayıdır.

### Yoxlanılan hallar

1. Tədbirin adı boşdur → `InvalidEventException("Event name cannot be empty")`
2. İştirakçı sayı ≤ 0 → `InvalidEventException("MaxParticipants must be greater than 0")`
3. Tarix keçmişdədir → `InvalidEventException("Event date cannot be in the past")`
4. Tarix formatı səhvdir → `InvalidEventException("Event date is invalid ...")`
5. Mövcud olmayan ID → `EventNotFoundException`
6. ID rəqəm deyil → `FormatException` ("ID must be a number")

### Log nümunəsi

```
2026-11-28 10:30 | Add Event | Success
2026-11-28 10:35 | Find Event | Error: Event not found (Id = 999)
2026-11-28 10:36 | Find Event | Error: ID must be a number
```

## 3. Testlər

> "Faktiki nəticə" sütununu proqramı işlədəndən sonra doldurun.

| № | Test | Daxiletmə | Gözlənilən nəticə | Faktiki nəticə |
|---|---|---|---|---|
| 1 | Düzgün tədbir əlavə etmək | 1 → `Karyera Günü` → `20.05.2030` → `100` | Tədbir əlavə olunur | |
| 2 | Boş tədbir adı | 1 → (boş Enter) → `20.05.2030` → `100` | Xəta mesajı göstərilir | |
| 3 | İştirakçı sayı -5 | 1 → `Konfrans` → `20.05.2030` → `-5` | Xəta idarə olunur | |
| 4 | Mövcud olmayan ID | 3 → `999` | "Tədbir tapılmadı" mesajı | |
| 5 | ID yerinə hərf | 3 → `abc` | Proqram dayanmır, xəta idarə olunur | |
| 6 | Keçmiş tarix (əlavə) | 1 → `Test` → `01.01.2020` → `10` | Xəta mesajı göstərilir | |

## 4. Debugging (Visual Studio)

Qəsdən xəta: `EventManager.cs`, `FindById` metodunda

```csharp
var found = _events.FirstOrDefault(e => e.Id == id);
```

sətrini bununla dəyişin:

```csharp
var found = _events.FirstOrDefault(e => e.Id == id + 1);
```

**Simptom:** Tədbir əlavə olunub (`Id = 1`), amma menyudan 3 → `1` seçəndə "Event not found" çıxır.

Addımlar (hər birində screenshot çəkin):

1. **Breakpoint** — `var found = ...` sətrinə F9 ilə qoyun, F5 ilə işə salın, 3 → `1` daxil edin. **(Screenshot 1)**
2. **Locals** — `id = 1` və `_events`-in içində `Id = 1` olan elementi görün.
3. **Watch** — `id`, `id + 1`, `_events.Count` ifadələrini əlavə edin. `id + 1 = 2` olduğunu görürük. **(Screenshot 2)**
4. **Step Over (F10)** — sətri keçin, `found == null` olur və exception atılır.
5. **Step Into (F11)** — `Program.FindEvent` içində `Manager.FindById(id)` sətrində F11 ilə metodun içinə girin.
6. **Call Stack** — `EventManager.FindById ← Program.FindEvent ← Program.Execute ← Program.Main` zəncirini görün. **(Screenshot 3)**
7. Səbəb: filtr şərtindəki `id + 1`. Düzəlt: `e.Id == id`. Test bitdikdən sonra kodu əvvəlki halına qaytarın.

## 5. Qısa hesabat

**Hansı xətalar aşkar edildi?**
Boş ad, iştirakçı sayı ≤ 0, keçmiş tarix, səhv tarix formatı, mövcud olmayan ID, ID-nin rəqəm olmaması.
Debugging zamanı qəsdən yaradılmış məntiq xətası (`id + 1`) tapıldı.

**Xətalar necə idarə olundu?**
Servis `InvalidEventException` və `EventNotFoundException` atır. `Program.Execute` metodunda `try-catch-finally`
ilə hər xəta növü ayrıca tutulur, istifadəçiyə mesaj göstərilir, `finally` blokunda nəticə `events-log.txt`-ə yazılır.
Proqram çökmür.

**Debugging zamanı hansı alətlərdən istifadə edildi?**
Breakpoint, Step Over, Step Into, Watch, Locals, Call Stack.
