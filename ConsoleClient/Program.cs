using System.Globalization;
using Core.Controllers;
using Core.DAO;
using Core.Models;

var adresaDao = new AdresaDAO();
var autorDao = new AutorDAO();
var autorKnjigaDao = new AutorKnjigaDAO();
var izdavacDao = new IzdavacDAO();
var knjigaDao = new KnjigaDAO();
var posetilacDao = new PosetilacDAO();
var kupovinaDao = new KupovinaDAO();
var zeljeDao = new ZeljeDAO();
var autorController = new AutorController(autorDao);
var knjigaController = new KnjigaController(knjigaDao);
var posetilacController = new PosetilacController(posetilacDao);

while (true)
{
    Console.Clear();
    Console.WriteLine("=== SAJAM KNJIGA ===");
    Console.WriteLine("1. Adrese");
    Console.WriteLine("2. Autori");
    Console.WriteLine("3. Izdavači");
    Console.WriteLine("4. Knjige");
    Console.WriteLine("5. Posetioci");
    Console.WriteLine("6. Kupovine");
    Console.WriteLine("7. Lista želja");
    Console.WriteLine("0. Izlaz");

    switch (ReadText("Izbor: "))
    {
        case "1": AddressMenu(); break;
        case "2": AuthorMenu(); break;
        case "3": PublisherMenu(); break;
        case "4": BookMenu(); break;
        case "5": VisitorMenu(); break;
        case "6": PurchaseMenu(); break;
        case "7": WishlistMenu(); break;
        case "0": return;
        default: Pause("Nepoznata opcija."); break;
    }
}

void WishlistMenu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== LISTA ŽELJA ===");
        Console.WriteLine("1. Dodaj knjigu na listu želja");
        Console.WriteLine("2. Prikaži listu želja posetioca");
        Console.WriteLine("3. Ukloni knjigu sa liste želja");
        Console.WriteLine("4. Kupi knjigu sa liste želja");
        Console.WriteLine("5. Prikaži sve stavke lista želja");
        Console.WriteLine("0. Nazad");

        switch (ReadText("Izbor: "))
        {
            case "1":
            {
                string cardNumber = ReadText("Broj članske karte: ");
                int bookId = ReadInt("ID knjige: ");

                if (posetilacDao.GetAllPosetioci().All(p => p.BrojClanskeKarte != cardNumber))
                {
                    Pause("Posetilac ne postoji.");
                    break;
                }

                if (knjigaDao.GetKnjigaByID(bookId) == null)
                {
                    Pause("Knjiga ne postoji.");
                    break;
                }

                try
                {
                    zeljeDao.AddZelja(cardNumber, bookId);
                    Pause("Knjiga je dodata na listu želja.");
                }
                catch (InvalidOperationException exception)
                {
                    Pause(exception.Message);
                }
                break;
            }
            case "2":
            {
                string cardNumber = ReadText("Broj članske karte: ");
                PrintWishlist(zeljeDao.GetZeljeZaPosetioca(cardNumber));
                break;
            }
            case "3":
            {
                string cardNumber = ReadText("Broj članske karte: ");
                int bookId = ReadInt("ID knjige: ");
                Pause(zeljeDao.RemoveZelja(cardNumber, bookId) == null
                    ? "Knjiga nije na listi želja."
                    : "Knjiga je uklonjena sa liste želja.");
                break;
            }
            case "4":
            {
                string cardNumber = ReadText("Broj članske karte: ");
                int bookId = ReadInt("ID knjige: ");
                Zelje? zelja = zeljeDao.GetZelja(cardNumber, bookId);

                if (zelja == null)
                {
                    Pause("Knjiga nije na listi želja.");
                    break;
                }

                Kupovina kupovina = new(
                    0,
                    ReadDateTime("Datum kupovine (yyyy-MM-dd): "),
                    ReadDouble("Ocena: "),
                    ReadText("Komentar: "))
                {
                    BrojClanskeKarte = cardNumber,
                    PosetilacKupuje = new Posetilac { BrojClanskeKarte = cardNumber },
                    KupljenaKnjiga = new Knjiga { Id = bookId }
                };

                kupovinaDao.AddKupovina(kupovina);
                zeljeDao.RemoveZelja(cardNumber, bookId);
                Pause("Kupovina je upisana, a knjiga uklonjena sa liste želja.");
                break;
            }
            case "5":
                PrintWishlist(zeljeDao.GetAllZelje());
                break;
            case "0": return;
            default: Pause("Nepoznata opcija."); break;
        }
    }
}

