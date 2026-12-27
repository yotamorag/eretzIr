using EretzIr.Models;

namespace EretzIr.Interfaces;

// Interface: defines the operations available from the player service.
public interface IPlayerService
{
    Player CreateDefaultPlayer();
    int AddPoint(int currentScore);
}
