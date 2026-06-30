```bash
cd BibliotekaMVC
dotnet run
```


## Jak utworzyć / odtworzyć bazę


```bash
rm library.db

dotnet run
```

Albo ręcznie:

```bash
dotnet ef database update
```



## Odpowiedzi

**1. Co oznacza ORM i jaki problem rozwiązuje EF Core?**

ORM (Object-Relational Mapper) to warstwa, która mapuje obiekty C# na tabele w relacyjnej bazie danych i odwrotnie. EF Core eliminuje konieczność pisania surowego SQL przy prostych operacjach CRUD — zamiast `SELECT * FROM Books WHERE Id = 5` piszemy `_db.Books.FindAsync(5)`. Kod jest bardziej czytelny i łatwiejszy do utrzymania.

**2. Jaka jest rola DbContext?**

`DbContext` jest centralnym punktem dostępu do bazy danych — reprezentuje sesję z bazą. Śledzi zmiany w obiektach (`change tracking`), zarządza połączeniem, tłumaczy LINQ na SQL i koordynuje zapis przez `SaveChangesAsync()`. To też miejsce, gdzie definiujemy encje (`DbSet`) i konfigurujemy model przez `OnModelCreating`.

**3. Czym DbSet różni się od zwykłej listy w C#?**

`List<T>` trzyma dane w pamięci. `DbSet<T>` jest zapytaniem do bazy — dopóki nie wywołamy `.ToListAsync()`, `.FirstOrDefaultAsync()` itp., żadne dane nie są ładowane. `DbSet` obsługuje LINQ, które EF Core tłumaczy na SQL po stronie bazy, co jest znacznie wydajniejsze przy dużych danych.

**4. Dlaczego DbContext w aplikacji webowej powinien być Scoped?**

Scoped oznacza, że jeden egzemplarz `DbContext` żyje przez czas jednego żądania HTTP. To właściwe podejście, bo `DbContext` nie jest thread-safe. Singleton prowadziłby do błędów przy równoległych żądaniach, a Transient tworzyłby zbyt wiele połączeń i uniemożliwiał śledzenie zmian w obrębie jednej operacji.

**5. Co robi migracja EF Core?**

Migracja to zapis różnicy między aktualnym modelem C# a poprzednim stanem bazy. Składa się z metody `Up` (jak przejść naprzód — tworzy tabele, kolumny, klucze) i `Down` (jak cofnąć zmiany). `dotnet ef migrations add` generuje plik C# z tymi metodami, a `dotnet ef database update` wykonuje go na bazie.

**6. Dlaczego seeding powinien być idempotentny?**

Aplikacja może być uruchamiana wiele razy. Jeśli seeder przy każdym starcie wstawia te same dane, w bazie pojawią się duplikaty. Idempotentność oznacza, że wielokrotne uruchomienie seedera daje ten sam wynik. Przy `HasData` z EF Core gwarantuje to stałe `Id` — EF wie, które rekordy już istnieją i ich nie duplikuje. Własny seeder można zabezpieczyć sprawdzając `if (!db.Authors.Any())` przed wstawianiem.

**7. Kiedy Code First jest dobrym wyborem, a kiedy lepiej rozważyć Database First?**

Code First sprawdza się przy nowych projektach, gdzie zaczynamy od zera — model danych ewoluuje razem z kodem, migracje trzymamy w repozytorium, wszystko wersjonowane. Dobry też przy team development, bo zmiany schematu są widoczne w plikach C# i w pull requestach.

Database First jest lepszy, gdy baza już istnieje (legacy system, DBA zarządza schematem, baza jest współdzielona z innymi aplikacjami). Wtedy generujemy klasy z istniejącej bazy przez `dotnet ef dbcontext scaffold` zamiast tworzyć tabele z kodu.
