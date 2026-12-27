using System.Windows.Input;
using EretzIr.Interfaces;
using EretzIr.Models;

namespace EretzIr.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly IPlayerService _playerService;
    private readonly Player _player;

    public string PlayerName => _player.Name;

    public int Score
    {
        get => _player.Score;
        private set
        {
            if (_player.Score == value)
                return;

            _player.Score = value;
            OnPropertyChanged();
        }
    }

    public ICommand AddPointCommand { get; }
    public ICommand ResetCommand { get; }

    public MainViewModel(IPlayerService playerService)
    {
        _playerService = playerService;
        _player = _playerService.CreateDefaultPlayer();

        AddPointCommand = new Command(AddPoint);
        ResetCommand = new Command(Reset);
    }

    private void AddPoint()
    {
        Score = _playerService.AddPoint(Score);
    }

    private void Reset()
    {
        Score = 0;
    }
}