void AddressMenu()
{
    while (true)
    {
        ShowCrudMenu("ADRESE");
        switch (ReadText("Izbor: "))
        {
            case "1": adresaDao.AddAdresa(ReadAddress()); Pause("Adresa je dodata."); break;
            case "2":
                int id = ReadInt("ID adrese: ");
                Adresa? address = adresaDao.GetAdresaByID(id);
                if (address == null) { Pause("Adresa ne postoji."); break; }
                address = ReadAddress(id);
                Pause(adresaDao.UpdateAdresa(address) == null ? "Adresa ne postoji." : "Adresa je izmenjena.");
                break;
            case "3": Pause(adresaDao.RemoveAdresa(ReadInt("ID adrese: ")) == null ? "Adresa ne postoji." : "Adresa je obrisana."); break;
            case "4": PrintAll(adresaDao.GetAllAdresa()); break;
            case "0": return;
            default: Pause("Nepoznata opcija."); break;
        }
    }
}

void AuthorMenu()
{
    while (true)
    {
        ShowCrudMenu("AUTORI", includeSearch: true);
        switch (ReadText("Izbor: "))
        {
            case "1": autorDao.AddAutor(ReadAuthor()); Pause("Autor je dodat."); break;
            case "2":
                int id = ReadInt("ID autora: ");
                if (autorDao.GetAutorByID(id) == null) { Pause("Autor ne postoji."); break; }
                Pause(autorDao.UpdateAutor(ReadAuthor(id)) == null ? "Autor ne postoji." : "Autor je izmenjen.");
                break;
            case "3":
            {
                int authorId = ReadInt("ID autora: ");
                if (autorDao.GetAutorByID(authorId) == null)
                {
                    Pause("Autor ne postoji.");
                    break;
                }

                autorKnjigaDao.RemoveVezeZaAutora(authorId);
                autorController.RemoveAutor(authorId);
                Pause("Autor je obrisan.");
                break;
            }
            case "4": PrintAll(autorDao.GetAllAutor()); break;
            case "5": PrintAll(autorDao.Search(ReadText("Pretraga autora: "))); break;
            case "0": return;
            default: Pause("Nepoznata opcija."); break;
        }
    }
}

void PublisherMenu()
{
    while (true)
    {
        ShowCrudMenu("IZDAVAČI");
        switch (ReadText("Izbor: "))
        {
            case "1": izdavacDao.Add(new Izdavac(ReadText("Naziv: "))); Pause("Izdavač je dodat."); break;
            case "2":
                int id = ReadInt("ID izdavača: ");
                if (izdavacDao.GetById(id) == null) { Pause("Izdavač ne postoji."); break; }
                izdavacDao.Update(new Izdavac(id, ReadText("Novi naziv: ")));
                Pause("Izdavač je izmenjen.");
                break;
            case "3":
            {
                int publisherId = ReadInt("ID izdavača: ");
                if (izdavacDao.GetById(publisherId) == null)
                {
                    Pause("Izdavač ne postoji.");
                    break;
                }

                if (knjigaDao.GetAllKnjige().Any(book => book.IzdavacId == publisherId))
                {
                    Pause("Izdavač ne može biti obrisan jer postoje knjige koje mu pripadaju.");
                    break;
                }

                izdavacDao.Delete(publisherId);
                Pause("Izdavač je obrisan.");
                break;
            }
            case "4": PrintAll(izdavacDao.GetAll()); break;
            case "0": return;
            default: Pause("Nepoznata opcija."); break;
        }
    }
}

