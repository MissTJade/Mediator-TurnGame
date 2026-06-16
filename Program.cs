namespace Mediator;

using Mediator.GmLgc;
using Mediator.Unts;

class Program
{
    static internal List<Unit> uL_ListOfAvailableUnits = new List<Unit>();
    static void Main()
    {
        Console.WriteLine(@$"POV: You're a leader at your local Command Centre, defending against ""Abnormal, but mortal, SCPs""");
        Console.WriteLine("You're commanding 3 units: Drone, Infantry and Tank. Each unit deals more damage than the former, but has a higher chance of taking damage");
        Console.WriteLine("You gotta survive for a bit - good luck!");
        Console.WriteLine("(PS - If you're out of units, you lose)\n");

        Console.WriteLine(@"Type in anything to continue --- Type ""Exit"" to quit the game");
        if(Console.ReadLine().ToUpper() == "EXIT")
        {
            Console.WriteLine(@"Bai bai!");
            Environment.Exit(0);
        }
        Program program = new Program();

        var v_CC = new CentralCommand(); // Start initialization
        var v_DroneUnit = new DroneUnit();
        var v_InfantryUnit = new InfantryUnit();
        var v_TankUnit = new TankUnit();
        
        
        v_DroneUnit.SetMediator(v_CC); // continue.
        v_InfantryUnit.SetMediator(v_CC);
        v_TankUnit.SetMediator(v_CC);

        v_CC.ICC_DroneUnit = v_DroneUnit; // keep going..
        uL_ListOfAvailableUnits.Add(v_DroneUnit);
        v_CC.ICC_InfantryUnit = v_InfantryUnit;
        uL_ListOfAvailableUnits.Add(v_InfantryUnit);
        v_CC.ICC_TankUnit = v_TankUnit;
        uL_ListOfAvailableUnits.Add(v_TankUnit);

        v_DroneUnit.F_InitilizeUnit(); // almost there...
        v_InfantryUnit.F_InitilizeUnit();
        v_TankUnit.F_InitilizeUnit();

        string s_CheckedInput; // Ah, there we go.
        C_GameLogicData.F_SpawnNewEnemy();
        List<Unit> uL_ActiveFightParticipants = new List<Unit>();
        
        while (C_GameLogicData.i_VictoriesCount < 3) // Start combat against <X> enemies, currently 3
        {
            Console.WriteLine(@$"Your opponent is: ""{C_GameLogicData.s_EnemyName}"", with {C_GameLogicData.i_EnemyHealth} HP" + "\n"); // Show current opponent
            foreach (var v_CurrentUnit in uL_ListOfAvailableUnits) // Go through each unit in the list, and do some action
            {
                if (v_CurrentUnit.b_HasFled) // Do a comedic twist on the "Retreat" mechanic - aka, remove from the play ;)
                {
                    Console.WriteLine($"{v_CurrentUnit.s_UnitName} has fled the battlefield...\n...\noh, it seems that {v_CurrentUnit.s_UnitName} got blown up while running away... well sh*t\n");
                    uL_ListOfAvailableUnits.Remove(v_CurrentUnit);
                    Thread.Sleep(1000);
                    break;
                }
                C_GameLogic.F_CheckUnitState(v_CurrentUnit);
                Console.WriteLine($"What orders will you give to your {v_CurrentUnit.s_UnitName} unit? (Attack/Hold/Retreat)");
                while (true)
                {
                    s_CheckedInput = Console.ReadLine().ToUpper(); // Ask user for order to execute
                    switch (s_CheckedInput)
                    {
                        case "ATTACK":
                            v_CC.Send(v_CurrentUnit, s_CheckedInput);
                            uL_ActiveFightParticipants.Add(v_CurrentUnit);
                            break;
                        case "HOLD":
                            v_CC.Send(v_CurrentUnit, s_CheckedInput);
                            break;
                        case "RETREAT":
                            v_CC.Send(v_CurrentUnit, s_CheckedInput);
                            break;
                        default:
                            Console.WriteLine($"Invalid order {s_CheckedInput}");
                            Console.WriteLine($"What ACTUAL orders will you give to your {v_CurrentUnit.s_UnitName} unit? (Attack/Hold/Retreat)");
                            continue;
                    }
                    break;
                }
            }
            if (uL_ActiveFightParticipants.Count > 0)
            {
                C_GameLogic.F_ExecuteMainGameLoop(uL_ActiveFightParticipants);
                uL_ActiveFightParticipants.Clear();
            }
            else if (uL_ListOfAvailableUnits.Count == 0)
            {
                C_GameLogic.F_GameOver("Out Of Units");
            }
            else
            {
                Console.WriteLine(@"General Grievous: ""YOU IDIOT, WHY HAVEN'T YOU SENT OUT ANY DROIDS!?!?!?!"""+"\n");
            }
        }
        Console.WriteLine("ALERT! T-32 Tactical Blue Shell inbound. ALL UNITS RETREAT --- I REPEAT, ALL UNITS RETREAT");

        Console.WriteLine("\nYOU'RE WINNER!\n(Press any key to continue)");
        Console.ReadLine();
    }
}