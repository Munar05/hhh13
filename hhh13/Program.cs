public interface IVendingState
{
    void SelectTicket(VendingMachine vm, string ticketCode);
    void InsertMoney(VendingMachine vm, decimal amount);
    void Cancel(VendingMachine vm);
    void Dispense(VendingMachine vm);
}

public class VendingMachine
{
    public IVendingState State { get; set; }
    public decimal InsertedAmount { get; set; }
    public decimal TicketPrice { get; set; }
    public string SelectedTicket { get; set; }

    public VendingMachine()
    {
        State = new IdleState();
        InsertedAmount = 0;
        TicketPrice = 0;
        SelectedTicket = null;
    }

    public void SelectTicket(string ticketCode, decimal price)
    {
        TicketPrice = price;
        SelectedTicket = ticketCode;
        State.SelectTicket(this, ticketCode);
    }

    public void InsertMoney(decimal amount)
    {
        State.InsertMoney(this, amount);
    }

    public void Cancel()
    {
        State.Cancel(this);
    }

    public void Dispense()
    {
        State.Dispense(this);
    }

    public void Reset()
    {
        InsertedAmount = 0;
        TicketPrice = 0;
        SelectedTicket = null;
        State = new IdleState();
    }
}

public class IdleState : IVendingState
{
    public void SelectTicket(VendingMachine vm, string ticketCode)
    {
        System.Console.WriteLine($"Билет {ticketCode} выбран. Переход в состояние WaitingForMoney.");
        vm.State = new WaitingForMoneyState();
    }

    public void InsertMoney(VendingMachine vm, decimal amount)
    {
        System.Console.WriteLine("Сначала выберите билет.");
    }

    public void Cancel(VendingMachine vm)
    {
        System.Console.WriteLine("Нет транзакции для отмены.");
    }

    public void Dispense(VendingMachine vm)
    {
        System.Console.WriteLine("Невозможно выдать: билет не выбран и деньги не внесены.");
    }
}

public class WaitingForMoneyState : IVendingState
{
    public void SelectTicket(VendingMachine vm, string ticketCode)
    {
        System.Console.WriteLine("Билет уже выбран. Можете вставлять деньги или отменить.");
    }

    public void InsertMoney(VendingMachine vm, decimal amount)
    {
        vm.InsertedAmount += amount;
        System.Console.WriteLine($"Внесено {vm.InsertedAmount} из {vm.TicketPrice}.");
        if (vm.InsertedAmount >= vm.TicketPrice)
        {
            vm.State = new MoneyReceivedState();
            System.Console.WriteLine("Достаточно денег — переход в MoneyReceived.");
        }
    }

    public void Cancel(VendingMachine vm)
    {
        System.Console.WriteLine("Транзакция отменена на этапе ожидания денег. Возврат средств (если были).");
        vm.Reset();
    }

    public void Dispense(VendingMachine vm)
    {
        System.Console.WriteLine("Недостаточно денег для выдачи.");
    }
}

public class MoneyReceivedState : IVendingState
{
    public void SelectTicket(VendingMachine vm, string ticketCode)
    {
        System.Console.WriteLine("Транзакция в процессе — отмените текущую, чтобы выбрать другой билет.");
    }

    public void InsertMoney(VendingMachine vm, decimal amount)
    {
        vm.InsertedAmount += amount;
        System.Console.WriteLine($"Дополнительный ввод: всего {vm.InsertedAmount}.");
    }

    public void Cancel(VendingMachine vm)
    {
        System.Console.WriteLine("Транзакция отменена после приема денег. Возврат средств.");
        vm.Reset();
    }

    public void Dispense(VendingMachine vm)
    {
        System.Console.WriteLine($"Выдача билета {vm.SelectedTicket}. Сдача: {vm.InsertedAmount - vm.TicketPrice}");
        vm.State = new TicketDispensedState();
    }
}

public class TicketDispensedState : IVendingState
{
    public void SelectTicket(VendingMachine vm, string ticketCode)
    {
        System.Console.WriteLine("Пожалуйста, дождитесь окончания транзакции.");
    }

    public void InsertMoney(VendingMachine vm, decimal amount)
    {
        System.Console.WriteLine("Транзакция завершена, вставлять деньги нельзя.");
    }

    public void Cancel(VendingMachine vm)
    {
        System.Console.WriteLine("Невозможно отменить — билет уже выдан.");
    }

    public void Dispense(VendingMachine vm)
    {
        System.Console.WriteLine("Билет уже выдан. Возврат в Idle.");
        vm.Reset();
    }
}

public class Program
{
    public static void Main()
    {
        var vm = new VendingMachine();

        vm.SelectTicket("A1", 50m);

        vm.InsertMoney(20m);
        vm.InsertMoney(30m);

        vm.Dispense();

        vm.SelectTicket("B2", 75m);
        vm.Cancel(); 
    }
}
