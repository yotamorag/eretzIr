using EretzIr.Interfaces;
using EretzIr.Models;

namespace EretzIr.Services;

// Service: holds reusable application logic outside the ViewModel.
public class PlayerService : IPlayerService
{
    public Player CreateDefaultPlayer()
    {
        return new Player
        {
            Name = "שחקן ארץ עיר",
            Score = 0
        };
    }

    public int AddPoint(int currentScore)
    {
        return currentScore + 1;
    }
}
