using static System.Console;

namespace Observer.NetOptimized;

/// <summary>
/// Demonstrates the Observer design pattern.
/// </summary>
public class Program
{
    public static void Main()
    {
        var ibm = new IBM(120.00);

        var sorros = new Investor { Name = "Sorros" };
        var berkshire = new Investor { Name = "Berkshire" };

        ibm.Attach(sorros);
        ibm.Attach(berkshire);

        ibm.Price = 120.10;
        ibm.Price = 121.00;
        ibm.Price = 120.50;
        ibm.Price = 120.75;

        ibm.Detach(berkshire);
        ibm.Price = 121.25;

        ReadKey();
    }
}

/// <summary>
/// Contains the information sent to observers when a stock changes.
/// </summary>
public sealed class ChangeEventArgs : EventArgs
{
    public required string Symbol { get; init; }

    public double Price { get; init; }
}

/// <summary>
/// The subject in the Observer pattern.
/// </summary>
public abstract class Stock(string symbol, double price)
{
    private readonly string symbol = symbol;
    private double price = price;

    public event EventHandler<ChangeEventArgs>? Change;

    public double Price
    {
        get => price;
        set
        {
            if (price == value)
            {
                return;
            }

            price = value;
            OnChange(new ChangeEventArgs
            {
                Symbol = symbol,
                Price = price
            });
        }
    }

    public void Attach(IInvestor investor)
    {
        ArgumentNullException.ThrowIfNull(investor);
        Change += investor.Update;
    }

    public void Detach(IInvestor investor)
    {
        ArgumentNullException.ThrowIfNull(investor);
        Change -= investor.Update;
    }

    protected virtual void OnChange(ChangeEventArgs e)
    {
        Change?.Invoke(this, e);
    }
}

/// <summary>
/// A concrete subject representing IBM stock.
/// </summary>
public sealed class IBM(double price) : Stock("IBM", price)
{
}

/// <summary>
/// The observer contract.
/// </summary>
public interface IInvestor
{
    void Update(object? sender, ChangeEventArgs e);
}

/// <summary>
/// A concrete observer that receives stock price changes.
/// </summary>
public sealed class Investor : IInvestor
{
    public required string Name { get; init; }

    public void Update(object? sender, ChangeEventArgs e)
    {
        WriteLine("Notified {0} of {1}'s change to {2:C}", Name, e.Symbol, e.Price);
    }
}