void BookMenu()
{
    while (true)
    {
        ShowCrudMenu("KNJIGE", includeSearch: true);
        switch (ReadText("Izbor: "))
        {
            case "1":
            {
                Knjiga book = ReadBook();
                knjigaDao.AddKnjiga(book);
                SaveBookAuthors(book);
                Pause("Knjiga je dodata.");
                break;
            }
            case "2":
            {
                int id = ReadInt("ID knjige: ");
                if (knjigaDao.GetKnjigaByID(id) == null) { Pause("Knjiga ne postoji."); break; }

                Knjiga updatedBook = ReadBook(id);
                if (knjigaDao.UpdateKnjiga(updatedBook) == null)
                {
                    Pause("Knjiga ne postoji.");
                    break;
                }

                SaveBookAuthors(updatedBook);
                Pause("Knjiga je izmenjena.");
                break;
            }
            case "3":
            {
                int id = ReadInt("ID knjige: ");
                if (knjigaDao.GetKnjigaByID(id) == null)
                {
                    Pause("Knjiga ne postoji.");
                    break;
                }

                if (kupovinaDao.GettAllKupovine().Any(purchase => purchase.KupljenaKnjiga.Id == id))
                {
                    Pause("Knjiga ne može biti obrisana jer postoje evidentirane kupovine.");
                    break;
                }

                autorKnjigaDao.RemoveVezeZaKnjigu(id);
                zeljeDao.RemoveZeljeZaKnjigu(id);
                knjigaController.RemoveKnjiga(id);
                Pause("Knjiga je obrisana.");
                break;
            }
            case "4": PrintAll(GetBooksWithAuthors(knjigaDao.GetAllKnjige())); break;
            case "5": PrintAll(GetBooksWithAuthors(knjigaDao.Search(ReadText("Pretraga knjiga: ")))); break;
            case "0": return;
            default: Pause("Nepoznata opcija."); break;
        }
    }
}

void VisitorMenu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== POSETIOCI ===");
        Console.WriteLine("1. Dodavanje");
        Console.WriteLine("2. Izmena");
        Console.WriteLine("3. Brisanje");
        Console.WriteLine("4. Prikaži sve");
        Console.WriteLine("5. Prikaži profil po ID-u");
        Console.WriteLine("0. Nazad");
        switch (ReadText("Izbor: "))
        {
            case "1": posetilacDao.AddPosetilac(ReadVisitor()); Pause("Posetilac je dodat."); break;
            case "2":
                int id = ReadInt("ID posetioca: ");
                if (posetilacDao.GetPosetilacByID(id) == null) { Pause("Posetilac ne postoji."); break; }
                Pause(posetilacDao.UpdatePosetilac(ReadVisitor(id)) == null ? "Posetilac ne postoji." : "Posetilac je izmenjen.");
                break;
            case "3":
            {
                int visitorId = ReadInt("ID posetioca: ");
                Posetilac? visitor = posetilacDao.GetPosetilacByID(visitorId);
                if (visitor == null)
                {
                    Pause("Posetilac ne postoji.");
                    break;
                }

                if (kupovinaDao.GettAllKupovine().Any(purchase => purchase.PosetilacKupuje.BrojClanskeKarte == visitor.BrojClanskeKarte))
                {
                    Pause("Posetilac ne može biti obrisan jer postoje evidentirane kupovine.");
                    break;
                }

                zeljeDao.RemoveZeljeZaPosetioca(visitor.BrojClanskeKarte);
                posetilacController.RemovePosetilac(visitorId);
                Pause("Posetilac je obrisan.");
                break;
            }
            case "4": PrintAll(posetilacDao.GetAllPosetioci()); break;
            case "5":
            {
                int visitorId = ReadInt("ID posetioca: ");
                Posetilac? visitor = posetilacDao.GetPosetilacByID(visitorId);

                Console.Clear();
                if (visitor == null)
                {
                    Pause("Posetilac ne postoji.");
                    break;
                }

                Console.WriteLine("=== PROFIL POSETIOCA ===");
                Console.WriteLine(visitor);
                Pause();
                break;
            }
            case "0": return;
            default: Pause("Nepoznata opcija."); break;
        }
    }
}

