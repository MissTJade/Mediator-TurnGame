namespace Mediator.Unts;
interface ICommandCenter
{
    public void Send(Unit sender, string message);
}
class CentralCommand : ICommandCenter
{
    internal Unit ICC_DroneUnit { get; set; }
    internal Unit ICC_InfantryUnit { get; set; }
    internal Unit ICC_TankUnit { get; set; }

    public void Send(Unit u_Receiver, string message) // Send message to specific target, based on receiver's name
    {
        switch (u_Receiver.s_UnitName)
        {
            case "Drone":
                ICC_DroneUnit.Receive(message);
                break;
            case "Infantry":
                ICC_InfantryUnit.Receive(message);
                break;
            case "Tank":
                ICC_TankUnit.Receive(message);
                break;
            default:
                Console.WriteLine(message);
                break;
        }
    }
}
abstract class Unit
{
    ICommandCenter _ICC;
    internal void SetMediator(ICommandCenter ICC) => _ICC = ICC;

    internal string s_UnitName { get; set; } = "";
    internal int i_AmmoCount { get; set; }
    internal int i_MaxAmmoCount { get; set; }
    internal int i_AttackDamage { get; set; }
    internal decimal d_Health { get; set; }
    internal decimal d_MaxHealth { get; set; }
    internal bool b_HasFled { get; set; } = false; // has it fled the battlefield

    internal abstract void F_InitilizeUnit();

    internal void F_AlertCommand(Unit u_WhichUnit, string message)
    {
        _ICC.Send(u_WhichUnit, message);
    }

    internal void Receive(string message)
    {
        switch (message) // Pick appropriate action, based on which order was sent
        {
            case "ATTACK":
                Console.WriteLine($"{s_UnitName} prepares for combat.\n");
                break;
            case "HOLD":
                Console.WriteLine($"{s_UnitName} enters the backlines.\n");
                i_AmmoCount = i_MaxAmmoCount;
                d_Health = d_MaxHealth;
                break;
            case "RETREAT":
                if(b_HasFled == true)
                {
                    break;
                }
                else
                {
                    Console.WriteLine($"{s_UnitName} NIGERUNDAYO!!!\n");
                    b_HasFled = true;
                    break;
                }
            default:
                Console.WriteLine(message);
                break;
        }
    }
}

class DroneUnit : Unit
{
    internal override void F_InitilizeUnit()
    {
        s_UnitName = "Drone";
        i_MaxAmmoCount = 15;
        i_AmmoCount = i_MaxAmmoCount;
        i_AttackDamage = 5;
        d_MaxHealth = 50;
        d_Health = d_MaxHealth;
    }
}
class InfantryUnit : Unit
{
    internal override void F_InitilizeUnit()
    {
        s_UnitName = "Infantry";
        i_MaxAmmoCount = 10;
        i_AmmoCount = i_MaxAmmoCount;
        i_AttackDamage = 15;
        d_MaxHealth = 100;
        d_Health = d_MaxHealth;
    }
}
class TankUnit : Unit
{
    internal override void F_InitilizeUnit()
    {
        s_UnitName = "Tank";
        i_MaxAmmoCount = 5;
        i_AmmoCount = i_MaxAmmoCount;
        i_AttackDamage = 25;
        d_MaxHealth = 200;
        d_Health = d_MaxHealth;
    }
}
