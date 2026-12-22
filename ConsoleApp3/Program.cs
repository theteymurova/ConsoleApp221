using System;

public enum Bank
{
    ABB,
    Kapital,
    Leo
}

public abstract class Card
{
    public int Id { get; set; }
    public decimal Balance { get; set; }
    public decimal Bonus { get; set; }
    public string CardNumber { get; set; } = "";
    public Bank Bank { get; set; }

    public abstract bool WithDraw(decimal amount);
}

public sealed class DebitCard : Card
{
    public override bool WithDraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }

        Balance = Balance - amount;
        return true;
    }

    public override string ToString()
    {
        return "Debit Id: " + Id + " Bank: " + Bank + " Nomre: " + this.MaskCardNumber()
            + " Balans: " + Balance + " Bonus: " + Bonus;
    }
}

public sealed class CreditCard : Card
{
    public decimal Limit { get; set; }

    public override bool WithDraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance + Limit)
        {
            return false;
        }

        if (amount <= Balance)
        {
            Balance = Balance - amount;
        }
        else
        {
            decimal missing = amount - Balance;
            Balance = 0;
            Limit = Limit - missing;
        }

        return true;
    }

    public override string ToString()
    {
        return "Credit Id: " + Id + " Bank: " + Bank + " Nomre: " + this.MaskCardNumber()
            + " Balans: " + Balance + " Limit: " + Limit + " Bonus: " + Bonus;
    }
}

public interface ICardService
{
    void AddCard(Card card);
    Card GetCard(string cardNumber);
}

public class CardService : ICardService
{
    static Card[] cards = new Card[100];
    static int count = 0;

    public void AddCard(Card card)
    {
        if (card.CardNumber.Length != 16)
        {
            Console.WriteLine("Xeta: kart nomresi 16 reqem olmalidir");
            return;
        }

        for (int i = 0; i < 16; i++)
        {
            if (card.CardNumber[i] < '0' || card.CardNumber[i] > '9')
            {
                Console.WriteLine("Xeta: kart nomresinde yalniz reqem olmalidir");
                return;
            }
        }

        if (card is CreditCard)
        {
            CreditCard creditCard = (CreditCard)card;

            if (creditCard.Limit <= 0)
            {
                Console.WriteLine("Xeta: limit musbet olmalidir");
                return;
            }
        }

        if (GetCard(card.CardNumber) != null)
        {
            Console.WriteLine("Xeta: bu kart artiq var");
            return;
        }

        if (count == cards.Length)
        {
            Console.WriteLine("Xeta: massiv doludur");
            return;
        }

        cards[count] = card;
        count++;
    }

    public Card GetCard(string cardNumber)
    {
        for (int i = 0; i < count; i++)
        {
            if (cards[i].CardNumber == cardNumber)
            {
                return cards[i];
            }
        }

        return null;
    }
}

public static class CardExtensions
{
    public static string MaskCardNumber(this Card card)
    {
        string first = card.CardNumber.Substring(0, 4);
        string last = card.CardNumber.Substring(12);
        return first + " **** **** " + last;
    }

    public static bool ExpenseWithBonus(this Card card, decimal amount)
    {
        if (card.WithDraw(amount) == false)
        {
            return false;
        }

        if (card.Bank == Bank.ABB)
        {
            card.Bonus = card.Bonus + amount * 2 / 100;
        }
        else if (card.Bank == Bank.Leo)
        {
            card.Bonus = card.Bonus + amount * 4 / 100;
        }
        else if (card.Bank == Bank.Kapital)
        {
            card.Bonus = card.Bonus + amount * 5 / 100;
        }

        return true;
    }
}

public class Program
{
    public static void Main()
    {
        DebitCard debit = new DebitCard();
        debit.Id = 1;
        debit.CardNumber = "1234567812345678";
        debit.Balance = 500;
        debit.Bank = Bank.ABB;

        CreditCard credit = new CreditCard();
        credit.Id = 2;
        credit.CardNumber = "1111222233334444";
        credit.Balance = 100;
        credit.Limit = 500;
        credit.Bank = Bank.Leo;

        CardService service = new CardService();
        service.AddCard(debit);
        service.AddCard(credit);
        service.AddCard(debit);

        debit.ExpenseWithBonus(100);
        credit.ExpenseWithBonus(250);

        Card searchCard = service.GetCard("1111222233334444");
        Console.WriteLine(searchCard);
        Console.WriteLine(debit);
    }
}