void PurchaseMenu()
{
    while (true)
    {
        ShowCrudMenu("KUPOVINE");
        switch (ReadText("Izbor: "))
        {
            case "1": kupovinaDao.AddKupovina(ReadPurchase()); Pause("Kupovina je dodata."); break;
            case "2":
                int id = ReadInt("ID kupovine: ");
                if (kupovinaDao.GetKupovinaByID(id) == null) { Pause("Kupovina ne postoji."); break; }
                Pause(kupovinaDao.UpdateKupovina(ReadPurchase(id)) == null ? "Kupovina ne postoji." : "Kupovina je izmenjena.");
                break;
            case "3": Pause(kupovinaDao.RemoveKupovina(ReadInt("ID kupovine: ")) == null ? "Kupovina ne postoji." : "Kupovina je obrisana."); break;
            case "4": PrintAll(kupovinaDao.GettAllKupovine()); break;
            case "0": return;
            default: Pause("Nepoznata opcija."); break;
        }
    }
}

Adresa ReadAddress(int id = 0) => new(
    id,
    ReadText("Ulica: "),
    ReadText("Broj: "),
    ReadText("Grad: "),
    ReadText("Država: "));

Autor ReadAuthor(int id = 0) => new(
    id,
    ReadText("Ime: "),
    ReadText("Prezime: "),
    ReadDate("Datum rođenja (yyyy-MM-dd): "),
    ReadAddress(),
    ReadText("Telefon: "),
    ReadText("Email: "),
    ReadText("Broj lične karte: "),
    ReadInt("Godine iskustva: "),
    new List<Knjiga>());

Knjiga ReadBook(int id = 0)
{
    Knjiga book = new(
        id,
        ReadText("ISBN: "),
        ReadText("Naziv: "),
        ReadText("Žanr: "),
        ReadInt("Godina izdanja: "),
        ReadDouble("Cena: "),
        ReadInt("Broj strana: "),
        ReadInt("ID izdavača: "));
    book.Autori = ReadBookAuthors();
    return book;
}

List<Autor> ReadBookAuthors()
{
    while (true)
    {
        string input = ReadText("ID-jevi autora, razdvojeni zarezima (prazno ako nema): ");
        if (string.IsNullOrWhiteSpace(input)) return new List<Autor>();

        string[] authorIds = input.Split(',', StringSplitOptions.TrimEntries);
        List<Autor> authors = new();
        bool valid = true;

        foreach (string authorIdText in authorIds)
        {
            if (!int.TryParse(authorIdText, out int authorId))
            {
                valid = false;
                break;
            }

            Autor? author = autorDao.GetAutorByID(authorId);
            if (author == null)
            {
                valid = false;
                break;
            }

            if (!authors.Any(a => a.Id == authorId)) authors.Add(author);
        }

        if (valid) return authors;
        Console.WriteLine("Unet je neispravan ID autora. Pokušajte ponovo.");
    }
}

void SaveBookAuthors(Knjiga book)
{
    foreach (AutorKnjiga relation in autorKnjigaDao.GetAllAutoKnjigaVeze().Where(v => v.KnjigaId == book.Id).ToList())
        autorKnjigaDao.RemoveVeza(relation.AutorId, relation.KnjigaId);

    foreach (Autor author in book.Autori)
        autorKnjigaDao.AddVeza(author.Id, book.Id);
}

List<Knjiga> GetBooksWithAuthors(IEnumerable<Knjiga> books)
{
    List<AutorKnjiga> relations = autorKnjigaDao.GetAllAutoKnjigaVeze();
    foreach (Knjiga book in books)
    {
        book.Autori = relations
            .Where(relation => relation.KnjigaId == book.Id)
            .Select(relation => autorDao.GetAutorByID(relation.AutorId))
            .Where(author => author != null)
            .Select(author => author!)
            .ToList();
    }

    return books.ToList();
}

Posetilac ReadVisitor(int id = 0) => new(
    id,
    ReadText("Broj članske karte: "),
    ReadText("Ime: "),
    ReadText("Prezime: "),
    ReadDate("Datum rođenja (yyyy-MM-dd): "),
    ReadText("Telefon: "),
    ReadText("Email: "),
    ReadInt("Trenutna godina članstva: "),
    ReadStatus(),
    ReadDouble("Prosečna ocena: ")) { Adresa = ReadAddress() };

