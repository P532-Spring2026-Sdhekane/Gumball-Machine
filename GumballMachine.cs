using System;

namespace GumballMachine;

// Plain port of the Head First Java GumballMachine class.
// NO design patterns - just integer state constants and if/else branches.
public class GumballMachine
{
    // The four states from the state diagram
    public const int SOLD_OUT   = 0;
    public const int NO_QUARTER = 1;
    public const int HAS_QUARTER = 2;
    public const int SOLD       = 3;
     public const int WINNER     = 4;

    // Current state - starts in SOLD_OUT until we're loaded with gumballs
    private int state = SOLD_OUT;

    // How many gumballs are left in the machine
    private int count = 0;
    private readonly Random _random = new Random();
    // Last human-readable message produced by an action (for the UI to show)
    public string LastMessage { get; private set; } = "";

    public int State => state;
    public int Count => count;

    public string StateName => state switch
    {
        SOLD_OUT    => "SOLD_OUT",
        NO_QUARTER  => "NO_QUARTER",
        HAS_QUARTER => "HAS_QUARTER",
        SOLD        => "SOLD",
        WINNER      => "WINNER",
        _           => "UNKNOWN"
    };

    public GumballMachine(int count)
    {
        this.count = count;
        if (count > 0)
        {
            state = NO_QUARTER;
        }
    }

    // Customer inserts a quarter
    public void InsertQuarter()
    {
        if (state == HAS_QUARTER)
        {
            LastMessage = "You can't insert another quarter";
        }
        else if (state == NO_QUARTER)
        {
            state = HAS_QUARTER;
            LastMessage = "You inserted a quarter";
        }
        else if (state == SOLD_OUT)
        {
            LastMessage = "You can't insert a quarter, the machine is sold out";
        }
        else if (state == SOLD)
        {
            LastMessage = "Please wait, we're already giving you a gumball";
        }
    }

    // Customer changes their mind and wants the quarter back
    public void EjectQuarter()
    {
        if (state == HAS_QUARTER)
        {
            LastMessage = "Quarter returned";
            state = NO_QUARTER;
        }
        else if (state == NO_QUARTER)
        {
            LastMessage = "You haven't inserted a quarter";
        }
        else if (state == SOLD)
        {
            LastMessage = "Sorry, you already turned the crank";
        }
        else if (state == SOLD_OUT)
        {
            LastMessage = "You can't eject, you haven't inserted a quarter yet";
        }
    }

    // Customer turns the crank
    public void TurnCrank()
    {
        if (state == SOLD || state == WINNER)
        {
            LastMessage = "Turning twice doesn't get you another gumball!";
        }
        else if (state == NO_QUARTER)
        {
            LastMessage = "You turned but there's no quarter";
        }
        else if (state == SOLD_OUT)
        {
            LastMessage = "You turned, but there are no gumballs";
        }
        else if (state == HAS_QUARTER)
        {
            LastMessage = "You turned... ";
            state = SOLD;
            Dispense();
        }
        else if (state == HAS_QUARTER)
        {
            int winner = _random.Next(10); 
            if (winner == 0 && count > 1)
            {
                LastMessage = "You turned... LOTTERY! ";
                state = WINNER;
            }
            else
            {
                LastMessage = "You turned... ";
                state = SOLD;
            }
            Dispense();
        }
    }

    // Internal: dispense a gumball (called from TurnCrank when state == SOLD)
    private void Dispense()
    {
        if (state == SOLD)
        {
            LastMessage += "A gumball comes rolling out the slot";
            count = count - 1;
            if (count == 0)
            {
                LastMessage += " | Oops, out of gumballs!";
                state = SOLD_OUT;
            }
            //Random_winner = new Random().Next(10) == 0; 
            //if (Random_winner && count > 0)
            //{
            //    LastMessage += " | You win a second gumball!";
            //    count = count - 1;
            //}   
            else
            {
                state = NO_QUARTER;
            }
        }
        else if (state == WINNER)
        {
            LastMessage += "A gumball comes rolling out the slot";
            count = count - 1;

            if (count > 0)
            {
                LastMessage += " | A SECOND gumball comes rolling out!";
                count = count - 1;
            }
 
            if (count == 0)
            {
                LastMessage += " | Oops, out of gumballs!";
                state = SOLD_OUT;
            }
            else
            {
                state = NO_QUARTER;
            }
        }
        else if (state == NO_QUARTER)
        {
            LastMessage = "You need to pay first";
        }
        else if (state == SOLD_OUT)
        {
            LastMessage = "No gumball dispensed";
        }
        else if (state == HAS_QUARTER)
        {
            LastMessage = "No gumball dispensed";
        }
    }

    // Refill / reset helper so the UI can demo the full lifecycle
    public void Refill(int numGumballs)
    {
        count = numGumballs;
        if (count > 0)
        {
            state = NO_QUARTER;
            LastMessage = $"Machine refilled with {numGumballs} gumballs";
        }
        else
        {
            state = SOLD_OUT;
            LastMessage = "Refilled with 0 gumballs (still sold out)";
        }
    }
}
