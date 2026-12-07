using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

public interface IRozrahunok
{
    double PorahuvatySumu();
}

public class Tarif
{
    public string Nazva { get; set; }
    public double CinaZaGodynu { get; set; }
    public double CinaZaDen { get; set; }

    public Tarif()
    {
        Nazva = "Стандарт";
        CinaZaGodynu = 100;
        CinaZaDen = 1000;
    }

    public Tarif(string nazva, double cinaZaGodynu, double cinaZaDen)
    {
        Nazva = nazva;
        CinaZaGodynu = cinaZaGodynu;
        CinaZaDen = cinaZaDen;
    }

    public string InfoTarif()
    {
        return $"{Nazva}: {CinaZaGodynu} грн/год | {CinaZaDen} грн/день";
    }
}

public class Client
{
    public int Id { get; set; }
    public string Pib { get; set; }
    public string Telefon { get; set; }

    public Client()
    {
        Id = 0;
        Pib = "Невідомий";
        Telefon = "";
    }

    public Client(int id, string pib, string telefon)
    {
        Id = id;
        Pib = pib;
        Telefon = telefon;
    }

    public string InfoClient()
    {
        return $"[{Id}] {Pib} (тел: {Telefon})";
    }
}

public class Avto
{
    public string Nomer { get; set; }
    public string Marka { get; set; }
    public string NazvaTarifu { get; set; }

    public Avto()
    {
        Nomer = "AA0000AA";
        Marka = "Без марки";
        NazvaTarifu = "Стандарт";
    }

    public Avto(string nomer, string marka, string nazvaTarifu)
    {
        Nomer = nomer;
        Marka = marka;
        NazvaTarifu = nazvaTarifu;
    }

    public string InfoAvto()
    {
        return $"{Marka} ({Nomer}) - тариф '{NazvaTarifu}'";
    }
}

public class Arenda : IRozrahunok, IComparable<Arenda>
{
    public Client Client { get; set; }
    public Avto Avto { get; set; }
    public Tarif Tarif { get; set; }
    public string TypOplaty { get; set; }
    public int Kilkist { get; set; }

    public Arenda()
    {
        Client = new Client();
        Avto = new Avto();
        Tarif = new Tarif();
        TypOplaty = "день";
        Kilkist = 1;
    }

    public Arenda(Client client, Avto avto, Tarif tarif, string typOplaty, int kilkist)
    {
        Client = client;
        Avto = avto;
        Tarif = tarif;
        TypOplaty = typOplaty;
        Kilkist = kilkist;
    }

    public double PorahuvatySumu()
    {
        if (TypOplaty == "година")
        {
            return Tarif.CinaZaGodynu * Kilkist;
        }
        return Tarif.CinaZaDen * Kilkist;
    }

    public int CompareTo(Arenda other)
    {
        if (other == null) return 1;
        return PorahuvatySumu().CompareTo(other.PorahuvatySumu());
    }

    public string InfoArenda()
    {
        return $"Клієнт: {Client.Pib} | Авто: {Avto.Marka} ({Avto.Nomer}) | {Kilkist} ({TypOplaty}) | Сума: {PorahuvatySumu()} грн";
    }
}

public class BazaArendy
{
    public Dictionary<string, Tarif> Tarify { get; set; }
    public List<Client> Clienty { get; set; }
    public List<Avto> Avtomobili { get; set; }
    public List<Arenda> SpysokArend { get; set; }

    public BazaArendy()
    {
        Tarify = new Dictionary<string, Tarif>();
        Clienty = new List<Client>();
        Avtomobili = new List<Avto>();
        SpysokArend = new List<Arenda>();
    }

    public void DodatyTarif(Tarif tarif)
    {
        Tarify[tarif.Nazva] = tarif;
    }

    public void DodatyClienta(Client client)
    {
        Clienty.Add(client);
    }

    public void DodatyAvto(Avto avto)
    {
        Avtomobili.Add(avto);
    }

    public void OformytyArendu(Arenda arenda)
    {
        SpysokArend.Add(arenda);
    }

    public double SumaClienta(int clientId)
    {
        double suma = 0;
        foreach (var item in SpysokArend)
        {
            if (item.Client.Id == clientId)
            {
                suma += item.PorahuvatySumu();
            }
        }
        return suma;
    }

    public double ZagalnyiPrybutok()
    {
        double vsogo = 0;
        foreach (var item in SpysokArend)
        {
            vsogo += item.PorahuvatySumu();
        }
        return vsogo;
    }
}

public static class FailManager
{
    public static void ZberegtyVJson(string shlyah, BazaArendy baza)
    {
        var opcii = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(baza, opcii);
        File.WriteAllText(shlyah, json, Encoding.UTF8);
    }