Kupovina ReadPurchase(int id = 0)
{
    while (true)
    {
        string cardNumber = ReadText("Broj članske karte: ");
        if (!posetilacDao.GetAllPosetioci().Any(visitor => visitor.BrojClanskeKarte == cardNumber))
        {
            Console.WriteLine("Posetilac ne postoji.");
            continue;
        }

        int bookId = ReadInt("ID knjige: ");
        if (knjigaDao.GetKnjigaByID(bookId) == null)
        {
            Console.WriteLine("Knjiga ne postoji.");
            continue;
        }

        return new Kupovina(id, ReadDateTime("Datum kupovine (yyyy-MM-dd): "), ReadDouble("Ocena: "), ReadText("Komentar: "))
        {
            BrojClanskeKarte = cardNumber,
            PosetilacKupuje = new Posetilac { BrojClanskeKarte = cardNumber },
            KupljenaKnjiga = new Knjiga { Id = bookId }
        };
    }
}

StatusPosetioca ReadStatus()
{
    while (true)
    {
        string value = ReadText("Status (R/V): ").ToUpperInvariant();
        if (value == "R") return StatusPosetioca.R;
        if (value == "V") return StatusPosetioca.V;
        Console.WriteLine("Unesite R ili V.");
    }
}

string ReadText(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

int ReadInt(string prompt)
{
    while (true)
    {
        if (int.TryParse(ReadText(prompt), out int value)) return value;
        Console.WriteLine("Unesite ceo broj.");
    }
}

double ReadDouble(string prompt)
{
    while (true)
    {
        string input = ReadText(prompt).Replace(',', '.');
        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)) return value;
        Console.WriteLine("Unesite decimalni broj.");
    }
}

DateOnly ReadDate(string prompt)
{
    while (true)
    {
        if (DateOnly.TryParseExact(ReadText(prompt), "yyyy-MM-dd", out DateOnly value)) return value;
        Console.WriteLine("Format datuma mora biti yyyy-MM-dd.");
    }
}

DateTime ReadDateTime(string prompt)
{
    while (true)
    {
        if (DateTime.TryParseExact(ReadText(prompt), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime value)) return value;
        Console.WriteLine("Format datuma mora biti yyyy-MM-dd.");
    }
}

void ShowCrudMenu(string name, bool includeSearch = false)
{
    Console.Clear();
    Console.WriteLine($"=== {name} ===");
    Console.WriteLine("1. Dodavanje");
    Console.WriteLine("2. Izmena");
    Console.WriteLine("3. Brisanje");
    Console.WriteLine("4. Prikaz svih");
    if (includeSearch) Console.WriteLine("5. Pretraga");
    Console.WriteLine("0. Nazad");
}

void PrintWishlist(IEnumerable<Zelje> wishes)
{
    Console.Clear();
    bool hasItems = false;

    foreach (Zelje wish in wishes)
    {
        hasItems = true;
        int bookId = int.Parse(wish.KnjigaId);
        Knjiga? book = knjigaDao.GetKnjigaByID(bookId);
        Console.WriteLine($"Članska karta: {wish.BrojClanskeKarte}");
        Console.WriteLine($"Knjiga: {(book == null ? $"ID {bookId}" : $"{book.Naziv} (ID {book.Id})")}");
        Console.WriteLine("--------------------");
    }

    if (!hasItems) Console.WriteLine("Lista želja je prazna.");
    Pause();
}

void PrintAll<T>(IEnumerable<T> values)
{
    Console.Clear();
    foreach (T value in values) Console.WriteLine($"{value}\n--------------------");
    if (!values.Any()) Console.WriteLine("Nema podataka.");
    Pause();
}

void Pause(string message = "")
{
    if (!string.IsNullOrWhiteSpace(message)) Console.WriteLine(message);
    Console.WriteLine("Pritisnite Enter za nastavak...");
    Console.ReadLine();
}
