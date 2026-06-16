namespace Mediator.GmLgc;

using Mediator.Unts;

static class C_GameLogic
{
    static internal void F_GameOver(string s_Cause)
    {
        switch (s_Cause.ToUpper())
        {
            case "OUT OF UNITS":
                Console.WriteLine("You're out of available units - GAME OVER\n(Press any key to exit)");
                break;
            default:
                Console.WriteLine("GAME OVER\n(Press any key to exit)");
                break;
        }
        Console.ReadLine();
        Environment.Exit(0);
    }
    static internal void F_CheckUnitState(Unit u_Executer)
    {
        if (u_Executer.d_Health <= 25) // If low on HP, warn user
        {
            u_Executer.F_AlertCommand(u_Executer, $"Warning! {u_Executer.s_UnitName}'s low health: ({u_Executer.d_Health} HP). Requesting backup.");
        }
        else // Print normal HP stats otherwise
        {
            u_Executer.F_AlertCommand(u_Executer, $"{u_Executer.s_UnitName}'s at: {u_Executer.d_Health}/{u_Executer.d_MaxHealth}HP");
        }

        if (u_Executer.i_AmmoCount <= u_Executer.i_MaxAmmoCount * 0.2)  // If low on Ammo, warn user
        {
            u_Executer.F_AlertCommand(u_Executer, $"Warning! {u_Executer.s_UnitName}'s low on ammo: {u_Executer.i_AmmoCount} (Max: {u_Executer.i_MaxAmmoCount}). Requesting backup.");
        }
        else // Print normal ammo stats otherwise
        {
            u_Executer.F_AlertCommand(u_Executer, $"{u_Executer.s_UnitName}'s got loads of ammo: {u_Executer.i_AmmoCount} (Max: {u_Executer.i_MaxAmmoCount})");
        }
    }
    static internal void F_ExecuteMainGameLoop(List<Unit> sL_AttackingUnits)
    {
        int i_TotalDamageInTurn = 0;
        Random random = new Random();
        // do game logic
        foreach (var v_Attacker in sL_AttackingUnits)
        {
            if (v_Attacker.i_AmmoCount != 0) // Add damage to total and subtract ammo
            {
                i_TotalDamageInTurn += v_Attacker.i_AttackDamage;
                v_Attacker.i_AmmoCount--;
            }
            else // If attacker DOESN'T have any ammo, print an alert
            {
                Console.WriteLine($"ALERT! {v_Attacker.s_UnitName} cannot deal damage, it is out of ammo!");
            }
            v_Attacker.d_Health -= v_Attacker.d_MaxHealth / 4;
            if (v_Attacker.d_Health == 0)
            {
                Program.uL_ListOfAvailableUnits.Remove(v_Attacker);
                Console.WriteLine($"ALERT! {v_Attacker.s_UnitName} DIED!");
            }
        }
        C_GameLogicData.i_EnemyHealth -= i_TotalDamageInTurn; // Deal damage

        if (C_GameLogicData.i_EnemyHealth <= 0) // If enemy's defeated, let the user know, reroll a new one and increment the victories count
        {
            Console.WriteLine($@"You have defeated ""{C_GameLogicData.s_EnemyName}"" and dealth an extra {C_GameLogicData.i_EnemyHealth * (-1)} points of damage");
            C_GameLogicData.F_SpawnNewEnemy();
            C_GameLogicData.i_VictoriesCount++;
        }
        return;
    }
}
internal class C_GameLogicData
{
    internal static int i_VictoriesCount = 0;
    static List<string> sL_EnemyNames = new List<string> { "T-52 Apache Attack Helicopter", "George", "Your Mom, Somehow" };
    static internal int i_EnemyHealth { get; set; }
    static internal string s_EnemyName { get; set; } = "";
    static internal void F_SpawnNewEnemy()
    {
        Random random = new Random();
        s_EnemyName = sL_EnemyNames[random.Next(0, 3)]; // Pick a random enemy name from list
        if (s_EnemyName == "George") // If it's George, set their HP to 1 - cause funny
        {
            i_EnemyHealth = 1;
        }
        else
        {
            i_EnemyHealth = random.Next(4, 21) * 5; // Randomize HP (from 20-100) in multiples of 5
        }
    }
}