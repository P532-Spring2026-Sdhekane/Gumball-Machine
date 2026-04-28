using System;

namespace GumballMachine;

public interface IState
{
    void InsertQuarter();
    void EjectQuarter();
    void TurnCrank();
    void Dispense();
}


public class GumballMachine
{
    public IState SoldOutState    { get; }
    public IState NoQuarterState  { get; }
    public IState HasQuarterState { get; }
    public IState SoldState       { get; }
    public IState WinnerState     { get; }

    private IState _state;

    private int _count;

    public string LastMessage { get; set; } = "";

    public GumballMachine(int numberGumballs)
    {
        SoldOutState    = new SoldOutState(this);
        NoQuarterState  = new NoQuarterState(this);
        HasQuarterState = new HasQuarterState(this);
        SoldState       = new SoldState(this);
        WinnerState     = new WinnerState(this);

        _count = numberGumballs;
        _state = numberGumballs > 0 ? NoQuarterState : SoldOutState;
    }

    public void InsertQuarter() => _state.InsertQuarter();
    public void EjectQuarter()  => _state.EjectQuarter();
    public void TurnCrank()
    {
        _state.TurnCrank();
        _state.Dispense();   
    }

    public void SetState(IState state) => _state = state;

    public int Count => _count;
    public void ReleaseBall()
    {
        if (_count > 0) _count--;
    }

    public IState CurrentState => _state;
    public string StateName => _state.GetType().Name;

    public void Refill(int numGumballs)
    {
        _count = numGumballs;
        if (_count > 0)
        {
            _state = NoQuarterState;
            LastMessage = $"Machine refilled with {numGumballs} gumballs";
        }
        else
        {
            _state = SoldOutState;
            LastMessage = "Refilled with 0 gumballs (still sold out)";
        }
    }
}


public class NoQuarterState : IState
{
    private readonly GumballMachine _machine;
    public NoQuarterState(GumballMachine machine) => _machine = machine;

    public void InsertQuarter()
    {
        _machine.LastMessage = "You inserted a quarter";
        _machine.SetState(_machine.HasQuarterState);
    }

    public void EjectQuarter()
        => _machine.LastMessage = "You haven't inserted a quarter";

    public void TurnCrank()
        => _machine.LastMessage = "You turned but there's no quarter";

    public void Dispense() 
}



public class HasQuarterState : IState
{
    private readonly GumballMachine _machine;
    private readonly Random _random = new Random();

    public HasQuarterState(GumballMachine machine) => _machine = machine;

    public void InsertQuarter()
        => _machine.LastMessage = "You can't insert another quarter";

    public void EjectQuarter()
    {
        _machine.LastMessage = "Quarter returned";
        _machine.SetState(_machine.NoQuarterState);
    }

    public void TurnCrank()
    {
        int winner = _random.Next(10); // 0..9
        if (winner == 0 && _machine.Count > 1)
        {
            _machine.LastMessage = "You turned... LOTTERY! ";
            _machine.SetState(_machine.WinnerState);
        }
        else
        {
            _machine.LastMessage = "You turned... ";
            _machine.SetState(_machine.SoldState);
        }
    }

    public void Dispense() 
}


public class SoldState : IState
{
    private readonly GumballMachine _machine;
    public SoldState(GumballMachine machine) => _machine = machine;

    public void InsertQuarter()
        => _machine.LastMessage = "Please wait, we're already giving you a gumball";

    public void EjectQuarter()
        => _machine.LastMessage = "Sorry, you already turned the crank";

    public void TurnCrank()
        => _machine.LastMessage = "Turning twice doesn't get you another gumball!";

    public void Dispense()
    {
        _machine.LastMessage += "A gumball comes rolling out the slot";
        _machine.ReleaseBall();

        if (_machine.Count == 0)
        {
            _machine.LastMessage += " | Oops, out of gumballs!";
            _machine.SetState(_machine.SoldOutState);
        }
        else
        {
            _machine.SetState(_machine.NoQuarterState);
        }
    }
}

public class WinnerState : IState
{
    private readonly GumballMachine _machine;
    public WinnerState(GumballMachine machine) => _machine = machine;

    public void InsertQuarter()
        => _machine.LastMessage = "Please wait, we're already giving you a gumball";

    public void EjectQuarter()
        => _machine.LastMessage = "Sorry, you already turned the crank";

    public void TurnCrank()
        => _machine.LastMessage = "Turning twice doesn't get you another gumball!";

    public void Dispense()
    {
        _machine.LastMessage += "A gumball comes rolling out the slot";
        _machine.ReleaseBall();

        if (_machine.Count > 0)
        {
            _machine.LastMessage += " | A SECOND gumball comes rolling out!";
            _machine.ReleaseBall();
        }

        if (_machine.Count == 0)
        {
            _machine.LastMessage += " | Oops, out of gumballs!";
            _machine.SetState(_machine.SoldOutState);
        }
        else
        {
            _machine.SetState(_machine.NoQuarterState);
        }
    }
}

public class SoldOutState : IState
{
    private readonly GumballMachine _machine;
    public SoldOutState(GumballMachine machine) => _machine = machine;

    public void InsertQuarter()
        => _machine.LastMessage = "You can't insert a quarter, the machine is sold out";

    public void EjectQuarter()
        => _machine.LastMessage = "You can't eject, you haven't inserted a quarter yet";

    public void TurnCrank()
        => _machine.LastMessage = "You turned, but there are no gumballs";

    public void Dispense()
        => _machine.LastMessage = "No gumball dispensed";
}