    public static BazaArendy ZavantazhytyZJson(string shlyah)
    {
        if (!File.Exists(shlyah))
        {
            return new BazaArendy();
        }
        string json = File.ReadAllText(shlyah, Encoding.UTF8);
        return JsonSerializer.Deserialize<BazaArendy>(json) ?? new BazaArendy();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.Unicode;
        Console.InputEncoding = Encoding.Unicode;

        string failShlyah = "baza_arendy.json";
        BazaArendy baza = FailManager.ZavantazhytyZJson(failShlyah);

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ОРЕНДИ АВТО ===");
            Console.WriteLine("1. Ввести тариф оренди");
            Console.WriteLine("2. Зареєструвати клієнта");
            Console.WriteLine("3. Додати авто");
            Console.WriteLine("4. Оформити оренду авто");
            Console.WriteLine("5. Визначити суму оренди клієнта");
            Console.WriteLine("6. Підрахувати загальний прибуток компанії");
            Console.WriteLine("7. Показати всі оренди (відсортовані за сумою)");
            Console.WriteLine("8. Зберегти у JSON файл");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть пункт: ");

            string vybir = Console.ReadLine();

            if (vybir == "1")
            {
                Console.Write("Назва тарифу (напр. Економ, Комфорт): ");
                string nazva = Console.ReadLine();
                Console.Write("Ціна за годину (грн): ");
                double godyna = double.Parse(Console.ReadLine());
                Console.Write("Ціна за день (грн): ");
                double den = double.Parse(Console.ReadLine());

                Tarif t = new Tarif(nazva, godyna, den);
                baza.DodatyTarif(t);
                Console.WriteLine("Тариф додано!");
            }
            else if (vybir == "2")
            {
                int id = baza.Clienty.Count + 1;
                Console.Write("ПІБ клієнта: ");
                string pib = Console.ReadLine();
                Console.Write("Телефон: ");
                string tel = Console.ReadLine();

                Client c = new Client(id, pib, tel);
                baza.DodatyClienta(c);
                Console.WriteLine($"Клієнта зареєстровано з ID = {id}");
            }
            else if (vybir == "3")
            {
                if (baza.Tarify.Count == 0)
                {
                    Console.WriteLine("Спочатку додайте хоча б один тариф!");
                    continue;
                }

                Console.Write("Держномер авто: ");
                string nomer = Console.ReadLine();
                Console.Write("Марка авто: ");
                string marka = Console.ReadLine();

                Console.WriteLine("Доступні тарифи:");
                foreach (var t in baza.Tarify.Values)
                {
                    Console.WriteLine("- " + t.InfoTarif());
                }

                Console.Write("Введіть назву тарифу для цього авто: ");
                string nazvaTarifu = Console.ReadLine();

                if (!baza.Tarify.ContainsKey(nazvaTarifu))
                {
                    Console.WriteLine("Такого тарифу не існує!");
                    continue;
                }

                Avto avto = new Avto(nomer, marka, nazvaTarifu);
                baza.DodatyAvto(avto);
                Console.WriteLine("Авто додано!");
            }
            else if (vybir == "4")
            {
                if (baza.Clienty.Count == 0 || baza.Avtomobili.Count == 0)
                {
                    Console.WriteLine("Потрібно мати хоча б одного клієнта і одне авто!");
                    continue;
                }

                Console.WriteLine("Список клієнтів:");
                foreach (var c in baza.Clienty)
                {
                    Console.WriteLine(c.InfoClient());
                }
                Console.Write("Введіть ID клієнта: ");
                int idClienta = int.Parse(Console.ReadLine());

                Client vybranyiClient = null;
                foreach (var c in baza.Clienty)
                {
                    if (c.Id == idClienta)
                    {
                        vybranyiClient = c;
                        break;
                    }
                }

                if (vybranyiClient == null)
                {
                    Console.WriteLine("Клієнта не знайдено!");
                    continue;
                }

                Console.WriteLine("Список авто:");
                foreach (var a in baza.Avtomobili)
                {
                    Console.WriteLine("- " + a.InfoAvto());
                }
                Console.Write("Введіть держномер авто: ");
                string vybranyiNomer = Console.ReadLine();

                Avto vybraneAvto = null;
                foreach (var a in baza.Avtomobili)
                {
                    if (a.Nomer == vybranyiNomer)
                    {
                        vybraneAvto = a;
                        break;
                    }
                }

                if (vybraneAvto == null)
                {
                    Console.WriteLine("Авто з таким номером не знайдено!");
                    continue;
                }

                Tarif tarifAvto = baza.Tarify[vybraneAvto.NazvaTarifu];

                Console.Write("Тип оплати (1 - погодинна, 2 - денна): ");
                string typVybir = Console.ReadLine();
                string typOplaty = typVybir == "1" ? "година" : "день";

                Console.Write($"Введіть кількість ({typOplaty}): ");
                int kilkist = int.Parse(Console.ReadLine());

                Arenda novaArenda = new Arenda(vybranyiClient, vybraneAvto, tarifAvto, typOplaty, kilkist);
                baza.OformytyArendu(novaArenda);
                Console.WriteLine($"Оренду оформлено! До сплати: {novaArenda.PorahuvatySumu()} грн");
            }
            else if (vybir == "5")
            {
                foreach (var c in baza.Clienty)
                {
                    Console.WriteLine(c.InfoClient());
                }
                Console.Write("Введіть ID клієнта: ");
                int id = int.Parse(Console.ReadLine());
                double suma = baza.SumaClienta(id);
                Console.WriteLine($"Загальна сума оренди клієнта: {suma} грн");
            }
            else if (vybir == "6")
            {
                Console.WriteLine($"Загальний прибуток компанії: {baza.ZagalnyiPrybutok()} грн");
            }
            else if (vybir == "7")
            {
                baza.SpysokArend.Sort();
                Console.WriteLine("Усі оформлені оренди:");
                foreach (var a in baza.SpysokArend)
                {
                    Console.WriteLine(a.InfoArenda());
                }
            }
            else if (vybir == "8")
            {
                FailManager.ZberegtyVJson(failShlyah, baza);
                Console.WriteLine($"Дані збережено у файл {failShlyah}");
            }
            else if (vybir == "0")
            {
                FailManager.ZberegtyVJson(failShlyah, baza);
                break;
            }
            else
            {
                Console.WriteLine("Невідома команда.");
            }
        }
    }
}