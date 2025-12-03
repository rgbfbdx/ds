using System;

class Program
{
    static void Main()
    {
        Action showTime = () => Console.WriteLine(DateTime.Now.ToLongTimeString());
        Action showDate = () => Console.WriteLine(DateTime.Now.ToShortDateString());
        Action showDay = () => Console.WriteLine(DateTime.Now.DayOfWeek);

        Func<double, double, double, double> triangleArea = (a, b, c) =>
        {
            double p = (a + b + c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        };

        Func<double, double, double> rectArea = (w, h) => w * h;

        showTime();
        showDate();
        showDay();

        Console.WriteLine(triangleArea(3, 4, 5));
        Console.WriteLine(rectArea(5, 10));
    }
}
   


using System;

class CreditCard
{
    public string Number { get; set; }
    public string Owner { get; set; }
    public DateTime Expire { get; set; }

    private int pin;
    public int PIN
    {
        get => pin;
        set
        {
            pin = value;
            OnPinChanged?.Invoke();
        }
    }

    public double CreditLimit { get; set; }
    public double Money { get; private set; }

    public event Action OnDeposit;
    public event Action OnWithdraw;
    public event Action OnCreditStart;
    public event Action OnTargetReached;
    public event Action OnPinChanged;

    public double TargetSum { get; set; }

    public void Deposit(double sum)
    {
        Money += sum;
        OnDeposit?.Invoke();
        if (Money >= TargetSum) OnTargetReached?.Invoke();
    }

    public void Withdraw(double sum)
    {
        if (sum > Money && sum <= Money + CreditLimit)
            OnCreditStart?.Invoke();

        Money -= sum;
        OnWithdraw?.Invoke();
    }
}
