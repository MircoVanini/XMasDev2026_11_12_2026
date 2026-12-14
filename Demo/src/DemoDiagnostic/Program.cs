
using DemoDiagnostic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Uso non interattivo (es. agente di debug): dotnet run -- 5
bool interactive = args.Length == 0;

PrintMenu();

char choice;
if (interactive)
{
    choice = Console.ReadKey().KeyChar;
    Console.WriteLine();
}
else
{
    choice = args[0].FirstOrDefault();
    Console.WriteLine($"▶ Caso selezionato da riga di comando: {choice}");
}

switch (choice)
{
    case '1':
        NullReferenceException();
        break;

    case '2':
        InfiniteRecurse();
        break;

    case '3':
        RaceCondition();
        break;

    case '4':
        DeadLock().GetAwaiter().GetResult();
        break;

    case '5':
        SleighTrips();
        break;

    default:
        Console.WriteLine("❌ Tasto cattivo! Ritenta, Babbo Natale ti guarda 🎅");
        break;
}

if (interactive)
{
    Console.WriteLine("🛷 Premi un tasto per far partire la slitta");
    Console.ReadKey();
}

static void SleighTrips()
{
    var gifts = SleighLoader.ChristmasEveGifts();
    var trips = SleighLoader.PlanTrips(gifts);

    Console.WriteLine($"🎁 Regali da consegnare: {gifts.Count} – peso totale {gifts.Sum(g => g.WeightKg)} kg (capienza slitta {SleighLoader.CapacityKg} kg)");
    for (int i = 0; i < trips.Count; i++)
    {
        Console.WriteLine($"   Viaggio {i + 1}: {trips[i].Count} regali, {trips[i].Sum(g => g.WeightKg)} kg");
    }
    Console.WriteLine($"🛷 Viaggi della slitta: {trips.Count}");
}

static void NullReferenceException()
{
    // null reference exception example
    var f = new Foo();
    var name = f.Bar.Baz.Name;

    // breakpoint - tracepoint - local variables examples 
    var items = new List<Product>();
    for (int i = 0; i < 50; i++)
    {
        var product = new Product(i, $"{i}" + ((i % 2 == 0) ? "even" : "odd"), 1 * 1.1);
        items.Add(product);
    }

    // linq query example
    var itemsQuery = (from item in items
                      where item.Name.StartsWith("20")
                      where item.Price > 1.0
                      where item.Id % 2 == 1
                      select item).ToList();

    // quick actions example
    //string a = null;
    //Console.WriteLine("Length of a: " + a.Length);
}

static void InfiniteRecurse(int start = 0)
{
    InfiniteRecurse(++start);
}

static void RaceCondition()
{
    Thread t1 = new Thread(IncrementCounter);
    Thread t2 = new Thread(IncrementCounter);

    t1.Start();
    t2.Start();

    t1.Join();
    t2.Join();

    Console.WriteLine($"🧝 Regali contati dagli elfi: {counter}");
}

static void IncrementCounter()
{
    for (int i = 0; i < 1_000_000; i++)
    {
        counter++; //  NOT atomic operation → race Condition
    }
}

static async Task DeadLock()
{
    List<Task> tasks = new List<Task>();

    count = 0;
    for (int i = 0; i < 5; i++)
    {
        tasks.Add(Task.Run(TaskAcquireOne));
        tasks.Add(Task.Run(TaskAcquireTwo));
    }

    await Task.WhenAll(tasks);
}

static async Task TaskAcquireOne()
{
    await Task.Run(() =>
    {
        int i = count++;
        lock (Seller)
        {
            lock (Order)
            {
                Thread.Sleep(1000);
            }
        }
    });
}

static async Task TaskAcquireTwo()
{
    await Task.Run(() =>
    {
        int i = count++;
        lock (Order)
        {
            lock (Seller)
            {
                Thread.Sleep(1000);
            }
        }
    });
}

static void PrintMenu()
{
    // https://patorjk.com/software/taag/#p=display&f=ANSI%20Shadow&t=JINGLE%20BUGS

    Console.WriteLine(@"

     ██╗██╗███╗   ██╗ ██████╗ ██╗     ███████╗    ██████╗ ██╗   ██╗ ██████╗ ███████╗
     ██║██║████╗  ██║██╔════╝ ██║     ██╔════╝    ██╔══██╗██║   ██║██╔════╝ ██╔════╝
     ██║██║██╔██╗ ██║██║  ███╗██║     █████╗      ██████╔╝██║   ██║██║  ███╗███████╗
██   ██║██║██║╚██╗██║██║   ██║██║     ██╔══╝      ██╔══██╗██║   ██║██║   ██║╚════██║
╚█████╔╝██║██║ ╚████║╚██████╔╝███████╗███████╗    ██████╔╝╚██████╔╝╚██████╔╝███████║
 ╚════╝ ╚═╝╚═╝  ╚═══╝ ╚═════╝ ╚══════╝╚══════╝    ╚═════╝  ╚═════╝  ╚═════╝ ╚══════╝

██╗  ██╗ ██████╗     ██╗  ██╗ ██████╗     ██╗  ██╗ ██████╗ ████████╗███████╗██╗██╗  ██╗
██║  ██║██╔═══██╗    ██║  ██║██╔═══██╗    ██║  ██║██╔═══██╗╚══██╔══╝██╔════╝██║╚██╗██╔╝
███████║██║   ██║    ███████║██║   ██║    ███████║██║   ██║   ██║   █████╗  ██║ ╚███╔╝
██╔══██║██║   ██║    ██╔══██║██║   ██║    ██╔══██║██║   ██║   ██║   ██╔══╝  ██║ ██╔██╗
██║  ██║╚██████╔╝    ██║  ██║╚██████╔╝    ██║  ██║╚██████╔╝   ██║   ██║     ██║██╔╝ ██╗
╚═╝  ╚═╝ ╚═════╝     ╚═╝  ╚═╝ ╚═════╝     ╚═╝  ╚═╝ ╚═════╝    ╚═╝   ╚═╝     ╚═╝╚═╝  ╚═╝

");

    Console.WriteLine("🎅 Benvenuti nel laboratorio di Babbo Natale – DemoDiagnostic");
    Console.WriteLine("");
    Console.WriteLine("🔧 Quale giocattolo si è rotto stanotte?");
    Console.WriteLine("");

    Console.WriteLine("1) 🎁 Il pacco vuoto                  (NullReferenceException)");
    Console.WriteLine("2) 🦌 La renna che gira in tondo      (Stack overflow)");
    Console.WriteLine("3) 🧝 Elfi che si pestano i piedi     (Race condition)");
    Console.WriteLine("4) 🎄 Elfi bloccati sotto il vischio  (Deadlock)");
    Console.WriteLine("5) 🛷 Il carico della slitta          (Bug logico – da GitHub issue)");
}

static public partial class Program
{
    static volatile int count = 0;
    static int counter = 0;

    static object Seller = new();
    static object Order = new();
    static ManualResetEvent resetEvent = new ManualResetEvent(false);
};
